using System.Collections.Generic;
using System.Linq;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.OverlayGrid;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;
using TS._Project.Scripts.Core.UI;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Special
{
    [System.Serializable]
    public class InitialPassActionState: TurnState
    {
        private IOverlayGrid _overlayGrid;
        private IArrowPointerManager _arrowPointerManager;
        private List<TileBehaviour> _selectableTiles;
        private TileBehaviour _selectedTile;
        private IGridMaskOutline _gridMaskOutline;

        public InitialPassActionState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
            
        }

        public override void EnterState()
        {
            _overlayGrid = ServiceLocator.Instance.GetService<IOverlayGrid>();
            _arrowPointerManager = ServiceLocator.Instance.GetService<IArrowPointerManager>();
            _selectableTiles = new List<TileBehaviour>();
            _gridMaskOutline = ServiceLocator.Instance.GetService<IGridMaskOutline>();

            var rangeTiles = player.GetTilesWithingRange(player.GetSelectedAthlete().CurrentTile.Coords, 5f);
            _gridMaskOutline.Show(rangeTiles);

            _selectableTiles = rangeTiles.Where(t => t.IsOccupied && t.Athlete.Owner == player).ToList();

            rangeTiles.RemoveAll(t  => _selectableTiles.Contains(t));
            
            _overlayGrid.ShowTiles(_selectableTiles, TileStatus.Selectable);

            player.OnTileSelected += TileSelected;
        }

        private void TileSelected(TileBehaviour selectedTile)
        {
            if (!_selectableTiles.Contains(selectedTile))
            {
                statesController.SetState(statesController.BeginTurnState);
                return;
            }

            _selectedTile = selectedTile;
            _overlayGrid.HighlightTileAt(_selectedTile.Coords);
            uiController.ShowConfirmActionsMenu(_selectedTile.WorldPosition);

            var newPassingAction = new InitialPass(player, player.GetSelectedAthlete(),
                _selectedTile.Athlete);
            _arrowPointerManager.ProcessAction(newPassingAction);
        }

        public override void Confirm()
        {
            var newPassingAction = new InitialPass(player, player.GetSelectedAthlete(),
                _selectedTile.Athlete);
            
            player.AddTurnAction(newPassingAction);
            statesController.SetState(statesController.BeginTurnState);
        }

        public override void Cancel()
        {
            statesController.SetState(statesController.BeginTurnState);
        }
        
        public override void GoBack()
        {
            statesController.SetState(statesController.BeginTurnState);
        }
        
        public override void ExitState()
        {
            uiController.HideConfirmActionsMenu();
            
            _overlayGrid.HideAll();
            _gridMaskOutline.Hide();

            player.ClearTileSelectedCallbacks();
        }
    }
}