using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Ball;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.MatchState.States
{
    public class HalfTimeBreakState : MatchState
    {
        private BallBehaviour _ball;
        private FieldGridController _fieldGridController;
        private LocalPlayer _localPlayer;
        private LocalPlayer _opponentLocalPlayer;

        public HalfTimeBreakState(MatchStateController stateController, FieldGridController fieldGridController, LocalPlayer localPlayer, LocalPlayer opponentLocalPlayers, BallBehaviour ball) : base(stateController)
        {
            _ball = ball;
            _fieldGridController = fieldGridController;
            _localPlayer = localPlayer;
            _opponentLocalPlayer = opponentLocalPlayers;
        }

        public override IEnumerator ExecuteState()
        {
            PlaySequence();
            yield break;
        }

        // TODO: Again, async is used because it's cleaner and convenient. We should refactor the parent class
        private async void PlaySequence()
        {
            _localPlayer.HideAllEnergyBars();
            
            await MoveAthletesOutOfThePitch();
            _fieldGridController.ClearGrid();
            ChangeTeamsSide();
            RecoverEnergyToAllAthletes();
            _localPlayer.HideAllEnergyBars();

            
            _localPlayer.SetAthletesFacingDirection(AthleteFacingDirection.Left);
            _opponentLocalPlayer.SetAthletesFacingDirection(AthleteFacingDirection.Right);
            _localPlayer.ResetRoots();
            
            await MoveAthletesOnThePitch();

            stateController.StartSecondHalf();
            
            await PositionKickOffAthlete();
            
            // TODO: Fade:
            // Move Character From one side to the other
            // Make sure that te UI is properly set again
            // Any other animations will go here

            // TODO: This goes in other state. Init Second Half State.
            // Reset the timer in the corresponding second (settings)
            // Set init game state:
            ExitState();
        }

        private void RecoverEnergyToAllAthletes()
        {
            _localPlayer.SquadEnergyRecovery();
            _opponentLocalPlayer.SquadEnergyRecovery();
        }

        private async Task PositionKickOffAthlete()
        {
            var kickOffAthlete = _opponentLocalPlayer.GetKickoffAthlete();
            var tileToMoveOn = _fieldGridController.KickOffTileLocal;
            var canMove = _fieldGridController.TryMoveAthleteToTile(kickOffAthlete, tileToMoveOn);

            if (canMove)
            {
                _ball.AttachToPivot(kickOffAthlete.BallPivot);
                await kickOffAthlete.MoveTo(tileToMoveOn);
            }
        }
        
        private async Task MoveAthletesOnThePitch()
        {
            var tasks = new List<Task>();
            
            // TODO: The hardcoded value is setted here just bc we dont have a sequencer yet. Other class will be
            // Responsible for the coordination of athletes movements always.
            
            tasks.Add(_localPlayer.MoveAthletesToPitchPositions());
            tasks.Add(_opponentLocalPlayer.MoveAthletesToPitchPositions());

            await Task.WhenAll(tasks);
        }

        private void ChangeTeamsSide()
        {
            _opponentLocalPlayer.CurrentTeamRole = TeamRole.KickoffWithPossession;
            _opponentLocalPlayer.CurrentFieldSide = FieldSide.Left;
            
            _localPlayer.CurrentTeamRole = TeamRole.KickoffWithoutPossession;
            _localPlayer.CurrentFieldSide = FieldSide.Right;
            
            // TODO: Just for the prototype.
            if (_localPlayer.CurrentFieldSide == FieldSide.Left)
            {
                _fieldGridController.TryPositionAthletes(_localPlayer.GetLeftFormation());
                _fieldGridController.TryPositionAthletes(_opponentLocalPlayer.GetRightFormation());
            }
            
            if (_localPlayer.CurrentFieldSide == FieldSide.Right)
            {
                _fieldGridController.TryPositionAthletes(_localPlayer.GetRightFormation());
                _fieldGridController.TryPositionAthletes(_opponentLocalPlayer.GetLeftFormation());
            }
            
            _fieldGridController.SetGoal(_localPlayer.GetGoalKeeper(), GoalPosition.Right);
            _fieldGridController.SetGoal(_opponentLocalPlayer.GetGoalKeeper(), GoalPosition.Left);
            
            var athleteToSetTheBallTo = _opponentLocalPlayer.GetKickoffAthlete();
           
            _fieldGridController.SetBallToAthlete(athleteToSetTheBallTo, _ball);
            _opponentLocalPlayer.SetSelectedAthlete(athleteToSetTheBallTo);
            
            _ball.AttachToPivot(athleteToSetTheBallTo.BallPivot);
            //_ball.SetPosition(athleteToSetTheBallTo.BallPositionPivot.position);
        }

        private async Task MoveAthletesOutOfThePitch()
        {
            var tasks = new List<Task>();
            
            // TODO: The hardcoded value is setted here just bc we dont have a sequencer yet. Other class will be
            // Responsible for the coordination of athletes movements always.
            
            foreach (var athleteBehaviour in _localPlayer.GetAthletesOnThePitch())
                tasks.Add(athleteBehaviour.MoveTo(new Vector3(9.12f, 0, 5.5f)));
            foreach (var athleteBehaviour in _opponentLocalPlayer.GetAthletesOnThePitch())
                tasks.Add(athleteBehaviour.MoveTo(new Vector3(9.12f, 0, 5.5f)));
            
            await Task.WhenAll(tasks);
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
            
            stateController.SetState(stateController.OpponentPlayerTurn, this);
        }
    }
}