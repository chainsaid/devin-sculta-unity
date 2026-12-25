"""Original far-end detail vs matched before/after scene cameras.

The reference is an enlarged crop of the original artistic image; only the
two generated render columns have identical camera poses and resolution.
"""
import argparse
from pathlib import Path
from PIL import Image

from compare_reference02 import strip

ROOT=Path(__file__).resolve().parents[2]
BUILD=ROOT/"build/reference02_tunnel"


def same_size(a,b):
    if a.size != b.size:
        raise ValueError("Matched render images must share exact resolution")


def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument("--before-approach",type=Path,required=True)
    p.add_argument("--before-local",type=Path,required=True)
    p.add_argument("--after",type=Path,required=True)
    args=p.parse_args()
    ref=Image.open(ROOT/"references/02-Docking-Approach.png")
    original=ref.crop((760,295,1040,500))
    before=Image.open(args.before_local/"endframe_lit.png")
    after=Image.open(args.after/"endframe_lit.png")
    same_size(before,after)
    strip([original,before,after],
          ["Original far end (different camera)","Before: flat end-frame","After: open layered receiving frame"],
          (770,550),args.after/"endframe_comparison.jpg")
    old=Image.open(args.before_approach);new=Image.open(args.after/"approach_lit.png")
    same_size(old,new)
    w,h=old.size
    crop=(int(w*.345),int(h*.295),int(w*.655),int(h*.685))
    strip([original,old.crop(crop),new.crop(crop)],
          ["Original distant detail","Before: fixed approach crop","After: same fixed approach crop"],
          (650,520),args.after/"endframe_fixed_crop_comparison.jpg")
    old=Image.open(args.before_local/"gate_lit.png")
    new=Image.open(args.after/"gate_lit.png")
    same_size(old,new)
    strip([old,new],["Previous gate / terminal depth","New gate / asymmetric terminal depth"],
          (770,550),args.after/"gate_depth_comparison.jpg")


if __name__=="__main__":
    main()
