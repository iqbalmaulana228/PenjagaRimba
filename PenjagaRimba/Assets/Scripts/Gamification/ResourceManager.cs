using System;

namespace PenjagaRimba
{
    /// <summary>Bibit dan Air: terbatas, terisi ulang seiring waktu (Scarcity).</summary>
    public class ResourceManager
    {
        public int Seeds { get; private set; }
        public int Water { get; private set; }
        float seedTimer, waterTimer;

        public void Reset(int bonusSeeds)
        {
            Seeds = GameConfig.StartSeeds + bonusSeeds; Water = GameConfig.StartWater;
            seedTimer = 0f; waterTimer = 0f;
            GameEvents.ResourcesChanged();
        }

        public void Tick(float dt)
        {
            bool changed = false;
            seedTimer += dt; waterTimer += dt;
            while (seedTimer >= GameConfig.SeedRegenSec) { seedTimer -= GameConfig.SeedRegenSec; if (Seeds < GameConfig.MaxSeeds) { Seeds++; changed = true; } }
            while (waterTimer >= GameConfig.WaterRegenSec) { waterTimer -= GameConfig.WaterRegenSec; if (Water < GameConfig.MaxWater) { Water++; changed = true; } }
            if (changed) GameEvents.ResourcesChanged();
        }

        public bool TrySpendSeed() { if (Seeds <= 0) return false; Seeds--; GameEvents.ResourcesChanged(); return true; }
        public bool TrySpendWater() { if (Water <= 0) return false; Water--; GameEvents.ResourcesChanged(); return true; }
    }
}
