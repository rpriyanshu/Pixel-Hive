"""
Pixel Hive level art.

Every picture is an original, simple pixel drawing: a subject drawn in ASCII ('.' = transparent) composed
onto a procedural background. Uppercase letters / symbols are subject colours, lowercase letters are
background colours. `build_all()` returns the 30 pictures in level order.
"""

# Shared colour library (hex). Keeping one library keeps colours consistent across levels.
C = {
    "K": "#2B2233",  # outline
    "W": "#FFFFFF",
    "R": "#E8423F",  # red
    "D": "#A3242B",  # dark red
    "P": "#FF8FB1",  # pink
    "O": "#FF9A2E",  # orange
    "Y": "#FFD84A",  # yellow
    "B": "#8A5A3B",  # brown
    "T": "#C98B5A",  # tan
    "G": "#5DC04A",  # green
    "E": "#2F8A3B",  # dark green
    "L": "#7FD3FF",  # light blue
    "U": "#3F7BE0",  # blue
    "N": "#26407A",  # navy
    "V": "#9A5CE6",  # violet
    "S": "#C9CED6",  # silver / grey
    "H": "#6C7280",  # dark grey
    "C": "#FFE7C2",  # cream
    "A": "#3FC7B8",  # aqua
    "M": "#FF6FD8",  # magenta
}

# ---------------------------------------------------------------------------------------------- subjects

HEART = [
    ".KK.KK.",
    "KRRKRRK",
    "KRWRRRK",
    "KRRRRRK",
    ".KRRRK.",
    "..KRK..",
    "...K...",
]

APPLE = [
    "....E...",
    "...EG...",
    ".KKKEKK.",
    "KRRRRRRK",
    "KRWRRRRK",
    "KRRRRRRK",
    "KRRRRRRK",
    ".KRRRRK.",
    "..KKKK..",
]

MUSHROOM = [
    "...KKKKK...",
    "..KRRWRRK..",
    ".KRWWRRRRK.",
    "KRRRRRRWWRK",
    "KRWRRRRWWRK",
    "KKKKKKKKKKK",
    "...KCCCK...",
    "...KCCCK...",
    "...KCCCK...",
    "...KKKKK...",
]

ICECREAM = [
    "...KKKK...",
    "..KPPPPK..",
    ".KPPWPPPK.",
    ".KPPPPPPK.",
    "KCCCCCCCCK",
    "KCCWCCCCCK",
    ".KKKKKKKK.",
    ".KTBTBTBK.",
    "..KBTBTK..",
    "..KTBTBK..",
    "...KBTK...",
    "...KTBK...",
    "....KK....",
]

FISH = [
    "....KKKK.....",
    "...KOOOOK..KK",
    "..KOWOOOOKKOK",
    ".KOKOOYOOOOOK",
    "KOOOOOYOOOOOK",
    ".KOOOOYOOKKOK",
    "..KOOOOOOK.KK",
    "...KKKKKK....",
]

FLOWER = [
    "....KKK.....",
    "...KPPPK....",
    ".KKKPPPKKK..",
    "KPPKKYKKPPK.",
    "KPPKYYYKPPK.",
    ".KKKKYKKKK..",
    "...KPPPK....",
    "....KKGK....",
    "..KK.KGK....",
    ".KGGKKGK....",
    "..KGGGGK....",
    "....KGK.....",
    "....KGK.....",
]

HOUSE = [
    ".....KK......",
    "....KRRK.KK..",
    "...KRRRRKSK..",
    "..KRRRRRRKK..",
    ".KRRRRRRRRK..",
    "KKKKKKKKKKKK.",
    ".KCCCCCCCCK..",
    ".KCKKCCKKCK..",
    ".KCKLCCKLCK..",
    ".KCKKCCKKCK..",
    ".KCCCKKCCCK..",
    ".KCCCKBKCCK..",
    ".KCCCKBKCCK..",
    ".KKKKKKKKKK..",
]

STAR = [
    "......K......",
    ".....KYK.....",
    ".....KYK.....",
    "KKKKKYYYKKKKK",
    ".KYYYYYYYYYK.",
    "..KYYKYKYYK..",
    "...KYYYYYK...",
    "...KYYYYYK...",
    "..KYYYKYYYK..",
    "..KYYK.KYYK..",
    ".KYK.....KYK.",
    ".KK.......KK.",
]

