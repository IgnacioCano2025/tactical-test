using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.GameMatchLogic;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.Grid.Shapes;
using TS._Project.Scripts.Core.GameMatchLogic.PathSystem;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;
using TS._Project.Scripts.Core.Inputs;
using TS._Project.Scripts.Core.UI;
using TS._Project.Scripts.SelectionSystem;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;
using UnityEngine.UI;
using Logger = TS._Project.Scripts.Utilities.Logger;

namespace TS._Project.Scripts.Core
{
    public enum TeamRole
    {
        Attacker,
        Defender,
        GoalKick,
        KickoffWithPossession,
        KickoffWithoutPossession
    }

    public enum FieldSide
    {
        Left,
        Right
    }
    
    public interface IPlayer
    {
        public FieldSide CurrentFieldSide { get; set; }
    }
    
    public class LocalPlayer: MonoBehaviour, IPlayer
    {
        [Header("Dependencies")]
        [SerializeField] private SquadManager squadManager;
        [SerializeField] private PlayerTurnStatesController turnStatesController;
        [SerializeField] private Logger debug;
        [SerializeField] private UIPlayerActionsController uiController;
        [SerializeField] private UiArrowPointerManager arrowPointerManager;
        [SerializeField] private bool hideArrowPointers;
        [SerializeField] private SimpleWaypointsPath pitchEntrancePathLeft;
        [SerializeField] private SimpleWaypointsPath pitchEntrancePathRight;
        [ShowInInspector] public TeamRole CurrentTeamRole { get; set; }
        
        public event Action<TileBehaviour> OnTileSelected;
        public event Action<AthleteBehaviour> OnAthleteSelected;
        public event Action<AthleteBehaviour> OnAthleteDeselected;
        public event Action OnGoBackCommand;
        public event Action OnAnySelection;
        public event Action OnTryEndTurn;
        
        //TODO: Remove after
        public bool IsVisitant;
        
        public FieldSide CurrentFieldSide { get; set; }
        
        private IInputProvider _inputProvider;
        private ISelector _selector;
        private ISelectable _currentSelection;
        private List<ISelectable> _currentSelections; // TODO: TBD
        private GameMatchController _gameMatchController;
        private FieldGridController _fieldGridController;

        private AthleteBehaviour _previousSelectedAthlete;
        private AthleteBehaviour _selectedAthlete;
        private AthleteBehaviour SelectedAthlete
        {
            get => _selectedAthlete;
            set
            {
                _previousSelectedAthlete = _selectedAthlete;
                
                _selectedAthlete = value;
                if (_selectedAthlete == null)
                {
                    OnAthleteDeselected?.Invoke(_previousSelectedAthlete);
                    return;
                }
                if (_selectedAthlete != null)
                    OnAthleteSelected?.Invoke(_selectedAthlete);
            }
        }
        
        private AthleteActionsInfo _myActions;
        
        [ShowInInspector]
        private bool IsMyTurn { get; set; }
        private bool _cantTryToEndTurn;

        public void Initialize(GameMatchController gameMatchController)
        {
            _inputProvider = ServiceLocator.Instance.GetService<IInputProvider>();
            _selector = ServiceLocator.Instance.GetService<ISelector>();;
            
            _gameMatchController = gameMatchController;

            if (uiController != null)
                uiController.Initialize();
            
            turnStatesController.Initialize(this, uiController, debug);
            squadManager.Init(this);
            
            //TODO: We need to unsubscribe all this.
            _inputProvider.OnTouchPerformed += TouchPerformed;
            _inputProvider.OnRightClickPerformed += RightClickPerformed;
            _inputProvider.OnQPressed += TryEndTurnCommandPerformed;

            SetDefaultActionsInfo();
            _cantTryToEndTurn = true;
            
            debug.Log("Player Initialized");
        }

        private void OnDisable()
        {
            _inputProvider.OnTouchPerformed -= TouchPerformed;
            _inputProvider.OnRightClickPerformed -= RightClickPerformed;
            _inputProvider.OnQPressed -= TryEndTurnCommandPerformed;
        }

        public void BeginTurn()
        {
            foreach (var athlete in GetAthletesOnThePitch())
                athlete.PerformedLastTurn = false;
            
            IsMyTurn = true;
            turnStatesController.BeginPlayerTurn();
        }

        public void EndTurn()
        {
            IsMyTurn = false;
            turnStatesController.EndPlayerTurn();
            SetSelectedAthlete(null);
            ClearTileSelectedCallbacks();
            
            arrowPointerManager.HideAll();

            AddInitialActionIfNeeded();
        }

        private void AddInitialActionIfNeeded()
        {
            if (CurrentTeamRole != TeamRole.KickoffWithPossession) return;
            
            var athlete = GetAthleteWithTheBall();
            if (_myActions.Actions.Any(t => t.athletePerforming == athlete))
                return;

            var newLowPassAction = new InitialPass(this, athlete, GetAthletesOnThePitch()
                .FirstOrDefault(t => t.Data.Role != AthleteRole.Goalkeeper 
                                           && athlete.Data.Id != t.Data.Id));
            
            AddTurnAction(newLowPassAction);            
        }

