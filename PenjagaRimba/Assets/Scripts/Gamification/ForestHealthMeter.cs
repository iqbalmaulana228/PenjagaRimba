using UnityEngine;

namespace PenjagaRimba
{
    /// <summary>Meter Kesehatan Hutan 0-100% (Loss and Avoidance).</summary>
    public class ForestHealthMeter
    {
        public float Value { get; private set; }
        float neglectTimer;

        public void Bind()
        {
            GameEvents.OnTreePlanted += OnTree; GameEvents.OnFireExtinguished += OnFire;
            GameEvents.OnAnimalRescued += OnAnimal; GameEvents.OnAnimalLost += OnLost;
        }
        public void Unbind()
        {
            GameEvents.OnTreePlanted -= OnTree; GameEvents.OnFireExtinguished -= OnFire;
            GameEvents.OnAnimalRescued -= OnAnimal; GameEvents.OnAnimalLost -= OnLost;
        }

        public void Reset() { neglectTimer = 0f; Set(GameConfig.HealthStart); }

        void OnTree() { Add(GameConfig.HealthTree); }
        void OnFire() { Add(GameConfig.HealthFire); }
        void OnAnimal(Species s) { Add(GameConfig.HealthAnimal); }
        void OnLost() { Add(-GameConfig.HealthAnimalLost); }

        /// <summary>Api yang dibiarkan menyala mengurangi meter 2% per api setiap 10 detik.</summary>
        public void Tick(float dt, int activeFires)
        {
            neglectTimer += dt;
            while (neglectTimer >= GameConfig.NeglectIntervalSec)
            {
                neglectTimer -= GameConfig.NeglectIntervalSec;
                if (activeFires > 0) Add(-GameConfig.HealthFireNeglect * activeFires);
            }
        }

        void Add(float delta) { Set(Value + delta); }
        void Set(float v) { Value = Mathf.Clamp(v, 0f, 100f); GameEvents.HealthChanged(Value); }

        /// <summary>1 bintang: 50% ke atas; 2 bintang: 70% ke atas; 3 bintang: 85% ke atas.</summary>
        public static int Stars(float value)
        {
            if (value >= GameConfig.Star3) return 3;
            if (value >= GameConfig.Star2) return 2;
            if (value >= GameConfig.Star1) return 1;
            return 0;
        }
    }
}
