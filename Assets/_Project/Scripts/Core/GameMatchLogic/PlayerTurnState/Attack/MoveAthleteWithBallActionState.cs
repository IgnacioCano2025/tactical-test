using System.Collections.Generic;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.OverlayGrid;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;
using TS._Project.Scripts.Core.UI;
using TS._Project.Scripts.Utilities.Dependencies;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Attack
{
    [System.Serializable]
    public class MoveAthleteWithBallActionState : TurnState
    {
        private List<TileBehaviour> _selectableTiles;
        private TileBehaviour _selectedTile;
        private AthleteBehaviour _selectedAthlete;
        private IOverlayGrid _overlayGrid;
        private IArrowPointerManager _arrowPointerManager;
        private IGridMaskOutline _gridMaskOutline;
        
        private AthleteAction _previousAction;
        
        private int _movementEnergyCost;
        
        public MoveAthleteWithBallActionState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
            _selectableTiles = new List<TileBehaviour>();
        }

        public override void EnterState()
        {
            _overlayGrid = ServiceLocator.Instance.GetService<IOverlayGrid>();
            _arrowPointerManager = ServiceLocator.Instance.GetService<IArrowPointerManager>();
            _gridMaskOutline = ServiceLocator.Instance.GetService<IGridMaskOutline>();
            
            _selectedAthlete = player.GetSelectedAthlete();

            _selectableTiles.Clear();
            _movementEnergyCost = 0;

            _selectableTiles = _selectedAthlete.CurrentEnergy switch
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

            var newMoveAction = new MoveAthleteWithBall(player, _selectedAthlete,
                _selectedTile);
            _movementEnergyCost = energyCostProvider.GetCostOf(newMoveAction);

            _selectedAthlete.ShowEnergyCostPreview(_movementEnergyCost);
            
            _arrowPointerManager.ProcessAction(newMoveAction);
        }

        public override void ExitState()
        {
            uiController.HideConfirmActionsMenu();

            _overlayGrid.HideAll();
            _gridMaskOutline.Hide();
            player.ClearTileSelectedCallbacks();
        }

        public override void Confirm()
        {
            var newMoveAction = new MoveAthleteWithBall(player, _selectedAthlete,
                _selectedTile, _movementEnergyCost);
            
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
    }
}