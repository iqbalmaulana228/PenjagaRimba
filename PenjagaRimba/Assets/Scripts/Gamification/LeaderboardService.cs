using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace PenjagaRimba
{
    [Serializable] public class ScoreEntry { public string PlayerId, Name, WeekKey; public int Points; }
    [Serializable] public class ScoreList { public List<ScoreEntry> items = new List<ScoreEntry>(); }

    /// <summary>Papan peringkat mingguan (Social Influence). Skor ditunda saat luring dan disinkronkan saat daring.</summary>
    public class LeaderboardService : MonoBehaviour
    {
        public string Endpoint = "https://example.com/api/leaderboard";   // ganti dengan alamat layanan peringkat
        public string PlayerName = "Ranger";

        /// <summary>Kunci minggu = tanggal Senin pada minggu berjalan (peringkat reset setiap Senin).</summary>
        public static string WeekKey(DateTime now)
        {
            int diff = ((int)now.DayOfWeek + 6) % 7;
            return now.Date.AddDays(-diff).ToString("yyyy-MM-dd");
        }

        public void Submit(PlayerProfile p, int gained)
        {
            string key = WeekKey(DateTime.Now);
            if (p.WeekKey != key) { p.WeekKey = key; p.WeeklyPoints = 0; }
            p.WeeklyPoints += gained;
            p.PendingSync = true;
            TrySync(p);
        }

        public void TrySync(PlayerProfile p)
        {
            if (!p.PendingSync || Application.internetReachability == NetworkReachability.NotReachable) return;
            StartCoroutine(Post(p));
        }

        IEnumerator Post(PlayerProfile p)
        {
            var entry = new ScoreEntry { PlayerId = SystemInfo.deviceUniqueIdentifier, Name = PlayerName, WeekKey = p.WeekKey, Points = p.WeeklyPoints };
            byte[] body = Encoding.UTF8.GetBytes(JsonUtility.ToJson(entry));
            using (var req = new UnityWebRequest(Endpoint, "POST"))
            {
                req.uploadHandler = new UploadHandlerRaw(body);
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("Content-Type", "application/json");
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success) { p.PendingSync = false; SaveSystem.Save(p); }
            }
        }

        public IEnumerator Fetch(Action<List<ScoreEntry>> done)
        {
            using (var req = UnityWebRequest.Get(Endpoint + "?week=" + WeekKey(DateTime.Now)))
            {
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success)
                    done(JsonUtility.FromJson<ScoreList>(req.downloadHandler.text).items);
                else done(new List<ScoreEntry>());
            }
        }

        void OnApplicationFocus(bool focus) { if (focus && GameManager.I != null) TrySync(GameManager.I.Profile); }
    }
}
