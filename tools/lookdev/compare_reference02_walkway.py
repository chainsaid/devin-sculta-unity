"""Compare native layered service walkway against baseline and visual target."""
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
    original = Image.open(ROOT / "references/02-Docking-Approach.png")
    for view, refcrop in (
        ("approach", (622,125,1146,553)),
        ("mouth", (490,75,1250,580)),
    ):
        old = Image.open(a.before / f"{view}_lit.png")
        new = Image.open(a.after / f"{view}_lit.png")
        if old.size != new.size:
            raise ValueError(f"Camera dimensions changed: {view}")
        strip([original.crop(refcrop), old, new],
              ["Reference (different camera)", "875ce32 (same camera)",
               "Layered service walkway (same camera)"], (850,590),
              a.after / f"{view}_walkway_comparison.jpg")
        if view == "approach":
            w,h=old.size
            strip([original.crop((723,410,1046,553)),
                   old.crop((int(.20*w),int(.55*h),int(.80*w),h)),
                   new.crop((int(.20*w),int(.55*h),int(.80*w),h))],
                  ["Reference detail (different camera)", "875ce32 (same crop)",
                   "Layered walkway (same crop)"], (850,540),
                  a.after / "walkway_lower_detail_comparison.jpg")


if __name__ == "__main__":
    main()
