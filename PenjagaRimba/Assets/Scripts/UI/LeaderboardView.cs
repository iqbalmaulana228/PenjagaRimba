using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PenjagaRimba
{
    /// <summary>Panel Peringkat: menampilkan 20 skor mingguan tertinggi dari layanan peringkat.</summary>
    public class LeaderboardView : MonoBehaviour
    {
        public Transform Container; public TMP_Text RowPrefab;

        void OnEnable() { StartCoroutine(GameManager.I.Leaderboard.Fetch(Show)); }

        void Show(List<ScoreEntry> items)
        {
            foreach (Transform child in Container) Destroy(child.gameObject);
            if (items.Count == 0) { Instantiate(RowPrefab, Container).text = "Data peringkat belum tersedia atau perangkat sedang luring."; return; }
            items.Sort((a, b) => b.Points.CompareTo(a.Points));
            for (int i = 0; i < items.Count && i < 20; i++)
                Instantiate(RowPrefab, Container).text = (i + 1) + ". " + items[i].Name + "   " + items[i].Points + " Poin Daun";
        }
    }
}
