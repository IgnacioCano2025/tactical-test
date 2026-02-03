using System;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.Audio
{
    public class ToggleAudio: MonoBehaviour
    {
        [SerializeField] private bool toggleMusic;
        [SerializeField] private bool toggleEffects;

        private SoundManager _soundManager;

        private void Awake()
        {
            _soundManager = ServiceLocator.Instance.GetService<ISoundManager>() as SoundManager;
        }

        public void Toggle()
        {
            if (toggleMusic)
                _soundManager.ToggleMusic();
            if (toggleEffects)
                _soundManager.ToggleEffects();
        }
    }
}