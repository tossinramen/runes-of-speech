"""Renders the default character (profile.json look) from every side, the way the game composes it.
python Tools/art/preview_character.py out.png [hairStyle]"""
import os, re, sys
from PIL import Image

ROOT = os.path.join(os.path.dirname(__file__), '..', '..')
CH = os.environ.get('CHARACTER_OUT') or os.path.join(ROOT, 'Assets', 'Resources', 'Art', 'Character')
src = open(os.path.join(ROOT, 'Assets', 'Scripts', 'Player', 'PlayerProfile.cs'), encoding='utf-8').read()

def palette(name):
    block = re.search(r'public static readonly Color32\[\] ' + name + r'\s*=\s*\{(.*?)\};', src, re.S).group(1)
    return [tuple(int(v) for v in m) for m in re.findall(r'new Color32\((\d+), (\d+), (\d+), \d+\)', block)]

SKIN, HAIR, SHIRT, PANTS = palette('Skin'), palette('Hair'), palette('Shirt'), palette('Pants')

def tint(img, c):
    img = img.convert('RGBA')
    px = img.load()
    for y in range(img.height):
        for x in range(img.width):
            r, g, b, a = px[x, y]
            if a: px[x, y] = (r * c[0] // 255, g * c[1] // 255, b * c[2] // 255, a)
    return img

def compose(d, frame, look):
    out = Image.new('RGBA', (24, 32), (0, 0, 0, 0))
    for name, col in [('outline_' + d + frame, None), ('pants_' + d + frame, PANTS[look['pants']]), ('shirt_' + d + frame, SHIRT[look['shirt']]),
                      ('skin_' + d + frame, SKIN[look['skin']]), ('detail_' + d + frame, None), ('hair%d_%s' % (look['hairStyle'], d), HAIR[look['hairColor']])]:
        layer = Image.open(os.path.join(CH, name + '.png')).convert('RGBA')
        if col: layer = tint(layer, col)
        out.alpha_composite(layer)
    return out

def sheet(look, path, scale=8):
    shots = [('down', ''), ('right', ''), ('up', ''), ('left', ''), ('right', '_w1'), ('right', '_w2')]
    labels = ['front', 'right', 'back', 'left', 'walk 1', 'walk 2']
    img = Image.new('RGBA', (len(shots) * 28 * scale, 36 * scale), (92, 140, 70, 255))
    for i, (d, f) in enumerate(shots):
        c = compose('right' if d == 'left' else d, f, look)
        if d == 'left': c = c.transpose(Image.FLIP_LEFT_RIGHT)
        img.alpha_composite(c.resize((24 * scale, 32 * scale), Image.NEAREST), (i * 28 * scale + 2 * scale, 2 * scale))
    img.save(path)

if __name__ == '__main__':
    look = dict(skin=1, hairStyle=0, hairColor=0, shirt=0, pants=0)
    if len(sys.argv) > 2: look['hairStyle'] = int(sys.argv[2])
    sheet(look, sys.argv[1])
