"""Draws the signs of the small office, the big office that is for sale, the raft, the food stand, the moto pub and the
theatre with its posters. Run it from any folder:

    python Tools/Textures/signs.py

Needs Pillow and the DejaVu Sans Bold font.
"""
import math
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


def raft():
    """The board over the bar and over the gangway. The raft has no name yet, so it only says what it is."""
    navy, cream = (31, 63, 102), (246, 240, 224)
    image, draw = board((1024, 256), navy, cream)
    centred(draw, 30, "SPLAV", 120, cream)
    centred(draw, 168, "~  RAFT  ~", 50, (247, 209, 58))
    image.save(FOLDER / "sign_raft.png")


def _woman(draw, x, y, scale, fill):
    """A plain figure in a dress, as on toilet doors."""
    r = 26 * scale
    draw.ellipse((x - r, y, x + r, y + 2 * r), fill=fill)
    top = y + 2 * r + 8 * scale
    draw.polygon([(x - 18 * scale, top), (x + 18 * scale, top), (x + 48 * scale, top + 110 * scale),
                  (x - 48 * scale, top + 110 * scale)], fill=fill)
    for side in (-1, 1):
        draw.rectangle((x + side * 16 * scale - 8 * scale, top + 110 * scale, x + side * 16 * scale + 8 * scale,
                        top + 150 * scale), fill=fill)


def _man(draw, x, y, scale, fill):
    r = 26 * scale
    draw.ellipse((x - r, y, x + r, y + 2 * r), fill=fill)
    top = y + 2 * r + 8 * scale
    draw.rounded_rectangle((x - 34 * scale, top, x + 34 * scale, top + 90 * scale), radius=14 * scale, fill=fill)
    for side in (-1, 1):
        draw.rectangle((x + side * 17 * scale - 11 * scale, top + 86 * scale, x + side * 17 * scale + 11 * scale,
                        top + 150 * scale), fill=fill)


def wc_women():
    """Over the door of the women's toilet on the raft."""
    pink, white = (214, 74, 120), (255, 255, 255)
    image, draw = board((512, 256), pink, white)
    _woman(draw, 110, 30, 0.95, white)
    face = font(64)
    draw.text((200, 52), "ŽENSKI", font=face, fill=white)
    draw.text((200, 140), "WOMEN", font=font(52), fill=white)
    image.save(FOLDER / "sign_wc_women.png")


def wc_men():
    """Over the door of the men's toilet on the raft, which is out of order."""
    blue, white, red = (36, 86, 150), (255, 255, 255), (200, 45, 40)
    image, draw = board((512, 256), blue, white)
    _man(draw, 100, 26, 0.9, white)
    draw.text((172, 40), "MUŠKI / MEN", font=font(38), fill=white)
    draw.rounded_rectangle((170, 108, 490, 222), radius=16, fill=red)
    draw.text((188, 118), "NE RADI", font=font(42), fill=white)
    draw.text((188, 170), "OUT OF ORDER", font=font(30), fill=white)
    image.save(FOLDER / "sign_wc_men.png")


def food_stand():
    """The name over the counter of Mića's stand. "Pasulj" is Serbian for beans, the only filling he has."""
    red, yellow, green, cream = (200, 52, 38), (242, 194, 48), (61, 154, 80), (247, 239, 221)
    image, draw = board((1152, 312), red, yellow)
    centred(draw, 26, "EL PASULJ", 150, cream)
    draw.rectangle((150, 214, 1001, 220), fill=yellow)
    centred(draw, 232, "BURITO  ·  BURRITO", 50, yellow)
    for x in (70, 1082):
        # A chili pepper on each side.
        draw.ellipse((x - 22, 120, x + 22, 220), fill=green if x < 500 else yellow)
        draw.rectangle((x - 6, 96, x + 6, 126), fill=green)
    image.save(FOLDER / "sign_food_stand.png")


def food_menu():
    """The menu board next to the counter. The price is the one in Assets/Data/Food/FoodSettings.asset."""
    chalk, white, yellow = (38, 58, 46), (240, 238, 228), (242, 194, 48)
    image, draw = board((620, 820), chalk, (192, 122, 67))
    centred(draw, 50, "MENI", 84, yellow)
    centred(draw, 150, "MENU", 50, white)
    draw.line((90, 230, 530, 230), fill=white, width=4)
    centred(draw, 280, "Burito sa", 60, white)
    centred(draw, 355, "pasuljem", 60, white)
    centred(draw, 450, "Bean burrito", 46, (200, 210, 200))
    centred(draw, 560, "350 din", 96, yellow)
    centred(draw, 700, "samo to · that's it", 34, (200, 210, 200))
    image.save(FOLDER / "sign_food_menu.png")


