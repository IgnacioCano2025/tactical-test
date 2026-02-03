using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Athletes
{
    [CreateAssetMenu(menuName = "Tactical Strikers/Athlete/Athlete Default Attribute", fileName = "AthleteDefaultAttributes", order = 0)]
    public class AthleteDefaultAttributeByRoleSo : ScriptableObject
    {
        public AthleteRole role;
        public AthleteData defaultData;
    }
}