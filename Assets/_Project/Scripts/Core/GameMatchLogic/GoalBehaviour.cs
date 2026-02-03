using System.Collections.Generic;
using System.Linq;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic
{
    public class GoalBehaviour: MonoBehaviour
    {
        public AthleteBehaviour Goalkeeper { get; set; }
        [SerializeField] private List<Transform> goalPositions; // TODO: Convert this into a handler.
        [SerializeField] private List<Transform> savePositions; // TODO: Convert this into a handler.
        [SerializeField] private List<Transform> outFieldPositions; // TODO: Convert this into a handler.
        
        // TODO: Refactor!
        
        public Vector3 GetRandomOutFieldPosition()
        {
            return outFieldPositions.OrderBy(t => Random.Range(0,100)).FirstOrDefault().position;
        }

        public Vector3 GetSavePoint(GoalkeeperSaveDirection direction)
        {
            return savePositions[(int)direction].position;
        }

        public Vector3 GetGoalPoint(GoalkeeperSaveDirection direction)
        {
            return goalPositions[(int)direction].position;
        }
    }
}