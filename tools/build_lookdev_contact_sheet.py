#!/usr/bin/env python3
"""Generate an 8-scene side-by-side contact sheet and luminance/saturation audit JSON."""

from __future__ import annotations

import colorsys
import json
import sys
from pathlib import Path

from PIL import Image, ImageDraw, ImageOps

SCENE_PAIRS: list[tuple[str, str, str, str]] = [
    ("01", "Ghost Fleet", "01-Ghost-Fleet.png", "ghost_ring_unity_ref01_eva.png"),
    ("02", "Docking Approach", "02-Docking-Approach.png", "reference02_same_angle.png"),
    ("03", "Crew Airlock", "03-Crew-Airlock.png", "reference03_same_angle.png"),
    ("04", "Data Core Recovery", "04-Data-Core-Recovery.png", "reference04_same_angle.png"),
    ("05", "Habitat Ring", "05-Habitat-Ring.png", "reference05_same_angle.png"),
    ("06", "Cryogenic Archive", "06-Cryogenic-Archive.png", "reference06_same_angle.png"),
    ("07", "Hull Breach", "07-Hull-Breach.png", "reference07_same_angle.png"),
    ("08", "Drone Upgrade", "08-Drone-Upgrade.png", "reference08_same_angle.png"),
]


def _compute_image_metrics(path: Path) -> dict[str, float]:
    """Compute Rec.709 luminance stats, mean HSV saturation, and clip percentages."""
    with Image.open(path) as img:
        rgb = img.convert("RGB")
        # Downsample cleanly for fast deterministic summary stats.
        rgb.thumbnail((400, 225), Image.Resampling.BILINEAR)
        pixels = list(rgb.get_flattened_data())

    n = len(pixels)
    if n == 0:
        return {"mean": 0.0, "p10": 0.0, "p90": 0.0, "std": 0.0, "sat_mean": 0.0, "shadow_clip_pct": 0.0, "highlight_clip_pct": 0.0}

    lums: list[float] = []
    sat_sum = 0.0
    shadow_clip = 0
    highlight_clip = 0

    for r, g, b in pixels:
        rf, gf, bf = r / 255.0, g / 255.0, b / 255.0
        lum = 0.2126 * rf + 0.7152 * gf + 0.0722 * bf
        lums.append(lum)
        if lum <= 0.02:
            shadow_clip += 1
        if lum >= 0.98:
            highlight_clip += 1
        _, sat, _ = colorsys.rgb_to_hsv(rf, gf, bf)
        sat_sum += sat

    lums.sort()
    mean = sum(lums) / n
    var = sum((x - mean) ** 2 for x in lums) / n
    p10 = lums[min(n - 1, int(0.10 * n))]
    p90 = lums[min(n - 1, int(0.90 * n))]

    return {
        "mean": round(mean, 4),
        "p10": round(p10, 4),
        "p90": round(p90, 4),
        "std": round(var ** 0.5, 4),
        "sat_mean": round(sat_sum / n, 4),
        "shadow_clip_pct": round(100.0 * shadow_clip / n, 2),
        "highlight_clip_pct": round(100.0 * highlight_clip / n, 2),
    }


def _fit_tile(path: Path, size: tuple[int, int]) -> Image.Image:
    with Image.open(path) as img:
        return ImageOps.pad(img.convert("RGB"), size, method=Image.Resampling.BILINEAR, color=(14, 16, 20))


