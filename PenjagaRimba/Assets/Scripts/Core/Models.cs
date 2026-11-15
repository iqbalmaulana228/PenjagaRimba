using System;
using System.Collections.Generic;
using UnityEngine;

namespace PenjagaRimba
{
    public enum GameState { Beranda, PilihMisi, Bermain, Kuis, Hasil, Ensiklopedia }
    public enum TileType { Empty, Seedling, Tree, Fire, Burnt, Animal }
    public enum Species { Orangutan, HarimauSumatra, BadakJawa, Cenderawasih }
    public enum Region { Kalimantan, Sumatra, Papua }
    public enum BadgeId { Penanam, SahabatOrangutan, PemadamApi, AhliRimba, Penjelajah, PahlawanRimba }
    public enum ActionType { Tanam, Padamkan, Selamatkan }
    public enum ActionResult { Berhasil, SumberDayaKurang, PetakTidakSesuai }
    public enum MissionStatus { Berjalan, Berhasil, Gagal }

    /// <summary>Satu petak pada peta 3 x 4.</summary>
    public class Tile
    {
        public Vector2Int Pos;
        public TileType Type = TileType.Empty;
        public float Timer;          // umur tunas, umur api, atau waktu satwa terancam
        public Species Animal;
        public bool Snared;          // satwa terjerat (misi 4)
        public Tile(int x, int y) { Pos = new Vector2Int(x, y); }
    }

    [Serializable]
    public class MissionData
    {
        public string Id; public Region Region; public int Order; public string Title;
        public int TargetTrees; public int TargetAnimals; public float TargetHealth;
        public bool AllFiresMustBeOut; public float TimeLimit;     // 0 = tanpa batas waktu
        public int InitialFires; public int InitialAnimals; public bool Snared;
        public float RandomSpawnSec;                               // 0 = tanpa ancaman acak
    }

    public class MissionStats { public int Trees, FiresOut, AnimalsSaved, FiresSpawned, AnimalsLost; }

    [Serializable] public class MissionRecord { public string Id; public int Stars; }

    [Serializable]
    public class PlayerProfile
    {
        public int TotalPoints, TotalTrees, OrangutanRescued, QuizCorrect, BonusSeeds, WeeklyPoints;
        public string WeekKey = "", LastDailyDate = "";
        public bool PendingSync, SoundOn = true, VibrationOn = true;
        public string Language = "id";
        public List<int> Badges = new List<int>();
        public List<string> Cards = new List<string>();
        public List<MissionRecord> Records = new List<MissionRecord>();

        public int BestStars(string id)
        {
            foreach (var r in Records) if (r.Id == id) return r.Stars;
            return 0;
        }
    }

    [Serializable]
    public class Question
    {
        public string Text; public string[] Options; public int Correct;
        public string Explanation; public Region Region; public string CardId;
    }
}
