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

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Attack
{
    [System.Serializable]
    public class LowPassActionState : TurnState
    {
        private IOverlayGrid _overlayGrid;
        private IArrowPointerManager _arrowPointerManager;
        private List<TileBehaviour> _selectableTiles;
        private TileBehaviour _selectedTile;
        private IGridMaskOutline _gridMaskOutline;

        //private bool _isTryingToAssist;
        
        public LowPassActionState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
            
        }

        public override void EnterState()
        {
            _overlayGrid = ServiceLocator.Instance.GetService<IOverlayGrid>();
            _arrowPointerManager = ServiceLocator.Instance.GetService<IArrowPointerManager>();
            _selectableTiles = new List<TileBehaviour>();
            //_isTryingToAssist = DefineIfAddingSpecialActions(player.GetSelectedAthlete());
            _gridMaskOutline = ServiceLocator.Instance.GetService<IGridMaskOutline>();

            var rangeTiles = player.GetTilesWithingRange(player.GetSelectedAthlete().CurrentTile.Coords, 3.6f);
            _gridMaskOutline.Show(rangeTiles);

            _selectableTiles = rangeTiles.Where(t => t.IsOccupied && t.Athlete.Owner == player).ToList();

            rangeTiles.RemoveAll(t  => _selectableTiles.Contains(t));
            
            _overlayGrid.ShowTiles(rangeTiles, TileStatus.NonSelectable);
            _overlayGrid.ShowTiles(_selectableTiles, TileStatus.Selectable);

            //_overlayGrid.ShowTiles(_selectableTiles);
            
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

            /*
            if (_isTryingToAssist)
            {
                // Note: Show the arrow pointer
                var newAssistAction = new Assist(player, player.GetSelectedAthlete(),
                    _selectedTile.Athlete);
                _arrowPointerManager.ProcessAction(newAssistAction);
            
                uiController.ShowConfirmActionsMenu(_selectedTile.WorldPosition);
                return;
            }
            */
            
            var newPassingAction = new LowPass(player, player.GetSelectedAthlete(),
                _selectedTile.Athlete);
            
            var energyCost = energyCostProvider.GetCostOf(newPassingAction);
            player.GetSelectedAthlete().ShowEnergyCostPreview(energyCost);
            
            _arrowPointerManager.ProcessAction(newPassingAction);
        }

        public override void Confirm()
        {
            /*
            if (_isTryingToAssist)
            {
                var newAssistAction = new Assist(player, player.GetSelectedAthlete(),
                    _selectedTile.Athlete);
            
                player.AddTurnAction(newAssistAction);
                statesController.SetState(statesController.BeginTurnState);
                return;
            }
            */
            
            var newPassingAction = new LowPass(player, player.GetSelectedAthlete(),
                _selectedTile.Athlete);
            
            player.AddTurnAction(newPassingAction);
            statesController.SetState(statesController.BeginTurnState);
        }

        /*
        private bool DefineIfAddingSpecialActions(AthleteBehaviour selectedAthlete)
        {
            bool anyAthleteOnArea = player.GetAthletesOnThePitch().Any(athlete =>
                Vector2.Distance(athlete.CurrentTile.Coords, player.GetOpponentGoal().Goalkeeper.CurrentTile.Coords) <= 3);

            bool isEnableToAssist = player.IsEnableToAssist(selectedAthlete);

            if (isEnableToAssist && anyAthleteOnArea)
                return true;

            return false;
        }*/
        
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