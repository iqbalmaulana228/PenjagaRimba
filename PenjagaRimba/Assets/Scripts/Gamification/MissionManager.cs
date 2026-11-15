using System;
using System.Collections.Generic;

namespace PenjagaRimba
{
    /// <summary>Daftar misi, aturan pembukaan, penilaian status misi, dan misi harian (Scarcity).</summary>
    public class MissionManager
    {
        public readonly List<MissionData> All = new List<MissionData>();

        public MissionManager()
        {
            All.Add(new MissionData { Id = "KAL-1", Region = Region.Kalimantan, Order = 1, Title = "Bibit Pertama", TargetTrees = 8 });
            All.Add(new MissionData { Id = "KAL-2", Region = Region.Kalimantan, Order = 2, Title = "Api di Tepi Hutan",
                AllFiresMustBeOut = true, TimeLimit = 60f, InitialFires = 3, InitialAnimals = 1, TargetAnimals = 1 });
            All.Add(new MissionData { Id = "KAL-3", Region = Region.Kalimantan, Order = 3, Title = "Pulang ke Rumah",
                InitialAnimals = 2, TargetAnimals = 2 });
            All.Add(new MissionData { Id = "KAL-4", Region = Region.Kalimantan, Order = 4, Title = "Jerat di Rimba",
                InitialAnimals = 3, TargetAnimals = 3, Snared = true, TargetTrees = 5 });
            All.Add(new MissionData { Id = "KAL-5", Region = Region.Kalimantan, Order = 5, Title = "Hutan Hijau Kembali",
                TargetHealth = 85f, InitialFires = 2, InitialAnimals = 1, RandomSpawnSec = 12f });
        }

        public MissionData Get(string id) { return All.Find(m => m.Id == id); }

        /// <summary>Misi terbuka bila misi sebelumnya selesai; wilayah baru terbuka setelah 5 misi wilayah sebelumnya selesai.</summary>
        public bool IsUnlocked(MissionData m, PlayerProfile p)
        {
            if (m.Order > 1)
            {
                var prev = All.Find(x => x.Region == m.Region && x.Order == m.Order - 1);
                return prev != null && p.BestStars(prev.Id) > 0;
            }
            if (m.Region == Region.Kalimantan) return true;
            Region before = (Region)((int)m.Region - 1);
            foreach (var x in All) if (x.Region == before && p.BestStars(x.Id) == 0) return false;
            return true;
        }

        public MissionStatus Evaluate(MissionData m, MissionStats s, float health, int lives, float timeLeft, int activeFires)
        {
            if (health <= 0f || lives <= 0) return MissionStatus.Gagal;
            bool fireOk = !m.AllFiresMustBeOut || (s.FiresSpawned > 0 && activeFires == 0);
            bool done = s.Trees >= m.TargetTrees && s.AnimalsSaved >= m.TargetAnimals && fireOk && health >= m.TargetHealth;
            if (done) return MissionStatus.Berhasil;
            if (m.TimeLimit > 0f && timeLeft <= 0f) return MissionStatus.Gagal;
            return MissionStatus.Berjalan;
        }

        public void Record(PlayerProfile p, string id, int stars)
        {
            var rec = p.Records.Find(r => r.Id == id);
            if (rec == null) p.Records.Add(new MissionRecord { Id = id, Stars = stars });
            else if (stars > rec.Stars) rec.Stars = stars;     // hanya menyimpan bintang terbaik
        }

        public string DailyMissionId(DateTime date) { return All[date.DayOfYear % All.Count].Id; }
    }
}
