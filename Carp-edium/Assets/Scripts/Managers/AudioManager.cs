using UnityEngine;
using UnityEngine.Audio;
using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

namespace Carp {
    public class AudioManager : Singleton<AudioManager>
    {
        [SerializeField]
        private Sound startBGM;
        [SerializeField]
        private Sound uiClick;
        [SerializeField]
        private Sound deduction;
        [SerializeField]
        private Sound pageFlip;
        [SerializeField]
        private Sound continueDialogueSFX;
        [SerializeField]
        private Sound errorSFX;

        [SerializeField]
        private AudioMixer audioMixer;
        [SerializeField]
        private AudioSource bgmSource;
        [SerializeField]
        private AudioSource sfxSource;
        private AudioSource uicSource;
        private AudioSource dedSource;
        private AudioSource pagSource;
        private AudioSource conSource;
        private AudioSource errSource;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (SceneManager.GetActiveScene().name == "MainMenu") {
                Play(startBGM);
            }
            //bgmSource = gameObject.AddComponent<AudioSource>();
            //sfxSource = gameObject.AddComponent<AudioSource>();
            uicSource = gameObject.AddComponent<AudioSource>();
            uicSource.clip = uiClick.clip;
            uicSource.volume = uiClick.volume;
            uicSource.pitch = uiClick.pitch;
            uicSource.loop = uiClick.loop;
            uicSource.outputAudioMixerGroup = audioMixer.FindMatchingGroups("SoundEffects")[0];
            dedSource = gameObject.AddComponent<AudioSource>();
            dedSource.clip = deduction.clip;
            dedSource.volume = deduction.volume;
            dedSource.pitch = deduction.pitch;
            dedSource.loop = uiClick.loop;
            dedSource.outputAudioMixerGroup = audioMixer.FindMatchingGroups("SoundEffects")[0];
            if (pageFlip != null) {
                pagSource = gameObject.AddComponent<AudioSource>();
                pagSource.clip = pageFlip.clip;
                pagSource.volume = pageFlip.volume;
                pagSource.pitch = pageFlip.pitch;
                pagSource.loop = pageFlip.loop;
                pagSource.outputAudioMixerGroup = audioMixer.FindMatchingGroups("SoundEffects")[0];
            }
            if (continueDialogueSFX != null) {
                conSource = gameObject.AddComponent<AudioSource>();
                conSource.clip = continueDialogueSFX.clip;
                conSource.volume = continueDialogueSFX.volume;
                conSource.pitch = continueDialogueSFX.pitch;
                conSource.loop = continueDialogueSFX.loop;
                conSource.outputAudioMixerGroup = audioMixer.FindMatchingGroups("SoundEffects")[0];
            }
            errSource = gameObject.AddComponent<AudioSource>();
            errSource.clip = errorSFX.clip;
            errSource.volume = errorSFX.volume;
            errSource.pitch = errorSFX.pitch;
            errSource.loop = errorSFX.loop;
            errSource.outputAudioMixerGroup = audioMixer.FindMatchingGroups("SoundEffects")[0];

            // Listeners
            EvtSystem.EventDispatcher.AddListener<PlaySound>(Play);
            EvtSystem.EventDispatcher.AddListener<PlayPredeterminedSound>(SortSound);
        }

        private void Play(PlaySound evt) {
            Play(evt.sound);
        }

        private void Play(Sound sound) {
            if (sound == null) {
                Debug.LogWarning($"Sound: not found.");
                return;
            }

            if (sound.type == SoundType.SFX) {
                AudioSource[] existingSources = GetComponents<AudioSource>();
                foreach(AudioSource src in existingSources) {
                    if (src.clip == sound.clip) {
                        src.Stop();
                        src.Play();
                        return;
                    }
                }
                AudioSource newSource = gameObject.AddComponent<AudioSource>();
                newSource.clip = sound.clip;
                newSource.volume = sound.volume;
                newSource.pitch = sound.pitch;
                newSource.loop = sound.loop;
                newSource.outputAudioMixerGroup = audioMixer.FindMatchingGroups("SoundEffects")[0];
                newSource.Play();
            } else {
                bgmSource.Stop();
                bgmSource.clip = sound.clip;
                bgmSource.volume = sound.volume;
                bgmSource.pitch = sound.pitch;
                bgmSource.loop = sound.loop;
                bgmSource.outputAudioMixerGroup = audioMixer.FindMatchingGroups("Music")[0];
                bgmSource.Play();
            }
        }

        void SortSound(PlayPredeterminedSound evt) {
            switch (evt.preSound) {
            case PredeterminedSounds.UICLICK:
                PlayUIClick();
                break;
            case PredeterminedSounds.DEDUCTION:
                PlayDeduction();
                break;
            case PredeterminedSounds.PAGEFLIP:
                PlayPageFlip();
                break;
            case PredeterminedSounds.CONTINUESFX:
                PlayContinueSFX();
                break;
            case PredeterminedSounds.ERROR:
                PlayError();
                break;
            }
        }

        private void PlayUIClick() {
            if (uiClick == null) { return; }
            if (uicSource.isPlaying) {
                uicSource.Stop();
            }
            uicSource.Play();
        }
        private void PlayDeduction() {
            if (deduction == null) { return; }
            if (dedSource.isPlaying) {
                dedSource.Stop();
            }
            dedSource.Play();
        }
        private void PlayPageFlip() {
            if (pageFlip == null) { return; }
            if (pagSource.isPlaying) {
                pagSource.Stop();
            }
            pagSource.Play();
        }
        private void PlayContinueSFX() {
            if (continueDialogueSFX == null) { return; }
            if (conSource.isPlaying) {
                conSource.Stop();
            }
            conSource.Play();
        }
        private void PlayError() {
            if (errorSFX == null) { return; }
            if (errSource.isPlaying) {
                errSource.Stop();
            }
            errSource.Play();
        }

        public void Stop(Sound sound) {
            if (sound == null) {
                Debug.LogWarning($"Sound: not found.");
                return;
            }
            if (sound.type == SoundType.SFX) {
                foreach(AudioSource src in GetComponents<AudioSource>()) {
                    if (src.clip == sound.clip) {
                        src.Stop();
                    }
                }
            } else {
                bgmSource.Stop();
            }
        }

        public void OnDisable() {
            EvtSystem.EventDispatcher.RemoveListener<PlaySound>(Play);
            EvtSystem.EventDispatcher.RemoveListener<PlayPredeterminedSound>(SortSound);
        }
    }
}
