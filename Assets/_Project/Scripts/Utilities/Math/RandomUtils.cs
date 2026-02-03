using UnityEngine;

namespace TS._Project.Scripts.Utilities.Math
{
    public static class RandomUtils
    {
        public static bool Chance(float probabilityPercentage)
        {
            if (probabilityPercentage is < 1 and > 0)
                probabilityPercentage *= 100;
            
            float chanceValue = Random.Range(0f, 100f);
            return chanceValue <= probabilityPercentage;
        }
        
        public static bool Chance(float probabilityPercentage, float minThreshold, float maxThreshold)
        {
            float chanceValue = Random.Range(minThreshold, maxThreshold);
            return chanceValue <= probabilityPercentage;
        }
    }
}