def _winged_wheel(draw, x, y, scale, fill):
    """A wheel with a wing on each side, the old sign of bikers' clubs. Drawn here, not taken from anyone."""
    r = 34 * scale
    draw.ellipse((x - r, y - r, x + r, y + r), outline=fill, width=int(9 * scale))
    draw.ellipse((x - 9 * scale, y - 9 * scale, x + 9 * scale, y + 9 * scale), fill=fill)
    for k in range(6):
        a = math.pi * k / 3
        draw.line((x, y, x + r * math.cos(a), y + r * math.sin(a)), fill=fill, width=int(4 * scale))
    for side in (-1, 1):
        for k in range(3):
            start = x + side * (r + 6 * scale)
            draw.line((start, y - 6 * scale + k * 10 * scale, start + side * (60 - k * 11) * scale,
                       y - (26 - k * 6) * scale + k * 10 * scale), fill=fill, width=int(7 * scale))


def pub():
    """The board over the door of the moto pub. The name "Kod pune bešike" stays; the moto part is new."""
    black, red, chrome, cream = (24, 23, 24), (214, 46, 36), (205, 210, 214), (245, 236, 220)
    image, draw = board((1024, 256), black, red)
    draw.rounded_rectangle((24, 24, 999, 231), radius=18, outline=chrome, width=3)
    centred(draw, 38, "KOD PUNE BEŠIKE", 84, cream)
    draw.rectangle((250, 142, 773, 147), fill=red)
    centred(draw, 166, "MOTO PUB  ·  THE FULL BLADDER", 34, red)
    for x in (98, 926):
        _winged_wheel(draw, x, 184, 0.42, chrome)
    image.save(FOLDER / "sign_pub.png")


def theatre():
    """The name on the frieze over the columns of the theatre: gold letters on wine red."""
    wine, gold = (122, 26, 38), (232, 188, 84)
    image, draw = board((1280, 128), wine, gold)
    centred(draw, 22, "POZORIŠTE  ·  THEATRE", 76, gold)
    image.save(FOLDER / "sign_theatre.png")


def _mask(draw, x, y, scale, face, line, happy):
    """A theatre mask: comedy laughs, tragedy cries."""
    w, h = 120 * scale, 150 * scale
    draw.ellipse((x - w / 2, y - h / 2, x + w / 2, y + h / 2), fill=face, outline=line, width=int(5 * scale))
    for side in (-1, 1):
        ex, ey = x + side * 28 * scale, y - 22 * scale
        if happy:
            draw.arc((ex - 18 * scale, ey - 6 * scale, ex + 18 * scale, ey + 22 * scale), 200, 340, fill=line,
                     width=int(7 * scale))
        else:
            draw.arc((ex - 18 * scale, ey - 22 * scale, ex + 18 * scale, ey + 6 * scale), 20, 160, fill=line,
                     width=int(7 * scale))
    if happy:
        draw.chord((x - 38 * scale, y + 6 * scale, x + 38 * scale, y + 56 * scale), 0, 180, fill=line)
    else:
        draw.arc((x - 34 * scale, y + 30 * scale, x + 34 * scale, y + 80 * scale), 200, 340, fill=line,
                 width=int(8 * scale))


def _fitted(draw, y, text, size, fill, width=450):
    """Centred text, made smaller until it fits inside the frame."""
    while size > 12 and draw.textlength(text, font=font(size)) > width:
        size -= 2
    centred(draw, y, text, size, fill)


def _poster(name, background, accent, top, title, subtitle, bottom):
    """A portrait poster of a play, 512 x 768, with the two masks in the middle."""
    image = Image.new("RGB", (512, 768), background)
    draw = ImageDraw.Draw(image)
    draw.rectangle((14, 14, 497, 753), outline=accent, width=6)
    cream = (250, 243, 228)
    _fitted(draw, 40, top, 34, accent)
    for k, line in enumerate(title):
        _fitted(draw, 100 + k * 54, line, 48, cream)
    _mask(draw, 196, 410, 1.15, (240, 190, 70), DARK, True)
    _mask(draw, 316, 430, 1.15, (90, 130, 190), DARK, False)
    for k, line in enumerate(subtitle):
        _fitted(draw, 560 + k * 36, line, 28, cream)
    _fitted(draw, 690, bottom, 32, accent)
    image.save(FOLDER / name)


def theatre_posters():
    """The play of tonight (the castle and the throne on the stage are its scenery) and the next one.
    Both titles are placeholders made up for the demo."""
    _poster("sign_theatre_poster.png", (122, 26, 38), (232, 188, 84), "VEČERAS · TONIGHT",
            ["KRALJ BEZ ŠOLJE", "THE KING WITHOUT", "A TOILET"], ["komedija u tri čina", "a comedy in three acts"],
            "POZORIŠTE · THEATRE")
    _poster("sign_theatre_poster_next.png", (32, 52, 92), (232, 188, 84), "USKORO · COMING SOON",
            ["TIŠINA, MOLIM", "SILENCE,", "PLEASE"], ["drama bez reči", "a drama without words"],
            "POZORIŠTE · THEATRE")


if __name__ == "__main__":
    small_office()
    for_sale()
    raft()
    wc_women()
    wc_men()
    food_stand()
    food_menu()
    pub()
    theatre()
    theatre_posters()