        public void EndTurnAndReset()
        {
            ClearTileSelectedCallbacks();
            ClearTurnActions();
            arrowPointerManager.HideAll();
        }
        
        public void AddTurnAction(AthleteAction newAction)
        {
            ReplaceMoveActionIfNeeded(newAction);
            
            _myActions.AddAction(newAction);
            
            newAction.athletePerforming.ActionAssignedThisTurn = true;
            
            if (hideArrowPointers)
                return;
            
            arrowPointerManager.ProcessAction(newAction);
        }

        private void ReplaceMoveActionIfNeeded(AthleteAction newAction)
        {
            if (newAction is not (MoveAthlete or MoveAthleteWithBall))
                return;

            TileBehaviour newActionTile = null;
            
            if (newAction is MoveAthlete athlete)
                newActionTile = athlete.tileToMoveOn;
            if (newAction is MoveAthleteWithBall athleteWithBall)
                newActionTile = athleteWithBall.tileToMoveOn;
            
            var allMovementActions = _myActions.GetActionsOfType<MoveAthlete>();
            var allMovementWithBallActions = _myActions.GetActionsOfType<MoveAthleteWithBall>();

            foreach (var movementAction in allMovementActions)
            {
                if (movementAction.tileToMoveOn != newActionTile) continue;
                
                var newKeepPositionAction =
                    new KeepPosition(movementAction.player, movementAction.athletePerforming);
                _myActions.RemoveAthleteAction(movementAction.athletePerforming);
                _myActions.AddAction(newKeepPositionAction);
                    
                movementAction.athletePerforming.ActionAssignedThisTurn = false;
            
                if (hideArrowPointers)
                    return;
            
                arrowPointerManager.ProcessAction(newKeepPositionAction);
            }

            foreach (var movementAction in allMovementWithBallActions)
            {
                if (movementAction.tileToMoveOn != newActionTile) continue;
                var newKeepPositionAction =
                    new KeepPosition(movementAction.player, movementAction.athletePerforming);
                _myActions.RemoveAthleteAction(movementAction.athletePerforming);
                _myActions.AddAction(newKeepPositionAction);
                    
                movementAction.athletePerforming.ActionAssignedThisTurn = false;
            
                if (hideArrowPointers)
                    return;
            
                arrowPointerManager.ProcessAction(newKeepPositionAction);
            }
        }

        public void ClearAthleteAction(AthleteBehaviour athlete)
        {
            _myActions.RemoveAthleteAction(athlete);
            arrowPointerManager.ProcessAction(new KeepPosition(this, athlete));
        }
        
        private void SetDefaultActionsInfo()
        {
            _myActions = new AthleteActionsInfo(this, new List<AthleteAction>()
                { new NullAthleteAction() }
            );
        }
        
        // TODO: This is the same as using SetDefaultActionsInfo.
        public void ClearTurnActions()
        {
            SetDefaultActionsInfo();
        }
        
        public Dictionary<AthleteBehaviour, Vector2Int> GetLeftFormation()
        {
            return squadManager.GetLeftFormation();
        }
        
        public Dictionary<AthleteBehaviour, Vector2Int> GetRightFormation()
        {
            return squadManager.GetRightFormation();
        }
        
        public AthleteBehaviour GetSelectedAthlete()
        {
            return SelectedAthlete != null ? SelectedAthlete : null;
        }
        
        public AthleteBehaviour GetKickoffAthlete()
        {
            return squadManager.GetKickoffAthlete();
        }

        public void SetSelectedAthlete(AthleteBehaviour athlete)
        {
            if (SelectedAthlete != null)
                SelectedAthlete.IsSelected = false;
                        
            SelectedAthlete = athlete;

            if (athlete != null)
                SelectedAthlete.IsSelected = true;
        }

        public AthleteBehaviour GetAthleteWithTheBall()
        {
            return squadManager.GetAthleteWithTheBall();
        }
        
        private void TouchPerformed(Vector2 touchPosition)
        {
            if (!IsMyTurn) return;

            debug.Log("Touch or Click Performed");

            if (uiController.IsPointerOverUIElement(touchPosition))
            {
                debug.LogWarning("Touch Over UI Element");
                return;
            }
            
            _selector.TrySelection(touchPosition, out _currentSelection);
            //_selector.TrySelection(touchPosition, out _currentSelections);
            
            OnAnySelection?.Invoke(); // Note: Could be a null selection

            if (_currentSelection is TileBehaviour selectedTile)
            {
                OnTileSelected?.Invoke(selectedTile);
                return;
            }
        }

        private void RightClickPerformed()
        {
            if (!IsMyTurn) return;

            OnGoBackCommand?.Invoke();
        }

