using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem
{
    [CreateAssetMenu(menuName = "Tactical Strikers/Match/Actions Resolution Settings", fileName = "ActionsResolutionSettings", order = 0)]
    public class ActionsResolutionSettings: ScriptableObject
    {
        [Header("Shooting Settings")] 
        [Tooltip("The higher the value the easier it gets to make a goal")] public float ShootMultiplier;
        public float ShootDistanceMultiplier;
        public float ShootDistancePenalty;
        public float ShootSkillWeight;
        
        [Header("Attacking Automatic Actions Settings")]
        public float DistanceThresholdToBall;
        public float GlobalMultiplier;

        [Header("Low Pass Settings")] 
        public float LowPassMultiplier;
        public float LowPassDistanceMultiplier;
        
        [Header("Long Pass Settings")] 
        public float LongPassMultiplier;
        public float LongPassDistanceMultiplier;

        [Header("Tackle Settings")] 
        public float TackleMultiplier;
    }
}