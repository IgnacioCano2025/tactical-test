using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Athletes
{
    [CreateAssetMenu(menuName = "Tactical Strikers/Athlete/Default Attributes Settings", fileName = "DefaultAttributesSettings", order = 0)]
    public class AthletesDefaultDataSo : ScriptableObject
    {
        [SerializeField] private List<AthleteDefaultAttributeByRoleSo> defaultAttributes;

        public AthleteData GetDefaultAttributeFor(AthleteRole role)
        {
            var athleteDefaultData = defaultAttributes.FirstOrDefault(data => data.role == role);
            if (athleteDefaultData != null)
                return athleteDefaultData.defaultData;

            Debug.LogWarning("There is non default data for that role.");
            return new AthleteData();
        }
    }
}