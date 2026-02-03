using System.Collections.Generic;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.PathSystem
{
    [System.Serializable]
    public class Waypoint
    {
        [SerializeField] private Transform _transform;
         
        public Vector3 WorldPosition => _transform.position;
    }
    
    public class SimpleWaypointsPath : MonoBehaviour
    {
        public List<Waypoint> pathWay;
    }
}