CHERRY = [
    ".......KK...",
    "......KEEK..",
    ".....KEEK...",
    "....KEK.K...",
    "...KE...K...",
    "..KE.....K..",
    ".KKKK..KKKK.",
    "KRRWRK KRWRK",
    "KRRRRKKRRRRK",
    "KRRRRKKRRRRK",
    ".KRRK..KRRK.",
    "..KK....KK..",
]

CUPCAKE = [
    "......KK......",
    ".....KRRK.....",
    ".....KRRK.....",
    "...KKKKKKKK...",
    "..KPPPPWPPPK..",
    ".KPPMPPPPMPPK.",
    "KPPPPPMPPPPPPK",
    "KPMPPPPPPPMPPK",
    "KKKKKKKKKKKKKK",
    ".KTBTBTBTBTBK.",
    ".KTBTBTBTBTBK.",
    "..KTBTBTBTBK..",
    "..KTBTBTBTBK..",
    "...KKKKKKKK...",
]

SUN = [
    "......K.......",
    ".K....Y....K..",
    "..Y..KKK..Y...",
    "....KYYYK.....",
    "...KYYYYYK....",
    "KY.KYKYKYK.YK.",
    "...KYYYYYK....",
    "...KYKKKYK....",
    "....KYYYK.....",
    "..Y..KKK..Y...",
    ".K....Y....K..",
    "......K.......",
]

PINE = [
    ".......K.......",
    "......KYK......",
    "......KWK......",
    ".....KWWEK.....",
    "....KEEEEEK....",
    "...KWWEEEWWK...",
    "....KEEEEEK....",
    "...KEEWEEEEK...",
    "..KWWEEEEEWWK..",
    "...KEEEEEEEK...",
    "..KEEEWEEEEEK..",
    ".KWWEEEEEEEWWK.",
    "KEEEEEEEEEEEEEK",
    "KKKKKKKBKKKKKKK",
    "......KBK......",
    "......KBK......",
]

ROCKET = [
    "......KK......",
    ".....KSSK.....",
    "....KSRRSK....",
    "....KSSSSK....",
    "...KSSKKSSK...",
    "...KSKLLKSK...",
    "...KSKLLKSK...",
    "...KSSKKSSK...",
    "...KSSSSSSK...",
    "..KRKSSSSKRK..",
    ".KRRKSSSSKRRK.",
    ".KRRKSSSSKRRK.",
    ".KKKKKKKKKKKK.",
    "....KOYYOK....",
    ".....KOOK.....",
    "......KK......",
]

WATERMELON = [
    "KKKKKKKKKKKKKKK",
    "KEEEEEEEEEEEEEK",
    "KGGGGGGGGGGGGGK",
    ".KWWWWWWWWWWWK.",
    ".KRRRRRRRRRRRK.",
    "..KRRKRRRKRRK..",
    "..KRRRRRRRRRK..",
    "...KRRKRRRRK...",
    "....KRRRRKK....",
    ".....KRRRK.....",
    "......KRK......",
    ".......K.......",
]

BEE = [
    "....KK....KK....",
    "...KLLK..KLLK...",
    "...KLWLKKLWLK...",
    "....KLLKKLLK....",
    ".....KKYYKK.....",
    "....KYYYYYYK....",
    "...KYKYYYYKYK...",
    "...KYYYYYYYYK...",
    "...KKKKKKKKKK...",
    "...KYYYYYYYYK...",
    "...KKKKKKKKKK...",
    "....KYYYYYYK....",
    ".....KKKKKK.....",
    ".......KK.......",
]

SAILBOAT = [
    ".......K..........",
    ".......KK.........",
    ".......KWK........",
    ".......KWWK.......",
    "......KKWWWK......",
    ".....KRKWWWWK.....",
    "....KRRKWWWWWK....",
    "...KRRRKWWWWWWK...",
    "..KRRRRKWWWWWWWK..",
    ".KKKKKKKKKKKKKKKK.",
    "..KBBBBBBBBBBBBK..",
    "...KBTBTBTBTBTK...",
    "....KKKKKKKKKKK...",
]

CACTUS = [
    ".......KKK.......",
    "......KGGGK......",
    "..KK..KGWGK......",
    ".KGGK.KGGGK..KK..",
    ".KGWK.KGGGK.KGGK.",
    ".KGGKKKGWGK.KGWK.",
    "..KGGGGGGGKKKGGK.",
    "...KKKKGGGGGGGK..",
    "......KGGGKKKK...",
    "......KGWGK......",
    "......KGGGK......",
    "...KKKKKKKKKKK...",
    "...KOOOOOOOOOK...",
    "....KOOOOOOOK....",
    "....KOOOOOOOK....",
    ".....KKKKKKK.....",
]

