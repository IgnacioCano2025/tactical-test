using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TS._Project.Scripts.Core.Audio;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Ball;
using TS._Project.Scripts.Core.GameMatchLogic.ClashMechanic;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.UI;
using TS._Project.Scripts.Utilities;
using TS._Project.Scripts.Utilities.Dependencies;
using TS._Project.Scripts.Utilities.Math;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem
{
    public struct AthleteActionsInfo
    {
        public LocalPlayer Dealer { get; private set; }
        public List<AthleteAction> Actions { get; private set; }

        // TODO: Remember that "List" is a reference type. This is not an immutable struct.
        public AthleteActionsInfo(LocalPlayer dealer, List<AthleteAction> actions)
        {
            Dealer = dealer;
            Actions = actions;
        }

        public void RemoveAthleteAction(AthleteBehaviour athlete)
        {
            var athleteAction = Actions.FirstOrDefault(t => t.athletePerforming == athlete);

            if (athleteAction != null)
                Actions.Remove(athleteAction);
        }
        
        public void AddAction(AthleteAction newAction)
        {
            AthleteAction actionToRemove = new NullAthleteAction();
            
            foreach (var action in Actions)
            {
                // Note: Its a null action, we continue to the next one.
                if (action.athletePerforming == null)
                    continue;
                
                if (action.athletePerforming == newAction.athletePerforming)
                    actionToRemove = action;
            }

            if (actionToRemove is not NullAthleteAction)
                Actions.Remove(actionToRemove);
            
            Actions.Add(newAction);
        }

        public List<T> GetActionsOfType<T>()
        {
            return Actions.OfType<T>().ToList();
        }
    }

    public class ActionsResolutionController
    {
        private GameMatchController _gameMatchController;
        private FieldGridController _fieldGridController;
        private BallBehaviour _ball;
        
        private AthleteActionsInfo _attackerActionsInfo;
        private AthleteActionsInfo _defenderActionsInfo;

        private (LocalPlayer player, bool hasScored) _playerScoredInfo;

        private IDebug _debug;
        private ActionsResolutionSettings _settings;

        // TODO: This might be interesting to put inside a special conditions attribute (as an object) that will change the behaviour of the athlete.
        private AthleteBehaviour _currentTackler;        
        private AthleteBehaviour _currentTackleReceiver;
        

        private RealTimeMechanicManager _realTimeMechanicManager;
        private IArrowPointerManager _arrowPointerManager; // TODO: Just a hotfix to show the arrow. Rework later
        private IEnergyCostProvider _energyCostProvider;
        private SoundManager _soundManager;
        private AthletesAnimationsSequencer _sequencer;

        private bool _goalScoredThisInstance;
        
        public ActionsResolutionController(ActionsResolutionSettings settings, GameMatchController gameMatchController , FieldGridController fieldGridController, BallBehaviour ball, IDebug debug, RealTimeMechanicManager realTimeMechanicManager)
        {
            _settings = settings;
            _gameMatchController = gameMatchController;
            _fieldGridController = fieldGridController;
            _ball = ball;
            _debug = debug;
            _realTimeMechanicManager = realTimeMechanicManager;

            _arrowPointerManager = ServiceLocator.Instance.GetService<IArrowPointerManager>();
            _energyCostProvider = ServiceLocator.Instance.GetService<IEnergyCostProvider>();
            _soundManager = ServiceLocator.Instance.GetService<ISoundManager>() as SoundManager;
            _sequencer = ServiceLocator.Instance.GetService<IAthletesAnimationsSequencer>() as AthletesAnimationsSequencer;
        }

        public void SetActions(AthleteActionsInfo attackerActionsInfo, AthleteActionsInfo defenderActionsInfo)
        {
            _attackerActionsInfo = attackerActionsInfo;
            _defenderActionsInfo = defenderActionsInfo;
        }

        public (LocalPlayer scorer, bool hasScored) GetPlayerScoredInfo() 
            => _playerScoredInfo;

        private List<Task> _tasksToSolve;

        private List<MoveAthlete> _allMovementActions;
        
        public async Task SolveActions()
        {
            _goalScoredThisInstance = false;
            _playerScoredInfo = (null, false);
            _currentTackler = null;
            _currentTackleReceiver = null;
            
            _tasksToSolve = new List<Task>();

            _allMovementActions = new List<MoveAthlete>();
            
            foreach (var attackAction in _attackerActionsInfo.Actions)
            {
                switch (attackAction)
                {
                    case InitialPass passAction:
                        await SolveInitialPass(passAction);
                        break;
                }
            }
            
            foreach (var defenseAction in _defenderActionsInfo.Actions)
            {
                switch (defenseAction)
                {
                    case Tackle tackleAction:
                        await SolveTackle(tackleAction);
                        break;
                }
            }
            foreach (var attackAction in _attackerActionsInfo.Actions)
            {
                switch (attackAction)
                {
                    case MoveAthleteWithBall moveAction:
                        // tasksToSolve.Add(SolveMoveAthleteWithBall(moveAction));
                        _allMovementActions.Add(new MoveAthlete(moveAction.player,
                            moveAction.athletePerforming, moveAction.tileToMoveOn));
                        break;
                    case MoveAthlete moveAction:
                        _allMovementActions.Add(moveAction);
                        break;
                    case KeepPosition keepPositionAction:
                        _tasksToSolve.Add(SolveKeepPosition(keepPositionAction));
                        break;
                }
            }
            
            foreach (var defenseAction in _defenderActionsInfo.Actions)
            {
                switch (defenseAction)
                {
                    case MoveAthlete moveAction:
                        _allMovementActions.Add(moveAction);
                        break;
                    case KeepPosition keepPositionAction:
                        _tasksToSolve.Add(SolveKeepPosition(keepPositionAction));
                        break;
                }
            }
            await ProcessMovementActions();
            
            await Task.WhenAll(_tasksToSolve);
            _tasksToSolve.Clear();

            foreach (var defenseAction in _defenderActionsInfo.Actions)
            {
                switch (defenseAction)
                {
                    case Mark markAction:
                        _tasksToSolve.Add(SolveMark(markAction));
                        break;
                }
            }
            
            await Task.WhenAll(_tasksToSolve);
            _tasksToSolve.Clear();
            
            foreach (var attackAction in _attackerActionsInfo.Actions)
            {
                switch (attackAction)
                {
                    case LowPass lowPassAction:
                        //tasksToSolve.Add( SolveLowPass(lowPassAction));
                        await SolveLowPass(lowPassAction);
                        break;
                    case LongPass longPassAction:
                        //tasksToSolve.Add(SolveLongPass(longPassAction));
                        await SolveLongPass(longPassAction);
                        break;
                }
            }
            await Task.WhenAll(_tasksToSolve);

            foreach (var attackAction in _attackerActionsInfo.Actions)
            {
                switch (attackAction)
                {
                    case Shoot shootAction:
                        await SolveShoot(shootAction);
                        break;
                    case CrossPass crossAction:
                        await SolveCross(crossAction);
                        break;
                    case Assist assistAction:
                        await SolveAssist(assistAction);
                        break;
                }
            }

            if (_goalScoredThisInstance)
            {
                await _sequencer.TurnAroundAfterGoal();
                await Task.Delay(TimeSpan.FromSeconds(3f));
                return;
            }

            await _sequencer.TurnAroundAthletes();
        }

        private class MovementConflict
        {
            public List<AthleteBehaviour> athletesInConflict;
            public TileBehaviour tileToMoveOn;

            public MovementConflict(List<AthleteBehaviour> athletesInConflict, TileBehaviour tileToMoveOn)
            {
                this.athletesInConflict = athletesInConflict;
                this.tileToMoveOn = tileToMoveOn;
            }
        }
        
        private async Task ProcessMovementActions()
        {
            var movementConflicts = new List<MovementConflict>();

            foreach (var moveActionA in _allMovementActions.Reverse<MoveAthlete>())
            {
                foreach (var moveActionB in _allMovementActions.Reverse<MoveAthlete>())
                {
                    if (moveActionA.athletePerforming == moveActionB.athletePerforming) continue;
                    if (moveActionA.tileToMoveOn != moveActionB.tileToMoveOn) continue;
                    
                    _allMovementActions.Remove(moveActionA);
                    _allMovementActions.Remove(moveActionB);
                    
                    if (movementConflicts.Any(t => t.tileToMoveOn == moveActionA.tileToMoveOn))
                    {
                        var conflict =
                            movementConflicts.FirstOrDefault(t => t.tileToMoveOn == moveActionA.tileToMoveOn);
                            
                        if(!conflict.athletesInConflict.Contains(moveActionA.athletePerforming))
                            conflict.athletesInConflict.Add(moveActionA.athletePerforming);
                            
                        if(!conflict.athletesInConflict.Contains(moveActionB.athletePerforming))
                            conflict.athletesInConflict.Add(moveActionB.athletePerforming);
                        continue;
                    }

                    var athletesInConflict = new List<AthleteBehaviour>
                    {
                        moveActionA.athletePerforming,
                        moveActionB.athletePerforming
                    };
                    
                    movementConflicts.Add(new MovementConflict(athletesInConflict, moveActionA.tileToMoveOn ));
                }
            }
            
            //Note: Solve The conflicts
            foreach (var conflict in movementConflicts)
            {
                //Note: Decides the winner
                conflict.athletesInConflict = conflict.athletesInConflict.OrderBy(t => Random.Range(0, 100)).ToList();

                var winner = conflict.athletesInConflict[0];
                var loser = conflict.athletesInConflict[1];
                
                _tasksToSolve.Add(SolveMoveAthlete(new MoveAthlete(winner.Owner, winner, conflict.tileToMoveOn)));
                
                await loser.MoveTo(conflict.tileToMoveOn);
                await loser.MoveTo(loser.CurrentTile);
                
                // Note: View
                // _tasksToSolve.Add(loser.MoveTo(conflict.tileToMoveOn));
                // _tasksToSolve.Add(loser.MoveTo(loser.CurrentTile));
            }

            foreach (var movementAction in _allMovementActions)
            {
                _tasksToSolve.Add(SolveMoveAthlete(movementAction));
                
                /*
                _fieldGridController.TryMoveAthleteToTile(movementAction.athletePerforming, movementAction.tileToMoveOn);

                // Note: View
                await movementAction.athletePerforming.MoveTo(movementAction.tileToMoveOn);
                _tasksToSolve.Add(SolveMoveAthlete(new MoveAthlete(winner.Owner, winner, conflict.tileToMoveOn)));
*/
            }
        }

        private async Task SolveInitialPass(InitialPass passAction)
        {
            var ball = passAction.athletePerforming.Ball;
            var receiver = passAction.BallReceiver;

            //_fieldGridController.SetBallToAthlete(receiver);
           
            // TODO: Convert this into a queued action as any other view result.
            _debug.LogWarning($"Sender: {passAction.athletePerforming}", passAction.athletePerforming.gameObject);
            _debug.LogWarning($"Receiver: {receiver}", receiver.gameObject);
            
            // View
            /*
            await passAction.athletePerforming.Kick();
            await ball.ExecuteLowPass(receiver.BallPivot.position);
            ball.AttachToPivot(receiver.BallPivot);
            */
            await MakeThePassTo();
            
            async Task MakeThePassTo()
            {
                _fieldGridController.SetBallToAthlete(receiver);
           
                // View: Low Pass Here
                Vector3 destination = receiver.BallPivot.position;
                
                await passAction.athletePerforming.Kick();
                ball.ExecuteLowPass(destination);
               
                var timeToDestination = Mathf.Clamp(ball.GetTimeToDestination(destination) - 0.5f, 0, 10);//Note: Animation time until the ball touches the athlete chest. TODO: Make it a setting
                await Task.Delay(TimeSpan.FromSeconds(timeToDestination));
                
                await receiver.PlayReceiveLowBall();
                
                ball.AttachToPivot(receiver.BallPivot);
            }
        }

        private async Task SolveTackle(Tackle action)
        {
            _currentTackler = action.athletePerforming;
            var tileToTackle = action.tileToTackle;
            var tackleReceiver = tileToTackle.Athlete;
            
            if (!_energyCostProvider.IsEnergyEnoughNow(action))
                return;

            action.athletePerforming.PerformedLastTurn = true;
            
            if (tackleReceiver == null || tackleReceiver.Owner == _currentTackler.Owner || tackleReceiver.Data.Role == AthleteRole.Goalkeeper)
            {
                _debug.LogWarning("It's not possible to tackle an empty tile!");
                _debug.LogWarning("It's not possible to tackle a teammate");
                _debug.LogWarning("It's not possible to tackle a goalkeeper");
                //_fieldGridController.TryMoveAthleteToTile(_currentTackler, action.tileToTackle);
                //_currentTackler.MoveTo(tileToTackle, null);
                //await _currentTackler.MoveAndTackleTo(tileToTackle);
                return;
            }
            
            action.athletePerforming.CurrentEnergy -= _energyCostProvider.GetCostOf(action);
            await Task.Delay(TimeSpan.FromSeconds(0.6f)); //TODO: Review this value
            
            // Note: Action is invalid.
            if (_currentTackler == null)
            {
                _debug.LogWarning("It's not possible to perform a tackle without a tackler");
                return;
            }

            if (tackleReceiver.HasTheBall)
            {
                float tacklerAttributesSum = (_currentTackler.Data.Defense + _currentTackler.Data.Strength) * _settings.TackleMultiplier;
                // Random(1, Defensa + fuerza propia + ataque + fuerza rival + ((Tiles de distancia-1)*5) )
                float upperValue = tacklerAttributesSum +
                                   tackleReceiver.Data.Attack + tackleReceiver.Data.Strength + 5;

                float chance = Random.Range(1, upperValue);
                
                // Note: Tackle is effective.
                if (chance <= tacklerAttributesSum)
                {
                    // TODO: Move the receiver a tile behind.
                    // Take the ball from the
                    
                    _debug.Log("Tackle effective");
                    _currentTackleReceiver = tackleReceiver;
                    
                    //var backTiles= _fieldGridController.GetTilesBehind(tackleReceiver, 1);
                    var closestEmptyTile = _fieldGridController.GetClosestEmptyTile(tackleReceiver);
                    
                    //backTiles.RemoveAll(tile => tile.IsOccupied);

                    var receiverPreviousTile = tackleReceiver.CurrentTile;
                    
                    //_fieldGridController.TryMoveAthleteToTile(tackleReceiver, backTiles[0]); // TODO: If null will return error.
                    _fieldGridController.TryMoveAthleteToTile(tackleReceiver, closestEmptyTile); // TODO: If null will return error.
                    _fieldGridController.TryMoveAthleteToTile(_currentTackler, receiverPreviousTile); // TODO: If null will return error.
                    _fieldGridController.SetBallToAthlete(_currentTackler, _ball);

                    await tackleReceiver.MoveTo(receiverPreviousTile);
                    _ball.DetachFromPivot();
                    await Task.Delay(500);
                    _ball.AttachToPivot(_currentTackler.BallPivot);
                    await _currentTackler.MoveAndTackleTo(_currentTackler.CurrentTile);
                    await tackleReceiver.MoveTo(tackleReceiver.CurrentTile);

                    return;
                }
                
                _debug.Log("Tackle Ineffective");

                _ball.AttachToPivot(tackleReceiver.BallPivot);
                await tackleReceiver.MoveTo(tackleReceiver.CurrentTile.WorldPosition + new Vector3(0.6f, 0, 0.6f));
                await _currentTackler.MoveAndTackleTo(tackleReceiver.CurrentTile);
                await Task.Delay(TimeSpan.FromSeconds(0.7f));
                await _currentTackler.MoveTo(_currentTackler.CurrentTile);
                await tackleReceiver.MoveTo(tackleReceiver.CurrentTile);
                    
                return;
            }
            
            // Note: Tackling an Athlete without the ball.
            _debug.Log("Tackle an athlete without the ball");
        }

        private async Task SolveKeepPosition(KeepPosition keepPosition)
        {
            //keepPosition.athletePerforming.CurrentEnergy -= _energyCostProvider.GetCostOf(keepPosition);
            await Task.Delay(TimeSpan.FromSeconds(0.6f)); //TODO: Review this value
            
            await Task.Yield();
        }
        
        private async Task SolveMark(Mark action)
        {
            if (!_energyCostProvider.IsEnergyEnoughNow(action))
                return;
           
            action.athletePerforming.PerformedLastTurn = true;

            action.athletePerforming.CurrentEnergy -= _energyCostProvider.GetCostOf(action);
            //await Task.Delay(TimeSpan.FromSeconds(0.6f)); //TODO: Review this value
           
            var marker = action.athletePerforming;
            var athleteToMark = action.athleteToMark;

            TileBehaviour tileToGo = null;
            
            var opponentsFrontTiles = _fieldGridController.GetTilesAhead(athleteToMark, 1);
            var opponentsFreeFrontTiles = opponentsFrontTiles.Where(t => !t.IsOccupied).ToList();
            var  rangeTiles = _fieldGridController.GetTilesAround(marker.CurrentTile, 2);


            if (opponentsFreeFrontTiles.Count > 0)
            {
                tileToGo = opponentsFreeFrontTiles[0];
                if (!rangeTiles.Contains(tileToGo))
                {
                    var nearestTile =
                        rangeTiles.OrderBy(t => Vector2Int.Distance(tileToGo.Coords, t.Coords)).ToList();
                    tileToGo = nearestTile[0];
                }
            }
            else
            {
                tileToGo = rangeTiles.OrderBy(t => Vector2Int.Distance(t.Coords, athleteToMark.CurrentTile.Coords))
                    .FirstOrDefault(t => !t.IsOccupied);
            }

            bool isValid = _fieldGridController.TryMoveAthleteToTile(marker, tileToGo);

            if (!isValid)
                return;

            // Note. Remember this is view logic. That is way it moves to its own tile.
            await marker.MoveTo(marker.CurrentTile);
        }
        
        // TODO: Review the await here. Could be causing a bug related to "race" condition
        private async Task SolveMoveAthleteWithBall(MoveAthleteWithBall action)
        {
            bool isPossible = _fieldGridController.IsMovePossible(action.athletePerforming, action.tileToMoveOn);

            if (!action.athletePerforming.HasTheBall)
            {
                _debug.LogWarning("The athlete doesn't have the ball now.");
                return;
            }
            
            if (!isPossible)
                return;

            if (!_energyCostProvider.IsEnergyEnoughNow(action))
                return;
                        
            action.athletePerforming.PerformedLastTurn = true;
            
            action.athletePerforming.CurrentEnergy -= _energyCostProvider.GetCostOf(action);
            _fieldGridController.TryMoveAthleteToTile(action.athletePerforming, action.tileToMoveOn);

            await Task.Delay(TimeSpan.FromSeconds(1));

            // Note: View
            _ball.AttachToPivot(action.athletePerforming.BallPivot);
            await action.athletePerforming.MoveTo(action.tileToMoveOn);
            _ball.DetachFromPivot();
        }

        private async Task SolveMoveAthlete(MoveAthlete action)
        {
            bool isPossible = _fieldGridController.IsMovePossible(action.athletePerforming, action.tileToMoveOn);

            if (!isPossible)
                return;
            
            if (!_energyCostProvider.IsEnergyEnoughNow(action))
                return;
            
            action.athletePerforming.PerformedLastTurn = true;
            
            action.athletePerforming.CurrentEnergy -= _energyCostProvider.GetCostOf(action);
            _fieldGridController.TryMoveAthleteToTile(action.athletePerforming, action.tileToMoveOn);

            await Task.Delay(TimeSpan.FromSeconds(1));

            //Note: View
            await action.athletePerforming.MoveTo(action.tileToMoveOn);
            
            await Task.Yield();
        }
        
        private async Task<bool> SolveLowPass(LowPass action)
        {
            if (!_energyCostProvider.IsEnergyEnoughNow(action))
                return false;
            
            action.athletePerforming.PerformedLastTurn = true;
            
            action.athletePerforming.CurrentEnergy -= _energyCostProvider.GetCostOf(action);
            await Task.Delay(TimeSpan.FromSeconds(0.6f)); //TODO: Review this value
            
            var ball = action.athletePerforming.Ball;

            // Note: The passer doesn't have the ball anymore.
            if (ball == null)
            {
                _debug.LogWarning("The passer doesn't have the ball anymore.");
                return false;
            }
            
            var opponentAthletesInBallTrajectory = _fieldGridController.GetOpponentAthletesBetween(
                action.athletePerforming.CurrentTile, action.BallReceiver.CurrentTile, action.athletePerforming.Owner);

            float distance = Vector2.Distance(action.athletePerforming.CurrentTile.Coords, action.BallReceiver.CurrentTile.Coords);
            float chanceOfSuccess = 0;
            bool success = false;

            float passValue = 0;
            float distanceModifier = 0;
                
            // Note: Free trajectory
            if (opponentAthletesInBallTrajectory.Count == 0)
            {
                float passDelta = 0;
                float attackDelta = 0;
                
                passValue = (action.athletePerforming.Data.LowPass +
                                  action.athletePerforming.Data.Attack) * _settings.LowPassMultiplier;

                passDelta = 100 - action.athletePerforming.Data.LowPass;
                attackDelta = 100 - action.athletePerforming.Data.Attack;
                distanceModifier = (distance - 1) *
                                         ((passValue + passDelta + attackDelta) * _settings.LowPassDistanceMultiplier);

                chanceOfSuccess = passValue + passDelta + attackDelta + distanceModifier;
                
                success = RandomUtils.Chance(passValue, 1, chanceOfSuccess);

                // Note: The pass gets executed.
                if (success)
                {
                    await MakeThePassTo(action.BallReceiver);
                    return true;
                }
                // Note: The pass has failed. Not is send to the closest opponent athlete.
                var opponentReceiver = _fieldGridController.GetClosestOpponentAthletesTo(action.BallReceiver.CurrentTile,
                    action.athletePerforming.Owner).FirstOrDefault();

                await MakeThePassTo(opponentReceiver);
                return false;
            }

            var closestOpponent = opponentAthletesInBallTrajectory.FirstOrDefault();
            
            passValue = (action.athletePerforming.Data.LowPass + action.athletePerforming.Data.Attack) * _settings.LowPassMultiplier;
            
            float conflictPassValue = passValue + (closestOpponent.Data.Defense + closestOpponent.Data.Reflexes);

            distanceModifier = (distance - 1) * (conflictPassValue * _settings.LowPassDistanceMultiplier);
            chanceOfSuccess = conflictPassValue + distanceModifier;
                
            success = RandomUtils.Chance(passValue, 1, chanceOfSuccess);
            
            if (success)
            {
                await MakeThePassTo(action.BallReceiver);
                return true;
            }

            // Note: The pass has failed. Not is send to the closest opponent athlete.
            var interceptor = _fieldGridController.GetClosestOpponentAthletesTo(action.BallReceiver.CurrentTile,
                action.athletePerforming.Owner).FirstOrDefault();

            await MakeThePassTo(interceptor);
            return false;
            
            async Task MakeThePassTo(AthleteBehaviour receiver)
            {
                _fieldGridController.SetBallToAthlete(receiver);
           
                // TODO: Convert this into a queued action as any other view result.
                _debug.LogWarning($"Sender: {action.athletePerforming}", action.athletePerforming.gameObject);
                _debug.LogWarning($"Receiver: {receiver}", receiver.gameObject);
            
                // View: Low Pass Here
                Vector3 destination = receiver.BallPivot.position;
                
                await action.athletePerforming.Kick();
                ball.ExecuteLowPass(destination);
               
                var timeToDestination = Mathf.Clamp(ball.GetTimeToDestination(destination) - 0.5f, 0, 10);//Note: Animation time until the ball touches the athlete chest. TODO: Make it a setting
                await Task.Delay(TimeSpan.FromSeconds(timeToDestination));
                
                await receiver.PlayReceiveLowBall();
                
                ball.AttachToPivot(receiver.BallPivot);
            }
        }

        private async Task<bool> SolveLongPass(LongPass action)
        {
            if (!_energyCostProvider.IsEnergyEnoughNow(action))
                return false;
            
            action.athletePerforming.CurrentEnergy -= _energyCostProvider.GetCostOf(action);
            await Task.Delay(TimeSpan.FromSeconds(0.6f)); //TODO: Review this value
            
            var ball = action.athletePerforming.Ball;

            // Note: The passer doesn't have the ball anymore.
            if (ball == null)
            {
                _debug.LogWarning("The passer doesn't have the ball anymore.");
                return false;
            }
            
            action.athletePerforming.PerformedLastTurn = true;
            
            var opponentsAroundDestination = _fieldGridController.GetTilesAround(action.BallReceiver.CurrentTile, 1)
                .Where(tile => tile.IsOccupied && tile.Athlete.Owner != action.athletePerforming.Owner)
                .Select(tile => tile.Athlete)
                .ToList();
        
            float distance = Vector2.Distance(action.athletePerforming.CurrentTile.Coords, action.BallReceiver.CurrentTile.Coords);
            float chanceOfSuccess = 0;
            bool success = false;

            float passValue = 0;
            float distanceModifier = 0;

            if (opponentsAroundDestination.Count == 0)
            {
                float passDelta = 0;
                float attackDelta = 0;
                
                passValue = (action.athletePerforming.Data.LongPass +
                             action.athletePerforming.Data.Attack) * _settings.LongPassMultiplier;

                passDelta = 100 - action.athletePerforming.Data.LongPass;
                attackDelta = 100 - action.athletePerforming.Data.Attack;
                distanceModifier = (distance - 1) *
                                   ((passValue + passDelta + attackDelta) * _settings.LongPassDistanceMultiplier);

                chanceOfSuccess = passValue + passDelta + attackDelta + distanceModifier;
                
                success = RandomUtils.Chance(passValue, 1, chanceOfSuccess);
                
                // Note: The pass gets executed.
                if (success)
                {
                    await MakeThePassTo(action.BallReceiver);
                    return true;
                }
                // Note: The pass has failed. Not is send to the closest opponent athlete.
                var opponentReceiver = _fieldGridController.GetClosestOpponentAthletesTo(action.BallReceiver.CurrentTile,
                    action.athletePerforming.Owner).FirstOrDefault();

                await MakeThePassTo(opponentReceiver);
                return false;
            }

            var opponentWithHighestDefence = opponentsAroundDestination
                .OrderByDescending(athlete => athlete.Data.Defense).FirstOrDefault();
            
            passValue = (action.athletePerforming.Data.LongPass + action.athletePerforming.Data.Attack) * _settings.LongPassMultiplier;
            
            float conflictPassValue = passValue + (opponentWithHighestDefence.Data.Defense + opponentWithHighestDefence.Data.Reflexes);

            distanceModifier = (distance - 1) * (conflictPassValue * _settings.LongPassDistanceMultiplier);
            chanceOfSuccess = conflictPassValue + distanceModifier;
                
            success = RandomUtils.Chance(passValue, 1, chanceOfSuccess);
            if (success)
            {
                await MakeThePassTo(action.BallReceiver);
                return true;
            }
            
            await MakeThePassTo(opponentWithHighestDefence);
            return false;
            
            async Task MakeThePassTo(AthleteBehaviour receiver)
            {
                _fieldGridController.SetBallToAthlete(receiver);
           
                // TODO: Convert this into a queued action as any other view result.
                _debug.LogWarning($"Sender: {action.athletePerforming}", action.athletePerforming.gameObject);
                _debug.LogWarning($"Receiver: {receiver}", receiver.gameObject);
                
                // View
                Vector3 destination = receiver.ReceiveHighBallPivot.position;
                
                await action.athletePerforming.Kick();
                ball.ExecuteHighPass(destination);
               
                var timeToDestination = Mathf.Clamp(ball.GetTimeToDestination(destination) - 0.2f, 0, 10);//Note: Animation time until the ball touches the athlete chest. TODO: Make it a setting
                await Task.Delay(TimeSpan.FromSeconds(timeToDestination));
                
                await receiver.PlayReceiveHighBall();
                
                ball.AttachToPivot(receiver.BallPivot);
            }
        }
        
        private async Task SolveShoot(Shoot action)
        {
            if (!action.athletePerforming.HasTheBall)
            {
                _debug.LogWarning("The shooter doesn't have the ball!"); //TODO: This should never be possible. But, when in server its a must have.
                return;
            }

            if (!_energyCostProvider.IsEnergyEnoughNow(action))
                return;
            
            action.athletePerforming.PerformedLastTurn = true;
            
            action.athletePerforming.CurrentEnergy -= _energyCostProvider.GetCostOf(action);
            await Task.Delay(TimeSpan.FromSeconds(0.6f)); //TODO: Review this value
            
            var shooter = action.athletePerforming;
            var goalKeeper = _fieldGridController.GetOpponentGoalKeeper(action.athletePerforming.Owner);
            var goal = _fieldGridController.GetOpponentGoal(action.athletePerforming.Owner);
            float distanceToGoal = Vector2.Distance(shooter.CurrentTile.Coords, goalKeeper.CurrentTile.Coords);
            float chanceOfSuccess = 0;
            bool success = false;
            
            // Note: Show the arrow pointer. Should be done in a decoupled way.
            var newShootAction = new Shoot(shooter.Owner, shooter);
            _arrowPointerManager.ProcessAction(newShootAction);

            if (distanceToGoal >= 4)
            {
                distanceToGoal *= 3;
            }
            
            // TODO: In the derivative of this equation the shooditancepenalty factor do not have any incidense. We may remove it then.
            chanceOfSuccess = 100 + (distanceToGoal - _settings.ShootDistancePenalty) * _settings.ShootDistanceMultiplier;
            
            // Note: The real time mechanic gets executed.
            var value = await _realTimeMechanicManager.precisionBarMechanic.Execute(shooter, goalKeeper, (shooter.Data.Shooting * _settings.ShootSkillWeight) / chanceOfSuccess);
            _arrowPointerManager.HideAll();

            var finalSuccessModifier = (value * chanceOfSuccess) / 100 + value; // TODO: This is not accurate enough. Find the proper conversion rate.
            
            if (value >= 0)
                finalSuccessModifier += 1;
            else
                finalSuccessModifier = 1f - Mathf.Abs(finalSuccessModifier);

            _debug.Log($"Final Shooting Chance: {finalSuccessModifier}");
            
            success = RandomUtils.Chance( shooter.Data.Shooting * _settings.ShootSkillWeight * finalSuccessModifier, 1, chanceOfSuccess);
            // Note: The shoot is going outside the field.
            if (!success)
            {
                Vector3 outFieldPosition = _fieldGridController.GetRandomOutOfFieldPosition(goal); //TODO: Use physics in this particular case. Apply a force to the ball
                
                // View
                _ball.DetachFromPivot();
                await shooter.Shoot();
                await _ball.ExecuteShoot(outFieldPosition);
                
                _fieldGridController.SetBallToAthlete(goalKeeper);
                _ball.AttachToPivot(goalKeeper.BallPivot);
                return;
            }
            
            if (distanceToGoal > 7)
                chanceOfSuccess = 15f;
            else if (distanceToGoal > 5)
                chanceOfSuccess = 35f;
            else if (distanceToGoal > 3)
                chanceOfSuccess = 45f;
            else if (distanceToGoal > 2)
                chanceOfSuccess = 70f;

            bool result = RandomUtils.Chance(chanceOfSuccess * finalSuccessModifier); //TODO : Review This. Not the equation
            // Note: Goal Scored
            if (result)
            {
                _goalScoredThisInstance = true;
                
                _gameMatchController.PlayerScored(shooter.Owner);
                shooter.Ball = null; //TODO: TBD _fieldGridController.RemoveBallFromAthlete()
                shooter.HasTheBall = false;

                // TODO: All the View should be handled differently, why need to use a single controller that
                // receives the "Action Resolution" same as the Athlete Actions, and that will perform the synqued effects.
                            
                _playerScoredInfo = (shooter.Owner, true);
                
                // View
                _ball.DetachFromPivot();
                
                await ShowShootSequence(true, shooter, goalKeeper, goal);
                
                //Note: A goal has being made, inform the MatchController and then know what to do in the state controller.
                return;
            }
            
            // Note: Goalkeeper blocked the shoot.
            _fieldGridController.SetBallToAthlete(goalKeeper);

            // View
            await ShowShootSequence(false, shooter, goalKeeper, goal);
            
            _ball.AttachToPivot(goalKeeper.BallPivot);
            //await _ball.ExecuteLowPass(goalKeeper.BallPositionPivot.position);
        }

        private async Task ShowShootSequence(bool isGoal, AthleteBehaviour shooter,AthleteBehaviour goalKeeper, GoalBehaviour goal)
        {            
            var saveDirection = (GoalkeeperSaveDirection)Random.Range(0, 1);
            var shootDirection = saveDirection;

            if (isGoal)
            {
                shootDirection = saveDirection switch
                {
                    GoalkeeperSaveDirection.Left => GoalkeeperSaveDirection.Right,
                    GoalkeeperSaveDirection.Right => GoalkeeperSaveDirection.Left,
                    _ => throw new ArgumentOutOfRangeException()
                };
            }

            float timeToDestination = _ball.GetTimeToDestinationWhenShooting(goal.GetSavePoint(GoalkeeperSaveDirection.Left));
            timeToDestination -= 0.65f; //Note: Placeholder magic number that reflects the animation Timespan
            if (timeToDestination >= 0)
            {
                _ball.DetachFromPivot();
                await shooter.Shoot();

                if (!isGoal)
                    _ball.ExecuteShootWithBounce(goal.GetSavePoint(shootDirection));
                else //Note: Goal!
                {
                    _ball.ExecuteShoot(goal.GetGoalPoint(shootDirection));
                    _soundManager.PlayGoal();
                    
                }
                
                await Task.Delay(TimeSpan.FromSeconds(timeToDestination));
            
                goalKeeper.SaveMovement(saveDirection); //Note: Why are not waiting for the goalkeeper to getup
            }
            else
            {
                if (!isGoal)
                    shooter.Shoot(() => _ball.ExecuteShootWithBounce(goal.GetSavePoint(shootDirection)));
                else //Note: Goal!
                {
                    shooter.Shoot(() => _ball.ExecuteShoot(goal.GetGoalPoint(shootDirection)));
                    
                    _soundManager.PlayGoal();
                }

                await Task.Delay(TimeSpan.FromSeconds(0.33f));
                goalKeeper.SaveMovement(saveDirection);  //Note: Why are not waiting for the goalkeeper to getup
            }
        }
        
        private async Task SolveAssist(Assist action)
        {
            if (!_energyCostProvider.IsEnergyEnoughNow(action))
                return;
              
            action.athletePerforming.PerformedLastTurn = true;
            
            action.athletePerforming.CurrentEnergy -= _energyCostProvider.GetCostOf(action);
            await Task.Delay(TimeSpan.FromSeconds(0.6f)); //TODO: Review this value
            
            var lowPassAction = new LowPass(action.player, action.athletePerforming, action.BallReceiver);
            bool isLowPassEffective = await SolveLowPass(lowPassAction);

            if (isLowPassEffective)
            {
                var shootAction = new Shoot(action.player, action.BallReceiver);
                await SolveShoot(shootAction);
            }
        }

        private async Task SolveCross(CrossPass action)
        {
            if (!_energyCostProvider.IsEnergyEnoughNow(action))
                return;

            action.athletePerforming.PerformedLastTurn = true;
            
            action.athletePerforming.CurrentEnergy -= _energyCostProvider.GetCostOf(action);
            await Task.Delay(TimeSpan.FromSeconds(0.6f)); //TODO: Review this value
            
            var longPassAction = new LongPass(action.player, action.athletePerforming, action.BallReceiver);
            bool longPassEffective = await SolveLongPass(longPassAction);

            if (longPassEffective)
            {
                var shootAction = new Shoot(action.player, action.BallReceiver);
                await SolveShoot(shootAction);
            }
        }

    }
}