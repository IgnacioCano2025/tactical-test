using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Ball;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.MatchState.States
{
    public class InstanceResolutionState : MatchState
    {
        private LocalPlayer _player;
        private LocalPlayer _opponentPlayer;
        private ActionsResolutionController _resolutionController;
        private FieldGridController _fieldGridController;
        private BallBehaviour _ball;
        
        private bool _goalScoredThisTurn;
        
        public InstanceResolutionState(MatchStateController stateController, ActionsResolutionController resolutionController, FieldGridController fieldGridController, LocalPlayer player, LocalPlayer opponent, BallBehaviour ball) : base(stateController)
        {
            _resolutionController = resolutionController;
            _fieldGridController = fieldGridController;
            _player = player;
            _opponentPlayer = opponent;
            _ball = ball;
        }

        public override void EnterState()
        {
            base.EnterState();
            
            stateController.Logger.Log("Instance Resolution State Entered");
        }

        public override IEnumerator ExecuteState()
        {
            Execute();
            yield break;
        }

        public async Task Execute()
        {
            await Task.Delay(TimeSpan.FromSeconds(0.5f)); // TODO: Remove this magic number after the prototype
            
            stateController.Logger.Log("Execute Instance Resolution State");
            
            _goalScoredThisTurn = false;

            
            _player.HideAllPreviewEnergyBars();
            
            SendActions();

            await _resolutionController.SolveActions();
            
            UpdatePlayerRoles();
            
            // TODO: This might be better suited in the PlayerTurnState dou the fact that the are Bespoke team roles.
            SetKickoffPitchConditions(); //TODO: Also Please beware that we are using async calls ant that they are not in the same pipeline. Can cause raise conditions.
            
            await RepositionAthletesAndBall();

            await Task.Delay(TimeSpan.FromSeconds(0.5f)); // TODO: Remove this magic number after the prototype
             
            ExitState();
        }

        private void SendActions()
        {
            AthleteActionsInfo attackerActionsInfo;
            AthleteActionsInfo defenderActionsInfo;

            switch (_player.CurrentTeamRole)
            {
                case TeamRole.Attacker:
                {
                    attackerActionsInfo = _player.GetTurnActions();
                    defenderActionsInfo = _opponentPlayer.GetTurnActions();

                    _resolutionController.SetActions(attackerActionsInfo, defenderActionsInfo);
                    break;
                }
                case TeamRole.Defender:
                {
                    attackerActionsInfo = _opponentPlayer.GetTurnActions();
                    defenderActionsInfo = _player.GetTurnActions();

                    _resolutionController.SetActions(attackerActionsInfo, defenderActionsInfo);
                    break;
                }
                case TeamRole.KickoffWithPossession:
                {
                    attackerActionsInfo = _player.GetTurnActions();
                    defenderActionsInfo = _opponentPlayer.GetTurnActions();

                    _resolutionController.SetActions(attackerActionsInfo, defenderActionsInfo);
                    break;
                }
                case TeamRole.KickoffWithoutPossession:
                {
                    attackerActionsInfo = _opponentPlayer.GetTurnActions();
                    defenderActionsInfo = _player.GetTurnActions();

                    _resolutionController.SetActions(attackerActionsInfo, defenderActionsInfo);
                    break;
                }
                case TeamRole.GoalKick:
                {
                    attackerActionsInfo = _player.GetTurnActions();
                    defenderActionsInfo = _opponentPlayer.GetTurnActions();

                    _resolutionController.SetActions(attackerActionsInfo, defenderActionsInfo);
                    break;
                }
            }
        }

        private async Task RepositionAthletesAndBall()
        {
            if (!_goalScoredThisTurn)
                return;
            
            stateController.Logger.LogWarning("Reposition Athletes and Ball after a goal");

            var repositionTasks = new List<Task>();
            
            foreach (var athleteBehaviour in _player.GetAthletesOnThePitch())
                repositionTasks.Add(athleteBehaviour.MoveTo(athleteBehaviour.CurrentTile));
            foreach (var athleteBehaviour in _opponentPlayer.GetAthletesOnThePitch())
                repositionTasks.Add(athleteBehaviour.MoveTo(athleteBehaviour.CurrentTile));
            
            _ball.AttachToPivot(_fieldGridController.GetAthleteWithTheBall().BallPivot);

            await Task.WhenAll(repositionTasks);

            await PositionKickOffAthlete();
        }

        private async Task PositionKickOffAthlete()
        {
            var kickOffAthlete = _fieldGridController.GetAthleteWithTheBall();
            var tileToMoveOn = _fieldGridController.KickOffTileLocal;
            if (kickOffAthlete.Owner.CurrentFieldSide == FieldSide.Right)
                tileToMoveOn = _fieldGridController.KickOffTileVisitor;
            var canMove = _fieldGridController.TryMoveAthleteToTile(kickOffAthlete, tileToMoveOn);

            if (canMove)
            {
                _ball.AttachToPivot(kickOffAthlete.BallPivot);
                await kickOffAthlete.MoveTo(tileToMoveOn);
            }
        }
        
        private void SetKickoffPitchConditions()
        {
            if (!_goalScoredThisTurn)
                return;
            
            var scorer = _resolutionController.GetPlayerScoredInfo().scorer;
            var opponent = GetOpponent(scorer);

            if (_player.CurrentFieldSide == FieldSide.Left)
            {
                _fieldGridController.TryPositionAthletes(_player.GetLeftFormation());
                _fieldGridController.TryPositionAthletes(_opponentPlayer.GetRightFormation());
            }
            
            if (_player.CurrentFieldSide == FieldSide.Right)
            {
                _fieldGridController.TryPositionAthletes(_player.GetRightFormation());
                _fieldGridController.TryPositionAthletes(_opponentPlayer.GetLeftFormation());
            }
            
            _fieldGridController.SetBallToAthlete(opponent.GetKickoffAthlete());
        }

        private void UpdatePlayerRoles()
        {
            _goalScoredThisTurn = _resolutionController.GetPlayerScoredInfo().hasScored;
            
            if (_goalScoredThisTurn)
            {
                stateController.Logger.Log("Goal Scored This Turn");
                var scorer = _resolutionController.GetPlayerScoredInfo().scorer;
                scorer.CurrentTeamRole = TeamRole.KickoffWithoutPossession;

                GetOpponent(scorer).CurrentTeamRole = TeamRole.KickoffWithPossession;
                
                return;
            }
            
            var athleteWithTheBall = _fieldGridController.GetAthleteWithTheBall();
            
            if (athleteWithTheBall.Owner.Equals(_player) && athleteWithTheBall.Data.Role == AthleteRole.Goalkeeper)
            {
                _player.CurrentTeamRole = TeamRole.GoalKick;
                _opponentPlayer.CurrentTeamRole = TeamRole.Defender;
                return;
            }
            
            if (athleteWithTheBall.Owner.Equals(_player))
            {
                _player.CurrentTeamRole = TeamRole.Attacker;
                _opponentPlayer.CurrentTeamRole = TeamRole.Defender;
                return;
            }

            if(athleteWithTheBall.Owner != _player && athleteWithTheBall.Data.Role == AthleteRole.Goalkeeper)
            {
                _player.CurrentTeamRole = TeamRole.Defender;
                _opponentPlayer.CurrentTeamRole = TeamRole.GoalKick;
                return;
            }
            
            if(athleteWithTheBall.Owner != _player)
            {
                _player.CurrentTeamRole = TeamRole.Defender;
                _opponentPlayer.CurrentTeamRole = TeamRole.Attacker;
            }
        }

        private LocalPlayer GetOpponent(LocalPlayer player) =>
            _player == player ? _opponentPlayer : _player;
        
        public override void ExitState()
        {
            base.ExitState();

            if (Interrupted)
            {
                stateController.Logger.Log("Instance Resolution State Interrupted");
                return;
            }
            
            stateController.Logger.Log("Exit Instance Resolution State");

            if (stateController.matchSettings.PlayAgainstAI)
            {
                stateController.SetState(stateController.PlayerTurns, this);
                return;
            }
            
            stateController.SetState(stateController.LocalPlayerTurn, this);
        }
    }
}