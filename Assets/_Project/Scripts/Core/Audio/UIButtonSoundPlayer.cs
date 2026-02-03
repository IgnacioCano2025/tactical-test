using System;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;
using UnityEngine.UI;

namespace TS._Project.Scripts.Core.Audio
{
    [RequireComponent(typeof(Button))]
    public class UIButtonSoundPlayer : MonoBehaviour
    {
        [SerializeField] private AudioClip onClickedAudio;
        [SerializeField] private AudioClip onHoveredAudio;

        private Button _button;
        private SoundManager _soundManager;
        
        private void Awake()
        {
            _button = GetComponent<Button>();
            _soundManager = ServiceLocator.Instance.GetService<ISoundManager>() as SoundManager;
            
            _button.onClick.AddListener(PlayClickSound);
        }

        public void PlayHoverSound()
        {
            _soundManager.PlayUISound(onHoveredAudio);
        }

        public void PlayClickSound()
        {
            _soundManager.PlayUISound(onClickedAudio);
        }
    }
}