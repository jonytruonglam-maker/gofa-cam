# Vẽ logo Hoa Tiêu (vô lăng tàu + mũi tên dẫn đường) – chạy: python logo.py [out.png] [size]
import sys, math
from PIL import Image, ImageDraw
out = sys.argv[1] if len(sys.argv) > 1 else 'logo.png'
N = int(sys.argv[2]) if len(sys.argv) > 2 else 512
S = 2048; c = S / 2
img = Image.new('RGBA', (S, S), (0, 0, 0, 0))
# nền: ô vuông bo góc, chuyển màu xanh đậm -> xanh ngọc
bg = Image.new('RGBA', (S, S))
top, bot = (8, 92, 104), (46, 196, 182)
px = bg.load()
for y in range(S):
    t = y / (S - 1)
    col = tuple(int(top[i] + (bot[i] - top[i]) * t) for i in range(3)) + (255,)
    for x in range(S):
        px[x, y] = col
mask = Image.new('L', (S, S), 0)
ImageDraw.Draw(mask).rounded_rectangle((0, 0, S - 1, S - 1), radius=int(S * 0.22), fill=255)
img.paste(bg, (0, 0), mask)
d = ImageDraw.Draw(img)
W = (255, 255, 255, 255)
# vô lăng: 8 tay cầm + nan hoa
R_out, R_ring, ring_w = S * 0.40, S * 0.30, S * 0.055
for k in range(8):
    a = math.radians(k * 45 + 22.5)
    x1, y1 = c + math.cos(a) * S * 0.12, c + math.sin(a) * S * 0.12
    x2, y2 = c + math.cos(a) * R_out, c + math.sin(a) * R_out
    d.line((x1, y1, x2, y2), fill=W, width=int(S * 0.045))
    kr = S * 0.045
    d.ellipse((x2 - kr, y2 - kr, x2 + kr, y2 + kr), fill=W)
# vành
d.ellipse((c - R_ring, c - R_ring, c + R_ring, c + R_ring), outline=W, width=int(ring_w))
# đĩa giữa xanh đậm
r_hub = S * 0.20
d.ellipse((c - r_hub, c - r_hub, c + r_hub, c + r_hub), fill=(8, 92, 104, 255), outline=W, width=int(S * 0.02))
# mũi tên dẫn đường (vàng) chỉ lên
L = S * 0.15
arrow = [(c, c - L), (c + L * 0.72, c + L * 0.78), (c, c + L * 0.38), (c - L * 0.72, c + L * 0.78)]
d.polygon(arrow, fill=(255, 210, 0, 255))
d.line(arrow + [arrow[0]], fill=(255, 255, 255, 255), width=int(S * 0.012), joint='curve')
img.resize((N, N), Image.LANCZOS).save(out)
print('saved', out)
