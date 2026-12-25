"""Compare the actual native mouth strip geometry under a fixed camera."""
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
    ref = Image.open(ROOT / "references/02-Docking-Approach.png")
    for view, refcrop in (("mouth",(490,75,1250,580)), ("approach",(622,125,1146,553))):
        before = Image.open(a.before / f"{view}_lit.png")
        after = Image.open(a.after / f"{view}_lit.png")
        if before.size != after.size:
            raise ValueError(f"Camera dimensions changed: {view}")
        strip([ref.crop(refcrop),before,after],
              ["Reference (different camera)", "a5a5967 (same camera, 16 spp)",
               "Tangential mouth strips (same camera, 16 spp)"],
              (850,590),a.after / f"{view}_strip_comparison.jpg")
        if view == "mouth":
            w,h=before.size
            crop=(int(w*.23),int(h*.04),int(w*.77),int(h*.46))
            strip([ref.crop((622,102,1145,312)),before.crop(crop),after.crop(crop)],
                  ["Reference ring detail (different camera)","Previous radial lamps","New tangential lights"],
                  (780,450),a.after / "mouth_strip_detail_comparison.jpg")
if __name__ == "__main__":
    main()
