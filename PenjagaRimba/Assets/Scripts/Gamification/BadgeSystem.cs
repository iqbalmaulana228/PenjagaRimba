namespace PenjagaRimba
{
    /// <summary>Enam lencana awal (Development and Accomplishment).</summary>
    public class BadgeSystem
    {
        readonly PlayerProfile p;
        int firesThisMission;

        public BadgeSystem(PlayerProfile profile) { p = profile; }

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

        public void BeginMission() { firesThisMission = 0; }

        void OnTree() { p.TotalTrees++; if (p.TotalTrees >= 100) Unlock(BadgeId.Penanam); }
        void OnFire() { firesThisMission++; if (firesThisMission >= 5) Unlock(BadgeId.PemadamApi); }
        void OnAnimal(Species s)
        {
            if (s != Species.Orangutan) return;
            p.OrangutanRescued++;
            if (p.OrangutanRescued >= 10) Unlock(BadgeId.SahabatOrangutan);
        }
        void OnQuiz(bool correct, bool usedHelp)
        {
            if (!correct) return;
            p.QuizCorrect++;
            if (p.QuizCorrect >= 30) Unlock(BadgeId.AhliRimba);
        }

        public void CheckExplorer() { if (p.Cards.Count >= 10) Unlock(BadgeId.Penjelajah); }
        public void CheckLevel(int level) { if (level >= 4) Unlock(BadgeId.PahlawanRimba); }

        void Unlock(BadgeId b)
        {
            int id = (int)b;
            if (p.Badges.Contains(id)) return;
            p.Badges.Add(id);
            GameEvents.BadgeUnlocked(b);
        }
    }
}
