using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PenjagaRimba
{
    /// <summary>Layar 3: kuis mini.</summary>
    public class QuizView : MonoBehaviour
    {
        public TMP_Text NumberText, QuestionText, TimerText, ExplanationText, RulesText;
        public Button[] OptionButtons; public TMP_Text[] OptionLabels;
        public Image TimerBar; public Button HelpButton, NextButton;

        void OnEnable() { GameEvents.OnQuizUpdated += Redraw; Redraw(); }
        void OnDisable() { GameEvents.OnQuizUpdated -= Redraw; }

        void Redraw()
        {
            var q = GameManager.I == null ? null : GameManager.I.Quiz;
            if (q == null || q.Questions.Count == 0 || q.Index >= q.Questions.Count) return;
            Question cur = q.Current;
            NumberText.text = "Pertanyaan " + (q.Index + 1) + "/" + q.Questions.Count;
            QuestionText.text = cur.Text;
            TimerText.text = Mathf.CeilToInt(Mathf.Max(0f, q.TimeLeft)).ToString();
            TimerBar.fillAmount = Mathf.Clamp01(q.TimeLeft / GameConfig.QuizSeconds);
            RulesText.text = "Benar: +" + GameConfig.PointQuiz + " Poin Daun | Tanpa bantuan: +" + GameConfig.PointQuizNoHelp + " bonus";
            for (int i = 0; i < OptionButtons.Length; i++)
            {
                OptionLabels[i].text = (char)('A' + i) + ". " + cur.Options[i];
                OptionButtons[i].gameObject.SetActive(!q.Hidden[i]);
                OptionButtons[i].interactable = !q.Locked;
            }
            HelpButton.interactable = !q.HelpUsedThisMission && !q.Locked;
            ExplanationText.text = q.Locked ? (q.LastCorrect ? "Benar. " : "Salah. ") + cur.Explanation : "";
            NextButton.gameObject.SetActive(q.Locked);
        }

        // OnClick: tombol pilihan diberi indeks 0-3
        public void OnAnswer(int index) { GameManager.I.Quiz.Answer(index); }
        public void OnHelp() { GameManager.I.Quiz.UseFiftyFifty(); }
        public void OnNext() { GameManager.I.Quiz.Next(); }
    }
}
