using UnityEngine;
using UnityEngine.UI;

namespace PenjagaRimba
{
    /// <summary>Panel Pengaturan: suara, getar, dan bahasa. Nilai disimpan pada PlayerProfile.</summary>
    public class SettingsView : MonoBehaviour
    {
        public Toggle SoundToggle, VibrationToggle;

        void OnEnable()
        {
            var p = GameManager.I.Profile;
            SoundToggle.SetIsOnWithoutNotify(p.SoundOn);
            VibrationToggle.SetIsOnWithoutNotify(p.VibrationOn);
        }

        public void OnSound(bool on) { var p = GameManager.I.Profile; p.SoundOn = on; AudioListener.volume = on ? 1f : 0f; SaveSystem.Save(p); }
        public void OnVibration(bool on) { var p = GameManager.I.Profile; p.VibrationOn = on; SaveSystem.Save(p); }
        public void OnLanguage(string code) { var p = GameManager.I.Profile; p.Language = code; SaveSystem.Save(p); }   // "id" atau "en"
    }
}
