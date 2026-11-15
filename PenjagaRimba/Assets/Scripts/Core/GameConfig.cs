namespace PenjagaRimba
{
    /// <summary>Nilai awal prototipe (sesuai tabel Mekanika pada studi kasus).</summary>
    public static class GameConfig
    {
        // Peta
        public const int Columns = 3, Rows = 4;
        public const float SeedlingGrowSec = 4f;

        // Sumber daya
        public const int StartSeeds = 5, StartWater = 3, MaxSeeds = 10, MaxWater = 6, MaxBonusSeeds = 5;
        public const float SeedRegenSec = 20f, WaterRegenSec = 25f;

        // Poin Daun
        public const int PointTree = 10, PointFire = 15, PointAnimal = 25, PointQuiz = 20, PointQuizNoHelp = 10;

        // Meter Kesehatan Hutan (persen)
        public const float HealthStart = 40f, HealthTree = 2f, HealthFire = 3f, HealthAnimal = 5f;
        public const float HealthFireNeglect = 2f, HealthAnimalLost = 5f, NeglectIntervalSec = 10f;
        public const float Star1 = 50f, Star2 = 70f, Star3 = 85f;

        // Ancaman
        public const float FireSpreadSec = 10f, FireBurnOutSec = 20f, AnimalLimitSec = 45f;
        public const int Lives = 3;

        // Kuis mini
        public const int QuizQuestions = 3;
        public const float QuizSeconds = 10f;

        // Level Ranger: Pemula, Penjaga, Pelindung, Pahlawan Rimba
        public static readonly int[] LevelThreshold = { 0, 500, 1500, 3500 };

        // Misi harian
        public const int DailyBonusSeeds = 3;
    }
}
