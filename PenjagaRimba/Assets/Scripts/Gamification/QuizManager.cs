using System;
using System.Collections.Generic;

namespace PenjagaRimba
{
    /// <summary>Kuis mini: 3 soal, 10 detik per soal, bantuan 50:50 satu kali per misi.</summary>
    public class QuizManager
    {
        public List<Question> Questions = new List<Question>();
        public int Index; public float TimeLeft;
        public bool HelpUsedThisMission, HelpUsedThisQuestion, Locked;
        public bool[] Hidden = new bool[4];
        public bool LastCorrect; public Action OnFinished;

        readonly PlayerProfile profile; readonly EncyclopediaManager encyclopedia;
        readonly System.Random rng = new System.Random();

        public QuizManager(PlayerProfile p, EncyclopediaManager e) { profile = p; encyclopedia = e; }
        public Question Current { get { return Questions[Index]; } }

        public void Begin(Region region)
        {
            var pool = QuestionBank.ForRegion(region);
            for (int i = pool.Count - 1; i > 0; i--) { int j = rng.Next(i + 1); var tmp = pool[i]; pool[i] = pool[j]; pool[j] = tmp; }
            Questions = pool.GetRange(0, Math.Min(GameConfig.QuizQuestions, pool.Count));
            Index = 0; HelpUsedThisMission = false;
            StartQuestion();
        }

        void StartQuestion()
        {
            TimeLeft = GameConfig.QuizSeconds; HelpUsedThisQuestion = false; Locked = false;
            Array.Clear(Hidden, 0, Hidden.Length);
            GameEvents.QuizUpdated();
        }

        public void Tick(float dt)
        {
            if (Locked || Questions.Count == 0) return;
            TimeLeft -= dt;
            if (TimeLeft <= 0f) Answer(-1);          // waktu habis dihitung salah
            else GameEvents.QuizUpdated();
        }

        /// <summary>Menghapus dua pilihan salah; hanya satu kali per misi.</summary>
        public bool UseFiftyFifty()
        {
            if (HelpUsedThisMission || Locked) return false;
            HelpUsedThisMission = HelpUsedThisQuestion = true;
            int removed = 0;
            while (removed < 2)
            {
                int k = rng.Next(4);
                if (k != Current.Correct && !Hidden[k]) { Hidden[k] = true; removed++; }
            }
            GameEvents.QuizUpdated();
            return true;
        }

        public void Answer(int option)
        {
            if (Locked) return;
            Locked = true;
            LastCorrect = option == Current.Correct;
            if (LastCorrect)
            {
                if (!string.IsNullOrEmpty(Current.CardId)) encyclopedia.Unlock(Current.CardId);
                profile.BonusSeeds = Math.Min(GameConfig.MaxBonusSeeds, profile.BonusSeeds + 1);   // hadiah kuis
            }
            GameEvents.QuizAnswered(LastCorrect, HelpUsedThisQuestion);
            GameEvents.QuizUpdated();
        }

        /// <summary>Dipanggil setelah penjelasan jawaban ditampilkan.</summary>
        public void Next()
        {
            Index++;
            if (Index >= Questions.Count) { if (OnFinished != null) OnFinished(); }
            else StartQuestion();
        }
    }
}
