"""Compare the original reference to matching before/after native renders."""
import argparse
from pathlib import Path
from PIL import Image
from compare_reference02 import strip

ROOT=Path(__file__).resolve().parents[2]


def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument("--before-approach",type=Path,required=True)
    p.add_argument("--before",type=Path,required=True)
    p.add_argument("--after",type=Path,required=True)
    a=p.parse_args()
    original=Image.open(ROOT/"references/02-Docking-Approach.png")
    for view, prior, refcrop in (
        ("approach",a.before_approach,(622,125,1146,553)),
        ("mouth",a.before/"mouth_lit.png",(490,75,1250,580)),
        ("gate",a.before/"gate_lit.png",(797,310,993,484)),
    ):
        old=Image.open(prior); new=Image.open(a.after/f"{view}_lit.png")
        if old.size!=new.size:
            raise ValueError(f"Camera dimensions changed: {view}")
        strip([original.crop(refcrop),old,new],
              ["Reference crop (different camera)", "63c79cd (same camera)", "New environment (same camera)"],
              (850,590),a.after/f"{view}_atmosphere_comparison.jpg")


if __name__=="__main__":
    main()
