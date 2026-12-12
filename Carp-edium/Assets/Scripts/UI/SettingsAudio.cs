using UnityEngine;
using UnityEngine.Audio;

namespace Carp {
    public class SettingsAudio : MonoBehaviour
    {
        [SerializeField]
        private AudioMixer audioMixer;

        public void SetMasterVolume(float volume) {
            audioMixer.SetFloat("MasterVolume", volume);
        }
        
        public void SetMusicVolume(float volume) {
            audioMixer.SetFloat("MusicVolume", volume);
        }

        public void SetSoundEffectsVolume(float volume) {
            audioMixer.SetFloat("SoundEffectsVolume", volume);
        }

        public void SetAmbienceVolume(float volume) {
            audioMixer.SetFloat("AmbienceVolume", volume);
        }
    }
}
