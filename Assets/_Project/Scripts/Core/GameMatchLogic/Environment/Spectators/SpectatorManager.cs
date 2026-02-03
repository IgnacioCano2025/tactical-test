using System;
using FSG.MeshAnimator;
using FSG.MeshAnimator.ShaderAnimated;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TS._Project.Scripts.Core.GameMatchLogic.Environment.Spectators
{
    public class SpectatorManager: MonoBehaviour
    {
        [Title("Dependencies")] 
        [SerializeField] private MeshAnimatorBase[] meshAnimators;
        [SerializeField] private string[] animationNames;
        [SerializeField] private bool randomizeOnAwake;

        private void Awake()
        {
            if (!randomizeOnAwake)
                return;
            
            Initialize();
        }

        [Button("Play")]
        public void Initialize()
        {
            foreach (var meshAnimator in meshAnimators)
            {
                meshAnimator.PlayRandom(animationNames);
                meshAnimator.SetTimeNormalized(Random.Range(0,1f), true);
            }
        }
    }
}