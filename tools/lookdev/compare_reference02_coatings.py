"""Compare native radial coating and frame finish at unchanged cameras."""
import argparse
from pathlib import Path
from PIL import Image
from compare_reference02 import strip

ROOT = Path(__file__).resolve().parents[2]


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--before", type=Path, required=True)
    p.add_argument("--after", type=Path, required=True)
    a = p.parse_args()
    reference = Image.open(ROOT / "references/02-Docking-Approach.png")
    for view, refcrop in (
        ("approach", (622,125,1146,553)),
        ("mouth", (490,75,1250,580)),
    ):
        old = Image.open(a.before / f"{view}_lit.png")
        new = Image.open(a.after / f"{view}_lit.png")
        if old.size != new.size:
            raise ValueError(f"Camera dimensions changed: {view}")
        strip([reference.crop(refcrop), old, new],
              ["Reference (different camera)", "7e1bdb9 (same camera, 24 spp)",
               "Coating breakup (same camera, 16 spp)"], (850,590),
              a.after / f"{view}_coating_comparison.jpg")
        if view == "approach":
            w,h = old.size
            crop = (0, 0, int(w*.48), int(h*.76))
            strip([reference.crop((623,130,871,454)), old.crop(crop), new.crop(crop)],
                  ["Reference radial detail (different camera)",
                   "Previous coating (same crop, 24 spp)", "Localized chipped coating (same crop, 16 spp)"],
                  (640,680), a.after / "radial_coating_detail_comparison.jpg")
            floor = (int(w*.2), int(h*.55), int(w*.8), h)
            strip([reference.crop((723,410,1046,553)), old.crop(floor), new.crop(floor)],
                  ["Reference steel detail (different camera)", "Previous wear (same crop, 24 spp)",
                   "Subdued clustered abrasion (same crop, 16 spp)"],
                  (700,510), a.after / "walkway_abrasion_comparison.jpg")


if __name__ == "__main__":
    main()
