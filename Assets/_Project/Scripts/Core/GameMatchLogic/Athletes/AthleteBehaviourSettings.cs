using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Athletes
{
    [CreateAssetMenu(menuName = "Tactical Strikers/Athlete/Athlete Behaviour Settings", fileName = "AthleteBehaviourSettings", order = 0)]
    public class AthleteBehaviourSettings: ScriptableObject
    {
        [Header("Animation Settings")] 
        public float distanceThresholdToTackle;

        [Header("Movement Settings")] 
        public float stopDistance;
    }
}