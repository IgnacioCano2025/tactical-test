using System.Collections;
using System.Threading.Tasks;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Ball;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.MatchState.States
{
    public class InitSecondHalfState : MatchState
    {
        private BallBehaviour _ball;
        private FieldGridController _fieldGridController;
        private LocalPlayer _localPlayer;
        private LocalPlayer _opponentLocalPlayer;
        
        public InitSecondHalfState(MatchStateController stateController, FieldGridController fieldGridController, LocalPlayer localPlayer, LocalPlayer opponentLocalPlayers, BallBehaviour ball) : base(stateController)
        {
            _ball = ball;
            _fieldGridController = fieldGridController;
            _localPlayer = localPlayer;
            _opponentLocalPlayer = opponentLocalPlayers;
        }

        public override void EnterState()
        {
            base.EnterState();
            
            Debug.Log("Init Game State Entered");
        }

        public override IEnumerator ExecuteState()
        {
            RunState();
            yield return null;
        }

        private async void RunState()
        {
            // TODO: Refactor this to define how is local, and how starts with the ball randomly or bespokly but not hard coded.
            
            var athleteToSetTheBallTo = _localPlayer.GetKickoffAthlete();
            _fieldGridController.SetBallToAthlete(athleteToSetTheBallTo, _ball);
            _localPlayer.SetSelectedAthlete(athleteToSetTheBallTo); // Note: Also selected in the player turn. That way we can mimic the server client logic.             
            _ball.SetPosition(athleteToSetTheBallTo.BallPivot.position);

            _localPlayer.CurrentTeamRole = TeamRole.KickoffWithPossession;
            _localPlayer.CurrentFieldSide = FieldSide.Left;
            
            _opponentLocalPlayer.CurrentTeamRole = TeamRole.KickoffWithoutPossession;
            _opponentLocalPlayer.CurrentFieldSide = FieldSide.Right;

            _localPlayer.SetAthletesFacingDirection(AthleteFacingDirection.Left);
            _opponentLocalPlayer.SetAthletesFacingDirection(AthleteFacingDirection.Right);
            
            await PositionKickOffAthlete();
            
            
            ExitState();
        }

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
            
            // TODO: After prototyping it should be set to PlayersTurn
            stateController.SetState(stateController.LocalPlayerTurn, this);
        }
    }
}