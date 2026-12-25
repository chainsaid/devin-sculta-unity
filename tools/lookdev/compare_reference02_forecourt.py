"""Compare native entrance surroundings under unchanged cameras and native connected forecourt deck."""
import argparse
from pathlib import Path
from PIL import Image
from compare_reference02 import strip

ROOT = Path(__file__).resolve().parents[2]

if __name__ == "__main__":
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--before", type=Path, required=True)
    p.add_argument("--after", type=Path, required=True)
    p.add_argument("--views", nargs="+", choices=("mouth", "approach"), default=["mouth"])
    p.add_argument("--before-label", default="ecd2cbc (same camera, 16 spp)")
    p.add_argument("--after-label", default="Connected forecourt deck (same camera, 16 spp)")
    a = p.parse_args()
    ref = Image.open(ROOT / "references/02-Docking-Approach.png")
    for view, refcrop in (("mouth",(440,40,1300,620)), ("approach",(622,125,1146,553))):
        if view not in a.views:
            continue
        before = Image.open(a.before / f"{view}_lit.png")
        after = Image.open(a.after / f"{view}_lit.png")
        if before.size != after.size:
            raise ValueError(f"Camera dimensions changed: {view}")
        strip([ref.crop(refcrop),before,after],
              ["Reference (different camera)", a.before_label,
               a.after_label],
              (850,590),a.after / f"{view}_forecourt_comparison.jpg")
