#!/usr/bin/env python3
"""Merender pratinjau 8 tampilan (540x960) dari sprite proyek dan teks yang dibentuk persis seperti pada skrip UI.
BUKAN tangkapan layar Unity. Setelah scene dibangun (Penjaga Rimba > Bangun Scene), ganti dengan tangkapan layar asli."""
import os
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); SP = os.path.join(HERE, "..", "Assets", "Sprites")
OUT = os.path.join(HERE, "..", "Docs", "preview"); os.makedirs(OUT, exist_ok=True)
W, H = 540, 960
DK, MID, PALE, RED, BLUE, GOLD, BG = "#1B5E20", "#2E7D32", "#DCEDD6", "#D32F2F", "#1976D2", "#F9A825", "#F9FBF8"
B = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"; R = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"
def F(s, bold=True): return ImageFont.truetype(B if bold else R, s)
def spr(n, size): return Image.open(os.path.join(SP, n + ".png")).convert("RGBA").resize((size, size), Image.LANCZOS)
def new(): im = Image.new("RGB", (W, H), BG); return im, ImageDraw.Draw(im)
def box(im, d, x0, y0, x1, y1, fill, r=18): d.rounded_rectangle((x0, y0, x1, y1), radius=r, fill=fill)
def ctext(d, x0, y0, x1, y1, t, font, fill="white"):
    b = d.textbbox((0, 0), t, font=font); d.text(((x0 + x1 - (b[2] - b[0])) / 2 - b[0], (y0 + y1 - (b[3] - b[1])) / 2 - b[1]), t, font=font, fill=fill)
def btn(im, d, x0, y0, x1, y1, t, fill, fs=22): box(im, d, x0, y0, x1, y1, fill); ctext(d, x0, y0, x1, y1, t, F(fs))
def lt(d, x, y, t, font, fill): d.text((x, y), t, font=font, fill=fill)
def bar(d, x0, y0, x1, y1, v, col): d.rounded_rectangle((x0, y0, x1, y1), 8, fill="#D5DDD2"); d.rounded_rectangle((x0, y0, x0 + (x1 - x0) * v, y1), 8, fill=col)
def paste(im, s, x, y): im.paste(s, (x, y), s)
def save(im, n): im.save(os.path.join(OUT, n + ".png"))

def beranda():
    im, d = new(); paste(im, spr("logo", 240), 150, 90)
    ctext(d, 0, 350, W, 410, "Penjaga Rimba", F(44), DK); ctext(d, 0, 410, W, 445, "Selamatkan Hutan Nusantara", F(21, False), MID)
    btn(im, d, 110, 490, 430, 570, "MAIN", MID, 38)
    btn(im, d, 50, 610, 260, 670, "Misi", MID); btn(im, d, 280, 610, 490, 670, "Ensiklopedia", MID, 20)
    btn(im, d, 50, 690, 260, 750, "Peringkat", GOLD); btn(im, d, 280, 690, 490, 750, "Pengaturan", GOLD, 21)
    save(im, "layar1_beranda")

def hud():
    im, d = new()
    lt(d, 16, 14, "Lv 2", F(22), DK); ctext(d, 120, 14, 420, 44, "Api di Tepi Hutan", F(22), DK); lt(d, 440, 14, "47 dtk", F(22), RED)
    lt(d, 16, 52, "Poin Daun: 145", F(22), DK); d.text((524, 52), "Nyawa: 3", font=F(22), fill=RED, anchor="ra")
    lt(d, 16, 88, "Kesehatan Hutan 58%", F(20), DK); bar(d, 16, 116, 524, 134, 0.58, MID)
    lt(d, 16, 146, "Bibit: 4 | Air: 2", F(22), BLUE)
    box(im, d, 20, 190, 520, 690, PALE, 22)
    grid = [["tree", "tree", "seedling"], ["empty", "fire", "tree"], ["animal_orangutan", "empty", "fire"], ["seedling", "empty", "burnt"]]
    for y, row in enumerate(grid):                       # baris atas peta = Rows-1, seperti GridView.Awake
        for x, n in enumerate(row):
            name = n if n.startswith("animal") else "tile_" + n
            paste(im, spr(name, 150), 40 + x * 160, 200 + y * 122 + 0, ) if False else paste(im, spr(name, 116), 56 + x * 154, 202 + y * 122)
    paste(im, spr("ranger_mark", 54), 56 + 1 * 154 + 60, 202 + 1 * 122 - 4)
    ctext(d, 0, 700, W, 730, "Aksi tidak sesuai dengan petak", F(19), RED)
    btn(im, d, 16, 745, 186, 815, "Tanam", MID, 24); btn(im, d, 196, 745, 346, 815, "Padamkan", BLUE, 21); btn(im, d, 356, 745, 524, 815, "Selamatkan", GOLD, 19)
    btn(im, d, 190, 850, 350, 900, "Jeda", DK, 22)
    save(im, "layar2_permainan")