        public void TryEndTurnCommandPerformed()
        {
            if (!IsMyTurn) return;

            if (!_cantTryToEndTurn) return;
            
            OnTryEndTurn?.Invoke();
            StartCoroutine(TryEndTurnCommandCooldown());
        }

        private IEnumerator TryEndTurnCommandCooldown()
        {
            float elapsedTime = 0;
            _cantTryToEndTurn = false;
            
            while (elapsedTime <= 5)
            {
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            _cantTryToEndTurn = true;
        }
        
        public List<TileBehaviour> GetTilesAroundInShape(TileBehaviour center, int radius, IGridShape gridShape)
        {
            // TODO: We assuming that the current selected athlete is not null and also is the one with the ball.
            return _gameMatchController.GetTilesAroundInShape(SelectedAthlete.CurrentTile, radius, gridShape);
        }
        
        public List<TileBehaviour> GetTilesAroundSelectedAthlete(int radius)
        {
            // TODO: We assuming that the current selected athlete is not null and also is the one with the ball.
            return _gameMatchController.GetTilesAround(SelectedAthlete.CurrentTile, radius);
        }

        public List<TileBehaviour> GetSelectedAthleteMovementRange(int radius)
        {
            return _gameMatchController.GetRangeTiles(SelectedAthlete.CurrentTile, radius);
        }
        
        public AthleteBehaviour GetGoalKeeper()
        {
            return squadManager.GetAthletesOnTheField()
                .FirstOrDefault(athlete => athlete.Data.Role == AthleteRole.Goalkeeper);
        }

        public GoalBehaviour GetOpponentGoal()
        {
            return _gameMatchController.GetOpponentGoal(this);
        }

        public List<AthleteBehaviour> GetOpponentAthletes()
        {
            return _gameMatchController.GetOpponent(this).GetAthletesOnThePitch();
        }
        
        public List<AthleteBehaviour> GetAthletesOnThePitch()
        {
            return squadManager.GetAthletesOnTheField();
        }
        
        public AthleteActionsInfo GetTurnActions()
        {
            return _myActions;
        }

        public void ClearTileSelectedCallbacks()
        {
            OnTileSelected = null;
        }

        public bool IsEnableToCross(AthleteBehaviour athlete)
        {
            return _gameMatchController.IsEnableToCross(athlete);
        }

        public bool IsEnableToAssist(AthleteBehaviour athlete)
        {
            return _gameMatchController.IsEnableToAssist(athlete);
        }

        public List<TileBehaviour> GetTilesAt(List<Vector2Int> rangeTilesCoords)
        {
            return _gameMatchController.GetTilesAt(rangeTilesCoords);
        }

        public List<TileBehaviour> GetTilesWithingRange(Vector2Int center, float range)
        {
            return _gameMatchController.GetTilesWithingRange(center, range);
        }

        public void SquadEnergyRecovery()
        {
            foreach (var athlete in GetAthletesOnThePitch())
            {
                athlete.CurrentEnergy += athlete.PerformedLastTurn
                    ? athlete.Data.EnergyRecovery
                    : athlete.Data.EnergyRecovery * 2;
            }
        }

        public void ShowAllEnergyBars()
        {
            foreach (var athlete in GetAthletesOnThePitch())
                athlete.ShowEnergyBar();
        }
        public void HideAllEnergyBars()
        {
            foreach (var athlete in GetAthletesOnThePitch())
                athlete.HideEnergyBar();
        }

        public void HideAllPreviewEnergyBars()
        {
            foreach (var athlete in GetAthletesOnThePitch())
                athlete.HidePreviewEnergyBar();
        }

        public void CleanAthleteActions()
        {
            foreach (var athlete in GetAthletesOnThePitch())
                athlete.ActionAssignedThisTurn = false;
        }

        public async Task MoveAthletesToPitchPositions()
        {
            var tasks = new List<Task>();
            
            foreach (var athlete in GetAthletesOnThePitch())
            {
                await Task.Delay(500);
                tasks.Add(MoveToFinalDestination(athlete));
            }

            async Task MoveToFinalDestination(AthleteBehaviour athlete)
            {
                switch (CurrentFieldSide)
                {
                    case FieldSide.Left:
                        await athlete.FollowPath(pitchEntrancePathLeft);
                        break;
                    case FieldSide.Right:
                        await athlete.FollowPath(pitchEntrancePathRight);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
                await athlete.MoveTo(athlete.CurrentTile);
            }
            
            await Task.WhenAll(tasks);
        }

        public void SetAthletesFacingDirection(AthleteFacingDirection direction)
        {
            foreach (var athlete in GetAthletesOnThePitch())
                athlete.FacingDirection = direction;
        }

        public void ResetRoots()
        {
            foreach (var athlete in GetAthletesOnThePitch())
                athlete.ResetRoot();
        }
    }
}