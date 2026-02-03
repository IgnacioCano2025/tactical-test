using System;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.Audio
{
    public class LevelMusicPlayer: MonoBehaviour
    {
        [SerializeField] private AudioClip levelMusic;
        [SerializeField] private AudioClip levelAmbience;

        private SoundManager _soundManager;
        
        private void Start()
        {
            _soundManager = ServiceLocator.Instance.GetService<ISoundManager>() as SoundManager;

            if (levelMusic != null)
                _soundManager.PlayMusic(levelMusic);
            if (levelAmbience != null)
                _soundManager.PlayAmbience(levelAmbience);
        }

        private void OnDestroy()
        {
            if (_soundManager == null)
                return;
            
            if (levelMusic != null)
                _soundManager.StopMusic();

            if (levelAmbience != null)
                _soundManager.StopAmbience();
        }
    }
}