def kuis():
    im, d = new()
    lt(d, 24, 22, "Pertanyaan 1/3", F(22), DK); d.text((516, 18), "7", font=F(30), fill=RED, anchor="ra")
    bar(d, 24, 62, 516, 76, 0.7, MID)
    qs = "Peran utama orangutan bagi hutan adalah ..."
    ctext(d, 24, 100, 516, 230, "Peran utama orangutan\nbagi hutan adalah ...", F(27), DK)
    opts = ["A. Menyebarkan biji buah", "B. Menebang pohon tua", "C. Mengurangi curah hujan", "D. Mengeringkan tanah"]
    for i, o in enumerate(opts): box(im, d, 24, 260 + i * 78, 516, 322 + i * 78, MID, 16); d.text((44, 291 + i * 78), o, font=F(21), fill="white", anchor="lm")
    btn(im, d, 24, 600, 200, 650, "50:50", GOLD, 24)
    ctext(d, 24, 840, 516, 880, "Benar: +20 Poin Daun | Tanpa bantuan: +10 bonus", F(15, False), MID)
    save(im, "layar3_kuis")

def hasil():
    im, d = new(); ctext(d, 0, 20, W, 70, "MISI SELESAI!", F(38), DK); ctext(d, 0, 70, W, 100, "Hutan Hijau Kembali", F(22), MID)
    for i in range(3):
        s = spr("icon_star", 110)
        if i >= 2:
            g = Image.new("RGBA", s.size, (150, 150, 150, 255)); g.putalpha(s.split()[3]); s = g
        else:
            g = Image.new("RGBA", s.size, (249, 168, 37, 255)); g.putalpha(s.split()[3]); s = g
        paste(im, s, 60 + i * 150, 115)
    rows = ["Pohon ditanam 14 (+140)", "Api dipadamkan 6 (+90)", "Satwa diselamatkan 1 (+25)", "Kuis mini 2/3 (+40)", "Bonus tanpa bantuan (+0)"]
    for i, r in enumerate(rows): lt(d, 50, 250 + i * 36, r, F(21, False), DK)
    ctext(d, 0, 445, W, 485, "Total Poin Daun +295", F(28), MID); ctext(d, 0, 488, W, 515, "Kesehatan Hutan 83%", F(21), DK)
    bar(d, 40, 540, 500, 556, 1870 / 3500, BLUE); ctext(d, 0, 562, W, 592, "Menuju Lv 4 (Pahlawan Rimba) 1870 / 3500", F(16), BLUE)
    ctext(d, 0, 600, W, 630, "Lencana dimiliki: 2 / 6", F(19), GOLD)
    btn(im, d, 24, 690, 190, 750, "Ulangi", BLUE, 22); btn(im, d, 200, 690, 366, 750, "Lanjut", MID, 22); btn(im, d, 376, 690, 516, 750, "Bagikan", GOLD, 20)
    btn(im, d, 160, 790, 380, 840, "Beranda", DK, 21)
    save(im, "layar4_hasil")

