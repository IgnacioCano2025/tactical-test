using System.Collections.Generic;
using System.Linq;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.UI;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.BehaviourSeleccion.AIBehaviours
{
    class RightBackBehaviour : AthleteAI
    {
        private List<AthleteBehaviour> _opponentsInPressureArea;
        
        public RightBackBehaviour(LocalPlayer player, FieldGridController gridController, List<AthleteBehaviour> myAthletes, List<AthleteBehaviour> opponentAthletes, AthleteBehaviour athlete) : base(player, gridController, myAthletes, opponentAthletes, athlete)
        {
        }
        
        public override void SetBehaviour()
        {
            if (player.CurrentTeamRole == TeamRole.KickoffWithPossession && athlete.IsKickOffAthlete == true)
            {
                MakeInitialPass();
                return;
            }
            
            FieldCorner corner = FieldCorner.LowerLeft;
          
            if (player.CurrentFieldSide == FieldSide.Right)
                corner = FieldCorner.UpperRight;
            
            _opponentsInPressureArea = opponentAthletes
                .Where(opponentAthlete => gridController.IsAthleteInsidePressureAreaOf(athlete, opponentAthlete))
                .OrderBy(t => Vector2.Distance(t.CurrentTile.Coords, gridController.GetFieldCorner(corner).Coords))
                .ToList();
            
            if (player.CurrentTeamRole == TeamRole.Attacker || player.CurrentTeamRole == TeamRole.KickoffWithPossession )
            {
                if (athlete.HasTheBall)
                {
                    SetAttackBehaviourWithBall();
                    return;
                }

                SetAttackBehaviourWithoutBall();
                return;
            }
            
            SetDefenseBehaviour();
        }

        private void MakeInitialPass()
        {
            var newInitialPassAction = new InitialPass(player, athlete,
                myAthletes.FirstOrDefault(t => t.Data.Role != AthleteRole.Goalkeeper && t != athlete));
            
            player.AddTurnAction(newInitialPassAction);
        }
        
        protected override void SetDefenseBehaviour()
        {
            if (TackleIfBallIsNear())
            {
                return;
            }
            
            if (_opponentsInPressureArea.Count != 0)
            {
                var newMarkAction = new Mark(player, athlete, _opponentsInPressureArea[0]);
                player.AddTurnAction(newMarkAction);
                return;
            }

            RepositionIfNeeded();
        }

        private bool TackleIfBallIsNear()
        {
            if (!Utilities.Math.RandomUtils.Chance(0.45f))
                return false;
           
            var tileWithBallOwner = athlete.CurrentTile.Neighbours.FirstOrDefault(t =>
                t.Athlete != null && t.Athlete.HasTheBall && t.Athlete.Data.Role != AthleteRole.Goalkeeper);
            if (tileWithBallOwner == null)
                return false;

            var newTackleAction = new Tackle(player, athlete, tileWithBallOwner);
            player.AddTurnAction(newTackleAction);

            return true;
        }

        protected override void SetAttackBehaviourWithBall()
        {
            //Note: Someone inside the pressure area
            if (_opponentsInPressureArea.Count != 0 || Utilities.Math.RandomUtils.Chance(0.75f))
            {
                var closestTeammates = myAthletes
                    .OrderBy(t => Vector2Int.Distance(athlete.CurrentTile.Coords, t.CurrentTile.Coords)).ToList();
                closestTeammates.Remove(athlete);
                
                var newPassAction = new LowPass(player, athlete, closestTeammates[Random.Range(1, 3)]);
                player.AddTurnAction(newPassAction);
                return;
            }

            FieldCorner corner = FieldCorner.LowerRight;
          
            if (player.CurrentFieldSide == FieldSide.Right)
                corner = FieldCorner.UpperLeft;
            
            // TODO: This could be predefined somehow. The tile...
            var pathToCorner = gridController.GetPathInsideAreaTo(athlete,
                gridController.GetFieldCorner(corner));
                
            var moveToCorner = new MoveAthlete(player, athlete, pathToCorner);
            player.AddTurnAction(moveToCorner);
                
            //Note Tryis to move forward.
            Debug.LogWarning("Moving Forward");
        }

        protected override void SetAttackBehaviourWithoutBall()
        {
            //Note: Without the ball
            if (_opponentsInPressureArea.Count != 0)
            {
                var newMarkAction = new Mark(player, athlete, _opponentsInPressureArea[0]);
                player.AddTurnAction(newMarkAction);
                return;
            }

            RepositionIfNeeded();
        }

        private void RepositionIfNeeded()
        {
            // Note: Is Inside its positioning area so does nothing.
            if (gridController.IsAthleteInsidePositioningAreaOf(athlete, athlete))
            {
                // TODO: Already in position, then dont move. Caveat, it should move to a predefined position
                Debug.Log("Already in position");
                return;
            }

            //Note: Tries to move to its positioning area.
            var pathToPositioningArea = gridController.GetShortestPathToPositioningAreaOf(athlete);
            var newMoveAction = new MoveAthlete(player, athlete, pathToPositioningArea);
            player.AddTurnAction(newMoveAction);
        }
    }
}