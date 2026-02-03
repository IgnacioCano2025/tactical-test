using System;
using System.Collections.Generic;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions
{
    [System.Serializable]
    public struct MovementEnergyCost
    {
        public int cost;
    }

    [CreateAssetMenu(menuName = "Tactical Strikers/Athlete/Actions Energy Cost Settings", fileName = "Actions Energy Cost Settings", order = 0)]
    public class EnergyCostSettings: ScriptableObject
    {
        public int AssistCost;
        public int CrossPassCost;
        public int initialPassCost;
        public int KeepPositionCost;
        public int LongPassCost;
        public int lowPassCost;
        public int markCost;
        public List<MovementEnergyCost> MoveAthleteWithBallCost;
        public List<MovementEnergyCost> MoveAthleteCost;
        public int ShootCost;
        public int TackleCost;
    }
}