using System;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.Installers;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions
{
    public class EnergyCostProvider : MonoBehaviour, IEnergyCostProvider, IServiceInstaller
    {
        [SerializeField] private EnergyCostSettings settings;
        
        public void Install()
        {
            ServiceLocator.Instance.RegisterService<IEnergyCostProvider>(this);
        }

        public bool IsEnergyEnoughNow(AthleteAction action)
        {
            bool enoughEnergy = action.athletePerforming.CurrentEnergy - GetCostOf(action) >= 0f;

            if (!enoughEnergy)
                Debug.LogWarning($"There is not enough energy to perform the action: {action}");
            
            return enoughEnergy;
        }
        
        public int GetCostOf(AthleteAction action)
        {
            switch (action)
            {
                case Assist assist:
                    return settings.AssistCost;
                case CrossPass crossPass:
                    return settings.CrossPassCost;
                case InitialPass initialPass:
                    return settings.initialPassCost;
                case KeepPosition keepPosition:
                    return settings.KeepPositionCost;
                case LongPass longPass:
                    return settings.LongPassCost;
                case LowPass lowPass:
                    return settings.lowPassCost;
                case Mark mark:
                    return settings.markCost;
                case MoveAthlete moveAthlete:
                    return GetMovementCost(moveAthlete.startingTile, moveAthlete.tileToMoveOn);
                case MoveAthleteWithBall moveAthleteWithBall:
                    return GetMovementWithBallCost(moveAthleteWithBall.startingTile, moveAthleteWithBall.tileToMoveOn);
                case NullAthleteAction nullAthleteAction:
                    return 0;
                case Shoot shoot:
                    return settings.ShootCost;
                case Tackle tackle:
                    return settings.TackleCost;
                default:
                    throw new ArgumentOutOfRangeException(nameof(action));
            }
        }

        private int GetMovementWithBallCost(TileBehaviour from, TileBehaviour to)
        {
            var distanceToSelectedTile = Vector2.Distance(from.Coords, to.Coords);
            int valueCost = 0;
            
            if (distanceToSelectedTile <= 1.1f)
            {
                valueCost = settings.MoveAthleteWithBallCost[0].cost;
            }
            else if (distanceToSelectedTile <= 1.5)
            {
                valueCost = settings.MoveAthleteWithBallCost[1].cost;
            }
            else
            {
                valueCost = settings.MoveAthleteWithBallCost[2].cost;
            }
        
            return valueCost;
        }
        
        public int GetMovementCost(TileBehaviour from, TileBehaviour to)
        {
            var distanceToSelectedTile = Vector2.Distance(from.Coords, to.Coords);
            int valueCost = 0;
            
            if (distanceToSelectedTile <= 1.1f)
            {
                valueCost = settings.MoveAthleteCost[0].cost;
            }
            else if (distanceToSelectedTile <= 1.5)
            {
                valueCost = settings.MoveAthleteCost[1].cost;
            }
            else
            {
                valueCost = settings.MoveAthleteCost[2].cost;
            }
        
            return valueCost;
        }
    }
}