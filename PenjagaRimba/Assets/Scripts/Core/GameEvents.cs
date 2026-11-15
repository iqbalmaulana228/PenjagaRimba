using System;

namespace PenjagaRimba
{
    /// <summary>Penghubung antar sistem (pola Observer) agar kelas tidak saling bergantung langsung.</summary>
    public static class GameEvents
    {
        public static event Action OnTreePlanted;            public static void TreePlanted() { OnTreePlanted?.Invoke(); }
        public static event Action OnFireExtinguished;       public static void FireExtinguished() { OnFireExtinguished?.Invoke(); }
        public static event Action<Species> OnAnimalRescued; public static void AnimalRescued(Species s) { OnAnimalRescued?.Invoke(s); }
        public static event Action OnAnimalLost;             public static void AnimalLost() { OnAnimalLost?.Invoke(); }
        public static event Action OnTileBurnedOut;          public static void TileBurnedOut() { OnTileBurnedOut?.Invoke(); }
        public static event Action<bool, bool> OnQuizAnswered; public static void QuizAnswered(bool ok, bool help) { OnQuizAnswered?.Invoke(ok, help); }
        public static event Action OnQuizUpdated;            public static void QuizUpdated() { OnQuizUpdated?.Invoke(); }
        public static event Action<int> OnPointsChanged;     public static void PointsChanged(int v) { OnPointsChanged?.Invoke(v); }
        public static event Action<int> OnLevelUp;           public static void LevelUp(int v) { OnLevelUp?.Invoke(v); }
        public static event Action<BadgeId> OnBadgeUnlocked; public static void BadgeUnlocked(BadgeId b) { OnBadgeUnlocked?.Invoke(b); }
        public static event Action<string> OnCardUnlocked;   public static void CardUnlocked(string id) { OnCardUnlocked?.Invoke(id); }
        public static event Action<float> OnHealthChanged;   public static void HealthChanged(float v) { OnHealthChanged?.Invoke(v); }
        public static event Action OnResourcesChanged;       public static void ResourcesChanged() { OnResourcesChanged?.Invoke(); }
        public static event Action<int> OnLivesChanged;      public static void LivesChanged(int v) { OnLivesChanged?.Invoke(v); }
        public static event Action<float> OnTimeChanged;     public static void TimeChanged(float v) { OnTimeChanged?.Invoke(v); }
        public static event Action OnGridChanged;            public static void GridChanged() { OnGridChanged?.Invoke(); }
        public static event Action<GameState> OnStateChanged; public static void StateChanged(GameState s) { OnStateChanged?.Invoke(s); }
        public static event Action<MissionStatus> OnMissionFinished; public static void MissionFinished(MissionStatus s) { OnMissionFinished?.Invoke(s); }
    }
}
