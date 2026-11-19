"""Icons for the expansion: Carmen's dishes and Don Remedio's potions.

Run:  python Tools/art/generate_expansion_items.py
"""
from generate_items import canvas, icon


def plate(d):
    d.ellipse([1, 7, 14, 14], fill=(236, 236, 240))
    d.ellipse([3, 8, 12, 13], fill=(214, 214, 224))


def dishes():
    img, d = canvas()                                             # salad
    d.pieslice([1, 3, 14, 16], 0, 180, fill=(236, 236, 240))
    for x, y, c in ((4, 7, (90, 170, 70)), (7, 6, (120, 200, 90)), (10, 7, (90, 170, 70)), (6, 8, (210, 60, 50)), (9, 8, (210, 60, 50)), (5, 6, (120, 200, 90))):
        d.ellipse([x - 1, y - 1, x + 1, y + 1], fill=c)
    icon("dish_salad", img)

    img, d = canvas()                                             # fried eggs in a pan
    d.line([(12, 9), (15, 4)], fill=(60, 50, 50), width=2)
    d.ellipse([0, 5, 12, 15], fill=(70, 70, 80))
    d.ellipse([1, 6, 6, 11], fill=(250, 250, 244)); d.ellipse([6, 9, 11, 14], fill=(250, 250, 244))
    d.ellipse([3, 8, 4, 9], fill=(250, 190, 40)); d.ellipse([8, 11, 9, 12], fill=(250, 190, 40))
    icon("dish_eggs", img)

    img, d = canvas()                                             # fish soup bowl
    d.pieslice([1, 2, 14, 15], 0, 180, fill=(170, 110, 70))
    d.rectangle([1, 7, 14, 8], fill=(220, 140, 70))
    d.point((5, 7), fill=(240, 120, 60)); d.point((10, 8), fill=(250, 240, 220))
    d.line([(5, 2), (5, 5)], fill=(230, 230, 240)); d.line([(9, 1), (9, 4)], fill=(230, 230, 240))
    icon("dish_soup", img)

    img, d = canvas()                                             # tortilla de patatas
    plate(d)
    d.ellipse([3, 5, 12, 12], fill=(236, 190, 80))
    d.line([(7, 6), (7, 11)], fill=(200, 150, 60)); d.line([(4, 8), (11, 8)], fill=(200, 150, 60))
    icon("dish_tortilla", img)

    img, d = canvas()                                             # gazpacho in a glass
    d.polygon([(4, 3), (11, 3), (10, 14), (5, 14)], fill=(220, 230, 240))
    d.polygon([(4, 5), (11, 5), (10, 14), (5, 14)], fill=(214, 70, 50))
    d.rectangle([7, 1, 8, 6], fill=(90, 170, 70))
    icon("dish_gazpacho", img)


def potion(name, liquid, big=False):
    img, d = canvas()
    if big:
        d.ellipse([2, 4, 13, 15], fill=liquid)
        d.rectangle([6, 1, 9, 5], fill=(220, 230, 240))
    else:
        d.ellipse([3, 6, 12, 15], fill=liquid)
        d.rectangle([6, 2, 9, 7], fill=(220, 230, 240))
    d.rectangle([6, 1, 9, 2], fill=(150, 100, 60))                # cork
    d.point((5, 9 if not big else 7), fill=(255, 255, 255))      # glint
    icon(name, img)


def detective_hat():
    img, d = canvas()
    d.ellipse([1, 9, 14, 13], fill=(120, 88, 58))                 # brim
    d.pieslice([3, 3, 12, 16], 180, 360, fill=(150, 112, 74))     # crown
    d.rectangle([3, 8, 12, 9], fill=(90, 60, 40))                  # band
    for x in range(4, 12, 3):
        d.point((x, 6), fill=(120, 88, 58))                       # check pattern
    icon("gear_detective_hat", img)


if __name__ == "__main__":
    detective_hat()
    dishes()
    potion("potion_heal", (210, 50, 60))
    potion("potion_mana", (60, 110, 220))
    potion("potion_big", (170, 80, 210), big=True)
    print("expansion items written")
