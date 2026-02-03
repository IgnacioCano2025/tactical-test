using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Ball
{
    [CreateAssetMenu(menuName = "Tactical Strikers/Ball/BallSettings", fileName = "BallSettings", order = 0)]
    public class BallSettings : ScriptableObject
    {
        [Title("Low Pass Settings")]
        public float LowPassSpeed;
        public float LowPassVerticalMovementAmount;
        public float LowPassYMoveTime;
        public bool LowPassUseCustomCurve;
        [HideIf("LowPassUseCustomCurve")] public Ease LowPassEaseType;
        [ShowIf("LowPassUseCustomCurve")] public AnimationCurve LowPassCurve;
        [ShowIf("LowPassUseCustomCurve")] public AnimationCurve LowPassYCurve;
        public float LowPassRotation;
        public float LowPassXRotationTime;

        [Title("High Pass Settings")] 
        public float HighPassSpeed;
        public bool HighPassUseCustomCurve;
        public float HighPassRotation;
        public float HighPassBounceStrength;
        [HideIf("HighPassUseCustomCurve")] public Ease HighPassEaseType;
        [ShowIf("HighPassUseCustomCurve")] public AnimationCurve HighPassEaseCurve;
        public float HighPassBaseVerticalMovement;
        
        [Title("Shoot Settings")]
        public float ShootSpeed;
        public Ease ShootEaseType;
        public AnimationCurve ShootEaseCurve;
        public float ShootRotation;
        public float ShootRotationTime;

        [Title("Bounce Settings")] public float BounceRotation;

        
        [Title("Sounds")] 
        public AudioClip BallKickSoft;
        public AudioClip BallKickMedium;
        public AudioClip BallKickStrong;
        public AudioClip BallTouch;
    }
}