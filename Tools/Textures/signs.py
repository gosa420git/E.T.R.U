"""Draws the signs of the small office and of the big office that is for sale. Run it from any folder:

    python Tools/Textures/signs.py

Needs Pillow and the DejaVu Sans Bold font.
"""
import pathlib

from PIL import Image, ImageDraw, ImageFont

FOLDER = pathlib.Path(__file__).resolve().parents[2] / "Assets/Art/Textures"
FONT = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"
DARK = (30, 31, 36)


def font(size):
    return ImageFont.truetype(FONT, size)


def centred(draw, y, text, size, fill):
    face = font(size)
    width = draw.textlength(text, font=face)
    draw.text(((draw.im.size[0] - width) / 2, y), text, font=face, fill=fill)


def board(size, background, border):
    image = Image.new("RGB", size, background)
    draw = ImageDraw.Draw(image)
    draw.rounded_rectangle((10, 10, size[0] - 11, size[1] - 11), radius=26, outline=border, width=9)
    return image, draw


def small_office():
    """The sign over the door of the boss's small office. Its words are a placeholder until the author decides."""
    image, draw = board((1280, 256), (238, 232, 216), DARK)
    centred(draw, 50, "KANCELARIJA / OFFICE", 86, DARK)
    centred(draw, 176, "PRIVREMENI NATPIS  ·  TEMPORARY SIGN", 34, (176, 60, 40))
    image.save(FOLDER / "sign_small_office.png")


def for_sale():
    """The big office stands empty until Gordan buys it."""
    image, draw = board((1024, 256), (246, 244, 238), (200, 45, 40))
    draw.rectangle((26, 26, 997, 150), fill=(200, 45, 40))
    centred(draw, 32, "NA PRODAJU", 96, (255, 255, 255))
    centred(draw, 166, "FOR SALE", 60, DARK)
    image.save(FOLDER / "sign_for_sale.png")


if __name__ == "__main__":
    small_office()
    for_sale()
