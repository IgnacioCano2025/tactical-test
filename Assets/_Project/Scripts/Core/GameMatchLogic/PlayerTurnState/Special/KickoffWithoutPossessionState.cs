using System.Collections.Generic;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.OverlayGrid;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Special
{
    
    [System.Serializable]
    public class KickoffWithoutPossessionState : TurnState
    {
        private IOverlayGrid _overlayGrid;
        private List<TileBehaviour> _selectableTiles;
        private TileBehaviour _selectedTile;
        
        public KickoffWithoutPossessionState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
        }

        public override void EnterState()
        {
            var nullAction = new NullAthleteAction();
            
            player.AddTurnAction(nullAction);     
          
            statesController.SetState(statesController.WaitingForEndOfTurnState);
        }

        public override void ExitState()
        {
            player.ClearTileSelectedCallbacks();
        }
    }
    
}