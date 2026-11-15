using TMPro;
using UnityEngine;

namespace PenjagaRimba
{
    /// <summary>Layar 5: ensiklopedia. Kartu terkunci tampil sebagai "???".</summary>
    public class EncyclopediaView : MonoBehaviour
    {
        public Transform Container; public TMP_Text CardPrefab, CounterText, FactText;
        public string CategoryFilter = "Satwa";

        void OnEnable() { Rebuild(); }
        public void ShowCategory(string category) { CategoryFilter = category; Rebuild(); }   // tab Satwa dan Tumbuhan

        void Rebuild()
        {
            var g = GameManager.I; if (g == null) return;
            foreach (Transform child in Container) Destroy(child.gameObject);
            foreach (var card in g.Encyclopedia.Cards)
            {
                if (card.Category != CategoryFilter) continue;
                TMP_Text item = Instantiate(CardPrefab, Container);
                item.text = g.Encyclopedia.IsUnlocked(card.Id) ? card.Name + "\n" + card.Status : "???\nTerkunci";
            }
            CounterText.text = g.Profile.Cards.Count + "/" + g.Encyclopedia.Cards.Count;
            FactText.text = "Tahukah kamu? " + g.Encyclopedia.RandomUnlockedFact();
        }
    }
}
