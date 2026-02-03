using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Ball;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.MatchState.States
{
    public class InitFirstHalfState : MatchState
    {
        private BallBehaviour _ball;
        private FieldGridController _fieldGridController;
        private LocalPlayer _localPlayer;
        private LocalPlayer _opponentLocalPlayer;
        
        public InitFirstHalfState(MatchStateController stateController, FieldGridController fieldGridController, LocalPlayer localPlayer, LocalPlayer opponentLocalPlayers, BallBehaviour ball) : base(stateController)
        {
            _ball = ball;
            _fieldGridController = fieldGridController;
            _localPlayer = localPlayer;
            _opponentLocalPlayer = opponentLocalPlayers;
        }

        // TODO: An Async workflow prof to be cleaner in this cases. Refactor the parent class. 
        public override IEnumerator ExecuteState()
        {
            RunState();
            yield break;
        }

        private async void RunState()
        {
            // TODO: Refactor this to define how is local, and how starts with the ball randomly or bespokly but not hard coded.

            _localPlayer.CurrentTeamRole = TeamRole.KickoffWithPossession;
            _localPlayer.CurrentFieldSide = FieldSide.Left;
            
            _opponentLocalPlayer.CurrentTeamRole = TeamRole.KickoffWithoutPossession;
            _opponentLocalPlayer.CurrentFieldSide = FieldSide.Right;
            
            _fieldGridController.TryPositionAthletes(_localPlayer.GetLeftFormation());
            _fieldGridController.TryPositionAthletes(_opponentLocalPlayer.GetRightFormation());
            
            // Note: View //TODO: In the future will be managed by the sequencer.
            await MoveAthletesToThePitch();
            
            // TODO: Should be done after any movement, not possible right now due animation issues.
            // Note: Set Athletes initial Facing direction
            _localPlayer.SetAthletesFacingDirection(AthleteFacingDirection.Right);
            _opponentLocalPlayer.SetAthletesFacingDirection(AthleteFacingDirection.Left);
            
            _fieldGridController.SetGoal(_localPlayer.GetGoalKeeper(), GoalPosition.Left);
            _fieldGridController.SetGoal(_opponentLocalPlayer.GetGoalKeeper(), GoalPosition.Right);
            
            var athleteToSetTheBallTo = _localPlayer.GetKickoffAthlete();
            _fieldGridController.SetBallToAthlete(athleteToSetTheBallTo, _ball);
            _localPlayer.SetSelectedAthlete(athleteToSetTheBallTo);
            _ball.SetPosition(athleteToSetTheBallTo.BallPivot.position);
            
            // Note: View //TODO: In the future will be managed by the sequencer.
            await PositionKickOffAthlete();
            
            stateController.StartFirstHalf();
            
            ExitState();
        }

        private async Task MoveAthletesToThePitch()
        {
            var tasks = new List<Task>();

            tasks.Add(_localPlayer.MoveAthletesToPitchPositions());
            tasks.Add(_opponentLocalPlayer.MoveAthletesToPitchPositions());
            
            await Task.WhenAll(tasks);
        }

        // Note: Completely bespoke method
        private async Task PositionKickOffAthlete()
        {
            var kickOffAthlete = _localPlayer.GetKickoffAthlete();
            var tileToMoveOn = _fieldGridController.KickOffTileLocal;
            var canMove = _fieldGridController.TryMoveAthleteToTile(kickOffAthlete, tileToMoveOn);

            if (canMove)
            {
                _ball.AttachToPivot(kickOffAthlete.BallPivot);
                await kickOffAthlete.MoveTo(tileToMoveOn);
            }
        }
        
        public override void ExitState()
        {
            base.ExitState();
            
            if (Interrupted)
                return;

            if (stateController.matchSettings.PlayAgainstAI)
            {
                stateController.SetState(stateController.PlayerTurns, this);
                return;
            }
            
            stateController.SetState(stateController.LocalPlayerTurn, this);
        }
    }
}