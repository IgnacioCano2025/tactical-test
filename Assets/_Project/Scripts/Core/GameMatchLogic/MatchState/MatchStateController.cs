using System;
using System.Collections;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem;
using TS._Project.Scripts.Core.GameMatchLogic.Ball;
using TS._Project.Scripts.Core.GameMatchLogic.ClashMechanic;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.MatchState.States;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;
using Logger = TS._Project.Scripts.Utilities.Logger;

namespace TS._Project.Scripts.Core.GameMatchLogic.MatchState
{
    public interface IMatchStateController
    {
    }
    
    public class MatchStateController : MonoBehaviour, IMatchStateController
    {
    [Header("Dependencies")] [SerializeField]
    private Logger logger;

    [SerializeField] private MatchStateSettings matchStateSettings;
    [SerializeField] private RealTimeMechanicManager realTimeMechanicManager;
    public GameMatchSettings matchSettings;


    // TODO: Remove this events after
    public event Action<int> OnPlayerTurnBegins;
    public event Action OnPlayerTurnEnds;
    public event Action OnResolutionStarted;
    public event Action OnHalfTimeBreakReached;
    public event Action OnHalfTimeBreakEnded;

    public Logger Logger => logger;
    public MatchStateSettings MatchStateSettings => matchStateSettings;
    public IMatchTimer Timer => _timer;

    public InitFirstHalfState InitFirstHalf { get; private set; }
    public PlayerTurnsState PlayerTurns { get; private set; }
    public InstanceResolutionState InstanceResolution { get; private set; }
    public HalfTimeBreakState HalfTimeBreakState { get; private set; }
    public EndMatchState EndMatchState { get; private set; }

    // TODO: Remove this two classes after prototype validation.
    public LocalPlayerTurnState LocalPlayerTurn { get; private set; }
    public OpponentPlayerTurnState OpponentPlayerTurn { get; private set; }

    private MatchState _currentState;

    private GameMatchController _gameMatchController;
    private FieldGridController _fieldGridController;
    private LocalPlayer _localPlayer;
    private LocalPlayer _opponentLocalPlayer;
    private BallBehaviour _ball;
    private ActionsResolutionController _resolutionController;
    private IMatchTimer _timer;

    private Coroutine _currentStateCoroutine;

    public void Init(GameMatchController gameMatchController, FieldGridController fieldGridController,
        BallBehaviour ball, LocalPlayer localPlayer, LocalPlayer opponentPlayer)
    {
        _gameMatchController = gameMatchController;
        _fieldGridController = fieldGridController;
        _ball = ball;
        _localPlayer = localPlayer;
        _opponentLocalPlayer = opponentPlayer;
        _timer = ServiceLocator.Instance.GetService<IMatchTimer>();

        _resolutionController = new ActionsResolutionController(matchStateSettings.ResolutionSettings,
            _gameMatchController, _fieldGridController, _ball, Logger, realTimeMechanicManager);

        // States Initialization
        InitFirstHalf = new InitFirstHalfState(this, _fieldGridController, _localPlayer, _opponentLocalPlayer, _ball);
        HalfTimeBreakState =
            new HalfTimeBreakState(this, _fieldGridController, _localPlayer, _opponentLocalPlayer, _ball);
        ;
        EndMatchState = new EndMatchState(this, _gameMatchController, _localPlayer, _opponentLocalPlayer);

        PlayerTurns = new PlayerTurnsState(this, _localPlayer, _opponentLocalPlayer, _fieldGridController);
        InstanceResolution = new InstanceResolutionState(this, _resolutionController, _fieldGridController,
            _localPlayer, _opponentLocalPlayer, _ball);

        // TODO: Remove after. Only for the Prototype
        LocalPlayerTurn = new LocalPlayerTurnState(this, localPlayer, _fieldGridController);
        OpponentPlayerTurn = new OpponentPlayerTurnState(this, opponentPlayer, _fieldGridController);

        // Note. Begins!
        SetState(InitFirstHalf, null);
    }

    internal void StartFirstHalf()
    {
        _timer.StartTimer();
        _timer.SubscribeNewCountdown((int) (matchStateSettings.HalfTimeDurationInMinutes * 60),
            () => StartCoroutine(HalfTimeBreak()), this);
    }

    private IEnumerator HalfTimeBreak()
    {
        _timer.StopTimer();

        _currentState.InterruptState();

        yield return new WaitUntil(() => !_currentState.IsStateRunning);

        SetState(InstanceResolution, null);
        _currentState.InterruptState();
        yield return new WaitUntil(() => !_currentState.IsStateRunning);

        SetState(HalfTimeBreakState, null);
        OnHalfTimeBreakReached?.Invoke();
    }

    internal void StartSecondHalf()
    {
        _timer.ResetFrom(45);
        _timer.SubscribeNewCountdown((int) (matchStateSettings.HalfTimeDurationInMinutes * 60),
            () => StartCoroutine(EndMatch()), this);
        OnHalfTimeBreakEnded?.Invoke();
    }

    private IEnumerator EndMatch()
    {
        Debug.LogWarning("End Match");
        _timer.StopTimer();

        _currentState.InterruptState();

        yield return new WaitUntil(() => !_currentState.IsStateRunning);

        SetState(InstanceResolution, null);
        _currentState.InterruptState();
        yield return new WaitUntil(() => !_currentState.IsStateRunning);

        SetState(EndMatchState, null);
    }

    // TODO: Just a quick Workaround
    private int initialTurnFlag = 0;

    public void SetState(MatchState nextState, MatchState previousState)
    {
        switch (previousState)
        {
            case PlayerTurnsState:
                OnPlayerTurnEnds?.Invoke();
                break;
        }

        switch (nextState)
        {
            case PlayerTurnsState:
            {
                int playersTurnDurationToDisplay = matchStateSettings.PlayerTurnDurationInSeconds;
                if (_localPlayer.CurrentTeamRole == TeamRole.KickoffWithPossession ||
                    _localPlayer.CurrentTeamRole == TeamRole.KickoffWithoutPossession)
                    playersTurnDurationToDisplay = matchStateSettings.FirstInstanceDurationInSeconds;

                if (matchSettings.PlayAgainstAI && initialTurnFlag < 1 && matchSettings.automaticFirstTurn)
                {
                    initialTurnFlag++;
                    break;
                }

                OnPlayerTurnBegins?.Invoke(playersTurnDurationToDisplay);
                break;
            }
            case InstanceResolutionState:
            {
                if (matchSettings.PlayAgainstAI && initialTurnFlag < 2 && matchSettings.automaticFirstTurn)
                    initialTurnFlag++;

                OnResolutionStarted?.Invoke();
                _localPlayer.HideAllPreviewEnergyBars();

                break;
            }
        }

        _currentState = nextState;
        _currentState.EnterState();
        _currentStateCoroutine = StartCoroutine(_currentState.ExecuteState());
    }

    public bool CanBePaused() =>
        _currentState is PlayerTurnsState or InstanceResolutionState;
    }

}