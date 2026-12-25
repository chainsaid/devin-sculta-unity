"""Label visual comparisons without claiming reference and render camera match.

The previous and current approach images must use the unchanged fixed camera.
The supplied original reference is cropped around the tunnel, not projected.
"""
import argparse
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont, ImageOps

ROOT=Path(__file__).resolve().parents[2]
BUILD=ROOT/"build/reference02_tunnel"


def fit(image,size):
    return ImageOps.contain(image.convert("RGB"),size,Image.Resampling.LANCZOS)


def strip(images,labels,size,out):
    w,h=size
    canvas=Image.new("RGB",(len(images)*w,h+46),(15,18,23))
    try:
        font=ImageFont.truetype("DejaVuSans.ttf",20)
    except OSError:
        font=ImageFont.load_default()
    draw=ImageDraw.Draw(canvas)
    for i,(im,label) in enumerate(zip(images,labels)):
        f=fit(im,size)
        canvas.paste(f,(i*w+(w-f.width)//2,46+(h-f.height)//2))
        draw.text((i*w+12,12),label,fill=(235,238,240),font=font)
    canvas.save(out,quality=95)


def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument("--before",type=Path,required=True)
    p.add_argument("--after",type=Path,required=True)
    p.add_argument("--mouth",type=Path,required=True)
    p.add_argument("--before-mouth",type=Path,default=None,
                   help="Optional previous entrance context at the same camera")
    p.add_argument("--out",type=Path,default=BUILD/"lookdev-lattice")
    args=p.parse_args();args.out.mkdir(parents=True,exist_ok=True)
    reference=Image.open(ROOT/"references/02-Docking-Approach.png")
    before=Image.open(args.before);after=Image.open(args.after);mouth=Image.open(args.mouth)
    if before.size!=after.size:
        raise ValueError("Before/after must preserve the fixed camera image size")
    strip([reference.crop((530,90,1190,550)),before,after],
          ["Original tunnel crop (different camera)","Before (fixed camera)","After (same fixed camera)"],
          (800,555),args.out/"structure_comparison.jpg")
    w,h=before.size
    crop=(int(w*.015),int(h*.04),int(w*.39),int(h*.84))
    strip([reference.crop((553,148,850,510)),before.crop(crop),after.crop(crop)],
          ["Original left-side detail","Previous left-side detail","New exposed frame + drape"],
          (500,680),args.out/"left_detail_comparison.jpg")
    mw,mh=mouth.size
    mouth_crop=mouth.crop((int(mw*.15),int(mh*.15),int(mw*.85),int(mh*.85)))
    strip([reference.crop((530,90,1190,550)),mouth_crop],
          ["Original tunnel crop","New entrance ring (cropped context view)"],
          (800,555),args.out/"mouth_context_comparison.jpg")
    if args.before_mouth:
        old_mouth=Image.open(args.before_mouth)
        if old_mouth.size != mouth.size:
            raise ValueError("Before/after mouth cameras must share image size")
        old_crop=old_mouth.crop((int(mw*.15),int(mh*.15),int(mw*.85),int(mh*.85)))
        strip([reference.crop((530,90,1190,550)),old_crop,mouth_crop],
              ["Original entrance crop","Previous band (same context camera)","Near-continuous new ochre band"],
              (800,555),args.out/"entrance_band_comparison.jpg")
        walk_crop=(int(w*.22),int(h*.42),int(w*.78),int(h*.99))
        strip([reference.crop((756,356,1121,555)),before.crop(walk_crop),after.crop(walk_crop)],
              ["Original transfer walkway","Previous grating (fixed camera)","New plated deck (same camera)"],
              (660,477),args.out/"walkway_detail_comparison.jpg")


if __name__=="__main__":
    main()
