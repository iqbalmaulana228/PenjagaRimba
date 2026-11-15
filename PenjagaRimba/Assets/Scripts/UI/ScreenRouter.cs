using UnityEngine;

namespace PenjagaRimba
{
    /// <summary>Menampilkan satu panel layar sesuai GameState. Urutan array mengikuti enum GameState.</summary>
    public class ScreenRouter : MonoBehaviour
    {
        public GameObject[] Screens;   // 0 Beranda, 1 PilihMisi, 2 Bermain, 3 Kuis, 4 Hasil, 5 Ensiklopedia
        public GameObject LeaderboardPanel, SettingsPanel;   // panel tambahan dari Beranda

        void OnEnable() { GameEvents.OnStateChanged += Show; if (GameManager.I != null) Show(GameManager.I.State); }
        void OnDisable() { GameEvents.OnStateChanged -= Show; }

        void Show(GameState s)
        {
            for (int i = 0; i < Screens.Length; i++) Screens[i].SetActive(i == (int)s);
        }

        // Dipanggil dari tombol (OnClick) pada Inspector
        public void GoHome() { GameManager.I.SetState(GameState.Beranda); }
        public void GoMissions() { GameManager.I.SetState(GameState.PilihMisi); }
        public void GoEncyclopedia() { GameManager.I.SetState(GameState.Ensiklopedia); }
        public void StartMission(string id) { GameManager.I.StartMission(id); }
        public void RetryMission() { GameManager.I.StartMission(GameManager.I.Current.Id); }
        public void OpenLeaderboard(bool open) { LeaderboardPanel.SetActive(open); }
        public void OpenSettings(bool open) { SettingsPanel.SetActive(open); }
        public void QuitGame() { Application.Quit(); }
    }
}
