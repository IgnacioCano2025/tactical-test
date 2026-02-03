using System;
using System.Collections;
using UnityEngine;

namespace TS._Project.Scripts.Core.Audio
{
    public class SoundEffect : MonoBehaviour
    {
        [SerializeField] private AudioSource source;

        private Action<SoundEffect> _returnToPoolAction;

        public void Initialize(Action<SoundEffect> onRelease)
        {
            gameObject.SetActive(true);
            _returnToPoolAction += onRelease;
        }
        
        public void PlaySound(AudioClip clip)
        {
            source.PlayOneShot(clip);
            StartCoroutine(TurnOffWhenStop());
        }
        
        private IEnumerator TurnOffWhenStop()
        {
            while (source.isPlaying)
            {
                yield return null;
            }
            _returnToPoolAction?.Invoke(this);
            _returnToPoolAction = null;
        }
    }
}