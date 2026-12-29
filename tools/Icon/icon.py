"""The icon of the game and the launcher: a hot N of cut metal, on dark rock. python tools/Icon/icon.py writes src/Norforge/Icon.ico and .bmp."""
import os
from PIL import Image, ImageChops, ImageDraw, ImageFilter

S = 1024
OUT = os.path.join(os.path.dirname(__file__), '../../src/Norforge')


def shape(points, size=S):
    m = Image.new('L', (size, size))
    ImageDraw.Draw(m).polygon([(x * size, y * size) for x, y in points], fill=255)
    return m


def heat(stops):
    """From top to bottom."""
    column = Image.new('RGB', (1, S))
    for y in range(S):
        t = y / (S - 1)
        for (a, ca), (b, cb) in zip(stops, stops[1:]):
            if a <= t <= b:
                k = (t - a) / (b - a)
                column.putpixel((0, y), tuple(round(p + (q - p) * k) for p, q in zip(ca, cb)))
                break
    return column.resize((S, S))


def draw(small):
    """small: for 32 pixels and less, a wider letter and no edge."""
    c = .17
    tile = shape([(c, .02), (.98, .02), (.98, 1 - c), (1 - c, .98), (.02, .98), (.02, c)])
    image = Image.new('RGBA', (S, S))
    image.paste(heat([(0, (44, 28, 48)), (.55, (30, 18, 32)), (1, (92, 28, 16))]), mask=tile)
    a, b, w = (.15, .85, .2) if small else (.2, .8, .165)
    top, end, k = (.16, .84, .07) if small else (.2, .8, .06)
    letter = ImageChops.lighter(ImageChops.lighter(
        shape([(a + k, top), (a + w, top), (a + w, end), (a, end), (a, top + k)]),
        shape([(b - w, top), (b, top), (b, end - k), (b - k, end), (b - w, end)])),
        shape([(a + k, top), (a + w + .03, top), (b - k, end), (b - w - .03, end)]))
    glow = letter.filter(ImageFilter.GaussianBlur(S * .05)).point(lambda v: round(v * .75))
    image.paste((255, 92, 30), mask=ImageChops.multiply(glow, tile))
    image.paste(heat([(0, (255, 226, 160)), (.2, (255, 214, 140)), (.5, (255, 124, 52)), (.8, (206, 56, 26)), (1, (160, 36, 20))]), mask=letter)
    if not small:
        inner = tile.filter(ImageFilter.MinFilter(9)).filter(ImageFilter.MinFilter(9)).filter(ImageFilter.MinFilter(9))
        image.paste((120, 78, 96), mask=ImageChops.subtract(tile, inner))
    return image


large, little = draw(False), draw(True)
sizes = [16, 20, 24, 32, 40, 48, 64, 128, 256]
images = [(little if n <= 32 else large).resize((n, n), Image.LANCZOS) for n in sizes]
images[-1].save(os.path.join(OUT, 'Icon.ico'), sizes=[(n, n) for n in sizes], append_images=images[:-1])
images[-1].save(os.path.join(OUT, 'Icon.bmp'))   # with its transparency: the game's window takes this one
