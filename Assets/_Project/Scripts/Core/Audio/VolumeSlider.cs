using System;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;
using UnityEngine.UI;

namespace TS._Project.Scripts.Core.Audio
{
    public class VolumeSlider: MonoBehaviour
    {
        [SerializeField] private Slider slider;

        private SoundManager _soundManager;

        private void Awake()
        {
            _soundManager = ServiceLocator.Instance.GetService<ISoundManager>() as SoundManager;
        }

        private void Start()
        {
            _soundManager.ChangeMasterVolume(slider.value);
            slider.onValueChanged.AddListener(val => _soundManager.ChangeMasterVolume(val));
        }
    }
}