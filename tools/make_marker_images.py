from PIL import Image, ImageDraw, ImageFont
from pathlib import Path

out = Path(r"E:\Azem\content\lingo\images")
out.mkdir(parents=True, exist_ok=True)

W, H = 512, 320
BG = (18, 20, 28, 255)
CARD = (28, 32, 44, 255)


def font(size: int):
    for name in [r"C:\Windows\Fonts\segoeui.ttf", r"C:\Windows\Fonts\arial.ttf"]:
        try:
            return ImageFont.truetype(name, size)
        except Exception:
            pass
    return ImageFont.load_default()


title_f = font(28)
body_f = font(18)
small_f = font(16)


def base(title: str, subtitle: str):
    img = Image.new("RGBA", (W, H), BG)
    d = ImageDraw.Draw(img)
    d.rounded_rectangle((16, 16, W - 16, H - 16), radius=18, fill=CARD)
    d.text((36, 28), title, fill=(245, 210, 110, 255), font=title_f)
    d.text((36, 66), subtitle, fill=(170, 180, 200, 255), font=small_f)
    return img, d


def player(d, x, y, r=18, color=(120, 190, 255, 255)):
    d.ellipse((x - r, y - r, x + r, y + r), outline=color, width=3)
    d.ellipse((x - 6, y - 10, x + 6, y + 2), fill=color)
    d.rounded_rectangle((x - 10, y + 2, x + 10, y + 16), radius=4, fill=color)


img, d = base("STACK", "Stand together on the marked player")
cx, cy = 260, 190
d.ellipse((cx - 70, cy - 70, cx + 70, cy + 70), outline=(255, 200, 80, 255), width=5)
d.ellipse((cx - 50, cy - 50, cx + 50, cy + 50), outline=(255, 170, 40, 180), width=3)
for dx, dy in [(-95, 0), (95, 0), (0, -85), (0, 85)]:
    d.line((cx + dx, cy + dy, cx + int(dx * 0.45), cy + int(dy * 0.45)), fill=(255, 200, 80, 255), width=4)
player(d, cx, cy, 20, (255, 220, 120, 255))
player(d, cx - 55, cy + 10, 14)
player(d, cx + 55, cy + 10, 14)
player(d, cx, cy + 55, 14)
img.save(out / "stack.png")

img, d = base("SPREAD", "Give other players space")
spots = [(120, 180), (220, 150), (320, 180), (420, 160), (260, 230)]
for i, (x, y) in enumerate(spots):
    d.ellipse((x - 34, y - 34, x + 34, y + 34), outline=(120, 210, 255, 220), width=3)
    player(d, x, y, 14)
    d.text((x - 8, y - 52), str(i + 1), fill=(180, 220, 255, 255), font=small_f)
img.save(out / "spread.png")

img, d = base("FLARE / PROXIMITY", "Farther = safer")
cx, cy = 260, 195
for r, col in [(110, (255, 80, 80, 60)), (75, (255, 80, 80, 90)), (40, (255, 80, 80, 140))]:
    d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=col, outline=(255, 100, 100, 220), width=2)
player(d, cx, cy, 16, (255, 120, 120, 255))
player(d, 420, 200, 14, (120, 220, 140, 255))
d.text((390, 230), "safe", fill=(140, 230, 160, 255), font=small_f)
img.save(out / "flare.png")

img, d = base("TETHER", "A line connects you to something")
player(d, 120, 190, 18)
player(d, 390, 190, 18, (255, 160, 120, 255))
d.line((140, 190, 370, 190), fill=(180, 255, 120, 255), width=5)
d.ellipse((245, 180, 275, 200), fill=(180, 255, 120, 255))
img.save(out / "tether.png")

img, d = base("TOWER / SOAK", "Stand inside the glowing circle")
cx, cy = 260, 195
d.ellipse((cx - 80, cy - 55, cx + 80, cy + 55), outline=(160, 120, 255, 255), width=5)
d.ellipse((cx - 60, cy - 40, cx + 60, cy + 40), fill=(120, 90, 200, 70), outline=(190, 160, 255, 200), width=3)
player(d, cx - 20, cy, 14)
player(d, cx + 22, cy, 14)
d.text((210, 255), "step in", fill=(200, 180, 255, 255), font=small_f)
img.save(out / "tower.png")

img, d = base("DONUT / SAFE SPOT", "Danger ring — stand in the safe band")
cx, cy = 260, 195
d.ellipse((cx - 105, cy - 105, cx + 105, cy + 105), fill=(255, 70, 70, 70), outline=(255, 90, 90, 220), width=3)
d.ellipse((cx - 55, cy - 55, cx + 55, cy + 55), fill=(28, 32, 44, 255), outline=(120, 220, 140, 255), width=4)
player(d, cx, cy, 14, (120, 220, 140, 255))
d.text((230, 255), "safe here", fill=(140, 230, 160, 255), font=small_f)
img.save(out / "donut.png")

img, d = base("TANKBUSTER", "Huge hit on the tank")
player(d, 180, 200, 20, (255, 180, 80, 255))
d.text((150, 240), "TANK", fill=(255, 180, 80, 255), font=small_f)
d.polygon([(300, 120), (430, 200), (300, 280)], outline=(255, 90, 90, 255))
d.line([(300, 120), (430, 200), (300, 280), (300, 120)], fill=(255, 90, 90, 255), width=4)
d.text((330, 190), "BOOM", fill=(255, 140, 140, 255), font=body_f)
player(d, 110, 210, 12)
player(d, 90, 180, 12)
img.save(out / "tankbuster.png")

img, d = base("RAIDWIDE", "Hits the whole party")
d.ellipse((80, 110, 440, 270), outline=(255, 140, 80, 255), width=4)
d.ellipse((110, 130, 410, 250), fill=(255, 120, 60, 40))
for x in range(140, 400, 50):
    player(d, x, 190, 12)
img.save(out / "raidwide.png")

img, d = base("CLEAVE", "Wide hit in front of the boss")
d.ellipse((70, 150, 150, 230), fill=(80, 80, 100, 255), outline=(200, 200, 220, 255), width=3)
d.text((85, 240), "BOSS", fill=(200, 200, 220, 255), font=small_f)
d.polygon([(150, 150), (420, 110), (420, 270), (150, 230)], fill=(255, 70, 70, 70), outline=(255, 90, 90, 255))
player(d, 120, 190, 14, (255, 180, 80, 255))
player(d, 100, 260, 12, (120, 220, 140, 255))
d.text((70, 280), "safe behind / beside", fill=(140, 230, 160, 255), font=small_f)
img.save(out / "cleave.png")

print("wrote", sorted(p.name for p in out.glob("*.png")))
