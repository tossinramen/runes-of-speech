"""Small, skinny quest marks for the minimap and the big map: mark_bang.png (!) and mark_ask.png (?).
Yellow with a dark 1-pixel outline.  Run:  python Tools/art/generate_quest_marks.py"""
from PIL import Image
import os, uuid, shutil

OUT = os.path.join(os.path.dirname(__file__), '..', '..', 'Assets', 'Resources', 'Art', 'UI')
YELLOW, LIGHT, DARK = (255, 210, 40, 255), (255, 242, 150, 255), (58, 30, 12, 255)

SHAPES = {
    'mark_bang': [
        "##",
        "##",
        "##",
        "##",
        "##",
        "##",
        "..",
        "##",
    ],
    'mark_ask': [
        ".###.",
        "#...#",
        "....#",
        "...#.",
        "..#..",
        "..#..",
        ".....",
        "..#..",
    ],
}

def make(name, rows):
    w, h = len(rows[0]) + 2, len(rows) + 2
    im = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    inner = {(x + 1, y + 1) for y, r in enumerate(rows) for x, c in enumerate(r) if c == '#'}
    for (x, y) in inner:                      # outline: every empty neighbour (8 directions) of the shape
        for dx in (-1, 0, 1):
            for dy in (-1, 0, 1):
                p = (x + dx, y + dy)
                if p not in inner: im.putpixel(p, DARK)
    for (x, y) in inner:                      # fill, with a lighter left edge
        im.putpixel((x, y), LIGHT if (x - 1, y) not in inner and name == 'mark_bang' else YELLOW)
    path = os.path.join(OUT, name + '.png')
    im.save(path)
    meta = path + '.meta'
    if not os.path.exists(meta):              # same import settings as the other quest icons, new guid
        src = open(os.path.join(OUT, 'quest_bang.png.meta'), encoding='utf-8').read()
        old = [l for l in src.splitlines() if l.startswith('guid:')][0]
        open(meta, 'w', encoding='utf-8').write(src.replace(old, 'guid: ' + uuid.uuid4().hex))
    print(name, im.size)

for n, rows in SHAPES.items(): make(n, rows)
