#!/usr/bin/env python3
"""Pembuat aset prosedural Penjaga Rimba (karya tim; tanpa aset pihak ketiga).
Hasil: Assets/Sprites/*.png (256x256, flat illustration) dan Assets/Audio/*.wav.
Jalankan: python3 Tools/generate_assets.py   (butuh Pillow dan NumPy)"""
import os, math, wave, struct, hashlib
import numpy as np
from PIL import Image, ImageDraw

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets")
SP, AU = os.path.join(ROOT, "Sprites"), os.path.join(ROOT, "Audio")
os.makedirs(SP, exist_ok=True); os.makedirs(AU, exist_ok=True)
S, K = 256, 4                      # ukuran akhir dan faktor supersampling
BIG = S * K

# palet sesuai Tabel 5.2 laporan
DK, MID, PALE, RED, BLUE, GOLD, BG = "#1B5E20", "#2E7D32", "#DCEDD6", "#D32F2F", "#1976D2", "#F9A825", "#F9FBF8"

def canvas(bg=None):
    im = Image.new("RGBA", (BIG, BIG), bg or (0, 0, 0, 0)); return im, ImageDraw.Draw(im)
def P(*v): return [x * K for x in v]
def save(im, name):
    im.resize((S, S), Image.LANCZOS).save(os.path.join(SP, name + ".png"))
def tile_bg(d, col=PALE):
    d.rounded_rectangle(P(6, 6, 250, 250), radius=28 * K, fill=col, outline="#B7D3AE", width=3 * K)

def grass(d):
    for x, y in [(40, 200), (70, 215), (190, 205), (215, 190), (150, 220), (110, 210)]:
        d.polygon(P(x, y, x + 6, y - 22, x + 12, y), fill="#7DB36F")

def empty():
    im, d = canvas(); tile_bg(d); grass(d); save(im, "tile_empty")

def seedling():
    im, d = canvas(); tile_bg(d)
    d.ellipse(P(78, 176, 178, 214), fill="#8D6E63")
    d.rectangle(P(124, 120, 132, 188), fill=MID)
    d.ellipse(P(78, 92, 130, 132), fill="#43A047"); d.ellipse(P(126, 76, 182, 120), fill="#66BB6A")
    save(im, "tile_seedling")

def tree():
    im, d = canvas(); tile_bg(d)
    d.rectangle(P(114, 150, 142, 214), fill="#6D4C41")
    d.ellipse(P(52, 60, 204, 172), fill=MID); d.ellipse(P(74, 36, 182, 118), fill="#43A047")
    d.ellipse(P(100, 70, 150, 110), fill="#66BB6A")
    save(im, "tile_tree")

def fire():
    im, d = canvas(); tile_bg(d, "#F6D9D5")
    d.polygon(P(128, 36, 186, 118, 200, 176, 170, 220, 86, 220, 56, 176, 74, 112, 104, 138), fill=RED)
    d.polygon(P(128, 84, 168, 150, 176, 190, 150, 216, 106, 216, 82, 188, 98, 146, 116, 160), fill="#FB8C00")
    d.polygon(P(128, 136, 152, 180, 148, 210, 108, 210, 104, 180), fill="#FFD54F")
    save(im, "tile_fire")

def burnt():
    im, d = canvas(); tile_bg(d, "#CFCFCB")
    d.rectangle(P(120, 80, 138, 206), fill="#3E2723")
    d.line(P(129, 120, 90, 90), fill="#3E2723", width=10 * K); d.line(P(129, 140, 170, 106), fill="#3E2723", width=10 * K)
    d.ellipse(P(70, 200, 190, 226), fill="#616161")
    save(im, "tile_burnt")

def eyes(d, x1, x2, y, r=6, col="#212121"):
    for x in (x1, x2): d.ellipse(P(x - r, y - r, x + r, y + r), fill=col)

def orangutan():
    im, d = canvas(); tile_bg(d)
    d.ellipse(P(58, 110, 198, 236), fill="#D9622B")                         # badan
    d.ellipse(P(66, 36, 190, 150), fill="#E8793A")                          # kepala
    d.ellipse(P(88, 70, 168, 138), fill="#F2B98C")                          # wajah
    d.ellipse(P(30, 90, 76, 190), fill="#D9622B"); d.ellipse(P(180, 90, 226, 190), fill="#D9622B")  # lengan
    eyes(d, 110, 146, 96); d.ellipse(P(118, 112, 138, 126), fill="#C98A5E")
    d.arc(P(110, 114, 146, 134), 20, 160, fill="#5D4037", width=3 * K)
    save(im, "animal_orangutan")

def harimau():
    im, d = canvas(); tile_bg(d)
    d.ellipse(P(44, 50, 212, 220), fill="#F9A825")
    for pts in [(50, 90, 90, 100), (56, 130, 92, 128), (206, 90, 166, 100), (200, 130, 164, 128)]:
        d.line(P(*pts), fill="#212121", width=8 * K)
    for x in (128,):
        d.line(P(x, 54, x, 84), fill="#212121", width=8 * K)
    d.polygon(P(52, 70, 70, 30, 100, 60), fill="#F9A825"); d.polygon(P(204, 70, 186, 30, 156, 60), fill="#F9A825")
    d.ellipse(P(80, 120, 176, 200), fill="#FFF3E0")
    eyes(d, 104, 152, 108, 7); d.polygon(P(118, 140, 138, 140, 128, 154), fill="#D81B60")
    d.line(P(128, 154, 128, 168), fill="#212121", width=3 * K)
    save(im, "animal_harimau")

