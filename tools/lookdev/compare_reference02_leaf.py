"""Original torn panel crop vs exact matching previous/current render views."""
import argparse
from pathlib import Path
from PIL import Image

from compare_reference02 import strip

ROOT=Path(__file__).resolve().parents[2]


def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument("--before-approach",type=Path,required=True)
    p.add_argument("--before-detail",type=Path,required=True)
    p.add_argument("--after",type=Path,required=True)
    args=p.parse_args()
    original=Image.open(ROOT/"references/02-Docking-Approach.png").crop((880,90,1150,420))
    old=Image.open(args.before_approach)
    new=Image.open(args.after/"approach_lit.png")
    if old.size!=new.size:
        raise ValueError("Fixed approach camera images must have matching dimensions.")
    w,h=old.size
    crop=(int(w*.49),int(h*.045),int(w*.835),int(h*.465))
    strip([original,old.crop(crop),new.crop(crop)],
          ["Original panel (different camera)","Previous narrow leaf (fixed camera)","New broad suspended panel"],
          (650,650),args.after/"peeled_fixed_crop_comparison.jpg")
    old=Image.open(args.before_detail)
    new=Image.open(args.after/"peeled_lit.png")
    if old.size!=new.size:
        raise ValueError("Local inspection cameras must have matching dimensions.")
    strip([original,old,new],
          ["Original torn panel crop","Previous local close-up","New panel / ties / oxide (same camera)"],
          (760,550),args.after/"peeled_local_comparison.jpg")


if __name__=="__main__":
    main()
