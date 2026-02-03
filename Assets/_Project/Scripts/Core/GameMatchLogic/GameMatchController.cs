using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Ball;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.Grid.Shapes;
using TS._Project.Scripts.Core.GameMatchLogic.MatchState;
using TS._Project.Scripts.Utilities;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic
{

    public enum MatchResultType
    {
        Win,
        Lose,
        Draw
    }
    public readonly struct GameMatchResult
    {
        public readonly MatchResultType resultType;
        public readonly int playerGoals;
        public readonly int opponentGoals;

        public GameMatchResult(MatchResultType resultType, int playerGoals, int opponentGoals)
        {
            this.resultType = resultType;
            this.playerGoals = playerGoals;
            this.opponentGoals = opponentGoals;
        }
    }

    public interface IGameMatchController
    {
    }

    public class GameMatchController : MonoBehaviour, IGameObjectInitializer, IGameMatchController
    {
        [Header("Settings")]
        [SerializeField] [AssetsOnly] private GameMatchSettings matchSettings;

        [Header("Dependencies")]
        [SerializeField] private FieldGridController fieldGridController;
        [SerializeField] private LocalPlayer localPlayer; //TODO: This should be provided not by reference, but by services.
        [SerializeField] private LocalPlayer opponentLocalPlayer; //TODO: This should be provided not by reference, but by services.
        [SerializeField] private MatchStateController matchStateController;
        [SerializeField] private BallBehaviour ball;

        [Header("Add Features")]
        [SerializeField] private PlayerTurnFeatureSettings playerTurnFeatures;

        public event Action<GameMatchResult> OnMatchEnded;
        public event Action OnGoalScored;
        public event Action<IPlayer, int> OnPlayerScored;
        public int goalMultiplier = 1;
        
        private Dictionary<IPlayer, int> _matchScores;

        private FieldGridLocal _fieldGridLocal; // TODO: We could provide different IGridProvider with an Installer
        private IDebug _debug;
        
        public void Initialize()
        {
            _fieldGridLocal = new FieldGridLocal(matchSettings.fieldDimensions);
            ServiceLocator.Instance.RegisterService<IFieldGridProvider>(_fieldGridLocal);
            
            _debug = ServiceLocator.Instance.GetService<IDebug>();
            
            localPlayer.Initialize(this);
            opponentLocalPlayer.Initialize(this);

            _matchScores = new Dictionary<IPlayer, int> {{localPlayer, 0}, {opponentLocalPlayer, 0}};
            
            fieldGridController.Init(_fieldGridLocal, ball, matchSettings);

            foreach (var feature in playerTurnFeatures.Added)
            {
                feature.Initialize(this, matchStateController, fieldGridController);
            }

            // Note: Registered but not initialized yet. Should be wrapped by the facade. Now is used for UI events
            ServiceLocator.Instance.RegisterService<IMatchStateController>(matchStateController);
            ServiceLocator.Instance.RegisterService<IGameMatchController>(this);
        }

        private void OnDestroy()
        {
            foreach (var feature in playerTurnFeatures.Added)
            {
                feature.Dispose();
            }
            ServiceLocator.Instance.RemoveService<IFieldGridProvider>();
            ServiceLocator.Instance.RemoveService<IMatchStateController>();
            ServiceLocator.Instance.RemoveService<IGameMatchController>();
        }

        // TODO: This then will be done by a LateInstaller or something like that.
        private async void Start()
        {
            //await SetGameField();

            await Task.Delay(2000); // TODO: This is a workaround bc tiles are not properly instantiated yet.

            StarMatchState();
        }

        public List<AthleteBehaviour> GetLocalPlayerAthletes()
        {
            return localPlayer.GetAthletesOnThePitch();
        }

        public Dictionary<IPlayer, int> GetScores()
        {
            return new(_matchScores);
        }

        public List<TileBehaviour> GetTilesAroundInShape(TileBehaviour center, int radius, IGridShape gridShape)
        {
            return fieldGridController.GetTilesAroundInShape(center, radius, gridShape);
        }

        public List<TileBehaviour> GetTilesAround(TileBehaviour center, int radius)
        {
            return fieldGridController.GetTilesAround(center, radius);
        }

        public List<TileBehaviour> GetRangeTiles(TileBehaviour center, int radius)
        {
            return fieldGridController.GetRangeTiles(center, radius);
        }
        
        public List<TileBehaviour> GetTilesAt(List<Vector2Int> rangeTilesCoords)
        {
            return fieldGridController.GetTilesAt(rangeTilesCoords);
        }
        
        public void PlayerScored(IPlayer scorer)
        {
            if (!_matchScores.ContainsKey(scorer)) return;

            _matchScores[scorer] += 1 * goalMultiplier;
            
            OnPlayerScored?.Invoke(scorer, _matchScores[scorer]);
        }

        /*
        private async Task SetGameField()
        {
            await fieldGridController.TryPositionAthletes(localPlayer.GetFormation());
            await fieldGridController.TryPositionAthletes(opponentLocalPlayer.GetFormation());
            fieldGridController.SetGoals();
        }*/

        private void StarMatchState()
        {
            matchStateController.Init(this, fieldGridController, ball, localPlayer, opponentLocalPlayer);
        }

        public GoalBehaviour GetOpponentGoal(LocalPlayer player)
        {
            return fieldGridController.GetOpponentGoal(player);
        }

        public void GameEnded()
        {
            //TODO: Refactor this.
            var scores = _matchScores.ToList().OrderBy(pair => pair.Value).ToList();

            // TODO: Only for the prototype      
            //StartCoroutine(ReturnToMainMenu());
            
            if (scores[0].Value == scores[1].Value)
            {
                _debug.LogWarning("Review This Value");
                var resultDraw = new GameMatchResult(MatchResultType.Draw, scores[0].Value, scores[1].Value);
                OnMatchEnded?.Invoke(resultDraw);
                return;
            }
            
            if ((LocalPlayer) scores[1].Key == localPlayer)
            {
                _debug.LogWarning("Review This Value");
                var resultWin = new GameMatchResult(MatchResultType.Win, scores[1].Value, scores[0].Value);
                OnMatchEnded?.Invoke(resultWin);
                return;
            }
            
            _debug.LogWarning("Review This Value");
            var resultLose = new GameMatchResult(MatchResultType.Win, scores[0].Value, scores[1].Value);
            OnMatchEnded?.Invoke(resultLose);
        }

        /*
        // TODO: Only for the prototype      
        private IEnumerator ReturnToMainMenu()
        {
            yield return new WaitForSeconds(4f);
            ServiceLocator.Instance.GetService<ISceneLoader>().LoadScene(0);
        }
        */
        public LocalPlayer GetOpponent(LocalPlayer player) =>
            player.Equals(localPlayer) ? opponentLocalPlayer : localPlayer;

        // TODO: A property might be a good feet.
        public LocalPlayer GetPlayer() =>
            localPlayer;
        
        public bool IsEnableToCross(AthleteBehaviour athlete)
        {
            return fieldGridController.IsEnableToCross(athlete);
        }

        public bool IsEnableToAssist(AthleteBehaviour athlete)
        {
            return fieldGridController.IsEnableToAssist(athlete);
        }

        public List<TileBehaviour> GetTilesWithingRange(Vector2Int center, float range)
        {
            return fieldGridController.GetTilesWithingRange(center, range);
        }
    }
}