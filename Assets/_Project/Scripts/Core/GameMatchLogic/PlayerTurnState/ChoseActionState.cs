using System;
using System.Collections.Generic;
using System.Linq;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Attack;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;
using TS._Project.Scripts.Utilities;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState
{
    public class ChoseActionState: TurnState
    {
        private List<AthleteAction> _possibleAthleteActions;
        private AthleteBehaviour _selectedAthlete;
        private List<TileBehaviour> _selectableTiles;

        private IEnergyCostProvider _energyCostProvider;
        private IDebug _debug;

        public ChoseActionState(PlayerTurnStatesController statesController, LocalPlayer player, UIPlayerActionsController uiController) : base(statesController, player, uiController)
        {
            _debug = ServiceLocator.Instance.GetService<IDebug>();
            _energyCostProvider = ServiceLocator.Instance.GetService<IEnergyCostProvider>();

            _possibleAthleteActions = new List<AthleteAction>();
            _selectableTiles = new List<TileBehaviour>();
        }

        public override void EnterState()
        {
            // TODO: Define the possible actions that an athlete can do dependengin on their circunstances.
            _possibleAthleteActions.Clear();
            _selectableTiles.Clear();
            _selectedAthlete = player.GetSelectedAthlete();
            
            var availableAthletes = player.GetAthletesOnThePitch()
                .Where(athlete => athlete.Data.Role != AthleteRole.Goalkeeper && athlete != _selectedAthlete)
                .ToList();

            if (player.CurrentTeamRole == TeamRole.GoalKick)
                availableAthletes.Add(player.GetGoalKeeper());
            
            foreach (var athleteBehaviour in availableAthletes)
                _selectableTiles.Add(athleteBehaviour.CurrentTile);
            
            var currentTeamRole = player.CurrentTeamRole;
            var athleteRole = _selectedAthlete.Data.Role;

            if (_selectedAthlete == null)
            {
                _debug.LogWarning("This state can't be executed without a selected athlete.");
                return;
            }
            
            // Note. So all the buttons are available when builded.
            uiController.EnableAllButtons();

            DefinePossibleActions(currentTeamRole);
            BuildMenu();
            ShowMenu();

            player.OnTileSelected += TileSelected;
        }

        private void TileSelected(TileBehaviour selectedTile)
        {
            if (!_selectableTiles.Contains(selectedTile))
            {
                GoBack();
                return;
            }
            
            player.OnTileSelected -= TileSelected;

            player.SetSelectedAthlete(selectedTile.Athlete);
            statesController.SetState(statesController.ChoseActionState);
        }

        private void DefinePossibleActions(TeamRole currentTeamRole)
        {
            switch (currentTeamRole)
            {
                case TeamRole.Attacker:
                    AddOffensiveActions();
                    break;
                case TeamRole.Defender:
                    AddDefensiveActions();
                    break;
                case TeamRole.GoalKick:
                    AddOffensiveActions();
                    break;
                case TeamRole.KickoffWithPossession:
                    AddKickOffWithPossessionActions();
                    break;
                case TeamRole.KickoffWithoutPossession:
                    AddKickoffWithoutPossessionActions();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void AddOffensiveActions()
        {
            if (_selectedAthlete.HasTheBall && _selectedAthlete.Data.Role == AthleteRole.Goalkeeper)
            {
                AddAction(new LongPass());
                AddAction(new LowPass());
                return;
            }
            
            if (_selectedAthlete.HasTheBall)
            {
                AddAction(new Shoot());
                AddAction(new LongPass());
                AddAction(new LowPass());
                AddAction(new MoveAthleteWithBall());
                AddAction(new KeepPosition());
                
                //DefineIfAddingSpecialActions();

                return;
            }

            AddAction(new KeepPosition());
            AddAction(new MoveAthlete());
        }

        private void DefineIfAddingSpecialActions()
        {
            bool anyAthleteOnArea = player.GetAthletesOnThePitch().Any(athlete =>
                Vector2.Distance(athlete.CurrentTile.Coords, player.GetOpponentGoal().Goalkeeper.CurrentTile.Coords) <= 3);

            bool isEnableToCross = player.IsEnableToCross(_selectedAthlete); //TODO: Change to a proper name is on area or something.
            bool isEnableToAssist = player.IsEnableToAssist(_selectedAthlete);

            if (isEnableToCross && anyAthleteOnArea)
                AddAction(new CrossPass());

            if (isEnableToCross && anyAthleteOnArea)
                AddAction(new Assist());
        }

        private void AddDefensiveActions()
        {
            AddAction(new Tackle());
            AddAction(new MoveAthlete());
            AddAction(new KeepPosition());
            AddAction(new Mark());
        }

        private void AddKickOffWithPossessionActions()
        {
            if (_selectedAthlete.HasTheBall)
            {
                AddAction(new LowPass());
                return;
            }

            AddAction(new KeepPosition());
            AddAction(new MoveAthlete());
        }

        private void AddKickoffWithoutPossessionActions()
        {
            AddAction(new NullAthleteAction());
            AddAction(new MoveAthlete());
        }

        private void AddAction(AthleteAction action)
        {
            action.athletePerforming = _selectedAthlete; // TODO: it's horrible utterly horrible and fascinating
            
            if (action is KeepPosition && !action.athletePerforming.ActionAssignedThisTurn)
                return;
            
            _possibleAthleteActions.Add(action);

            if (action is MoveAthlete || action is MoveAthleteWithBall)
                return;

            
            if (!_energyCostProvider.IsEnergyEnoughNow(action))
            {
                uiController.DisableButton(action);
            }
        }
        
        private void BuildMenu()
        {
            var actionMenuBuilder = uiController.BuildMenu();

            foreach (var athleteAction in _possibleAthleteActions)
            {
                switch (athleteAction)
                {
                    case LongPass:
                        actionMenuBuilder.WithLongPass().OnActionSelected += LongPassSelected;
                        break;
                    case LowPass:
                        actionMenuBuilder.WithShortPass().OnActionSelected += ShortPassSelected;
                        break;
                    case MoveAthlete:
                        actionMenuBuilder.WithMove().OnActionSelected += MoveSelected;
                        break;
                    case MoveAthleteWithBall:
                        actionMenuBuilder.WithMoveWithBall().OnActionSelected += MoveWithBallSelected;
                        break;
                    case Shoot:
                        actionMenuBuilder.WithShoot().OnActionSelected += ShootSelected;
                        break;
                    case Tackle:
                        actionMenuBuilder.WithTackle().OnActionSelected += TackleSelected;
                        break;
                    case KeepPosition:
                        actionMenuBuilder.WithKeepPosition().OnActionSelected += KeepPositionSelected;
                        break;
                    case Mark:
                        //TODO: Mark Removed. Here to re-integrate it
                        //actionMenuBuilder.WithMarkPosition().OnActionSelected += MarkSelected;
                        break;
                    case CrossPass:
                        actionMenuBuilder.WithCross().OnActionSelected += CrossSelected;
                        break;
                    case Assist:
                        actionMenuBuilder.WithAssist().OnActionSelected += AssistSelected;
                        break;
                    case NullAthleteAction:
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(athleteAction));
                }
            }
        }

        private void ShowMenu()
        {
            uiController.ShowMenu(player.GetSelectedAthlete());
        }
        
        private void TackleSelected()
        {
            var desiredAction =  new Tackle(player, _selectedAthlete, null);
            if (!_energyCostProvider.IsEnergyEnoughNow(desiredAction))
            {
                uiController.ShowInsufficientEnergyText(desiredAction);
                return;
            }
            
            statesController.SetState(statesController.TackleActionState);
        }

        private void KeepPositionSelected()
        {
            statesController.SetState(statesController.KeepPositionActionState);
        }
        
        private void MarkSelected()
        {
            var desiredAction =  new Mark(player, _selectedAthlete, null);
            if (!_energyCostProvider.IsEnergyEnoughNow(desiredAction))
            {
                uiController.ShowInsufficientEnergyText(desiredAction);
                return;
            }
            
            statesController.SetState(statesController.MarkActionState);
        }
        
        private void ShootSelected()
        {
            var desiredAction =  new Shoot(player, _selectedAthlete);
            if (!_energyCostProvider.IsEnergyEnoughNow(desiredAction))
            {
                uiController.ShowInsufficientEnergyText(desiredAction);
                return;
            }
            
            statesController.SetState(statesController.ShootActionState);
        }

        private void MoveWithBallSelected()
        {
            statesController.SetState(statesController.MoveAthleteWithBallActionState);
        }

        private void MoveSelected()
        {
            //TODO: Add simple move
            statesController.SetState(statesController.MoveAthleteActionState);
        }

        private void ShortPassSelected()
        {
            if (player.CurrentTeamRole == TeamRole.KickoffWithPossession)
            {
                statesController.SetState(statesController.InitialPassActionState);
                return;
            }
            
            var desiredAction =  new LowPass(player, _selectedAthlete, null);
            if (!_energyCostProvider.IsEnergyEnoughNow(desiredAction))
            {
                uiController.ShowInsufficientEnergyText(desiredAction);
                return;
            }
            
            statesController.SetState(statesController.LowPassActionState);
        }

        private void LongPassSelected()
        {
            var desiredAction =  new LongPass(player, _selectedAthlete, null);
            if (!_energyCostProvider.IsEnergyEnoughNow(desiredAction))
            {
                uiController.ShowInsufficientEnergyText(desiredAction);
                return;
            }
            
            statesController.SetState(statesController.LongPassActionState);
        }

        private void CrossSelected()
        {
            statesController.SetState(statesController.CrossActionState);
        }
        
        private void AssistSelected()
        {
            statesController.SetState(statesController.AssistActionState);
        }

        public override void GoBack()
        {
            statesController.SetState(statesController.ChoseAthleteState);
        }
        
        public override void ExitState()
        {
            player.ClearTileSelectedCallbacks();
            uiController.HideMenu();
        }
    }
}