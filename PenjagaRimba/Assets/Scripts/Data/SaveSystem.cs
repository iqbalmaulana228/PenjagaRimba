using System.IO;
using UnityEngine;

namespace PenjagaRimba
{
    /// <summary>Penyimpanan progres lokal (format JSON) sehingga permainan dapat dimainkan luring.</summary>
    public static class SaveSystem
    {
        static string FilePath { get { return Path.Combine(Application.persistentDataPath, "savegame.json"); } }

        public static PlayerProfile Load()
        {
            try { if (File.Exists(FilePath)) return JsonUtility.FromJson<PlayerProfile>(File.ReadAllText(FilePath)); }
            catch (System.Exception e) { Debug.LogWarning("Berkas simpanan gagal dibaca: " + e.Message); }
            return new PlayerProfile();
        }

        public static void Save(PlayerProfile p)
        {
            try { File.WriteAllText(FilePath, JsonUtility.ToJson(p)); }
            catch (System.Exception e) { Debug.LogWarning("Berkas simpanan gagal ditulis: " + e.Message); }
        }
    }
}
