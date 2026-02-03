using System;
using System.Collections.Generic;
using System.Linq;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.BehaviourSeleccion.AIBehaviours;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.BehaviourSeleccion
{
    public class BehaviourSelector
    {
        private LocalPlayer _player;
        private FieldGridController _gridController;

        private List<AthleteBehaviour> _myAthletes;
        private List<AthleteBehaviour> _opponentAthletes;

        public BehaviourSelector(LocalPlayer player, FieldGridController gridController)
        {
            _player = player;
            _gridController = gridController;
            
            _myAthletes = player.GetAthletesOnThePitch();
            //Note: Just for performance reasons whe order the athletes closer to the goal.
            _opponentAthletes = _player.GetOpponentAthletes().OrderBy(opponentAthlete =>
                Vector2.Distance(opponentAthlete.CurrentTile.Coords, _player.GetGoalKeeper().CurrentTile.Coords)).ToList();
        }

        public void SetAIBehaviours()
        {
            SetBehaviours();
        }
        
        private void SetBehaviours()
        {
            foreach (var athlete in _player.GetAthletesOnThePitch())
            {
                switch (athlete.Data.Role)
                {
                    case AthleteRole.Goalkeeper:
                        var newGoalkeeperBehaviour = new GoalKeeperBehaviour(_player, _gridController, _myAthletes,
                            _opponentAthletes, athlete);
                        newGoalkeeperBehaviour.SetBehaviour();
                        break;
                    case AthleteRole.RightBack:
                        var newRightBackBehaviour = new RightBackBehaviour(_player, _gridController, _myAthletes, _opponentAthletes, athlete);
                        newRightBackBehaviour.SetBehaviour();
                        break;
                    case AthleteRole.CenterBack:
                        break;
                    case AthleteRole.LeftBack:
                        var newLeftBackBehaviour = new LeftBackBehaviour(_player, _gridController, _myAthletes, _opponentAthletes, athlete);
                        newLeftBackBehaviour.SetBehaviour();
                        break;
                    case AthleteRole.RightMidfielder:
                        break;
                    case AthleteRole.CenterMidfielder:
                        var newCenterMidfielderBehaviour = new CenterMidfielderBehaviour(_player, _gridController, _myAthletes, _opponentAthletes, athlete);
                        newCenterMidfielderBehaviour.SetBehaviour();
                        break;
                    case AthleteRole.LeftMidfielder:
                        break;
                    case AthleteRole.RightWing:
                        var newRightWingBehaviour = new RightWingBehaviour(_player, _gridController, _myAthletes, _opponentAthletes, athlete);
                        newRightWingBehaviour.SetBehaviour();
                        break;
                    case AthleteRole.LeftWing:
                        var newLeftWingBehaviour = new LeftWingBehaviour(_player, _gridController, _myAthletes, _opponentAthletes, athlete);
                        newLeftWingBehaviour.SetBehaviour();
                        break;
                    case AthleteRole.CenterForward:
                        break;
                    case AthleteRole.Striker:
                        break;
                    case AthleteRole.Attacker:
                        break;
                    case AthleteRole.Defender:
                        break;
                    case AthleteRole.Midfielder:
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }
      
    }
}