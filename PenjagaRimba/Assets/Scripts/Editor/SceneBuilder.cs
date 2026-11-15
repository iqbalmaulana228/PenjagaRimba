#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PenjagaRimba.EditorTools
{
    /// <summary>Menu Penjaga Rimba > Bangun Scene: merakit Canvas, enam layar, panel tambahan, prefab, dan seluruh referensi inspector
    /// secara otomatis dari aset pada Assets/Sprites dan Assets/Audio. Perlu TextMeshPro Essentials (Window > TextMeshPro > Import).</summary>
    public static class SceneBuilder
    {
        static readonly Color Dark = Hex("1B5E20"), Mid = Hex("2E7D32"), Pale = Hex("DCEDD6"), Back = Hex("F9FBF8"), Red = Hex("D32F2F"), Blue = Hex("1976D2"), Gold = Hex("F9A825");
        static Color Hex(string h) { Color c; ColorUtility.TryParseHtmlString("#" + h, out c); return c; }
        static Sprite Spr(string n) { return AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/" + n + ".png"); }
        static AudioClip Clip(string n) { return AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/" + n + ".wav"); }

        // ---------- pembantu UI ----------
        static RectTransform Rt(GameObject g, float x0, float y0, float x1, float y1)
        {
            var r = g.GetComponent<RectTransform>() ?? g.AddComponent<RectTransform>();
            r.anchorMin = new Vector2(x0, y0); r.anchorMax = new Vector2(x1, y1); r.offsetMin = r.offsetMax = Vector2.zero; return r;
        }
        static GameObject Obj(string name, Transform parent) { var g = new GameObject(name, typeof(RectTransform)); g.transform.SetParent(parent, false); return g; }
        static Image Img(string name, Transform p, float x0, float y0, float x1, float y1, Color c, Sprite s = null)
        {
            var g = Obj(name, p); Rt(g, x0, y0, x1, y1); var i = g.AddComponent<Image>(); i.color = c; i.sprite = s; i.preserveAspect = s != null; return i;
        }
        static TMP_Text Txt(string name, Transform p, string text, float size, float x0, float y0, float x1, float y1, Color c, bool bold = false, TextAlignmentOptions a = TextAlignmentOptions.Center)
        {
            var g = Obj(name, p); Rt(g, x0, y0, x1, y1); var t = g.AddComponent<TextMeshProUGUI>();
            t.text = text; t.fontSize = size; t.color = c; t.alignment = a; t.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal; t.enableWordWrapping = true; return t;
        }
        static Button Btn(string name, Transform p, string label, float x0, float y0, float x1, float y1, Color bg, float size = 44)
        {
            var i = Img(name, p, x0, y0, x1, y1, bg); var b = i.gameObject.AddComponent<Button>(); b.targetGraphic = i;
            Txt("Label", i.transform, label, size, 0, 0, 1, 1, Color.white, true); return b;
        }
        static GameObject Panel(string name, Transform p, Color c) { var i = Img(name, p, 0, 0, 1, 1, c); return i.gameObject; }
        static Slider Bar(string name, Transform p, float x0, float y0, float x1, float y1, Color fill)
        {
            var root = Obj(name, p); Rt(root, x0, y0, x1, y1); var s = root.AddComponent<Slider>();
            Img("Background", root.transform, 0, 0, 1, 1, new Color(0, 0, 0, 0.15f));
            var area = Obj("Fill Area", root.transform); Rt(area, 0, 0, 1, 1);
            var f = Img("Fill", area.transform, 0, 0, 1, 1, fill); s.fillRect = f.rectTransform; s.targetGraphic = f; s.interactable = false;
            s.minValue = 0; s.maxValue = 1; s.value = 0; return s;
        }
        static Toggle Tog(string name, Transform p, string label, float y0, float y1)
        {
            var root = Obj(name, p); Rt(root, 0.1f, y0, 0.9f, y1); var t = root.AddComponent<Toggle>();
            var bg = Img("Background", root.transform, 0, 0.1f, 0.14f, 0.9f, Color.white); var ck = Img("Checkmark", bg.transform, 0.1f, 0.1f, 0.9f, 0.9f, Mid);
            t.targetGraphic = bg; t.graphic = ck; t.isOn = true;
            Txt("Label", root.transform, label, 44, 0.2f, 0, 1, 1, Dark, true, TextAlignmentOptions.Left); return t;
        }
        static void OnClick(Button b, UnityAction a) { UnityEventTools.AddPersistentListener(b.onClick, a); }
        static void OnClick(Button b, UnityAction<string> a, string v) { UnityEventTools.AddStringPersistentListener(b.onClick, a, v); }
        static void OnClick(Button b, UnityAction<int> a, int v) { UnityEventTools.AddIntPersistentListener(b.onClick, a, v); }
        static void OnClick(Button b, UnityAction<bool> a, bool v) { UnityEventTools.AddBoolPersistentListener(b.onClick, a, v); }
        static Button SavePrefabButton(string path, string label, Color c)
        {
            var g = Obj("Row", null); Rt(g, 0, 0, 1, 1); var i = g.AddComponent<Image>(); i.color = c; var b = g.AddComponent<Button>(); b.targetGraphic = i;
            g.AddComponent<LayoutElement>().minHeight = 130; var t = Txt("Label", g.transform, label, 42, 0.03f, 0, 0.97f, 1, Color.white, true, TextAlignmentOptions.Left);
            var prefab = PrefabUtility.SaveAsPrefabAsset(g, path); Object.DestroyImmediate(g); return prefab.GetComponent<Button>();
        }
        static TMP_Text SavePrefabText(string path, float size, Color c)
        {
            var g = Obj("Item", null); var t = g.AddComponent<TextMeshProUGUI>(); t.fontSize = size; t.color = c; t.alignment = TextAlignmentOptions.Left;
            g.AddComponent<LayoutElement>().minHeight = 110; var prefab = PrefabUtility.SaveAsPrefabAsset(g, path); Object.DestroyImmediate(g); return prefab.GetComponent<TMP_Text>();
        }
        static Transform VList(string name, Transform p, float x0, float y0, float x1, float y1, float spacing = 14)
        {
            var g = Obj(name, p); Rt(g, x0, y0, x1, y1); var v = g.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing; v.childControlHeight = true; v.childControlWidth = true; v.childForceExpandHeight = false; return g.transform;
        }

        [MenuItem("Penjaga Rimba/Bangun Scene")]
        public static void Build()
        {
            System.IO.Directory.CreateDirectory("Assets/Prefabs"); System.IO.Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)); cam.tag = "MainCamera";
            var cc = cam.GetComponent<Camera>(); cc.clearFlags = CameraClearFlags.SolidColor; cc.backgroundColor = Back; cc.orthographic = true;
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var cv = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            cv.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var sc = cv.GetComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1080, 1920); sc.matchWidthOrHeight = 0.5f;
            var router = cv.AddComponent<ScreenRouter>();

            var gm = new GameObject("GameManager"); gm.AddComponent<GameManager>();
            var am = gm.AddComponent<AudioManager>();
            am.Plant = Clip("sfx_plant"); am.Extinguish = Clip("sfx_extinguish"); am.Rescue = Clip("sfx_rescue");
            am.Correct = Clip("sfx_correct"); am.Wrong = Clip("sfx_wrong"); am.Click = Clip("sfx_click"); am.Music = Clip("music_forest");

            // prefab
            var tileGo = Obj("Tile", null); Rt(tileGo, 0, 0, 1, 1); var tileImg = tileGo.AddComponent<Image>(); var tileBtn = tileGo.AddComponent<Button>(); tileBtn.targetGraphic = tileImg;
            var mark = Obj("Ranger", tileGo.transform); Rt(mark, 0.55f, 0.55f, 1f, 1f); var markImg = mark.AddComponent<Image>(); markImg.raycastTarget = false;
            var tilePrefab = PrefabUtility.SaveAsPrefabAsset(tileGo, "Assets/Prefabs/Tile.prefab").GetComponent<Button>(); Object.DestroyImmediate(tileGo);
            var rowPrefab = SavePrefabButton("Assets/Prefabs/MissionRow.prefab", "Misi", Mid);
            var cardPrefab = SavePrefabText("Assets/Prefabs/Card.prefab", 40, Dark);
            var scorePrefab = SavePrefabText("Assets/Prefabs/ScoreRow.prefab", 40, Dark);

            var S = new GameObject[6];
            // ---- Layar 1: Beranda
            S[0] = Panel("Beranda", cv.transform, Back);
            Img("Logo", S[0].transform, 0.25f, 0.62f, 0.75f, 0.86f, Color.white, Spr("logo"));
            Txt("Judul", S[0].transform, "Penjaga Rimba", 84, 0.05f, 0.54f, 0.95f, 0.62f, Dark, true);
            Txt("Subjudul", S[0].transform, "Selamatkan Hutan Nusantara", 46, 0.05f, 0.49f, 0.95f, 0.54f, Mid);
            var main = Btn("MAIN", S[0].transform, "MAIN", 0.2f, 0.36f, 0.8f, 0.46f, Mid, 64); OnClick(main, router.GoMissions);
            var bm = Btn("Misi", S[0].transform, "Misi", 0.1f, 0.25f, 0.48f, 0.33f, Mid); OnClick(bm, router.GoMissions);
            var be = Btn("Ensiklopedia", S[0].transform, "Ensiklopedia", 0.52f, 0.25f, 0.9f, 0.33f, Mid, 38); OnClick(be, router.GoEncyclopedia);
            var bl = Btn("Peringkat", S[0].transform, "Peringkat", 0.1f, 0.15f, 0.48f, 0.23f, Gold); OnClick(bl, router.OpenLeaderboard, true);
            var bs = Btn("Pengaturan", S[0].transform, "Pengaturan", 0.52f, 0.15f, 0.9f, 0.23f, Gold, 40); OnClick(bs, router.OpenSettings, true);

            // ---- Layar 6: Pilih Misi
            S[1] = Panel("PilihMisi", cv.transform, Back);
            Txt("Judul", S[1].transform, "Pilih Misi", 72, 0.05f, 0.9f, 0.95f, 0.97f, Dark, true);
            var mlv = S[1].AddComponent<MissionListView>(); string[] regions = { "Kalimantan", "Sumatra", "Papua" };
            for (int i = 0; i < 3; i++) { var tb = Btn("Tab" + regions[i], S[1].transform, regions[i], 0.05f + i * 0.31f, 0.83f, 0.34f + i * 0.31f, 0.89f, Blue, 36); OnClick(tb, mlv.ShowRegion, i); }
            mlv.Container = VList("Daftar", S[1].transform, 0.05f, 0.25f, 0.95f, 0.81f); mlv.RowPrefab = rowPrefab;
            mlv.SummaryText = Txt("Ringkasan", S[1].transform, "", 40, 0.05f, 0.17f, 0.95f, 0.23f, Dark, true);
            var back1 = Btn("Beranda", S[1].transform, "Beranda", 0.25f, 0.06f, 0.75f, 0.14f, Gold); OnClick(back1, router.GoHome);

            // ---- Layar 2: Permainan
            S[2] = Panel("Bermain", cv.transform, Back);
            var hud = S[2].AddComponent<HudView>();
            hud.LevelText = Txt("Level", S[2].transform, "Lv 1", 40, 0.03f, 0.95f, 0.25f, 0.99f, Dark, true, TextAlignmentOptions.Left);
            hud.MissionText = Txt("Misi", S[2].transform, "", 40, 0.25f, 0.95f, 0.75f, 0.99f, Dark, true);
            hud.TimeText = Txt("Waktu", S[2].transform, "", 40, 0.75f, 0.95f, 0.97f, 0.99f, Red, true, TextAlignmentOptions.Right);
            hud.PointsText = Txt("Poin", S[2].transform, "", 40, 0.03f, 0.91f, 0.5f, 0.95f, Dark, true, TextAlignmentOptions.Left);
            hud.LivesText = Txt("Nyawa", S[2].transform, "", 40, 0.5f, 0.91f, 0.97f, 0.95f, Red, true, TextAlignmentOptions.Right);
            hud.HealthText = Txt("KesehatanTeks", S[2].transform, "", 38, 0.03f, 0.875f, 0.97f, 0.91f, Dark, true, TextAlignmentOptions.Left);
            hud.HealthBar = Bar("KesehatanHutan", S[2].transform, 0.03f, 0.855f, 0.97f, 0.875f, Mid);
            hud.ResourceText = Txt("Sumber", S[2].transform, "", 42, 0.03f, 0.81f, 0.97f, 0.85f, Blue, true);
            var area = Img("AreaPeta", S[2].transform, 0.04f, 0.27f, 0.96f, 0.8f, Pale);
            var gridObj = Obj("Peta", area.transform); Rt(gridObj, 0.02f, 0.02f, 0.98f, 0.98f);
            var glg = gridObj.AddComponent<GridLayoutGroup>(); glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount; glg.constraintCount = GameConfig.Columns; glg.cellSize = new Vector2(280, 280); glg.spacing = new Vector2(10, 10); glg.childAlignment = TextAnchor.MiddleCenter;
            var gv = gridObj.AddComponent<GridView>(); gv.TilePrefab = tilePrefab; gv.Container = gridObj.transform;
            gv.Empty = Spr("tile_empty"); gv.Seedling = Spr("tile_seedling"); gv.Tree = Spr("tile_tree"); gv.Fire = Spr("tile_fire"); gv.Burnt = Spr("tile_burnt");
            gv.Orangutan = Spr("animal_orangutan"); gv.Harimau = Spr("animal_harimau"); gv.Badak = Spr("animal_badak"); gv.Cenderawasih = Spr("animal_cenderawasih"); gv.RangerMark = Spr("ranger_mark");
            hud.FeedbackText = Txt("Umpan", S[2].transform, "", 38, 0.03f, 0.225f, 0.97f, 0.27f, Red, true);
            var bt = Btn("Tanam", S[2].transform, "Tanam", 0.03f, 0.11f, 0.35f, 0.21f, Mid, 40); OnClick(bt, hud.OnTanam);
            var bp = Btn("Padamkan", S[2].transform, "Padamkan", 0.36f, 0.11f, 0.68f, 0.21f, Blue, 36); OnClick(bp, hud.OnPadamkan);
            var bsv = Btn("Selamatkan", S[2].transform, "Selamatkan", 0.69f, 0.11f, 0.97f, 0.21f, Gold, 34); OnClick(bsv, hud.OnSelamatkan);
            var bj = Btn("Jeda", S[2].transform, "Jeda", 0.35f, 0.02f, 0.65f, 0.09f, Dark, 38); OnClick(bj, hud.OnPause, true);
            hud.PausePanel = Panel("PanelJeda", S[2].transform, new Color(0, 0, 0, 0.7f)); hud.PausePanel.SetActive(false);
            Txt("Jeda", hud.PausePanel.transform, "Permainan dijeda", 64, 0.05f, 0.62f, 0.95f, 0.72f, Color.white, true);
            var rs = Btn("Lanjut", hud.PausePanel.transform, "Lanjut", 0.25f, 0.5f, 0.75f, 0.58f, Mid); OnClick(rs, hud.OnPause, false);
            var ul = Btn("Ulangi", hud.PausePanel.transform, "Ulangi", 0.25f, 0.4f, 0.75f, 0.48f, Blue); OnClick(ul, hud.OnPause, false); OnClick(ul, router.RetryMission);
            var kl = Btn("Keluar", hud.PausePanel.transform, "Keluar", 0.25f, 0.3f, 0.75f, 0.38f, Red); OnClick(kl, hud.OnPause, false); OnClick(kl, router.GoHome);

            // ---- Layar 3: Kuis mini
            S[3] = Panel("Kuis", cv.transform, Back);
            var qv = S[3].AddComponent<QuizView>();
            qv.NumberText = Txt("Nomor", S[3].transform, "", 44, 0.05f, 0.92f, 0.65f, 0.97f, Dark, true, TextAlignmentOptions.Left);
            qv.TimerText = Txt("Waktu", S[3].transform, "", 56, 0.7f, 0.92f, 0.95f, 0.97f, Red, true, TextAlignmentOptions.Right);
            var tb2 = Img("BilahWaktu", S[3].transform, 0.05f, 0.9f, 0.95f, 0.915f, Mid); tb2.type = Image.Type.Filled; tb2.fillMethod = Image.FillMethod.Horizontal; tb2.fillAmount = 1; qv.TimerBar = tb2;
            qv.QuestionText = Txt("Soal", S[3].transform, "", 50, 0.05f, 0.72f, 0.95f, 0.89f, Dark, true);
            qv.OptionButtons = new Button[4]; qv.OptionLabels = new TMP_Text[4];
            for (int i = 0; i < 4; i++)
            {
                float top = 0.7f - i * 0.1f; var ob = Btn("Pilihan" + (char)('A' + i), S[3].transform, "", 0.05f, top - 0.085f, 0.95f, top, Mid, 40);
                OnClick(ob, qv.OnAnswer, i); qv.OptionButtons[i] = ob; qv.OptionLabels[i] = ob.GetComponentInChildren<TMP_Text>();
            }
            qv.HelpButton = Btn("Bantuan5050", S[3].transform, "50:50", 0.05f, 0.22f, 0.4f, 0.29f, Gold, 40); OnClick(qv.HelpButton, qv.OnHelp);
            qv.ExplanationText = Txt("Penjelasan", S[3].transform, "", 38, 0.05f, 0.1f, 0.95f, 0.21f, Dark);
            qv.RulesText = Txt("Aturan", S[3].transform, "", 34, 0.05f, 0.04f, 0.95f, 0.09f, Mid);
            qv.NextButton = Btn("Lanjut", S[3].transform, "Lanjut", 0.5f, 0.22f, 0.95f, 0.29f, Blue, 40); OnClick(qv.NextButton, qv.OnNext);

            // ---- Layar 4: Hasil misi
            S[4] = Panel("Hasil", cv.transform, Back);
            var rv = S[4].AddComponent<ResultView>();
            rv.TitleText = Txt("Judul", S[4].transform, "", 72, 0.05f, 0.9f, 0.95f, 0.97f, Dark, true);
            rv.MissionText = Txt("Misi", S[4].transform, "", 44, 0.05f, 0.85f, 0.95f, 0.9f, Mid, true);
            rv.Stars = new Image[3]; for (int i = 0; i < 3; i++) rv.Stars[i] = Img("Bintang" + (i + 1), S[4].transform, 0.12f + i * 0.28f, 0.72f, 0.36f + i * 0.28f, 0.84f, Color.gray, Spr("icon_star"));
            rv.BreakdownText = Txt("Rincian", S[4].transform, "", 42, 0.08f, 0.5f, 0.92f, 0.71f, Dark, false, TextAlignmentOptions.Left);
            rv.TotalText = Txt("Total", S[4].transform, "", 54, 0.05f, 0.44f, 0.95f, 0.5f, Mid, true);
            rv.HealthText = Txt("Hutan", S[4].transform, "", 42, 0.05f, 0.39f, 0.95f, 0.44f, Dark, true);
            rv.LevelBar = Bar("BilahLevel", S[4].transform, 0.08f, 0.355f, 0.92f, 0.375f, Blue);
            rv.LevelText = Txt("Level", S[4].transform, "", 36, 0.05f, 0.31f, 0.95f, 0.35f, Blue, true);
            rv.BadgeText = Txt("Lencana", S[4].transform, "", 38, 0.05f, 0.26f, 0.95f, 0.31f, Gold, true);
            var ulang = Btn("Ulangi", S[4].transform, "Ulangi", 0.05f, 0.12f, 0.36f, 0.21f, Blue, 38); OnClick(ulang, router.RetryMission);
            rv.NextButton = Btn("Lanjut", S[4].transform, "Lanjut", 0.38f, 0.12f, 0.69f, 0.21f, Mid, 38); OnClick(rv.NextButton, router.GoMissions);
            var share = Btn("Bagikan", S[4].transform, "Bagikan", 0.71f, 0.12f, 0.95f, 0.21f, Gold, 34); share.gameObject.AddComponent<ShareButton>(); OnClick(share, share.GetComponent<ShareButton>().Share);
            var home4 = Btn("Beranda", S[4].transform, "Beranda", 0.3f, 0.03f, 0.7f, 0.1f, Dark, 38); OnClick(home4, router.GoHome);

            // ---- Layar 5: Ensiklopedia
            S[5] = Panel("Ensiklopedia", cv.transform, Back);
            var ev = S[5].AddComponent<EncyclopediaView>();
            Txt("Judul", S[5].transform, "Ensiklopedia", 72, 0.05f, 0.9f, 0.7f, 0.97f, Dark, true, TextAlignmentOptions.Left);
            ev.CounterText = Txt("Hitung", S[5].transform, "", 56, 0.7f, 0.9f, 0.95f, 0.97f, Mid, true, TextAlignmentOptions.Right);
            var ts = Btn("TabSatwa", S[5].transform, "Satwa", 0.05f, 0.83f, 0.48f, 0.89f, Blue, 38); OnClick(ts, ev.ShowCategory, "Satwa");
            var tt = Btn("TabTumbuhan", S[5].transform, "Tumbuhan", 0.52f, 0.83f, 0.95f, 0.89f, Blue, 38); OnClick(tt, ev.ShowCategory, "Tumbuhan");
            ev.Container = VList("Kartu", S[5].transform, 0.05f, 0.3f, 0.95f, 0.81f); ev.CardPrefab = cardPrefab;
            ev.FactText = Txt("Fakta", S[5].transform, "", 40, 0.05f, 0.14f, 0.95f, 0.28f, Dark);
            var home5 = Btn("Beranda", S[5].transform, "Beranda", 0.25f, 0.04f, 0.75f, 0.12f, Gold); OnClick(home5, router.GoHome);

            // ---- Panel Peringkat dan Pengaturan (overlay)
            router.LeaderboardPanel = Panel("PanelPeringkat", cv.transform, Pale);
            Txt("Judul", router.LeaderboardPanel.transform, "Peringkat Mingguan", 64, 0.05f, 0.9f, 0.95f, 0.97f, Dark, true);
            var lv = router.LeaderboardPanel.AddComponent<LeaderboardView>(); lv.RowPrefab = scorePrefab; lv.Container = VList("Baris", router.LeaderboardPanel.transform, 0.05f, 0.15f, 0.95f, 0.88f);
            var cl = Btn("Tutup", router.LeaderboardPanel.transform, "Tutup", 0.3f, 0.04f, 0.7f, 0.12f, Red); OnClick(cl, router.OpenLeaderboard, false);
            router.SettingsPanel = Panel("PanelPengaturan", cv.transform, Pale);
            Txt("Judul", router.SettingsPanel.transform, "Pengaturan", 64, 0.05f, 0.9f, 0.95f, 0.97f, Dark, true);
            var sv = router.SettingsPanel.AddComponent<SettingsView>();
            sv.SoundToggle = Tog("Suara", router.SettingsPanel.transform, "Suara", 0.76f, 0.84f); UnityEventTools.AddPersistentListener(sv.SoundToggle.onValueChanged, sv.OnSound);
            sv.VibrationToggle = Tog("Getar", router.SettingsPanel.transform, "Getar", 0.66f, 0.74f); UnityEventTools.AddPersistentListener(sv.VibrationToggle.onValueChanged, sv.OnVibration);
            Txt("Bahasa", router.SettingsPanel.transform, "Bahasa", 44, 0.1f, 0.58f, 0.9f, 0.64f, Dark, true, TextAlignmentOptions.Left);
            var id = Btn("BahasaID", router.SettingsPanel.transform, "Indonesia", 0.1f, 0.5f, 0.48f, 0.57f, Mid, 38); OnClick(id, sv.OnLanguage, "id");
            var en = Btn("BahasaEN", router.SettingsPanel.transform, "English", 0.52f, 0.5f, 0.9f, 0.57f, Mid, 38); OnClick(en, sv.OnLanguage, "en");
            var cl2 = Btn("Tutup", router.SettingsPanel.transform, "Tutup", 0.3f, 0.04f, 0.7f, 0.12f, Red); OnClick(cl2, router.OpenSettings, false);
            router.LeaderboardPanel.SetActive(false); router.SettingsPanel.SetActive(false);

            router.Screens = S;
            for (int i = 1; i < 6; i++) S[i].SetActive(false);   // GameManager.Awake menampilkan Beranda melalui ScreenRouter

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true) };
            Debug.Log("Scene Main.unity dibangun. Tekan Play.");
        }
    }
}
#endif
