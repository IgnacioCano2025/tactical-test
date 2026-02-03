using System.Collections;
using TS._Project.Scripts.Core.GameMatchLogic.BehaviourSeleccion;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.MatchState.States
{
    public class PlayerTurnsState : MatchState
    {
        private bool playersTurnUnfinished;
        private LocalPlayer _player;
        private LocalPlayer _opponentPlayer;
        private FieldGridController _fieldGridController;
        
        public PlayerTurnsState(MatchStateController stateController, LocalPlayer player, LocalPlayer opponentPlayer, FieldGridController fieldGridController) : base(stateController)
        {
            _player = player;
            _opponentPlayer = opponentPlayer;
            _fieldGridController = fieldGridController;

            _player.OnTryEndTurn += PlayerTriesEndTurn;
        }

        public override IEnumerator ExecuteState()
        {
            stateController.Logger.Log("Execute Local Player Turn State");

            playersTurnUnfinished = true;

            if (_player.CurrentTeamRole == TeamRole.KickoffWithPossession || _player.CurrentTeamRole == TeamRole.KickoffWithoutPossession)
            {
                Debug.LogWarning("Initial Player Timer");
                stateController.Timer.SubscribeNewCountdown(
                    stateController.MatchStateSettings.FirstInstanceDurationInSeconds,
                    () => playersTurnUnfinished = false, this);
            }
            else
            {
                Debug.LogWarning("Normal player Timer");

                stateController.Timer.SubscribeNewCountdown(
                    stateController.MatchStateSettings.PlayerTurnDurationInSeconds,
                    () => playersTurnUnfinished = false, this);
                
            }

            _player.ClearTurnActions();

            _player.SquadEnergyRecovery();
            _player.ShowAllEnergyBars();
            _player.CleanAthleteActions();
            
            _opponentPlayer.SquadEnergyRecovery();
            
            if (stateController.matchSettings.PlayerUsesAutomaticActions)
            {
                ExecuteTurnsWithAutomaticActionsOn();
            }
            else
            {
                ExecuteTurnsWithAutomaticActionsOff();
            }
            
            // Note: Wait for player Turn.
            yield return new WaitUntil(() => !playersTurnUnfinished);
            
            ExitState();
        }

        private void ExecuteTurnsWithAutomaticActionsOn()
        {
            BehaviourSelector selector = new BehaviourSelector(_player, _fieldGridController);
            selector.SetAIBehaviours();
            
            // Note: The state machine of the player gets executed
            _player.BeginTurn();
            
            // Note: AI Behaviour
            BehaviourSelector opponentBehaviourSelector = new BehaviourSelector(_opponentPlayer, _fieldGridController);
            _opponentPlayer.ClearTurnActions();
            opponentBehaviourSelector.SetAIBehaviours();
        }
        
        private void ExecuteTurnsWithAutomaticActionsOff()
        {
            if (_player.CurrentTeamRole == TeamRole.KickoffWithPossession || _player.CurrentTeamRole == TeamRole.GoalKick)
            {
                /*
                BehaviourSelector selector = new BehaviourSelector(_player, _fieldGridController);
                selector.SetAIBehaviours();
            */
            }

            // Note: The state machine of the player gets executed
            _player.BeginTurn();
            
            // Note: AI Behaviour
            BehaviourSelector opponentBehaviourSelector = new BehaviourSelector(_opponentPlayer, _fieldGridController);
            _opponentPlayer.ClearTurnActions();
            opponentBehaviourSelector.SetAIBehaviours();
        }
        
        private void PlayerTriesEndTurn()
        {
            playersTurnUnfinished = false;
            stateController.Timer.ClearCountdownsOf(this);
        }
        
        private void ForceEndPlayerTurn()
        {
            playersTurnUnfinished = false;
            //_player.EndTurnAndReset();
        }

        public override void ExitState()
        {
            base.ExitState();
            
            stateController.Logger.Log("Finish Execute State Local Player Turn State");

            _player.EndTurn();
            _opponentPlayer.EndTurn();

            stateController.Logger.Log("Local Player Exit State");

            if (Interrupted)
                return;
            
            stateController.SetState(stateController.InstanceResolution, this);
        }
        
        
        public override void InterruptState()
        {
            base.InterruptState();
            ForceEndPlayerTurn();
        }
    }
}