using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PenjagaRimba
{
    /// <summary>Layar 2: antarmuka status, tombol aksi, dan peta petak.</summary>
    public class HudView : MonoBehaviour
    {
        public TMP_Text LevelText, PointsText, ResourceText, MissionText, LivesText, TimeText, HealthText, FeedbackText;
        public Slider HealthBar;
        public GameObject PausePanel;

        void OnEnable()
        {
            GameEvents.OnHealthChanged += SetHealth; GameEvents.OnPointsChanged += SetPoints;
            GameEvents.OnResourcesChanged += SetResources; GameEvents.OnLivesChanged += SetLives; GameEvents.OnTimeChanged += SetTime;
            Refresh();
        }
        void OnDisable()
        {
            GameEvents.OnHealthChanged -= SetHealth; GameEvents.OnPointsChanged -= SetPoints;
            GameEvents.OnResourcesChanged -= SetResources; GameEvents.OnLivesChanged -= SetLives; GameEvents.OnTimeChanged -= SetTime;
        }

        void Refresh()
        {
            var g = GameManager.I; if (g == null) return;
            int level = LevelSystem.LevelFor(g.Profile.TotalPoints);
            LevelText.text = "Lv " + level;
            MissionText.text = g.Current != null ? g.Current.Title : "";
            SetHealth(g.Health.Value); SetPoints(g.Points.MissionTotal); SetResources(); SetLives(g.Lives); SetTime(g.TimeLeft);
        }

        void SetHealth(float v) { HealthBar.value = v / 100f; HealthText.text = "Kesehatan Hutan " + Mathf.RoundToInt(v) + "%"; }
        void SetPoints(int v) { PointsText.text = "Poin Daun: " + v; }
        void SetResources() { var r = GameManager.I.Resources; ResourceText.text = "Bibit: " + r.Seeds + " | Air: " + r.Water; }
        void SetLives(int v) { LivesText.text = "Nyawa: " + v; }
        void SetTime(float t) { TimeText.text = GameManager.I.Current != null && GameManager.I.Current.TimeLimit > 0f ? Mathf.CeilToInt(t) + " dtk" : ""; }

        // Tombol aksi (OnClick)
        public void OnTanam() { Do(ActionType.Tanam); }
        public void OnPadamkan() { Do(ActionType.Padamkan); }
        public void OnSelamatkan() { Do(ActionType.Selamatkan); }

        void Do(ActionType a)
        {
            var g = GameManager.I;
            ActionResult r = g.Ranger.Execute(a);
            FeedbackText.text = r == ActionResult.Berhasil ? "" : r == ActionResult.SumberDayaKurang ? "Sumber daya tidak cukup" : "Aksi tidak sesuai dengan petak";
#if UNITY_ANDROID || UNITY_IOS
            if (r == ActionResult.Berhasil && g.Profile.VibrationOn) Handheld.Vibrate();
#endif
        }

        public void OnPause(bool pause) { Time.timeScale = pause ? 0f : 1f; PausePanel.SetActive(pause); }
    }
}
