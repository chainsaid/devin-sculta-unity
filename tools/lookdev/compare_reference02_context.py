"""Compare native entrance surroundings under unchanged cameras and light."""
import argparse
from pathlib import Path
from PIL import Image
from compare_reference02 import strip

ROOT = Path(__file__).resolve().parents[2]

if __name__ == "__main__":
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--before", type=Path, required=True)
    p.add_argument("--after", type=Path, required=True)
    a = p.parse_args()
    ref = Image.open(ROOT / "references/02-Docking-Approach.png")
    for view, refcrop in (("mouth",(440,40,1300,620)), ("approach",(622,125,1146,553))):
        before = Image.open(a.before / f"{view}_lit.png")
        after = Image.open(a.after / f"{view}_lit.png")
        if before.size != after.size:
            raise ValueError(f"Camera dimensions changed: {view}")
        strip([ref.crop(refcrop),before,after],
              ["Reference (different camera)", "6c82867 (same camera, 16 spp)",
               "Exterior frame and service pockets (same camera, 16 spp)"],
              (850,590),a.after / f"{view}_context_comparison.jpg")
