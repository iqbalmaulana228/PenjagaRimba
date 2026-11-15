namespace PenjagaRimba
{
    /// <summary>Poin Daun (Development and Accomplishment).</summary>
    public class PointSystem
    {
        readonly PlayerProfile profile;
        public int Trees, Fires, Animals, Quiz;     // jumlah kejadian pada misi berjalan
        public int QuizPoints, QuizBonus;           // poin jawaban benar dan bonus tanpa bantuan

        public PointSystem(PlayerProfile p) { profile = p; }
        public int TreePoints { get { return Trees * GameConfig.PointTree; } }
        public int FirePoints { get { return Fires * GameConfig.PointFire; } }
        public int AnimalPoints { get { return Animals * GameConfig.PointAnimal; } }
        public int MissionTotal { get { return TreePoints + FirePoints + AnimalPoints + QuizPoints + QuizBonus; } }

        public void Bind()
        {
            GameEvents.OnTreePlanted += OnTree; GameEvents.OnFireExtinguished += OnFire;
            GameEvents.OnAnimalRescued += OnAnimal; GameEvents.OnQuizAnswered += OnQuiz;
        }
        public void Unbind()
        {
            GameEvents.OnTreePlanted -= OnTree; GameEvents.OnFireExtinguished -= OnFire;
            GameEvents.OnAnimalRescued -= OnAnimal; GameEvents.OnQuizAnswered -= OnQuiz;
        }

        public void BeginMission() { Trees = Fires = Animals = Quiz = QuizPoints = QuizBonus = 0; GameEvents.PointsChanged(0); }

        void OnTree() { Trees++; Notify(); }
        void OnFire() { Fires++; Notify(); }
        void OnAnimal(Species s) { Animals++; Notify(); }
        void OnQuiz(bool correct, bool usedHelp)
        {
            if (correct)
            {
                Quiz++; QuizPoints += GameConfig.PointQuiz;
                if (!usedHelp) QuizBonus += GameConfig.PointQuizNoHelp;
            }
            Notify();
        }
        void Notify() { GameEvents.PointsChanged(MissionTotal); }

        /// <summary>Memindahkan poin misi ke total pemain dan memeriksa kenaikan level.</summary>
        public int Commit()
        {
            int before = LevelSystem.LevelFor(profile.TotalPoints);
            int gained = MissionTotal;
            profile.TotalPoints += gained;
            int after = LevelSystem.LevelFor(profile.TotalPoints);
            if (after > before) GameEvents.LevelUp(after);
            return gained;
        }
    }

    /// <summary>Level Ranger berdasarkan total Poin Daun.</summary>
    public static class LevelSystem
    {
        public static int LevelFor(int totalPoints)
        {
            int level = 1;
            for (int i = 1; i < GameConfig.LevelThreshold.Length; i++)
                if (totalPoints >= GameConfig.LevelThreshold[i]) level = i + 1;
            return level;
        }

        public static string NameOf(int level)
        {
            string[] names = { "Pemula", "Penjaga", "Pelindung", "Pahlawan Rimba" };
            return names[level - 1];
        }

        /// <summary>Mengembalikan target poin level berikutnya; level terakhir mengembalikan ambang saat ini.</summary>
        public static int NextTarget(int level)
        {
            return level >= GameConfig.LevelThreshold.Length ? GameConfig.LevelThreshold[level - 1] : GameConfig.LevelThreshold[level];
        }
    }
}
