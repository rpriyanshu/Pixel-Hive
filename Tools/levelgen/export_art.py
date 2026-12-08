"""Exports Tools/levelgen/out/art_XX.txt (input for the C# generator) and a preview contact sheet."""
import os, sys
from PIL import Image, ImageDraw
sys.path.insert(0, os.path.dirname(__file__))
from art import build_all, palette_and_pixels

OUT = os.path.join(os.path.dirname(__file__), "out")
os.makedirs(OUT, exist_ok=True)
arts = build_all()
thumbs = []
for i, (name, grid) in enumerate(arts, 1):
    h = len(grid); w = len(grid[0])
    assert all(len(r) == w for r in grid), name
    pal, px = palette_and_pixels(grid)
    with open(os.path.join(OUT, f"art_{i:02d}.txt"), "w") as f:
        f.write(f"{i}\n{name}\n{w} {h}\n{' '.join(pal)}\n{' '.join(map(str, px))}\n")
    cell = 8
    im = Image.new("RGB", (w * cell, h * cell))
    d = ImageDraw.Draw(im)
    for y in range(h):
        for x in range(w):
            d.rectangle([x*cell, y*cell, x*cell+cell-1, y*cell+cell-1], fill=pal[px[y*w+x]])
    thumbs.append((name, im, len(pal), w*h))
    print(f"{i:02d} {name:12s} {w}x{h} colors={len(pal)} cells={w*h}")
cols = 6
tw = 200
sheet = Image.new("RGB", (cols * tw, ((len(thumbs)+cols-1)//cols) * (tw+16)), "white")
d = ImageDraw.Draw(sheet)
for k, (name, im, nc, cells) in enumerate(thumbs):
    im2 = im.copy(); im2.thumbnail((tw-10, tw-10), Image.NEAREST)
    x, y = (k % cols) * tw, (k // cols) * (tw + 16)
    sheet.paste(im2, (x+5, y+5))
    d.text((x+5, y+tw-4), f"{k+1}. {name}", fill="black")
sheet.save(os.path.join(os.path.dirname(__file__), "..", "..", "Docs", "levels_preview.png"))
