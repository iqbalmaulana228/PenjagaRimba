# Penjaga Rimba: Selamatkan Hutan Nusantara (Unity 2022.3 LTS, C#)

Kode sumber logika permainan, sistem gamifikasi (Octalysis + MDA), penyimpanan, dan antarmuka layar 1-6.

## Struktur
- Assets/Sprites, Assets/Audio : 12 sprite PNG dan 7 audio WAV (lihat ASSETS.md); dibuat oleh Tools/generate_assets.py
- Assets/Scripts/Editor : SceneBuilder (menu Penjaga Rimba > Bangun Scene)
- Tools : generate_assets.py (aset), render_preview.py (pratinjau UI di Docs/preview)
- Assets/Scripts/Core         : GameManager, GridManager, RangerController, ThreatSpawner, GameEvents, GameConfig, Models
- Assets/Scripts/Gamification : ResourceManager, ForestHealthMeter, PointSystem (+LevelSystem), BadgeSystem, QuizManager, MissionManager, EncyclopediaManager, LeaderboardService
- Assets/Scripts/Data         : SaveSystem, QuestionBank
- Assets/Scripts/UI           : ScreenRouter, MissionListView, HudView, GridView, QuizView, ResultView, EncyclopediaView, LeaderboardView, SettingsView, ShareButton

## Cara cepat (otomatis)
1. Buka folder ini sebagai proyek Unity 2022.3 LTS (2D), impor TextMeshPro Essentials (Window > TextMeshPro > Import TMP Essential Resources).
2. Jalankan menu Penjaga Rimba > Bangun Scene; scene Assets/Scenes/Main.unity dibuat beserta prefab dan seluruh referensi.
3. Tekan Play, lalu ambil tangkapan layar dengan Game View (rasio 9:16). Catatan: SceneBuilder belum diuji pada Unity; bila ada galat kompilasi atau referensi, ikuti langkah manual di bawah.

## Langkah penyiapan manual di Unity
1. Buat proyek 2D (URP tidak wajib) pada Unity 2022.3 LTS, pasang paket TextMeshPro, lalu salin folder Assets/Scripts.
2. Buat satu scene dengan Canvas (portrait 1080 x 1920) berisi enam panel: Beranda, PilihMisi, Bermain, Kuis, Hasil, Ensiklopedia.
3. Pasang GameManager pada objek kosong "GameManager"; pasang ScreenRouter pada Canvas dan isi array Screens sesuai urutan enum GameState.
4. Panel Bermain: pasang HudView dan GridView (isi prefab tombol petak, wadah GridLayoutGroup 3 kolom, serta sprite). Hubungkan tombol Tanam/Padamkan/Selamatkan ke HudView.OnTanam/OnPadamkan/OnSelamatkan.
5. Panel Kuis: pasang QuizView; tombol pilihan A-D memanggil OnAnswer(0..3), tombol bantuan memanggil OnHelp, tombol lanjut memanggil OnNext.
6. Panel Hasil: pasang ResultView; tombol Lanjut memanggil ScreenRouter.GoMissions, tombol Ulangi memanggil ScreenRouter.RetryMission.
7. Panel Pilih Misi: pasang MissionListView (prefab baris berupa Button dengan satu TMP_Text anak; tombol tab wilayah memanggil ShowRegion(0..2)). Panel Ensiklopedia: pasang EncyclopediaView (prefab kartu berupa TMP_Text). Tombol Bagikan pada panel Hasil memanggil ShareButton.Share.
8. Panel Peringkat dan Pengaturan (overlay dari Beranda): pasang LeaderboardView dan SettingsView, isi LeaderboardPanel dan SettingsPanel pada ScreenRouter. Ganti LeaderboardService.Endpoint dengan alamat layanan peringkat yang digunakan.
9. File > Build Settings > Android > Build untuk menghasilkan APK.

Catatan: seluruh nilai keseimbangan berada di GameConfig.cs sehingga mudah disesuaikan setelah uji coba pengguna.
