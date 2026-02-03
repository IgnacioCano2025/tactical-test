using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic
{
    [CreateAssetMenu(menuName = "Tactical Strikers/Features/PlayerTurnFeatureSettings", fileName = "PlayerTurnFeatureSettings", order = 0)]
    public class PlayerTurnFeatureSettings : ScriptableObject
    {
        [SerializeField] private PlayerTurnFeature[] features;

        public PlayerTurnFeature[] Added => features;
    }
}
