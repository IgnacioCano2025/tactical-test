using System.Collections;
using TS._Project.Scripts.Core.GameMatchLogic.BehaviourSeleccion;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.MatchState.States
{
    public class OpponentPlayerTurnState : MatchState
    {
        private bool playersTurnUnfinished;
        private LocalPlayer _player;
        private FieldGridController _fieldGridController;
        
        public OpponentPlayerTurnState(MatchStateController stateController, LocalPlayer player, FieldGridController fieldGridController) : base(stateController)
        {
            _player = player;
            _fieldGridController = fieldGridController;
        }

        public override IEnumerator ExecuteState()
        {
            stateController.Logger.Log("Execute Opponent Local Player Turn State");

            playersTurnUnfinished = true;
            
            if (_player.CurrentTeamRole == TeamRole.KickoffWithPossession || _player.CurrentTeamRole == TeamRole.KickoffWithoutPossession)
            {
                Debug.LogWarning("Initial Opponent Timer");

                stateController.Timer.SubscribeNewCountdown(
                    stateController.MatchStateSettings.FirstInstanceDurationInSeconds,
                    () => playersTurnUnfinished = false, this);
            }
            else
            {
                Debug.LogWarning("Normal Opponent Timer");

                stateController.Timer.SubscribeNewCountdown(
                    stateController.MatchStateSettings.PlayerTurnDurationInSeconds,
                    () => playersTurnUnfinished = false, this);
            }

            // Note: The state machine of the player gets executed

            BehaviourSelector selector = new BehaviourSelector(_player, _fieldGridController);
            
            _player.ClearTurnActions();
            selector.SetAIBehaviours();
            _player.BeginTurn();

            // Note: Wait for Opponent Player and Local Player action execution.
            
            yield return new WaitUntil(() => !playersTurnUnfinished);
            
            ExitState();
        }

        private void ForceEndPlayerTurn()
        {
            playersTurnUnfinished = false;
            _player.EndTurnAndReset();
        }

        public override void ExitState()
        {
            base.ExitState();
            
            stateController.Logger.Log("Finish Execute State Opponent Local Player Turn State");

            _player.EndTurn();
            
            stateController.Logger.Log("Opponent Local Player Exit State");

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