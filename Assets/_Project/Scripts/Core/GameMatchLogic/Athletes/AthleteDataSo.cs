using Sirenix.OdinInspector;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Athletes
{
    public enum AthleteRole
    {
        Goalkeeper,
        RightBack,
        CenterBack,
        LeftBack,
        RightMidfielder,
        CenterMidfielder,
        LeftMidfielder,
        RightWing,
        LeftWing,
        CenterForward,
        Striker,
        Attacker,
        Defender,
        Midfielder
    }

    [CreateAssetMenu(menuName = "Tactical Strikers/Athlete/Athlete Data", fileName = "AthleteData", order = 0)]
    public class AthleteDataSo : ScriptableObject
    {
        [Header("Settings")]
        [SerializeField] private AthletesDefaultDataSo defaultData;
        [SerializeField] private AthleteData data;
        public AthleteData GetAthleteData()
        {
            return new AthleteData(data);
        }

        [Button("Reset to Default Values")]
        public void ResetToDefault()
        {
            data = defaultData.GetDefaultAttributeFor(data.Role);
        }
    }
}