BALLOON = [
    "......KKKKK......",
    "....KKRYRYRKK....",
    "...KRRYRYRYRRK...",
    "..KRRYYRYRYYRRK..",
    "..KRYYRRYRRYYRK..",
    "..KRYYRRYRRYYRK..",
    "..KRRYYRYRYYRRK..",
    "...KRRYRYRYRRK...",
    "....KRRYRYRRK....",
    ".....KKRYRKK.....",
    "......K...K......",
    "......K...K......",
    ".....KKKKKKK.....",
    ".....KBTBTBK.....",
    ".....KTBTBTK.....",
    "......KKKKK......",
]

OWL = [
    "..KK.........KK..",
    "..KBK.......KBK..",
    "..KBBKKKKKKKBBK..",
    "..KBBBBBBBBBBBK..",
    ".KBKKKBBBBBKKKBK.",
    ".KKWWWKBBBKWWWKK.",
    ".KKWKWKBBBKWKWKK.",
    ".KKWWWKKOKKWWWKK.",
    ".KBKKKBKOKBKKKBK.",
    ".KBBTTTBBBTTTBBK.",
    ".KBTTCTTTTTCTTBK.",
    ".KBTTTTCTCTTTTBK.",
    "..KBTCTTTTTCTBK..",
    "..KBBTTTTTTTBBK..",
    "...KBBBBBBBBBK...",
    "....KOOKKKOOK....",
]

DONUT = [
    ".....KKKKKKK.....",
    "...KKPPPPPPPKK...",
    "..KPPMPPPWPPPPK..",
    ".KPPPPPPYPPPMPPK.",
    ".KPWPPKKKKKPPPPK.",
    "KPPPPK.....KPYPPK",
    "KPMPPK.....KPPPPK",
    "KTPPPK.....KPPWTK",
    "KTTPPPKKKKKPPPTTK",
    ".KTTPPPMPPPPPTTK.",
    ".KTTTTPPPYPTTTTK.",
    "..KTTTTTTTTTTTK..",
    "...KKTTTTTTTKK...",
    ".....KKKKKKK.....",
]

FROG = [
    "...KKKK....KKKK...",
    "..KGWWGK..KGWWGK..",
    "..KGWKGK..KGKWGK..",
    ".KGGGGGKKKKGGGGGK.",
    ".KGGGGGGGGGGGGGGK.",
    "KGGPGGGGGGGGGGPGGK",
    "KGGGGGGGGGGGGGGGGK",
    "KGGKGGGGGGGGGGKGGK",
    "KGGGKKKKKKKKKKGGGK",
    ".KGGGGGGGGGGGGGGK.",
    ".KGYYYYYYYYYYYYGK.",
    "..KGYYYYYYYYYYGK..",
    "...KKGGKKKKGGKK...",
    "...KGGGK..KGGGK...",
    "...KKKKK..KKKKK...",
]

LIGHTHOUSE = [
    ".......KKK.......",
    "......KRRRK......",
    ".....KKKKKKK.....",
    "......KYYYK......",
    "......KYYYK......",
    ".....KKKKKKK.....",
    "......KWWWK......",
    "......KRRRK......",
    ".....KRRRRRK.....",
    ".....KWWWWWK.....",
    ".....KWWWWWK.....",
    "....KRRRRRRRK....",
    "....KRRRRRRRK....",
    "....KWWKKWWWK....",
    "...KWWWKBKWWWK...",
    "...KWWWKBKWWWK...",
    "..KKKKKKKKKKKKK..",
    ".KSSHSSHSSHSSHSK.",
    "KKKKKKKKKKKKKKKKK",
]

SUSHI = [
    "..................",
    "....KKKKKKKKKK....",
    "...KOOWOOWOOWOK...",
    "..KOOWOOWOOWOOOK..",
    "..KKKKKKKKKKKKKK..",
    "..KWWWWWWWWWWWWK..",
    "..KWCWWWWWCWWWWK..",
    "..KWWWWCWWWWWCWK..",
    "...KKKKKKKKKKKK...",
    "..................",
    "....KKKKKKKKKK....",
    "...KNNNNNNNNNNK...",
    "..KNKKKKKKKKKKNK..",
    "..KNKWWWWWWWWKNK..",
    "..KNKWWRRRRWWKNK..",
    "..KNKWWRGGRWWKNK..",
    "..KNKWWRRRRWWKNK..",
    "..KNKWWWWWWWWKNK..",
    "...KKKKKKKKKKKK...",
]

