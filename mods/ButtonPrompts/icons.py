"""Draws the icons of the buttons, for both kinds of controllers: icons/<style>/<PadButton>.png. Needs Pillow.

    python icons.py <a bold .ttf font>

Plain signs of our own, none of the makers' logos or pictures. All are squares of 128, to be seen at about a third of that.
"""
import math, os, sys
from PIL import Image, ImageDraw, ImageFont

SIZE, FINE = 128, 4   # drawn four times as large, then made smaller
S = SIZE * FINE
INK, WHITE, DARK, RIM = '#15161a', '#ffffff', '#2a2d36', '#8b93a7'
FONT = sys.argv[1]


def font(size):
    f = ImageFont.truetype(FONT, int(size * S))
    try:
        f.set_variation_by_name('Bold')
    except OSError:
        pass
    return f


def new():
    image = Image.new('RGBA', (S, S))
    return image, ImageDraw.Draw(image)


def box(cx, cy, w, h):
    return [(cx - w / 2) * S, (cy - h / 2) * S, (cx + w / 2) * S, (cy + h / 2) * S]


def line(d, points, width, color):
    d.line([(x * S, y * S) for x, y in points], color, int(width * S), 'curve')
    for x, y in points:
        d.ellipse(box(x, y, width, width), color)


def text(d, words, size, color, cx=.5, cy=.5):
    f = font(size)
    l, t, r, b = d.textbbox((0, 0), words, font=f)
    d.text((cx * S - (l + r) / 2, cy * S - (t + b) / 2), words, color, font=f)


def disc(d, fill, rim=None):
    d.ellipse(box(.5, .5, .98, .98), rim or fill)
    if rim:
        d.ellipse(box(.5, .5, .86, .86), fill)


def letter(words, fill, ink=WHITE):
    image, d = new()
    disc(d, fill)
    text(d, words, .72, ink)
    return image


def shape(kind, color):
    image, d = new()
    disc(d, DARK, RIM)
    w = .1
    if kind == 'cross':
        line(d, [(.33, .33), (.67, .67)], w, color)
        line(d, [(.67, .33), (.33, .67)], w, color)
    elif kind == 'circle':
        d.ellipse(box(.5, .5, .5, .5), color)
        d.ellipse(box(.5, .5, .5 - 2 * w, .5 - 2 * w), DARK)
    elif kind == 'square':
        line(d, [(.32, .32), (.68, .32), (.68, .68), (.32, .68), (.32, .32)], w, color)
    else:
        line(d, [(.5, .25), (.73, .64), (.27, .64), (.5, .25)], w, color)
    return image


def shoulder(words, trigger):
    """A bumper is low and wide, a trigger high with a round top."""
    image, d = new()
    top, bottom = (.04, .96) if trigger else (.17, .83)
    for grow, color in ((0, INK), (.05, '#e9ecf2')):
        left, high, right, low = .01 * S + grow * S, (top + grow) * S, (.99 - grow) * S, (bottom - grow) * S
        if trigger:
            d.rounded_rectangle([left, high, right, high + .8 * S], (.4 - grow) * S, color)
            high = .45 * S
        d.rounded_rectangle([left, high, right, low], (.16 - grow / 2) * S, color)
    text(d, words, .54, INK, cy=.55 if trigger else .5)
    return image


def stick(words):
    image, d = new()
    disc(d, DARK, RIM)
    d.ellipse(box(.5, .5, .66, .66), '#e9ecf2')
    text(d, words, .46, INK)
    return image


def dpad(way):
    image, d = new()
    arm = {'Up': (.5, .22), 'Down': (.5, .78), 'Left': (.22, .5), 'Right': (.78, .5)}[way]
    for grow, color in ((.06, RIM), (0, DARK)):
        d.rounded_rectangle(box(.5, .5, .32 + grow, .9 + grow), .06 * S, color)
        d.rounded_rectangle(box(.5, .5, .9 + grow, .32 + grow), .06 * S, color)
    d.rounded_rectangle(box(*arm, .3, .3), .05 * S, WHITE)
    return image


def small(kind, playstation):
    """The two in the middle, and the one that opens the system's menu."""
    image, d = new()
    disc(d, DARK, RIM)
    if kind == 'menu':
        for y in (.35, .5, .65):
            line(d, [(.31, y), (.69, y)], .075, WHITE)
    elif kind == 'home':
        d.polygon([(x * S, y * S) for x, y in ((.5, .22), (.8, .5), (.7, .5), (.7, .73), (.3, .73), (.3, .5), (.2, .5))], WHITE)
    elif playstation:   # three rays
        for turn in (-38, 0, 38):
            a = math.radians(turn - 90)
            line(d, [(.5 + .12 * math.cos(a), .68 + .12 * math.sin(a)), (.5 + .38 * math.cos(a), .68 + .38 * math.sin(a))], .08, WHITE)
    else:   # two windows
        for x, y in ((.42, .42), (.58, .58)):
            d.rectangle(box(x, y, .37, .37), DARK)
            d.rectangle(box(x, y, .33, .33), WHITE)
            d.rectangle(box(x, y, .2, .2), DARK)
    return image


icons = {
    'Xbox': {
        'A': letter('A', '#3fa535'), 'B': letter('B', '#dc3a34'), 'X': letter('X', '#2f74d8'), 'Y': letter('Y', '#f2b51d', INK),
        'LeftShoulder': shoulder('LB', False), 'RightShoulder': shoulder('RB', False), 'LeftTrigger': shoulder('LT', True), 'RightTrigger': shoulder('RT', True),
        'LeftStick': stick('L'), 'RightStick': stick('R'),
    },
    'PlayStation': {
        'A': shape('cross', '#8fb4ff'), 'B': shape('circle', '#ff6b6b'), 'X': shape('square', '#f29ad8'), 'Y': shape('triangle', '#4fe0b0'),
        'LeftShoulder': shoulder('L1', False), 'RightShoulder': shoulder('R1', False), 'LeftTrigger': shoulder('L2', True), 'RightTrigger': shoulder('R2', True),
        'LeftStick': stick('L3'), 'RightStick': stick('R3'),
    },
}
for style, all_ in icons.items():
    all_['Start'], all_['Back'], all_['BigButton'] = (small(kind, style == 'PlayStation') for kind in ('menu', 'view', 'home'))
    for way in ('Up', 'Down', 'Left', 'Right'):
        all_['DPad' + way] = dpad(way)
    folder = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'icons', style)
    os.makedirs(folder, exist_ok=True)
    for name, image in all_.items():
        image.resize((SIZE, SIZE), Image.LANCZOS).save(os.path.join(folder, name + '.png'), optimize=True)
