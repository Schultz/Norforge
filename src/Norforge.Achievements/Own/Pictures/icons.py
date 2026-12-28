"""Draws the pictures of Norforge's own achievements, one for each group, and one for the mods'. Needs Pillow. Plain signs of our own.

    python icons.py
"""
import math, os
from PIL import Image, ImageDraw

SIZE, FINE = 128, 4
S = SIZE * FINE
HERE = os.path.dirname(os.path.abspath(__file__))


def star(cx, cy, r, inner=.42, points=5):
    return [((cx + math.sin(i * math.pi / points) * r * (1 if i % 2 == 0 else inner)) * S,
             (cy - math.cos(i * math.pi / points) * r * (1 if i % 2 == 0 else inner)) * S) for i in range(points * 2)]


def P(*points):
    return [(x * S, y * S) for x, y in points]


def draw(name, ground, sign):
    image = Image.new('RGBA', (S, S))
    d = ImageDraw.Draw(image)
    cut = .14
    d.polygon(P((cut, .02), (.98, .02), (.98, 1 - cut), (1 - cut, .98), (.02, .98), (.02, cut)), ground)
    sign(d, '#fff1e0', ground)
    image.resize((SIZE, SIZE), Image.LANCZOS).save(os.path.join(HERE, name + '.png'), optimize=True)


def story(d, ink, ground):      # a planet and its ring
    d.ellipse(P((.29, .29), (.71, .71)), ink)
    d.line(P((.14, .68), (.86, .32)), ground, int(.12 * S))
    d.line(P((.12, .69), (.88, .31)), ink, int(.05 * S))


def bosses(d, ink, ground):     # a skull
    d.ellipse(P((.24, .2), (.76, .68)), ink)
    d.rectangle(P((.36, .55), (.64, .8)), ink)
    for x in (.39, .61):
        d.ellipse(P((x - .075, .4), (x + .075, .55)), ground)
    for x in (.45, .55):
        d.line(P((x, .68), (x, .82)), ground, int(.025 * S))


def items(d, ink, ground):      # an orb on its stand
    d.ellipse(P((.3, .2), (.7, .6)), ink)
    d.ellipse(P((.38, .28), (.5, .4)), ground)
    d.polygon(P((.24, .8), (.32, .64), (.68, .64), (.76, .8)), ink)


def collection(d, ink, ground):  # four full tanks
    for x in (.24, .53):
        for y in (.24, .53):
            d.rectangle(P((x, y), (x + .23, y + .23)), ink)


def skills(d, ink, ground):     # upwards
    for y in (.2, .4, .6):
        d.polygon(P((.5, y), (.78, y + .24), (.62, y + .24), (.5, y + .135), (.38, y + .24), (.22, y + .24)), ink)


def challenges(d, ink, ground):
    d.polygon(star(.5, .52, .36), ink)


def secrets(d, ink, ground):    # a keyhole
    d.ellipse(P((.34, .2), (.66, .52)), ink)
    d.polygon(P((.44, .44), (.56, .44), (.64, .8), (.36, .8)), ink)


def mods(d, ink, ground):       # a piece of a puzzle
    d.rectangle(P((.24, .34), (.66, .76)), ink)
    d.ellipse(P((.37, .2), (.53, .38)), ink)
    d.ellipse(P((.62, .47), (.8, .63)), ink)
    d.ellipse(P((.2, .47), (.36, .63)), ground)


for sign, ground in ((story, '#a8452b'), (bosses, '#7d2340'), (items, '#2f6f8f'), (collection, '#3f7a34'), (skills, '#8a6a1c'), (challenges, '#b0721a'), (secrets, '#563a86'), (mods, '#3b5a6e')):
    draw(sign.__name__, ground, sign)
