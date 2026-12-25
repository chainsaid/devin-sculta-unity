"""Compare native routed service harness against baseline and visual target."""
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
              ["Reference (different camera)", "25b828c (same camera)",
               "Routed fine harness (same camera)"], (850,590),
              a.after / f"{view}_harness_comparison.jpg")


if __name__ == "__main__":
    main()
