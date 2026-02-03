using DG.Tweening;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions
{
    [CreateAssetMenu(menuName = "Tactical Strikers/UI/RadialMenu", fileName = "Radial Menu Settings", order = 0)]
    public class UIAthleteRadialMenuSettings : ScriptableObject
    {
        public Vector2 centerOffset;
        public float radius;
        public float clamp;
        public float rotation;

        [Header("Easing Settings")] 
        public float showingSpeed;
        public Ease showingEaseType;
        public float hidingSpeed;
        public Ease hidingEaseType;
        public float fadeSpeed;
    }
}