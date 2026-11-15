using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PenjagaRimba
{
    /// <summary>Layar 4: hasil misi.</summary>
    public class ResultView : MonoBehaviour
    {
        public TMP_Text TitleText, MissionText, BreakdownText, TotalText, HealthText, BadgeText, LevelText;
        public Image[] Stars; public Color StarOn = new Color(0.98f, 0.66f, 0.15f), StarOff = Color.gray;
        public Slider LevelBar; public Button NextButton;

        void OnEnable()
        {
            var g = GameManager.I; if (g == null) return;
            bool win = g.LastStatus == MissionStatus.Berhasil;
            TitleText.text = win ? "MISI SELESAI!" : "MISI GAGAL";
            MissionText.text = g.Current.Title;
            for (int i = 0; i < Stars.Length; i++) Stars[i].color = i < g.LastStars ? StarOn : StarOff;

            var p = g.Points;
            BreakdownText.text =
                "Pohon ditanam " + p.Trees + " (+" + p.TreePoints + ")\n" +
                "Api dipadamkan " + p.Fires + " (+" + p.FirePoints + ")\n" +
                "Satwa diselamatkan " + p.Animals + " (+" + p.AnimalPoints + ")\n" +
                "Kuis mini " + p.Quiz + "/" + GameConfig.QuizQuestions + " (+" + p.QuizPoints + ")\n" +
                "Bonus tanpa bantuan (+" + p.QuizBonus + ")";
            TotalText.text = "Total Poin Daun +" + p.MissionTotal;
            HealthText.text = "Kesehatan Hutan " + Mathf.RoundToInt(g.Health.Value) + "%";

            int total = g.Profile.TotalPoints, level = LevelSystem.LevelFor(total), next = LevelSystem.NextTarget(level);
            LevelText.text = level >= 4 ? "Level maksimum: " + LevelSystem.NameOf(level) : "Menuju Lv " + (level + 1) + " (" + LevelSystem.NameOf(level + 1) + ") " + total + " / " + next;
            LevelBar.value = Mathf.Clamp01((float)total / next);
            BadgeText.text = g.Profile.Badges.Count > 0 ? "Lencana dimiliki: " + g.Profile.Badges.Count + " / 6" : "";
            NextButton.interactable = win;
        }
    }
}