def ensiklopedia():
    im, d = new(); lt(d, 24, 20, "Ensiklopedia", F(34), DK); d.text((516, 28), "2/8", font=F(30), fill=MID, anchor="ra")
    btn(im, d, 24, 90, 260, 140, "Satwa", BLUE, 21); btn(im, d, 280, 90, 516, 140, "Tumbuhan", "#6C9BC9", 21)
    cards = [("Orangutan\nKritis (CR)", True, "animal_orangutan"), ("???\nTerkunci", False, "animal_harimau"), ("???\nTerkunci", False, "animal_badak"), ("???\nTerkunci", False, "animal_cenderawasih")]
    for i, (t, ok, s) in enumerate(cards):
        y = 160 + i * 130; box(im, d, 24, y, 516, y + 118, PALE if ok else "#E5E8E3", 16)
        sp = spr(s, 96)
        if not ok:
            g = Image.new("RGBA", sp.size, (120, 120, 120, 255)); g.putalpha(sp.split()[3].point(lambda v: v // 2)); sp = g
        paste(im, sp, 36, y + 11); d.multiline_text((150, y + 59), t, font=F(22), fill=DK if ok else "#7A7F78", anchor="lm", spacing=6)
    ctext(d, 30, 700, 510, 800, "Tahukah kamu? Orangutan menyebarkan biji buah sehingga membantu hutan tumbuh kembali.", F(18, False), DK) if False else None
    d.multiline_text((30, 700), "Tahukah kamu? Orangutan menyebarkan\nbiji buah sehingga membantu hutan\ntumbuh kembali.", font=F(19, False), fill=DK, spacing=6)
    btn(im, d, 130, 860, 410, 915, "Beranda", GOLD, 22)
    save(im, "layar5_ensiklopedia")

def pilihmisi():
    im, d = new(); lt(d, 24, 20, "Pilih Misi", F(36), DK)
    for i, r in enumerate(["Kalimantan", "Sumatra", "Papua"]): btn(im, d, 24 + i * 165, 90, 175 + i * 165, 136, r, BLUE if i == 0 else "#6C9BC9", 18)
    rows = [("1. Bibit Pertama   ***", MID), ("2. Api di Tepi Hutan   **-", MID), ("3. Pulang ke Rumah   ---", MID), ("4. Jerat di Rimba   [terkunci]", "#9FB59B"), ("5. Hutan Hijau Kembali   [terkunci]", "#9FB59B")]
    for i, (t, c) in enumerate(rows): box(im, d, 24, 170 + i * 92, 516, 250 + i * 92, c, 16); d.text((42, 210 + i * 92), t, font=F(20), fill="white", anchor="lm")
    ctext(d, 0, 650, W, 690, "Misi selesai: 2/5 | Bintang: 5/15", F(21), DK)
    btn(im, d, 130, 800, 410, 860, "Beranda", GOLD, 22)
    save(im, "layar6_pilih_misi")

def peringkat():
    im, d = new(); d.rectangle((0, 0, W, H), fill=PALE); ctext(d, 0, 20, W, 80, "Peringkat Mingguan", F(32), DK)
    d.multiline_text((30, 130), "Data peringkat belum tersedia atau\nperangkat sedang luring.", font=F(21, False), fill=DK, spacing=8)
    btn(im, d, 150, 840, 390, 900, "Tutup", RED, 22); save(im, "panel_peringkat")

def pengaturan():
    im, d = new(); d.rectangle((0, 0, W, H), fill=PALE); ctext(d, 0, 20, W, 80, "Pengaturan", F(34), DK)
    for i, t in enumerate(["Suara", "Getar"]):
        y = 130 + i * 80; box(im, d, 56, y, 100, y + 44, "white", 6); d.line((64, y + 24, 76, y + 36, 94, y + 10), fill=MID, width=6); d.text((120, y + 22), t, font=F(23), fill=DK, anchor="lm")
    lt(d, 56, 300, "Bahasa", F(23), DK); btn(im, d, 56, 345, 262, 395, "Indonesia", MID, 20); btn(im, d, 278, 345, 484, 395, "English", MID, 20)
    btn(im, d, 150, 840, 390, 900, "Tutup", RED, 22); save(im, "panel_pengaturan")

if __name__ == "__main__":
    for f in (beranda, hud, kuis, hasil, ensiklopedia, pilihmisi, peringkat, pengaturan): f()
    print(sorted(os.listdir(OUT)))
