using UnityEngine;

namespace PenjagaRimba
{
    /// <summary>Memutar efek suara dari GameEvents dan musik latar (umpan balik, Core Drive 2 dan 8).</summary>
    public class AudioManager : MonoBehaviour
    {
        public AudioClip Plant, Extinguish, Rescue, Correct, Wrong, Click, Music;
        AudioSource sfx, music;

        void Awake()
        {
            sfx = gameObject.AddComponent<AudioSource>();
            music = gameObject.AddComponent<AudioSource>();
            music.clip = Music; music.loop = true; music.volume = 0.35f;
            if (Music != null) music.Play();
        }

        void OnEnable()
        {
            GameEvents.OnTreePlanted += OnPlant; GameEvents.OnFireExtinguished += OnFire;
            GameEvents.OnAnimalRescued += OnAnimal; GameEvents.OnQuizAnswered += OnQuiz;
        }
        void OnDisable()
        {
            GameEvents.OnTreePlanted -= OnPlant; GameEvents.OnFireExtinguished -= OnFire;
            GameEvents.OnAnimalRescued -= OnAnimal; GameEvents.OnQuizAnswered -= OnQuiz;
        }

        void OnPlant() { Play(Plant); }
        void OnFire() { Play(Extinguish); }
        void OnAnimal(Species s) { Play(Rescue); }
        void OnQuiz(bool ok, bool help) { Play(ok ? Correct : Wrong); }
        public void PlayClick() { Play(Click); }
        void Play(AudioClip c) { if (c != null) sfx.PlayOneShot(c); }   // AudioListener.volume diatur oleh SettingsView
    }
}
