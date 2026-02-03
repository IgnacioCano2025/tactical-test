using System;
using System.Collections.Generic;
using DG.Tweening;
using TS._Project.Scripts.Core.Installers;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Pool;

namespace TS._Project.Scripts.Core.Audio
{
    public interface ISoundManager
    {
    }

    public enum AudioMixerGroup
    {
        Master,
        Music,
        Ambience,
        Effects
    }
    
    public class SoundManager : MonoBehaviour, IServiceInstaller, ISoundManager
    {
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource ambienceSource;
        [SerializeField] private GameObject effectsSourcesPrefab;
        [SerializeField] private GameObject UIEffectsSourcesPrefab;
        [SerializeField] private AudioMixer mixer;

        [Header("Generic Audio Clips")] 
        [SerializeField] private AudioClip goal;
        
        // TODO: Convert to a dictionary key value with the enum.
        private const string MIXER_VOLUME_MASTER = "Volume_Master";
        private const string MIXER_VOLUME_MUSIC = "Volume_Music";
        private const string MIXER_VOLUME_AMBIENCE = "Volume_Ambience";
        private const string MIXER_VOLUME_EFFECTS = "Volume_Effects";
        private const string MIXER_VOLUME_UI = "Volume_UI";
        
        private ObjectPool<SoundEffect> _effectsSources;
        private ObjectPool<SoundEffect> _UIEffectsSources;

        private float initialMusicVolume;
        private float initialAmbienceVolume;
        private float initialEffectsVolume;
        private float initialUIVolume;

        private const int volumeMuteValue = -80; // Universal value
        
        private Queue<Action> _changeSoundsQueue;
        private bool _fadingMusic;
        
        public void Install()
        {
            _effectsSources = new ObjectPool<SoundEffect>(() => Instantiate(effectsSourcesPrefab, transform.position, Quaternion.identity)
                    .GetComponent<SoundEffect>(),
                SetupEffect,
                source => source.gameObject.SetActive(false),
                source => Destroy(source.gameObject),
                true,
                20,
                500);
            
            _UIEffectsSources = new ObjectPool<SoundEffect>(() => Instantiate(UIEffectsSourcesPrefab, transform.position, Quaternion.identity)
                    .GetComponent<SoundEffect>(),
                SetupUIEffect,
                source => source.gameObject.SetActive(false),
                source => Destroy(source.gameObject),
                true,
                20,
                500);

            _changeSoundsQueue = new Queue<Action>();
            
            mixer.GetFloat(MIXER_VOLUME_MUSIC, out initialMusicVolume);
            mixer.GetFloat(MIXER_VOLUME_AMBIENCE, out initialAmbienceVolume);
            mixer.GetFloat(MIXER_VOLUME_EFFECTS, out initialEffectsVolume);
            mixer.GetFloat(MIXER_VOLUME_UI, out initialUIVolume);
            
            ServiceLocator.Instance.RegisterService<ISoundManager>(this);
        }


        // TODO: Refactor Later. Needs a level of abstraction.
        public void PlayGoal()
        {
            _effectsSources.Get().PlaySound(goal);
        }
        
        public void PlaySound(AudioClip clip)
        {
            _effectsSources.Get().PlaySound(clip);
        }
        
        public void PlayUISound(AudioClip clip)
        {
            _UIEffectsSources.Get().PlaySound(clip);
        }

        public void PlayMusic(AudioClip musicClip)
        {
            _fadingMusic = true;
            mixer.SetFloat(MIXER_VOLUME_MUSIC, volumeMuteValue);       
            
            PlayLoopedClip(musicSource, musicClip);
            
            mixer.DOSetFloat(MIXER_VOLUME_MUSIC, initialMusicVolume, 3f).OnComplete(HandleMultipleCalls);

            //TODO: Refactor. Needs a meaningfully/Self-explanatory name
            void HandleMultipleCalls()
            {
                _fadingMusic = false;
                if (_changeSoundsQueue.Count > 0)
                {
                    _changeSoundsQueue.Dequeue()?.Invoke();
                }
            }
        }
        public void StopMusic()
        {
            if (!_fadingMusic)
            {
                mixer.DOSetFloat(MIXER_VOLUME_MUSIC, volumeMuteValue, 1.25f);
                return;
            }
            _changeSoundsQueue.Enqueue(StopMusic);
            //musicSource.Stop();
        }
        
        public void PlayAmbience(AudioClip ambienceClip)
        {
            mixer.SetFloat(MIXER_VOLUME_AMBIENCE, volumeMuteValue);       
            
            PlayLoopedClip(ambienceSource, ambienceClip);
            
            mixer.DOSetFloat(MIXER_VOLUME_AMBIENCE, initialAmbienceVolume, 4f);
        }
        public void StopAmbience()
        {
            //ambienceSource.Stop();
            mixer.DOSetFloat(MIXER_VOLUME_AMBIENCE, volumeMuteValue, 1.25f);            
        } 
        
        private void PlayLoopedClip(AudioSource source, AudioClip clip)
        {
            source.clip = clip;
            source.loop = true;
            source.Play();
        }
        
        public void ChangeMasterVolume(float value)
        {
            var clampValue = Mathf.Clamp(value, 0.001f, 1);
            var finalVolume = Mathf.Log10(clampValue) * 20;

            //mixer.DOSetFloat(MIXER_VOLUME_MASTER, volumeValue,1f); //TODO: Looks like DoTween method is not working properly.
            
            mixer.SetFloat(MIXER_VOLUME_MASTER, finalVolume);
        }

        public void ToggleEffects()
        {
            //effectsSource.mute = effectsSource.mute;
        }
        
        public void ToggleMusic()
        {
            musicSource.mute = musicSource.mute;
        }
        
        private void SetupEffect(SoundEffect soundEffect)
        {
            soundEffect.transform.SetParent(this.transform);
            soundEffect.Initialize(ReleaseEffect);
        }
        private void ReleaseEffect(SoundEffect effect)
        {
            _effectsSources.Release(effect);
        }
        
        private void SetupUIEffect(SoundEffect UISoundEffect)
        {
            UISoundEffect.transform.SetParent(this.transform);
            UISoundEffect.Initialize(ReleaseUIEffect);
        }
        private void ReleaseUIEffect(SoundEffect effect)
        {
            _UIEffectsSources.Release(effect);
        }
    }
}