def badak():
    im, d = canvas(); tile_bg(d)
    d.rounded_rectangle(P(30, 100, 226, 200), radius=40 * K, fill="#78909C")
    d.ellipse(P(150, 80, 232, 170), fill="#90A4AE")
    d.polygon(P(214, 112, 238, 74, 228, 122), fill="#ECEFF1")               # cula
    d.polygon(P(168, 82, 180, 54, 196, 84), fill="#78909C")
    eyes(d, 196, 196, 112, 5)
    for x in (56, 96, 150, 190): d.rectangle(P(x, 190, x + 22, 230), fill="#607D8B")
    d.arc(P(54, 108, 134, 168), 200, 340, fill="#546E7A", width=4 * K)
    save(im, "animal_badak")

def cenderawasih():
    im, d = canvas(); tile_bg(d)
    for i, c in enumerate([RED, GOLD, "#FB8C00"]):                          # bulu ekor panjang
        d.line(P(120, 150, 40 + i * 10, 232 - i * 8), fill=c, width=7 * K)
    d.ellipse(P(84, 96, 184, 186), fill="#FBC02D")
    d.ellipse(P(130, 60, 196, 120), fill="#2E7D32")
    d.polygon(P(192, 86, 232, 98, 194, 106), fill="#FFB300")
    eyes(d, 168, 168, 84, 5)
    d.polygon(P(104, 130, 60, 112, 96, 160), fill=BLUE)                    # sayap
    save(im, "animal_cenderawasih")

def ranger_mark():
    im, d = canvas()
    d.ellipse(P(70, 26, 186, 142), fill=BLUE, outline="white", width=6 * K)
    d.ellipse(P(100, 50, 156, 106), fill="#F2C9A0")
    d.pieslice(P(94, 36, 162, 96), 180, 360, fill=DK)                      # topi
    d.rectangle(P(86, 70, 170, 80), fill=DK)
    eyes(d, 117, 139, 84, 4)
    save(im, "ranger_mark")

def star():
    im, d = canvas()
    pts=[]
    for i in range(10):
        r = 112 if i % 2 == 0 else 46; a = -math.pi / 2 + i * math.pi / 5
        pts += [128 + r * math.cos(a), 134 + r * math.sin(a)]
    d.polygon(P(*pts), fill="white", outline="#B26A00", width=4 * K)
    save(im, "icon_star")

def logo():
    im, d = canvas(BG)
    d.ellipse(P(28, 28, 228, 228), fill=PALE, outline=MID, width=8 * K)
    d.rectangle(P(116, 140, 140, 206), fill="#6D4C41")
    d.ellipse(P(60, 60, 196, 170), fill=MID); d.ellipse(P(86, 42, 170, 124), fill="#43A047")
    d.polygon(P(128, 160, 178, 200, 128, 188), fill=GOLD)
    save(im, "logo")

# ------------------------------ audio ------------------------------
SR = 22050
def tone(freq, dur, vol=0.5, kind="sine", decay=4.0):
    t = np.linspace(0, dur, int(SR * dur), False)
    if kind == "sine": w = np.sin(2 * np.pi * freq * t)
    elif kind == "tri": w = 2 / np.pi * np.arcsin(np.sin(2 * np.pi * freq * t))
    else: w = np.sign(np.sin(2 * np.pi * freq * t))
    env = np.exp(-decay * t / dur) * np.minimum(1, t / 0.005)
    return w * env * vol
def seq(parts):  return np.concatenate(parts)
def noise(dur, vol=0.3, decay=3.0):
    rng = np.random.default_rng(7); t = np.linspace(0, dur, int(SR * dur), False)
    return rng.uniform(-1, 1, t.size) * np.exp(-decay * t / dur) * vol
def wav(name, data):
    data = np.clip(data, -1, 1); pcm = (data * 32767).astype("<i2")
    with wave.open(os.path.join(AU, name + ".wav"), "wb") as f:
        f.setnchannels(1); f.setsampwidth(2); f.setframerate(SR); f.writeframes(pcm.tobytes())

def audio():
    wav("sfx_plant", seq([tone(392, .08, .5, "tri"), tone(523, .12, .5, "tri")]))
    wav("sfx_extinguish", noise(.45, .35, 2.5) + np.pad(tone(220, .45, .15, "sine", 3), (0, 0)))
    wav("sfx_rescue", seq([tone(f, .1, .5, "tri") for f in (523, 659, 784, 1047)]))
    wav("sfx_correct", seq([tone(660, .09, .5), tone(880, .18, .5)]))
    wav("sfx_wrong", seq([tone(220, .15, .5, "sq", 3), tone(165, .25, .5, "sq", 3)]) * 0.6)
    wav("sfx_click", tone(740, .05, .4, "tri", 6))
    notes = [262, 330, 392, 330, 294, 349, 440, 349]                         # latar lembut 16 detik
    bar = [tone(n, 1.0, .22, "sine", 1.2) + tone(n / 2, 1.0, .12, "sine", 1.2) for n in notes]
    wav("music_forest", np.concatenate(bar * 2))

if __name__ == "__main__":
    for f in (empty, seedling, tree, fire, burnt, orangutan, harimau, badak, cenderawasih, ranger_mark, star, logo, audio): f()
    print("selesai:", sorted(os.listdir(SP)), sorted(os.listdir(AU)))
