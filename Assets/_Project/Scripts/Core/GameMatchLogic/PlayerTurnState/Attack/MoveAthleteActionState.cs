using System.Collections.Generic;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.OverlayGrid;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;
using TS._Project.Scripts.Core.UI;
using TS._Project.Scripts.Utilities.Dependencies;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Attack
{
    [System.Serializable]
    public class MoveAthleteActionState : TurnState
    {
        private List<TileBehaviour> _selectableTiles;
        private TileBehaviour _selectedTile;
        private IOverlayGrid _overlayGrid;
        private IArrowPointerManager _arrowPointerManager;
        private IGridMaskOutline _gridMaskOutline;

        private int _moveRangeInUse;
        
        public MoveAthleteActionState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
        }

        public override void EnterState()
        {
            //TODO: We should catch this services just once, when the state is builded :D
            _overlayGrid = ServiceLocator.Instance.GetService<IOverlayGrid>();
            _arrowPointerManager = ServiceLocator.Instance.GetService<IArrowPointerManager>();
            _gridMaskOutline = ServiceLocator.Instance.GetService<IGridMaskOutline>();

            var selectedAthlete = player.GetSelectedAthlete();
            
            _moveRangeInUse = 0;
            
            _selectableTiles = selectedAthlete.CurrentEnergy switch
            {
                >= 3 => player.GetTilesAroundSelectedAthlete(3), 
                >= 2 => player.GetTilesAroundSelectedAthlete(2),
                >= 1 => player.GetTilesAroundSelectedAthlete(1),
                _ => _selectableTiles
            };
            
            _selectableTiles.RemoveAll(tile => tile.IsOccupied);
            _overlayGrid.ShowTiles(_selectableTiles, TileStatus.Selectable);

            var rangeTiles = player.GetTilesAroundSelectedAthlete(3);
            rangeTiles.RemoveAll(t => _selectableTiles.Contains(t));
            _overlayGrid.ShowTiles(rangeTiles, TileStatus.NonSelectable);
            
            _gridMaskOutline.Show(player.GetSelectedAthleteMovementRange(3));
            
            player.OnTileSelected += TileSelected;
        }

        private void TileSelected(TileBehaviour selectedTile)
        {
            if (!_selectableTiles.Contains(selectedTile))
            {
                player.ClearAthleteAction(player.GetSelectedAthlete());
                statesController.SetState(statesController.ChoseAthleteState);
                return;
            }

            _selectedTile = selectedTile;
            _overlayGrid.HighlightTileAt(_selectedTile.Coords);
            uiController.ShowConfirmActionsMenu(_selectedTile.WorldPosition);
            
            var newMoveAction = new MoveAthlete(player, player.GetSelectedAthlete(),
                _selectedTile);
            
            var energyCost = energyCostProvider.GetCostOf(newMoveAction);
            player.GetSelectedAthlete().ShowEnergyCostPreview(energyCost);
            
            _arrowPointerManager.ProcessAction(newMoveAction);
        }

        public override void Confirm()
        {
            var newMoveAction = new MoveAthlete(player, player.GetSelectedAthlete(),
                _selectedTile);
            
            player.AddTurnAction(newMoveAction);
            statesController.SetState(statesController.BeginTurnState);
        }

        public override void Cancel()
        {
            player.ClearAthleteAction(player.GetSelectedAthlete());
            statesController.SetState(statesController.BeginTurnState);
        }
        
        public override void GoBack()
        {
            player.ClearAthleteAction(player.GetSelectedAthlete());
            statesController.SetState(statesController.ChoseActionState);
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