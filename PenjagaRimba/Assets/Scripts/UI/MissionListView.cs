using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PenjagaRimba
{
    /// <summary>Layar 6: daftar misi per wilayah. Prefab baris berupa Button dengan satu TMP_Text sebagai anak.</summary>
    public class MissionListView : MonoBehaviour
    {
        public Region RegionShown = Region.Kalimantan;
        public Transform Container; public Button RowPrefab; public TMP_Text SummaryText;

        void OnEnable() { Rebuild(); }
        public void ShowRegion(int region) { RegionShown = (Region)region; Rebuild(); }   // dipanggil tombol tab wilayah

        void Rebuild()
        {
            var g = GameManager.I; if (g == null) return;
            foreach (Transform child in Container) Destroy(child.gameObject);
            int done = 0, stars = 0, total = 0;
            foreach (MissionData m in g.Missions.All)
            {
                if (m.Region != RegionShown) continue;
                total++;
                bool open = g.Missions.IsUnlocked(m, g.Profile);
                int s = g.Profile.BestStars(m.Id);
                if (s > 0) { done++; stars += s; }

                Button row = Instantiate(RowPrefab, Container);
                row.GetComponentInChildren<TMP_Text>().text = m.Order + ". " + m.Title + (open ? "   " + new string('*', s) + new string('-', 3 - s) : "   [terkunci]");
                row.interactable = open;
                string id = m.Id;
                row.onClick.AddListener(() => GameManager.I.StartMission(id));
            }
            SummaryText.text = "Misi selesai: " + done + "/" + total + " | Bintang: " + stars + "/" + (total * 3);
        }
    }
}
