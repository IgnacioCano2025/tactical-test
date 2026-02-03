using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using TS._Project.Scripts.Core.GameMatchLogic;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.UI.ArrowPointers;
using TS._Project.Scripts.Utilities.Dependencies;
using Unity.VisualScripting;
using UnityEngine;

namespace TS._Project.Scripts.Core.UI
{
    
    public interface IArrowPointerManager
    {
        public void ShowAll();
        public void HideAll();
        public void ProcessAction(AthleteAction action);
    }

    [System.Serializable]
    public struct ArrowAthletePair
    {
        public AthleteBehaviour Athlete { get;}
        public UIArrowPointer Arrow { get; }

        public ArrowAthletePair(AthleteBehaviour athlete, UIArrowPointer arrow)
        {
            Athlete = athlete;
            Arrow = arrow;
        }
    }
    
    public class UiArrowPointerManager : MonoBehaviour, IArrowPointerManager, ILateGameObjectInitializer
    {
        [SerializeField] private List<UIArrowPointer> _arrowPointersPool;
        
        private List<ArrowAthletePair> _arrowsInUseB;
        
        public void LateInitialize()
        {
            _arrowsInUseB = new List<ArrowAthletePair>();
            
            foreach (var pointer in _arrowPointersPool)
                pointer.Init();

            ServiceLocator.Instance.RegisterService<IArrowPointerManager>(this);
        }

        private void OnDestroy()
        {
            ServiceLocator.Instance.RemoveService<IArrowPointerManager>();
        }

        public void ShowAll()
        {
            throw new NotImplementedException();
        }

        public void HideAll()
        {
            foreach (var arrowPointer in _arrowPointersPool)
            {
                arrowPointer.Hide();
                arrowPointer.InUse = false;
            }
            _arrowsInUseB.Clear();
        }

        public void ProcessAction(AthleteAction action)
        {
            UIArrowPointer arrow;
            
            switch (action)
            {
                case Assist assist:
                    arrow = GetArrowFrom<PassesUIArrowPointer>(assist.athletePerforming);
                    arrow.DrawStraightLineBetween(assist.athletePerforming.CurrentTile.WorldPosition, assist.BallReceiver.CurrentTile.WorldPosition);
                    arrow.Show();
                    break;
                case CrossPass crossPass:
                    arrow = GetArrowFrom<PassesUIArrowPointer>(crossPass.athletePerforming);
                    arrow.DrawCurveArrowBetween(crossPass.athletePerforming.CurrentTile.WorldPosition, crossPass.BallReceiver.CurrentTile.WorldPosition);
                    arrow.Show();
                    break;
                case InitialPass initialPass:
                    arrow = GetArrowFrom<PassesUIArrowPointer>(initialPass.athletePerforming);
                    arrow.DrawStraightLineBetween(initialPass.athletePerforming.CurrentTile.WorldPosition, initialPass.BallReceiver.CurrentTile.WorldPosition);
                    arrow.Show();
                    break;
                case KeepPosition keepPosition:
                    arrow = GetArrowFrom<UIArrowPointer>(keepPosition.athletePerforming);
                    arrow.Hide(); //TODO: Careful, this will hide an arrow even if its not in use.
                    break;
                case LongPass longPass:
                    arrow = GetArrowFrom<PassesUIArrowPointer>(longPass.athletePerforming);
                    arrow.DrawCurveArrowBetween(longPass.athletePerforming.CurrentTile.WorldPosition, longPass.BallReceiver.CurrentTile.WorldPosition);
                    arrow.Show();
                    break;
                case LowPass lowPass:
                    arrow = GetArrowFrom<PassesUIArrowPointer>(lowPass.athletePerforming);
                    arrow.DrawStraightLineBetween(lowPass.athletePerforming.CurrentTile.WorldPosition, lowPass.BallReceiver.CurrentTile.WorldPosition);
                    arrow.Show();
                    break;
                case Mark mark:
                    arrow = GetArrowFrom<MarkUIArrowPointer>(mark.athletePerforming);
                    arrow.DrawStraightLineBetween(mark.athletePerforming.CurrentTile.WorldPosition, mark.athleteToMark.CurrentTile.WorldPosition);
                    arrow.Show();
                    break;
                case MoveAthlete moveAthlete:
                    arrow = GetArrowFrom<MovementUIArrowPointer>(moveAthlete.athletePerforming);
                    arrow.DrawStraightLineBetween(moveAthlete.athletePerforming.CurrentTile.WorldPosition, moveAthlete.tileToMoveOn.WorldPosition);
                    arrow.Show();
                    break;
                case MoveAthleteWithBall moveAthleteWithBall:
                    arrow = GetArrowFrom<MovementUIArrowPointer>(moveAthleteWithBall.athletePerforming);
                    arrow.DrawStraightLineBetween(moveAthleteWithBall.athletePerforming.CurrentTile.WorldPosition, moveAthleteWithBall.tileToMoveOn.WorldPosition);
                    arrow.Show();
                    break;
                case NullAthleteAction nullAthleteAction:
                    break;
                case Shoot shoot:
                    arrow = GetArrowFrom<StrikeUIArrowPointer>(shoot.athletePerforming);
                    arrow.DrawCurveArrowBetween(shoot.athletePerforming.CurrentTile.WorldPosition, shoot.player.GetOpponentGoal().GetGoalPoint(0));
                    arrow.Show();
                    break;
                case Tackle tackle:
                    arrow = GetArrowFrom<TackleUIArrowPointer>(tackle.athletePerforming);
                    arrow.DrawStraightLineBetween(tackle.athletePerforming.CurrentTile.WorldPosition, tackle.tileToTackle.WorldPosition);
                    arrow.Show();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(action));
            }
        }

        private UIArrowPointer GetArrowFrom<T>(AthleteBehaviour athlete)
        {
            bool isInside = _arrowsInUseB.Any(t => t.Athlete == athlete);
            
            // Note: If the arrow is not registered, meaning the athlete doesn't have an active arrow right not,
            //  then return a new one of the desired type from the pool an linked it to the athlete.
            if (!isInside)
            {
                var freeArrow = GetPointer<T>();

                if (freeArrow == null)
                {
                    Debug.LogError("There is not an available arrow of that type!");
                    return null;
                }
                
                _arrowsInUseB.Add(new ArrowAthletePair(athlete, freeArrow));
                freeArrow.InUse = true;
                return freeArrow;
            }

            // Note: We turn off the current athlete displayed Arrow
            var pair = _arrowsInUseB.FirstOrDefault(t => t.Athlete == athlete);
            pair.Arrow.InUse = false;
            pair.Arrow.Hide();
            _arrowsInUseB.Remove(pair);

            var newArrow = new ArrowAthletePair(athlete, GetPointer<T>());
            newArrow.Arrow.InUse = true;
            _arrowsInUseB.Add(newArrow);
            
            return newArrow.Arrow;
        }
        
        private UIArrowPointer GetPointer<T>()
        {
            //TODO: This not ensures the posibility of having just one available arrow for the whole game.
            // Meaning that is there is only one arrow, the chance exist that is being disable but used by the opponent athlete.
            // The solution would be to implement an actual builder. This is: Having the prefab as a reference to create a whole new object if needed.
            var thePointer = _arrowPointersPool.FirstOrDefault(t => t is T && !t.InUse);
            return thePointer;
        }
    }
}