def _missing_tile(label: str, size: tuple[int, int]) -> Image.Image:
    tile = Image.new("RGB", size, (28, 30, 36))
    draw = ImageDraw.Draw(tile)
    draw.rectangle([4, 4, size[0] - 5, size[1] - 5], outline=(90, 96, 108), width=2)
    draw.text((16, size[1] // 2 - 8), f"MISSING: {label}", fill=(210, 214, 224))
    return tile


def build_contact_sheet(
    root: Path,
    sheet_path: Path | None = None,
    json_path: Path | None = None,
    tile_size: tuple[int, int] = (480, 270),
) -> dict:
    """Build the 4x2 reference-vs-render contact sheet and audit JSON under *root*."""
    ref_dir = root / "references"
    shot_dir = root / "build" / "unity-validation" / "screenshots"
    reports_dir = root / "build" / "unity-validation" / "reports"
    sheet_out = sheet_path or (reports_dir / "all_scenes_contact_sheet.png")
    json_out = json_path or (reports_dir / "all_scenes_audit.json")
    sheet_out.parent.mkdir(parents=True, exist_ok=True)
    json_out.parent.mkdir(parents=True, exist_ok=True)

    tw, th = tile_size
    pad = 12
    label_h = 26
    pair_w = tw * 2 + 4
    cols, rows = 2, 4
    canvas_w = pad + cols * (pair_w + pad)
    canvas_h = pad + rows * (th + label_h + pad)
    canvas = Image.new("RGB", (canvas_w, canvas_h), (10, 12, 16))
    draw = ImageDraw.Draw(canvas)

    scenes_report: list[dict] = []
    for idx, (num, title, ref_name, shot_name) in enumerate(SCENE_PAIRS):
        col = idx % cols
        row = idx // cols
        x0 = pad + col * (pair_w + pad)
        y0 = pad + row * (th + label_h + pad)

        ref_path = ref_dir / ref_name
        shot_path = shot_dir / shot_name
        ref_exists = ref_path.is_file()
        shot_exists = shot_path.is_file()

        ref_metrics = _compute_image_metrics(ref_path) if ref_exists else None
        shot_metrics = _compute_image_metrics(shot_path) if shot_exists else None
        lum_delta = (
            round(shot_metrics["mean"] - ref_metrics["mean"], 4)
            if (ref_metrics is not None and shot_metrics is not None)
            else None
        )

        ref_tile = _fit_tile(ref_path, tile_size) if ref_exists else _missing_tile(ref_name, tile_size)
        shot_tile = _fit_tile(shot_path, tile_size) if shot_exists else _missing_tile(shot_name, tile_size)
        canvas.paste(ref_tile, (x0, y0 + label_h))
        canvas.paste(shot_tile, (x0 + tw + 4, y0 + label_h))

        header = f"Scene {num} - {title}  |  Left: Reference   Right: Unity Render"
        if lum_delta is not None:
            header += f"  |  lum={shot_metrics['mean']:.3f} (ref {ref_metrics['mean']:.3f}, delta {lum_delta:+.3f})"
        draw.text((x0 + 4, y0 + 6), header, fill=(225, 230, 240))

        scenes_report.append(
            {
                "scene": num,
                "title": title,
                "reference": ref_name,
                "render": shot_name,
                "reference_present": ref_exists,
                "render_present": shot_exists,
                "reference_metrics": ref_metrics,
                "render_metrics": shot_metrics,
                "luminance_mean_delta": lum_delta,
            }
        )

    canvas.save(sheet_out)
    payload = {
        "contact_sheet": str(sheet_out),
        "scene_count": len(scenes_report),
        "renders_present": sum(1 for item in scenes_report if item["render_present"]),
        "references_present": sum(1 for item in scenes_report if item["reference_present"]),
        "scenes": scenes_report,
    }
    json_out.write_text(json.dumps(payload, indent=2) + "\n", encoding="utf-8")
    return payload


def main() -> int:
    root = Path(sys.argv[1]).resolve() if len(sys.argv) > 1 else Path(__file__).resolve().parents[1]
    payload = build_contact_sheet(root)
    print(f"CONTACT_SHEET_OK: {payload['contact_sheet']}")
    print(f"AUDIT_JSON_OK: renders={payload['renders_present']}/{payload['scene_count']}")
    for s in payload["scenes"]:
        rm = s["reference_metrics"]
        sm = s["render_metrics"]
        if rm and sm:
            print(
                f"  Scene {s['scene']} ({s['title']}): "
                f"mean={sm['mean']:.3f} (ref {rm['mean']:.3f}, d={s['luminance_mean_delta']:+.3f}) "
                f"p10={sm['p10']:.3f} p90={sm['p90']:.3f} sat={sm['sat_mean']:.3f} "
                f"shClip={sm['shadow_clip_pct']:.1f}% hiClip={sm['highlight_clip_pct']:.1f}%"
            )
        else:
            print(f"  Scene {s['scene']} ({s['title']}): MISSING ref={s['reference_present']} render={s['render_present']}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
