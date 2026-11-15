using System;
using UnityEngine;

namespace PenjagaRimba
{
    /// <summary>Pengendali utama: alur layar, siklus misi, dan penghubung seluruh sistem gamifikasi.</summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager I { get; private set; }
        public GameState State { get; private set; }

        public PlayerProfile Profile; public GridManager Grid; public ResourceManager Resources; public RangerController Ranger;
        public ForestHealthMeter Health; public PointSystem Points; public BadgeSystem Badges; public QuizManager Quiz;
        public MissionManager Missions; public EncyclopediaManager Encyclopedia; public LeaderboardService Leaderboard;

        public MissionData Current; public MissionStats Stats = new MissionStats();
        public int Lives; public float TimeLeft; public MissionStatus LastStatus; public int LastStars;
        ThreatSpawner spawner;

        void Awake()
        {
            if (I != null) { Destroy(gameObject); return; }
            I = this; DontDestroyOnLoad(gameObject);

            Profile = SaveSystem.Load();
            Grid = new GridManager(); Resources = new ResourceManager(); Ranger = new RangerController(Grid, Resources);
            Health = new ForestHealthMeter(); Points = new PointSystem(Profile); Badges = new BadgeSystem(Profile);
            Missions = new MissionManager(); Encyclopedia = new EncyclopediaManager(Profile, Badges);
            Quiz = new QuizManager(Profile, Encyclopedia); Quiz.OnFinished = Conclude;
            Leaderboard = gameObject.AddComponent<LeaderboardService>();
            spawner = new ThreatSpawner(Grid);

            Points.Bind(); Health.Bind(); Badges.Bind(); Encyclopedia.Bind();
            GameEvents.OnTreePlanted += CountTree; GameEvents.OnFireExtinguished += CountFire;
            GameEvents.OnAnimalRescued += CountAnimal; GameEvents.OnTileBurnedOut += LoseLife;

            Leaderboard.TrySync(Profile);
            SetState(GameState.Beranda);
        }

        void OnDestroy()
        {
            if (I != this) return;
            Points.Unbind(); Health.Unbind(); Badges.Unbind(); Encyclopedia.Unbind();
            GameEvents.OnTreePlanted -= CountTree; GameEvents.OnFireExtinguished -= CountFire;
            GameEvents.OnAnimalRescued -= CountAnimal; GameEvents.OnTileBurnedOut -= LoseLife;
        }

        void CountTree() { Stats.Trees++; }
        void CountFire() { Stats.FiresOut++; }
        void CountAnimal(Species s) { Stats.AnimalsSaved++; }
        void LoseLife() { Lives--; GameEvents.LivesChanged(Lives); }

        public void SetState(GameState s) { State = s; GameEvents.StateChanged(s); }

        public void StartMission(string missionId)
        {
            MissionData m = Missions.Get(missionId);
            if (m == null || !Missions.IsUnlocked(m, Profile)) return;
            Current = m; Stats = new MissionStats();
            Grid.Reset(); Resources.Reset(Profile.BonusSeeds); Profile.BonusSeeds = 0;
            Health.Reset(); Points.BeginMission(); Badges.BeginMission();
            Lives = GameConfig.Lives; TimeLeft = m.TimeLimit; Ranger.Position = new Vector2Int(1, 1);
            spawner.Begin(m, Stats, LevelSystem.LevelFor(Profile.TotalPoints));
            GameEvents.LivesChanged(Lives); GameEvents.TimeChanged(TimeLeft);
            SetState(GameState.Bermain);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (State == GameState.Bermain)
            {
                Grid.Tick(dt); Resources.Tick(dt); spawner.Tick(dt); Health.Tick(dt, spawner.ActiveFires);
                if (Current.TimeLimit > 0f) { TimeLeft = Mathf.Max(0f, TimeLeft - dt); GameEvents.TimeChanged(TimeLeft); }
                MissionStatus status = Missions.Evaluate(Current, Stats, Health.Value, Lives, TimeLeft, spawner.ActiveFires);
                if (status != MissionStatus.Berjalan) FinishPlay(status);
            }
            else if (State == GameState.Kuis) Quiz.Tick(dt);
        }

        void FinishPlay(MissionStatus status)
        {
            LastStatus = status;
            GameEvents.MissionFinished(status);
            if (status == MissionStatus.Berhasil) { Quiz.Begin(Current.Region); SetState(GameState.Kuis); }
            else Conclude();
        }

        /// <summary>Dipanggil setelah kuis selesai (atau langsung bila misi gagal): hitung hasil, simpan, sinkronkan.</summary>
        void Conclude()
        {
            LastStars = LastStatus == MissionStatus.Berhasil ? Math.Max(1, ForestHealthMeter.Stars(Health.Value)) : 0;
            int gained = Points.Commit();
            Badges.CheckLevel(LevelSystem.LevelFor(Profile.TotalPoints));
            if (LastStatus == MissionStatus.Berhasil)
            {
                Missions.Record(Profile, Current.Id, LastStars);
                string today = DateTime.Now.ToString("yyyy-MM-dd");
                if (Current.Id == Missions.DailyMissionId(DateTime.Now) && Profile.LastDailyDate != today)
                {
                    Profile.LastDailyDate = today;                  // hadiah misi harian: tunas langka
                    Profile.BonusSeeds = Math.Min(GameConfig.MaxBonusSeeds, Profile.BonusSeeds + GameConfig.DailyBonusSeeds);
                }
            }
            Leaderboard.Submit(Profile, gained);
            SaveSystem.Save(Profile);
            SetState(GameState.Hasil);
        }
    }
}
