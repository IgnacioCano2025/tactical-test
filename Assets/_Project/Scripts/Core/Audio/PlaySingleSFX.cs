using Sirenix.OdinInspector;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.Audio
{
    public class PlaySingleSFX : MonoBehaviour
    {
        [SerializeField] private AudioClip clip;

        private SoundManager _soundManager;
        
        void Start() =>
            _soundManager = ServiceLocator.Instance.GetService<ISoundManager>() as SoundManager;
    
        [Button("Play Sound")]
        public void PlaySound()
        {
            _soundManager.PlaySound(clip);
        }
    }
}