SNOWMAN = [
    "......KKKKK......",
    "......KNNNK......",
    "......KNNNK......",
    "....KKKKKKKKK....",
    ".....KWWWWWK.....",
    "....KWKWWWKWK....",
    "....KWWWOOWWK....",
    "....KWKWWWKWK....",
    ".....KKKKKKK.....",
    "....KRRRRRRRK....",
    "...KWKRKWWWWWK...",
    "..KWWWWKWWWWWWK..",
    "..KWWWWWWKWWWWK..",
    "..KWWWWWWWWWWWK..",
    ".KWWWWWWWWWWWWWK.",
    ".KWWWWWKWWWWWWWK.",
    ".KWWWWWWWWWWWWWK.",
    "..KWWWWWKWWWWWK..",
    "...KKKKKKKKKKK...",
]

PARROT = [
    "......KKKKK.......",
    ".....KRRRRRK......",
    "....KRRWWRRRK.....",
    "....KRWKWRRRSKK...",
    "....KRRWWRRSSSK...",
    "....KRRRRRRKSSK...",
    "...KRRRRRRRKKSK...",
    "...KRRRRRRRK.KK...",
    "..KYYRRRRRRK......",
    "..KYYYRRRRK.......",
    "..KUUYYYRRK.......",
    "..KUUUYYRRK.......",
    "..KUUUUYYRK.......",
    "...KUUUUYYK.......",
    "...KKUUUUUK.......",
    "BBBBKKUUUKBBBBBBB.",
    "BBBBBBKUUKBBBBBBB.",
    "......KUUK........",
    "......KUK.........",
    "......KK..........",
]

CASTLE = [
    "KKK.KKK....KKK.KKK.",
    "KSK.KSK....KSK.KSK.",
    "KSKKKSK....KSKKKSK.",
    "KSSSSSK....KSSSSSK.",
    "KSKSKSK....KSKSKSK.",
    "KSSSSSKKKKKKSSSSSK.",
    "KSSSSSKSKSKSKSSSSK.",
    "KSSSSSSSSSSSSSSSSK.",
    "KSSKKSSSSSSSSKKSSK.",
    "KSSKLSSSSSSSSKLSSK.",
    "KSSSSSSSKKKSSSSSSK.",
    "KSSSSSSKBBBKSSSSSK.",
    "KSSSSSKBBBBBKSSSSK.",
    "KSSSSSKBBYBBKSSSSK.",
    "KSSSSSKBBBBBKSSSSK.",
    "KKKKKKKKKKKKKKKKKK.",
]

BUTTERFLY = [
    ".KKKK.......KKKK...",
    "KVVVVKK.K.KKVVVVK..",
    "KVYYVVVKKKVVVYYVK..",
    "KVYYVVVKBKVVVYYVK..",
    "KVVVVMVKBKVMVVVVK..",
    ".KVVMMVKBKVMMVVK...",
    "..KKVVVKBKVVVKK....",
    "...KVVVKBKVVVK.....",
    "..KVVYVKBKVYVVK....",
    "..KVYYVKBKVYYVK....",
    "..KVVVK.K.KVVVK....",
    "...KKK.....KKK.....",
]

CHEST = [
    "...KKKKKKKKKKKK...",
    "..KBBBBBBBBBBBBK..",
    ".KBTBBBBBBBBBBTBK.",
    "KBBBBBBBBBBBBBBBBK",
    "KYYYYYYYKKYYYYYYYK",
    "KKKKKKKKYYKKKKKKKK",
    "KBBBBBBKYYKBBBBBBK",
    "KBTBBBBBKKBBBBBTBK",
    "KBBBBBBBBBBBBBBBBK",
    "KYYYYYYYYYYYYYYYYK",
    "KBBBBBBBBBBBBBBBBK",
    "KBTBBBBBBBBBBBBTBK",
    "KKKKKKKKKKKKKKKKKK",
]

