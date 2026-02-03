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
    class CenterMidfielderBehaviour : AthleteAI
    {
        private List<AthleteBehaviour> _opponentsInPressureArea;
        
        public CenterMidfielderBehaviour(LocalPlayer player, FieldGridController gridController, List<AthleteBehaviour> myAthletes, List<AthleteBehaviour> opponentAthletes, AthleteBehaviour athlete) : base(player, gridController, myAthletes, opponentAthletes, athlete)
        {
        }
        
        public override void SetBehaviour()
        {
            if (player.CurrentTeamRole == TeamRole.KickoffWithPossession && athlete.IsKickOffAthlete == true)
            {
                MakeInitialPass();
                return;
            }
            
            _opponentsInPressureArea = opponentAthletes
                .Where(opponentAthlete => gridController.IsAthleteInsidePressureAreaOf(athlete, opponentAthlete))
                .OrderBy(t => Vector2.Distance(t.CurrentTile.Coords, gridController.GetFieldCenter().Coords))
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
            if (!Utilities.Math.RandomUtils.Chance(0.4f))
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
            // Note: Shooting if is at range
            if (gridController.IsInShootingRange(athlete))
            {
                var newShootingAction = new Shoot(player, athlete);
                player.AddTurnAction(newShootingAction);
                return;
            }
            
            // Note: Makes a pass if any teammate is free
            var athletesInOpponentFieldSide = myAthletes.Where(t =>
                Vector2Int.Distance(t.CurrentTile.Coords, player.GetOpponentGoal().Goalkeeper.CurrentTile.Coords) <= 5 &&
                t != athlete).ToList(); // TODO: Remove the magic number here.
            
            var freeTeamMate = athletesInOpponentFieldSide.FirstOrDefault(t => t.CurrentTile.GetNumberOfOpponentsAround(player) <= 2);
            if (freeTeamMate != null)
            {
                var newPassAction = new LowPass(player, athlete, freeTeamMate);
                player.AddTurnAction(newPassAction);
                return;
            }
            
            // Note: Move to any tile ahead that is free
            var tilesAhead = gridController.GetTilesAhead(athlete, 1);
            var tileToMoveOn = gridController.GetShortestPath(athlete.CurrentTile, tilesAhead[0]); //TODO: Needs to be a free tile.
            var newMoveAction = new MoveAthleteWithBall(player, athlete, tileToMoveOn);
            player.AddTurnAction(newMoveAction);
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

            if (!gridController.IsAthleteInsideInfluenceAreaOf(athlete, athlete))
            {
                // TODO: Find closest free tile inside that area and go there
                var tileToMoveOn = gridController.GetShortestPathToInfluenceAreaOf(athlete);
                var newMovementAction = new MoveAthlete(player, athlete, tileToMoveOn);
                
                player.AddTurnAction(newMovementAction);
                return;
            }

            var opponentsNear = opponentAthletes
                .Where(t => Vector2Int.Distance(t.CurrentTile.Coords, athlete.CurrentTile.Coords) <= 1.5)
                .ToList();

            // Note: Nobody near, so it stays there.
            if (opponentsNear.Count == 0)
            {
                var newKeepPositionAction = new KeepPosition(player, athlete);
                player.AddTurnAction(newKeepPositionAction);
                return;
            }
            
            // Note: Tries to find a free tile.

            var freestTiles = gridController.GetFreestTilesInMovementArea(athlete);
            var pathToFreeTile = gridController.GetPathInsideAreaTo(athlete, freestTiles[0]);

            var newMoveAction = new MoveAthlete(player, athlete, pathToFreeTile);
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

            // TODO: Define a go to location inside the positioning area
            // TODO: The movement should be the maximum amount, not just one.
            
            //Note: Tries to move to its positioning area.
            var pathToPositioningArea = gridController.GetShortestPathToPositioningAreaOf(athlete);
            var newMoveAction = new MoveAthlete(player, athlete, pathToPositioningArea);
            player.AddTurnAction(newMoveAction);
        }
    }
}