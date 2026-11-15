using System;
using UnityEngine;

namespace PenjagaRimba
{
    /// <summary>Mengatur kemunculan, penyebaran, dan batas waktu ancaman (api dan satwa terancam).</summary>
    public class ThreatSpawner
    {
        readonly GridManager grid;
        readonly System.Random rng = new System.Random();
        MissionData mission; MissionStats stats; int rangerLevel;
        float spreadTimer, spawnTimer;

        public ThreatSpawner(GridManager g) { grid = g; }
        public int ActiveFires { get { return grid.Count(TileType.Fire); } }

        public void Begin(MissionData m, MissionStats s, int level)
        {
            mission = m; stats = s; rangerLevel = level; spreadTimer = 0f; spawnTimer = 0f;
            for (int i = 0; i < m.InitialFires; i++) SpawnFire();
            for (int i = 0; i < m.InitialAnimals; i++) SpawnAnimal(false);
        }

        public void Tick(float dt)
        {
            bool changed = false;
            foreach (var t in grid.All())
            {
                if (t.Type == TileType.Fire)
                {
                    t.Timer += dt;
                    if (t.Timer >= GameConfig.FireBurnOutSec)      // petak terbakar habis, nyawa berkurang
                    { t.Type = TileType.Burnt; t.Timer = 0f; GameEvents.TileBurnedOut(); changed = true; }
                }
                else if (t.Type == TileType.Animal)
                {
                    t.Timer += dt;
                    if (t.Timer >= GameConfig.AnimalLimitSec)      // satwa tidak diselamatkan dalam 45 detik
                    { t.Type = TileType.Empty; t.Snared = false; t.Timer = 0f; stats.AnimalsLost++; GameEvents.AnimalLost(); changed = true; }
                }
            }

            if (mission.InitialFires > 0)                          // api menyebar setiap 10 detik
            {
                spreadTimer += dt;
                while (spreadTimer >= GameConfig.FireSpreadSec) { spreadTimer -= GameConfig.FireSpreadSec; SpreadFire(); changed = true; }
            }

            if (mission.RandomSpawnSec > 0f)                       // ancaman acak, makin sering seiring level
            {
                float interval = Mathf.Max(5f, mission.RandomSpawnSec - (rangerLevel - 1) * 1.5f);
                spawnTimer += dt;
                if (spawnTimer >= interval)
                {
                    spawnTimer = 0f;
                    if (rng.NextDouble() < 0.6) SpawnFire(); else SpawnAnimal(true);
                    changed = true;
                }
            }
            if (changed) GameEvents.GridChanged();
        }

        static bool Flammable(Tile t) { return t.Type == TileType.Empty || t.Type == TileType.Seedling || t.Type == TileType.Tree; }

        void SpawnFire()
        {
            Tile t = grid.RandomWhere(Flammable, rng);
            if (t == null) return;
            t.Type = TileType.Fire; t.Timer = 0f; stats.FiresSpawned++;
        }

        void SpreadFire()
        {
            var fires = grid.Find(t => t.Type == TileType.Fire);
            if (fires.Count == 0) return;
            Tile source = fires[rng.Next(fires.Count)];
            var options = grid.Neighbors(source).FindAll(Flammable);
            if (options.Count == 0) return;
            Tile target = options[rng.Next(options.Count)];
            target.Type = TileType.Fire; target.Timer = 0f; stats.FiresSpawned++;
        }

        void SpawnAnimal(bool allowSurprise)
        {
            Tile t = grid.RandomWhere(x => x.Type == TileType.Empty, rng);
            if (t == null) return;
            t.Type = TileType.Animal; t.Timer = 0f; t.Snared = mission.Snared;
            t.Animal = DefaultSpecies(mission.Region);
            if (allowSurprise && rng.NextDouble() < 0.10)          // satwa kejutan (Unpredictability)
                t.Animal = (Species)rng.Next(Enum.GetValues(typeof(Species)).Length);
        }

        static Species DefaultSpecies(Region r)
        {
            switch (r) { case Region.Sumatra: return Species.HarimauSumatra; case Region.Papua: return Species.Cenderawasih; default: return Species.Orangutan; }
        }
    }
}