HIVE = [
    "........KKK........",
    "........KBK........",
    "......KKKKKKK......",
    ".....KYYYYYYYK.....",
    "....KOOOOOOOOOK....",
    "...KYYYYYYYYYYYK...",
    "...KOOOOOOOOOOOK...",
    "..KYYYYYKKKYYYYYK..",
    "..KOOOOKKKKKOOOOK..",
    "..KYYYYKKKKKYYYYK..",
    "...KOOOOOOOOOOOK...",
    "...KYYYYYYYYYYYK...",
    "....KOOOOOOOOOK....",
    ".....KKKKKKKKK.....",
]

# ---------------------------------------------------------------------------------------------- backgrounds

def bg_solid(w, h, a):
    return [[a] * w for _ in range(h)]

def bg_bands(w, h, cols):
    """Horizontal colour bands (sky gradient, sunset...)."""
    g = []
    for y in range(h):
        g.append([cols[min(len(cols) - 1, y * len(cols) // h)]] * w)
    return g

def bg_diag(w, h, a, b, period=4):
    return [[a if ((x + y) // (period // 2)) % 2 == 0 else b for x in range(w)] for y in range(h)]

def bg_checker(w, h, a, b, size=3):
    return [[a if ((x // size) + (y // size)) % 2 == 0 else b for x in range(w)] for y in range(h)]

def bg_dots(w, h, a, b, step=5):
    return [[b if (x % step == 2 and y % step == 2) or (x % step == 0 and y % step == 4 and False) else a
             for x in range(w)] for y in range(h)]

def bg_diamonds(w, h, a, b, step=8):
    g = bg_solid(w, h, a)
    for cy in range(3, h, step):
        for cx in range(3 + (cy // step % 2) * (step // 2), w, step):
            for dy in range(-1, 2):
                for dx in range(-1, 2):
                    if abs(dx) + abs(dy) <= 1 and 0 <= cx + dx < w and 0 <= cy + dy < h:
                        g[cy + dy][cx + dx] = b
    return g

def bg_ground(w, h, sky, ground, ground_rows):
    return [[ground if y >= h - ground_rows else sky for x in range(w)] for y in range(h)]

def compose(subject, w, h, bg, anchor="center", dy=0):
    grid = [row[:] for row in bg]
    sh = len(subject)
    sw = max(len(r) for r in subject)
    ox = (w - sw) // 2
    if anchor == "bottom":
        oy = h - sh - dy
    else:
        oy = (h - sh) // 2 + dy
    for y, row in enumerate(subject):
        for x, ch in enumerate(row):
            if ch in ". ":
                continue
            gx, gy = ox + x, oy + y
            if 0 <= gx < w and 0 <= gy < h:
                grid[gy][gx] = ch
    return grid


def scale(subject, k):
    out = []
    for row in subject:
        r = "".join(ch * k for ch in row)
        for _ in range(k):
            out.append(r)
    return out


# Background colour aliases (lowercase keys)
BGC = {
    "a": "#BDE8FF",  # pale sky
    "b": "#9FD8F5",  # sky
    "c": "#FFF4D6",  # cream
    "d": "#FFE3EC",  # blush
    "e": "#D9F5C9",  # mint
    "f": "#C6B8F2",  # lavender
    "g": "#7CC86A",  # grass
    "h": "#4B8FD6",  # sea
    "i": "#2E3A6B",  # night
    "j": "#FFC48C",  # peach sky
    "k": "#F59AA0",  # sunset pink
    "l": "#E8D3A8",  # sand
    "m": "#FFFFFF",  # snow
    "n": "#DDE3EA",  # mist
}


def build_all():
    """Levels 1-2 stay small (tutorial); from level 3 every picture is rendered at 2x resolution: the subject is
    upscaled and the background pattern is regenerated at full resolution, so there are ~4x more, smaller pixels."""
    S = []

    def add(name, grid):
        S.append((name, grid))

    def add_scaled(level, name, subject, w, h, bg, anchor="center", dy=0):
        k = 1 if level <= 2 else 2
        add(name, compose(scale(subject, k) if k > 1 else subject, w * k, h * k, bg(w * k, h * k), anchor=anchor, dy=dy * k))

    add_scaled(1, "Heart", HEART, 9, 9, lambda W, H: bg_solid(W, H, "d"))
    add_scaled(2, "Apple", APPLE, 11, 11, lambda W, H: bg_solid(W, H, "e"))
    add_scaled(3, "Mushroom", MUSHROOM, 12, 12, lambda W, H: bg_ground(W, H, "a", "g", 2), anchor="bottom", dy=1)
    add_scaled(4, "Ice Cream", ICECREAM, 13, 14, lambda W, H: bg_diag(W, H, "d", "c"))
    add_scaled(5, "Goldfish", FISH, 15, 12, lambda W, H: bg_bands(W, H, ["a", "b", "h"]))
    add_scaled(6, "Flower", FLOWER, 14, 15, lambda W, H: bg_ground(W, H, "a", "g", 2), anchor="bottom")
    add_scaled(7, "Cottage", HOUSE, 15, 16, lambda W, H: bg_ground(W, H, "b", "g", 2), anchor="bottom", dy=1)
    add_scaled(8, "Lucky Star", STAR, 15, 14, lambda W, H: bg_dots(W, H, "i", "m", 4))
    add_scaled(9, "Cherries", CHERRY, 15, 15, lambda W, H: bg_checker(W, H, "c", "d", 3))
    add_scaled(10, "Cupcake", CUPCAKE, 16, 16, lambda W, H: bg_diamonds(W, H, "f", "m", 7))
    add_scaled(11, "Sunny Day", SUN, 16, 16, lambda W, H: bg_bands(W, H, ["b", "a", "a", "j"]))
    add_scaled(12, "Snowy Pine", PINE, 17, 18, lambda W, H: bg_ground(W, H, "n", "m", 2), anchor="bottom", dy=0)
    add_scaled(13, "Rocket", ROCKET, 17, 18, lambda W, H: bg_dots(W, H, "i", "j", 5))
    add_scaled(14, "Watermelon", WATERMELON, 18, 15, lambda W, H: bg_checker(W, H, "e", "c", 3))
    add_scaled(15, "Busy Bee", BEE, 18, 17, lambda W, H: bg_diamonds(W, H, "a", "m", 6))
    add_scaled(16, "Sailboat", SAILBOAT, 19, 18, lambda W, H: bg_bands(W, H, ["a", "a", "b", "b", "h", "h"]), anchor="bottom", dy=2)
    add_scaled(17, "Cactus", CACTUS, 19, 19, lambda W, H: bg_ground(W, H, "j", "l", 3), anchor="bottom", dy=1)
    add_scaled(18, "Balloon", BALLOON, 19, 19, lambda W, H: bg_bands(W, H, ["b", "a", "a", "n"]))
    add_scaled(19, "Owl", OWL, 19, 19, lambda W, H: bg_dots(W, H, "i", "f", 4))
    add_scaled(20, "Donut", DONUT, 20, 18, lambda W, H: bg_diag(W, H, "c", "d", 6))
    add_scaled(21, "Frog", FROG, 20, 18, lambda W, H: bg_ground(W, H, "e", "h", 3), anchor="bottom", dy=1)
    add_scaled(22, "Lighthouse", LIGHTHOUSE, 20, 21, lambda W, H: bg_bands(W, H, ["k", "j", "j", "h"]), anchor="bottom")
    add_scaled(23, "Sushi", SUSHI, 20, 21, lambda W, H: bg_checker(W, H, "c", "l", 4))
    add_scaled(24, "Snowman", SNOWMAN, 20, 21, lambda W, H: bg_ground(W, H, "b", "m", 2), anchor="bottom")
    add_scaled(25, "Parrot", PARROT, 21, 22, lambda W, H: bg_diamonds(W, H, "e", "g", 7))
    add_scaled(26, "Castle", CASTLE, 22, 20, lambda W, H: bg_ground(W, H, "a", "g", 3), anchor="bottom", dy=1)
    add_scaled(27, "Butterfly", BUTTERFLY, 22, 18, lambda W, H: bg_dots(W, H, "e", "d", 4))
    add_scaled(28, "Treasure", CHEST, 22, 20, lambda W, H: bg_ground(W, H, "h", "l", 4), anchor="bottom", dy=2)
    add_scaled(29, "Big Heart", scale(HEART, 3), 24, 24, lambda W, H: bg_diamonds(W, H, "d", "k", 8))
    add_scaled(30, "The Hive", scale(HIVE, 1), 24, 22, lambda W, H: bg_ground(W, H, "a", "g", 5), anchor="bottom", dy=3)
    return S


def palette_and_pixels(grid):
    """Converts a char grid to (palette hex list, pixel index list), palette ordered by first appearance."""
    hexes, pixels = [], []
    for row in grid:
        for ch in row:
            hx = C.get(ch) or BGC[ch]
            if hx not in hexes:
                hexes.append(hx)
            pixels.append(hexes.index(hx))
    return hexes, pixels
