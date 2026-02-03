using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Attack;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Defense;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.Special;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions;
using UnityEngine;
using Logger = TS._Project.Scripts.Utilities.Logger;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState
{
    public class PlayerTurnStatesController: MonoBehaviour
    {
        private LocalPlayer _player;
        private UIPlayerActionsController _uiController;
        
        // TODO: Refactor all this to be just instance of TurnState and use the polymorphic property of them.
        
        public BeginTurnState BeginTurnState { get; private set; }
        public ChoseAthleteState ChoseAthleteState { get; private set; }
        public ChoseActionState ChoseActionState { get; private set; }
        public WaitingForEndOfTurnState WaitingForEndOfTurnState { get; private set; }
        
        public KickoffWithPossessionState KickoffWithPossessionState { get; private set; } 
        public KickoffWithoutPossessionState KickoffWithoutPossessionState { get; private set; } 
        public InitialPassActionState InitialPassActionState { get; private set; }
        public CrossPassActionState CrossActionState { get; private set; }
        public AssistActionState AssistActionState { get; private set; }
        
        // Action States
        public MoveAthleteWithBallActionState MoveAthleteWithBallActionState { get; private set; }
        public MoveAthleteActionState MoveAthleteActionState { get; private set; }
        public LowPassActionState LowPassActionState { get; private set; } //TODO: Refactor to Shortpass
        public LongPassActionState LongPassActionState { get; private set; }
        public ShootActionState ShootActionState { get; private set; }
        public MarkAthleteActionState MarkAthleteActionState { get; private set; }
        public BringSecondMarkActionState BringSecondMarkActionState { get; private set; }
        public TackleActionState TackleActionState { get; private set; }
        public KeepPositionActionState KeepPositionActionState { get; private set; }
        public MarkActionState MarkActionState { get; private set; }

        
        private TurnState _currentState;
        private Logger _debug;
        
        public void Initialize(LocalPlayer player, UIPlayerActionsController uiController, Logger debug)
        {
            _player = player;
            _debug = debug;
                
            if (uiController != null)
            {
                _uiController = uiController;
                _uiController.GetConfirmButton().OnActionSelected += ConfirmAction;
                _uiController.GetCancelButton().OnActionSelected += CancelAction;
            }
            
            _player.OnGoBackCommand += BackAction;
            
            BeginTurnState = new BeginTurnState(this, _player, _uiController);
            ChoseAthleteState = new ChoseAthleteState(this, _player, _uiController);
            ChoseActionState = new ChoseActionState(this, _player, _uiController);

            WaitingForEndOfTurnState = new WaitingForEndOfTurnState(this, _player, _uiController);

            KickoffWithPossessionState = new KickoffWithPossessionState(this, _player, _uiController);
            KickoffWithoutPossessionState = new KickoffWithoutPossessionState(this, _player, _uiController);
            InitialPassActionState = new InitialPassActionState(this, _player , _uiController);
            CrossActionState = new CrossPassActionState(this, _player, _uiController);
            AssistActionState = new AssistActionState(this, _player, _uiController);
            
            MoveAthleteWithBallActionState = new MoveAthleteWithBallActionState(this, _player, _uiController);
            MoveAthleteActionState = new MoveAthleteActionState(this, _player, _uiController);
            LowPassActionState = new LowPassActionState(this, _player , _uiController);
            LongPassActionState = new LongPassActionState(this, _player , _uiController);
            ShootActionState = new ShootActionState(this, _player , _uiController);
            MarkAthleteActionState = new MarkAthleteActionState(this, _player, _uiController);
            BringSecondMarkActionState = new BringSecondMarkActionState(this, _player, _uiController);
            TackleActionState = new TackleActionState(this, _player, _uiController);
            KeepPositionActionState = new KeepPositionActionState(this, _player, _uiController);
            MarkActionState = new MarkActionState(this, _player, _uiController);
        }

        private void OnDisable()
        {
            Shutdown();
        }

        private void Shutdown()
        {
            if (_uiController != null)
            {
                _uiController.GetConfirmButton().OnActionSelected -= ConfirmAction;
                _uiController.GetCancelButton().OnActionSelected -= CancelAction;
            }

            _player.OnGoBackCommand -= BackAction;
        }
        
        public void BeginPlayerTurn()
        {
            SetState(BeginTurnState);
        }
        
        // Note: To be decided
        public void EndPlayerTurn()
        {
            StopAllCoroutines();
            _currentState?.ExitState();
            _currentState = null;
        }

        //NOTE: This is used bc there at least in the current approach confirm and cancel actions is often used.
        public void ConfirmAction()
        { 
            _currentState.Confirm();
        }

        public void BackAction()
        {
            Debug.LogWarning("BackAction");
            _currentState.GoBack();
        }
        
        public void CancelAction()
        {
            _currentState.Cancel();
        }
        
        public void SetState(TurnState state)
        {
            _debug.Log($"Previous State: {_currentState}");
            _debug.Log($"Current State: {state}");
            
            _currentState?.ExitState();

            _currentState = state;
            _currentState.EnterState();
            StartCoroutine(_currentState.ExecuteState());
        }
    }
}