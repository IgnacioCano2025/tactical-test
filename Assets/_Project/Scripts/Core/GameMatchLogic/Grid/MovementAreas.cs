using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Utilities;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Grid
{
    public enum AreaType
    {
        Movement,
        Pressure,
        Positioning,
        Influence,
        Shooting
    }
    
    public class AreaPoints
    {
        public List<Vector2Int> movementAreaPoints;
        public List<Vector2Int> pressureAreaPoints;
        public List<Vector2Int> positioningAreaPoints;
        public List<Vector2Int> influenceAreaPoints;
        public List<Vector2Int> shootingAreaPoints;

        public AreaPoints()
        {
            movementAreaPoints = new List<Vector2Int>();
            pressureAreaPoints = new List<Vector2Int>();
            positioningAreaPoints = new List<Vector2Int>();
            influenceAreaPoints = new List<Vector2Int>();
            shootingAreaPoints = new List<Vector2Int>();
        }
    }
    
    public class MovementAreas : MonoBehaviour
    {
        [Header("Role Areas")]
        [SerializeField] private AthleteMovementAreaSettings rightBackArea;
        [SerializeField] private AthleteMovementAreaSettings centerBackArea;
        [SerializeField] private AthleteMovementAreaSettings leftBackArea;
        [SerializeField] private AthleteMovementAreaSettings rightMidfielderArea;
        [SerializeField] private AthleteMovementAreaSettings centerMidfielderArea;
        [SerializeField] private AthleteMovementAreaSettings leftMidfielderArea;
        [SerializeField] private AthleteMovementAreaSettings rightWingArea;
        [SerializeField] private AthleteMovementAreaSettings leftWingArea;
        [SerializeField] private AthleteMovementAreaSettings centerForwardArea;
        [SerializeField] private AthleteMovementAreaSettings strikerArea;

        [Header("Special Areas")] 
        [SerializeField] private AthleteMovementAreaSettings crossArea;
        [SerializeField] private AthleteMovementAreaSettings assistPassArea;

        private AreaPoints _left_rightBackAreaPoints;
        private AreaPoints _left_centerBackAreaPoints;
        private AreaPoints _left_leftBackAreaPoints;
        private AreaPoints _left_rightMidfielderAreaPoints;
        private AreaPoints _left_centerMidfielderAreaPoints;
        private AreaPoints _left_leftMidfielderAreaPoints;
        private AreaPoints _left_rightWingAreaPoints;
        private AreaPoints _left_leftWingAreaPoints;
        private AreaPoints _left_centerForwardAreaPoints;
        private AreaPoints _left_strikerAreaPoints;
                
        private AreaPoints _right_rightBackAreaPoints;
        private AreaPoints _right_centerBackAreaPoints;
        private AreaPoints _right_leftBackAreaPoints;
        private AreaPoints _right_rightMidfielderAreaPoints;
        private AreaPoints _right_centerMidfielderAreaPoints;
        private AreaPoints _right_leftMidfielderAreaPoints;
        private AreaPoints _right_rightWingAreaPoints;
        private AreaPoints _right_leftWingAreaPoints;
        private AreaPoints _right_centerForwardAreaPoints;
        private AreaPoints _right_strikerAreaPoints;
               
        private AreaPoints _left_crossAreaPoints;
        private AreaPoints _right_crossAreaPoints;
        private AreaPoints _left_assistPassAreaPoints;
        private AreaPoints _right_assistPassAreaPoints;

        [Button("Show Left Back Area")]
        public void ShowLeftArea()
        {
            foreach (var point in _left_leftBackAreaPoints.movementAreaPoints)
            {
                var primitive = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                primitive.transform.position = transform.position = new Vector3(point.x, 1f, point.y);
                primitive.transform.localScale *= 0.2f;
            }
        }
        
        [Button("Show Right Back Area")]
        public void ShowRightArea()
        {
            foreach (var point in _right_leftBackAreaPoints.movementAreaPoints)
            {
                var primitive = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                primitive.transform.position = transform.position = new Vector3(point.x, 1f, point.y);
                primitive.transform.localScale *= 0.2f;
            }
        }
        
        public void InitializeAreas()
        {
            InitAreaPoints(ref _left_rightBackAreaPoints, ref _right_rightBackAreaPoints, rightBackArea);
            InitAreaPoints(ref _left_centerBackAreaPoints, ref _right_centerBackAreaPoints, centerBackArea);
            InitAreaPoints(ref _left_leftBackAreaPoints, ref _right_leftBackAreaPoints, leftBackArea);
            InitAreaPoints(ref _left_rightMidfielderAreaPoints, ref _right_rightMidfielderAreaPoints, rightMidfielderArea);
            InitAreaPoints(ref _left_centerMidfielderAreaPoints, ref _right_centerMidfielderAreaPoints, centerMidfielderArea);
            InitAreaPoints(ref _left_leftMidfielderAreaPoints, ref _right_leftMidfielderAreaPoints, leftMidfielderArea);
            InitAreaPoints(ref _left_rightWingAreaPoints, ref _right_rightWingAreaPoints, rightWingArea);
            InitAreaPoints(ref _left_leftWingAreaPoints, ref _right_leftWingAreaPoints, leftWingArea);
            InitAreaPoints(ref _left_centerForwardAreaPoints, ref _right_centerForwardAreaPoints, centerForwardArea);
            InitAreaPoints(ref _left_strikerAreaPoints, ref _right_strikerAreaPoints, strikerArea);
           
            InitAreaPoints(ref _left_crossAreaPoints, ref _right_crossAreaPoints, crossArea);
            InitAreaPoints(ref _left_assistPassAreaPoints, ref _right_assistPassAreaPoints, assistPassArea);
        }
        
        public Vector2Int GetClosestTileInsideAreaTo(AthleteBehaviour athleteOnArea, AthleteBehaviour to)
        {
            return GetClosestTileInsideAreaTo(athleteOnArea, to.CurrentTile);
        }

        
        public List<Vector2Int> GetMovementAreaCoords(AthleteBehaviour athleteWithArea)
        {
            return GetAthleteArea(athleteWithArea, AreaType.Movement); // TODO: Not ensuring immutability
        }
        
        public Vector2Int GetClosestTileInsideAreaTo(AthleteBehaviour athleteOnArea, TileBehaviour to)
        {
            var movementArea = GetAthleteArea(athleteOnArea, AreaType.Movement);
            return GetClosestPoint(movementArea, to.Coords);
        }
        
        public bool IsInsideMovementArea(AthleteBehaviour athlete)
        { 
            return IsPointInsideArea(athlete, athlete.CurrentTile.Coords);
        }

        public bool IsEnableToCross(AthleteBehaviour athlete)
        {
            if (athlete.Owner.CurrentFieldSide == FieldSide.Left)
                return IsPointInsideArea(_left_crossAreaPoints.movementAreaPoints, athlete.CurrentTile.Coords);
            
            return IsPointInsideArea(_right_crossAreaPoints.movementAreaPoints, athlete.CurrentTile.Coords);
        }
        
        public bool IsEnableToAssist(AthleteBehaviour athlete)
        {
            if (athlete == null)
            {
                Debug.LogWarning("There is not a valid athlete selected.");
                return false;
            }
            
            if (athlete.Owner.CurrentFieldSide == FieldSide.Left)
                return IsPointInsideArea(_left_assistPassAreaPoints.movementAreaPoints, athlete.CurrentTile.Coords);
            
            return IsPointInsideArea(_right_assistPassAreaPoints.movementAreaPoints, athlete.CurrentTile.Coords);
        }

        public bool IsInShootingRange(AthleteBehaviour athlete)
        {
            var area = GetAthleteArea(athlete, AreaType.Shooting);
            return IsPointInsideArea(area, athlete.CurrentTile.Coords);
        }

        private List<Vector2Int> GetAthleteArea(AthleteBehaviour athlete, AreaType type)
        {
            if (athlete.Owner.CurrentFieldSide == FieldSide.Left)
            {
                switch (athlete.Data.Role)
                {
                    case AthleteRole.Goalkeeper:
                        break;
                    case AthleteRole.RightBack:
                        return type switch
                        {
                            AreaType.Movement => _left_rightBackAreaPoints.movementAreaPoints,
                            AreaType.Pressure => _left_rightBackAreaPoints.pressureAreaPoints,
                            AreaType.Positioning => _left_rightBackAreaPoints.positioningAreaPoints,
                            AreaType.Influence => _left_rightBackAreaPoints.influenceAreaPoints,
                            AreaType.Shooting => _left_rightBackAreaPoints.shootingAreaPoints,
                            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                        };
                    case AthleteRole.CenterBack:
                        return type switch
                        {
                            AreaType.Movement => _left_centerBackAreaPoints.movementAreaPoints,
                            AreaType.Pressure => _left_centerBackAreaPoints.pressureAreaPoints,
                            AreaType.Positioning => _left_centerBackAreaPoints.positioningAreaPoints,
                            AreaType.Influence => _left_centerBackAreaPoints.influenceAreaPoints,
                            AreaType.Shooting => _left_centerBackAreaPoints.shootingAreaPoints,
                            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                        };
                    case AthleteRole.LeftBack:
                        return type switch
                        {
                            AreaType.Movement => _left_leftBackAreaPoints.movementAreaPoints,
                            AreaType.Pressure => _left_leftBackAreaPoints.pressureAreaPoints,
                            AreaType.Positioning => _left_leftBackAreaPoints.positioningAreaPoints,
                            AreaType.Influence => _left_leftBackAreaPoints.influenceAreaPoints,
                            AreaType.Shooting => _left_leftBackAreaPoints.shootingAreaPoints,
                            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                        };
                    case AthleteRole.RightMidfielder:
                        return type switch
                        {
                            AreaType.Movement => _left_rightMidfielderAreaPoints.movementAreaPoints,
                            AreaType.Pressure => _left_rightMidfielderAreaPoints.pressureAreaPoints,
                            AreaType.Positioning => _left_rightMidfielderAreaPoints.positioningAreaPoints,
                            AreaType.Influence => _left_rightMidfielderAreaPoints.influenceAreaPoints,
                            AreaType.Shooting => _left_rightMidfielderAreaPoints.shootingAreaPoints,
                            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                        };
                    case AthleteRole.CenterMidfielder:
                        return type switch
                        {
                            AreaType.Movement => _left_centerMidfielderAreaPoints.movementAreaPoints,
                            AreaType.Pressure => _left_centerMidfielderAreaPoints.pressureAreaPoints,
                            AreaType.Positioning => _left_centerMidfielderAreaPoints.positioningAreaPoints,
                            AreaType.Influence => _left_centerMidfielderAreaPoints.influenceAreaPoints,
                            AreaType.Shooting => _left_centerMidfielderAreaPoints.shootingAreaPoints,
                            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                        };
                    case AthleteRole.LeftMidfielder:
                        return type switch
                        {
                            AreaType.Movement => _left_leftMidfielderAreaPoints.movementAreaPoints,
                            AreaType.Pressure => _left_leftMidfielderAreaPoints.pressureAreaPoints,
                            AreaType.Positioning => _left_leftMidfielderAreaPoints.positioningAreaPoints,
                            AreaType.Influence => _left_leftMidfielderAreaPoints.influenceAreaPoints,
                            AreaType.Shooting => _left_leftMidfielderAreaPoints.shootingAreaPoints,
                            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                        };
                    case AthleteRole.RightWing:
                        return type switch
                        {
                            AreaType.Movement => _left_rightWingAreaPoints.movementAreaPoints,
                            AreaType.Pressure => _left_rightWingAreaPoints.pressureAreaPoints,
                            AreaType.Positioning => _left_rightWingAreaPoints.positioningAreaPoints,
                            AreaType.Influence => _left_rightWingAreaPoints.influenceAreaPoints,
                            AreaType.Shooting => _left_rightWingAreaPoints.shootingAreaPoints,
                            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                        };
                    case AthleteRole.LeftWing:
                        return type switch
                        {
                            AreaType.Movement => _left_leftWingAreaPoints.movementAreaPoints,
                            AreaType.Pressure => _left_leftWingAreaPoints.pressureAreaPoints,
                            AreaType.Positioning => _left_leftWingAreaPoints.positioningAreaPoints,
                            AreaType.Influence => _left_leftWingAreaPoints.influenceAreaPoints,
                            AreaType.Shooting => _left_leftWingAreaPoints.shootingAreaPoints,
                            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                        };
                    case AthleteRole.CenterForward:
                        return type switch
                        {
                            AreaType.Movement => _left_centerForwardAreaPoints.movementAreaPoints,
                            AreaType.Pressure => _left_centerForwardAreaPoints.pressureAreaPoints,
                            AreaType.Positioning => _left_centerForwardAreaPoints.positioningAreaPoints,
                            AreaType.Influence => _left_centerForwardAreaPoints.influenceAreaPoints,
                            AreaType.Shooting => _left_centerForwardAreaPoints.shootingAreaPoints,
                            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                        };
                    case AthleteRole.Striker:
                        return type switch
                        {
                            AreaType.Movement => _left_strikerAreaPoints.movementAreaPoints,
                            AreaType.Pressure => _left_strikerAreaPoints.pressureAreaPoints,
                            AreaType.Positioning => _left_strikerAreaPoints.positioningAreaPoints,
                            AreaType.Influence => _left_strikerAreaPoints.influenceAreaPoints,
                            AreaType.Shooting => _left_strikerAreaPoints.shootingAreaPoints,
                            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                        };
                    default:
                        throw new ArgumentOutOfRangeException();
                }
                return null;
            }
            switch (athlete.Data.Role)
            {
                case AthleteRole.Goalkeeper:
                    break;
                case AthleteRole.RightBack:
                    return type switch
                    {
                        AreaType.Movement => _right_rightBackAreaPoints.movementAreaPoints,
                        AreaType.Pressure => _right_rightBackAreaPoints.pressureAreaPoints,
                        AreaType.Positioning => _right_rightBackAreaPoints.positioningAreaPoints,
                        AreaType.Influence => _right_rightBackAreaPoints.influenceAreaPoints,
                        AreaType.Shooting => _right_rightBackAreaPoints.shootingAreaPoints,
                        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                    };
                case AthleteRole.CenterBack:
                    return type switch
                    {
                        AreaType.Movement => _right_centerBackAreaPoints.movementAreaPoints,
                        AreaType.Pressure => _right_centerBackAreaPoints.pressureAreaPoints,
                        AreaType.Positioning => _right_centerBackAreaPoints.positioningAreaPoints,
                        AreaType.Influence => _right_centerBackAreaPoints.influenceAreaPoints,
                        AreaType.Shooting => _right_centerBackAreaPoints.shootingAreaPoints,
                        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                    };
                case AthleteRole.LeftBack:
                    return type switch
                    {
                        AreaType.Movement => _right_leftBackAreaPoints.movementAreaPoints,
                        AreaType.Pressure => _right_leftBackAreaPoints.pressureAreaPoints,
                        AreaType.Positioning => _right_leftBackAreaPoints.positioningAreaPoints,
                        AreaType.Influence => _right_leftBackAreaPoints.influenceAreaPoints,
                        AreaType.Shooting => _right_leftBackAreaPoints.shootingAreaPoints,
                        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                    };
                case AthleteRole.RightMidfielder:
                    return type switch
                    {
                        AreaType.Movement => _right_rightMidfielderAreaPoints.movementAreaPoints,
                        AreaType.Pressure => _right_rightMidfielderAreaPoints.pressureAreaPoints,
                        AreaType.Positioning => _right_rightMidfielderAreaPoints.positioningAreaPoints,
                        AreaType.Influence => _right_rightMidfielderAreaPoints.influenceAreaPoints,
                        AreaType.Shooting => _right_rightMidfielderAreaPoints.shootingAreaPoints,
                        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                    };
                case AthleteRole.CenterMidfielder:
                    return type switch
                    {
                        AreaType.Movement => _right_centerMidfielderAreaPoints.movementAreaPoints,
                        AreaType.Pressure => _right_centerMidfielderAreaPoints.pressureAreaPoints,
                        AreaType.Positioning => _right_centerMidfielderAreaPoints.positioningAreaPoints,
                        AreaType.Influence => _right_centerMidfielderAreaPoints.influenceAreaPoints,
                        AreaType.Shooting => _right_centerMidfielderAreaPoints.shootingAreaPoints,
                        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                    };
                case AthleteRole.LeftMidfielder:
                    return type switch
                    {
                        AreaType.Movement => _right_leftMidfielderAreaPoints.movementAreaPoints,
                        AreaType.Pressure => _right_leftMidfielderAreaPoints.pressureAreaPoints,
                        AreaType.Positioning => _right_leftMidfielderAreaPoints.positioningAreaPoints,
                        AreaType.Influence => _right_leftMidfielderAreaPoints.influenceAreaPoints,
                        AreaType.Shooting => _right_leftMidfielderAreaPoints.shootingAreaPoints,
                        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                    };
                case AthleteRole.RightWing:
                    return type switch
                    {
                        AreaType.Movement => _right_rightWingAreaPoints.movementAreaPoints,
                        AreaType.Pressure => _right_rightWingAreaPoints.pressureAreaPoints,
                        AreaType.Positioning => _right_rightWingAreaPoints.positioningAreaPoints,
                        AreaType.Influence => _right_rightWingAreaPoints.influenceAreaPoints,
                        AreaType.Shooting => _right_rightWingAreaPoints.shootingAreaPoints,
                        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                    };
                case AthleteRole.LeftWing:
                    return type switch
                    {
                        AreaType.Movement => _right_leftWingAreaPoints.movementAreaPoints,
                        AreaType.Pressure => _right_leftWingAreaPoints.pressureAreaPoints,
                        AreaType.Positioning => _right_leftWingAreaPoints.positioningAreaPoints,
                        AreaType.Influence => _right_leftWingAreaPoints.influenceAreaPoints,
                        AreaType.Shooting => _right_leftWingAreaPoints.shootingAreaPoints,
                        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                    };
                case AthleteRole.CenterForward:
                    return type switch
                    {
                        AreaType.Movement => _right_centerForwardAreaPoints.movementAreaPoints,
                        AreaType.Pressure => _right_centerForwardAreaPoints.pressureAreaPoints,
                        AreaType.Positioning => _right_centerForwardAreaPoints.positioningAreaPoints,
                        AreaType.Influence => _right_centerForwardAreaPoints.influenceAreaPoints,
                        AreaType.Shooting => _right_centerForwardAreaPoints.shootingAreaPoints,
                        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                    };
                case AthleteRole.Striker:
                    return type switch
                    {
                        AreaType.Movement => _right_strikerAreaPoints.movementAreaPoints,
                        AreaType.Pressure => _right_strikerAreaPoints.pressureAreaPoints,
                        AreaType.Positioning => _right_strikerAreaPoints.positioningAreaPoints,
                        AreaType.Influence => _right_strikerAreaPoints.influenceAreaPoints,
                        AreaType.Shooting => _right_strikerAreaPoints.shootingAreaPoints,
                        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
                    };
                default:
                    throw new ArgumentOutOfRangeException();
            }
            return null;
        }
        
        public bool IsAthleteInsidePressureAreaOf(AthleteBehaviour athleteWithArea, AthleteBehaviour athleteToCheck)
        {
            return IsPointInsidePressureArea(athleteWithArea, athleteToCheck.CurrentTile.Coords);
        }
        
        public bool IsAthleteInsidePositioningAreaOf(AthleteBehaviour athleteWithArea, AthleteBehaviour athleteToCheck)
        {
            return IsPointInsidePositioningArea(athleteWithArea, athleteToCheck.CurrentTile.Coords);
        }
        
        public bool IsAthleteInsideInfluenceAreaOf(AthleteBehaviour athleteWithArea, AthleteBehaviour athleteToCheck)
        {
            return IsPointInsideInfluenceArea(athleteWithArea, athleteToCheck.CurrentTile.Coords);
        }
        
        public bool IsPointInsideArea(AthleteBehaviour athlete, Vector2Int coords, AreaType areaType = AreaType.Movement)
        {
            var area = GetAthleteArea(athlete, areaType);
            return IsPointInsideArea(area, coords);
        }
        
        public bool IsPointInsidePressureArea(AthleteBehaviour athlete, Vector2Int coords)
        {
            var pressureArea = GetAthleteArea(athlete, AreaType.Pressure);
            return IsPointInsideArea(pressureArea, coords);
        }
        
        public bool IsPointInsidePositioningArea(AthleteBehaviour athlete, Vector2Int coords)
        {
            var positioningArea = GetAthleteArea(athlete, AreaType.Positioning);
            return IsPointInsideArea(positioningArea, coords);
        }
        
        public bool IsPointInsideInfluenceArea(AthleteBehaviour athlete, Vector2Int coords)
        {
            var influeceArea = GetAthleteArea(athlete, AreaType.Influence);
            return IsPointInsideArea(influeceArea, coords);
        }
        
        private bool IsPointInsideArea(List<Vector2Int> area, Vector2Int point)
        {
            foreach (var pointInArea in area)
            {
                if (pointInArea == point)
                    return true;
            }

            return false;
        }

        public Vector2Int GetClosestMovementAreaPointOf(AthleteBehaviour athlete)
        {
            var movementArea = GetAthleteArea(athlete, AreaType.Movement);
            return GetClosestPoint(movementArea, athlete.CurrentTile.Coords);
        }

        public Vector2Int GetClosestPositioningAreaPointOf(AthleteBehaviour athlete)
        {
            var positioningArea = GetAthleteArea(athlete, AreaType.Positioning);
            return GetClosestPoint(positioningArea, athlete.CurrentTile.Coords);
        }
        public Vector2Int GetClosestInfluenceAreaPointOf(AthleteBehaviour athlete)
        {
            var influenceArea = GetAthleteArea(athlete, AreaType.Influence);
            return GetClosestPoint(influenceArea, athlete.CurrentTile.Coords);
        }
        
        private Vector2Int GetClosestPoint(List<Vector2Int> points, Vector2Int currentTileCoords)
        {
            return points.OrderBy(point => Vector2Int.Distance(point, currentTileCoords)).FirstOrDefault();
        }

        private void InitAreaPoints(ref AreaPoints leftAreaPoints, ref AreaPoints rightAreaPoints, AthleteMovementAreaSettings area)
        {
            leftAreaPoints = new AreaPoints();
            rightAreaPoints = new AreaPoints();
            
            for (int i = 0; i < area.validMovementArea.GetLength(0); i++)
            {
                for (int j = 0; j < area.validMovementArea.GetLength(1); j++)
                {
                    if (area.validMovementArea[i, j] != true) continue;

                    leftAreaPoints.movementAreaPoints.Add(new Vector2Int(i, j));
                    rightAreaPoints.movementAreaPoints.Add(ArrayUtils.GetReflexElementOf(new Vector2Int(i, j), ref area.validMovementArea));
                }
            }
            for (int i = 0; i < area.pressureMovementArea.GetLength(0); i++)
            {
                for (int j = 0; j < area.pressureMovementArea.GetLength(1); j++)
                {
                    if (area.pressureMovementArea[i, j] != true) continue;

                    leftAreaPoints.pressureAreaPoints.Add(new Vector2Int(i, j));
                    rightAreaPoints.pressureAreaPoints.Add(ArrayUtils.GetReflexElementOf(new Vector2Int(i, j), ref area.pressureMovementArea));
                }
            }
            
            for (int i = 0; i < area.positioningMovementArea.GetLength(0); i++)
            {
                for (int j = 0; j < area.positioningMovementArea.GetLength(1); j++)
                {
                    if (area.positioningMovementArea[i, j] != true) continue;

                    leftAreaPoints.positioningAreaPoints.Add(new Vector2Int(i, j));
                    rightAreaPoints.positioningAreaPoints.Add(ArrayUtils.GetReflexElementOf(new Vector2Int(i, j), ref area.positioningMovementArea));
                }
            }
            
            for (int i = 0; i < area.influenceMovementArea.GetLength(0); i++)
            {
                for (int j = 0; j < area.influenceMovementArea.GetLength(1); j++)
                {
                    if (area.influenceMovementArea[i, j] != true) continue;

                    leftAreaPoints.influenceAreaPoints.Add(new Vector2Int(i, j));
                    rightAreaPoints.influenceAreaPoints.Add(ArrayUtils.GetReflexElementOf(new Vector2Int(i, j), ref area.influenceMovementArea));
                }
            }
            
            for (int i = 0; i < area.shootingMovementArea.GetLength(0); i++)
            {
                for (int j = 0; j < area.shootingMovementArea.GetLength(1); j++)
                {
                    if (area.shootingMovementArea[i, j] != true) continue;

                    leftAreaPoints.shootingAreaPoints.Add(new Vector2Int(i, j));
                    rightAreaPoints.shootingAreaPoints.Add(ArrayUtils.GetReflexElementOf(new Vector2Int(i, j), ref area.shootingMovementArea));
                }
            }
        }
    }
}