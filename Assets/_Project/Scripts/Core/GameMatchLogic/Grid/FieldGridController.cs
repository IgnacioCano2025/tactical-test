using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.Ball;
using TS._Project.Scripts.Core.GameMatchLogic.Grid.Shapes;
using TS._Project.Scripts.Utilities;
using TS._Project.Scripts.Utilities.Dependencies;
using TS._Project.Scripts.Utilities.Math;
using Unity.Mathematics;
using UnityEngine;
using Random = System.Random;

namespace TS._Project.Scripts.Core.GameMatchLogic.Grid
{
    public enum GoalPosition
    {
        Left,
        Right
    }

    public enum GridDirection
    {
        Left,
        Right,
        Up,
        Down,
        UpRight,
        UpLeft,
        DownRight,
        DownLeft
    }

    public enum FieldCorner
    {
        UpperLeft,
        UpperRight,
        LowerLeft,
        LowerRight
    }

    public class FieldGridController : MonoBehaviour
    {
        private IFieldGridProvider _fieldFieldGridProvider;
        [AssetsOnly]
        [SerializeField] private GameObject fieldGridPrefab;
        [SerializeField] private List<GoalBehaviour> goals;
        [SerializeField] private MovementAreas movementAreas;

        [Header("Dependencies")]
        [SerializeField] private GridCollisionDetector gridCollisionDetector;

        public TileBehaviour KickOffTileLocal { get; private set; }// TODO: Remove
        public TileBehaviour KickOffTileVisitor { get; private set; } // TODO: Remove

        private GameMatchSettings _matchSettings;
        private TileBehaviour[,] _tileBehaviours;
        private List<AthleteBehaviour> _athletesOnThePitch;
        private AthleteBehaviour _currentAthleteWithBall;
        private BallBehaviour _ball;
        private IGridShapeProvider _shapeProvider;

        public async void Init(IFieldGridProvider fieldFieldGridProvider, BallBehaviour ball, GameMatchSettings matchSettings)
        {
            _fieldFieldGridProvider = fieldFieldGridProvider;
            _athletesOnThePitch = new List<AthleteBehaviour>();
            _ball = ball;
            _matchSettings = matchSettings;
            movementAreas.InitializeAreas();
            _shapeProvider = ServiceLocator.Instance.GetService<IGridShapeProvider>();


            await BuildInGameGrid();
        }

        public void SetGoal(AthleteBehaviour goalkeeper, GoalPosition position)
        {
            switch (position)
            {
                case GoalPosition.Left:
                    goals[(int)GoalPosition.Left].Goalkeeper = goalkeeper;
                    break;
                case GoalPosition.Right:
                    goals[(int)GoalPosition.Right].Goalkeeper = goalkeeper;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(position), position, null);
            }
        }

        public void SetGoals()
        {
            var goalkeepers = _athletesOnThePitch
                .Where(athlete => athlete.Data.Role == AthleteRole.Goalkeeper)
                .ToList();

            for (int i = 0; i < goals.Count; i++)
                goals[i].Goalkeeper = goalkeepers[i];
        }

        public bool TryMoveAthleteToTile(AthleteBehaviour athlete, TileBehaviour tileToMoveOn)
        {
            if (tileToMoveOn.IsOccupied)
            {
                Debug.LogWarning($"The Tile: {tileToMoveOn.Coords} is occupied.");
                return false;
            }

            if (!IsInReach(athlete, tileToMoveOn))
            {
                Debug.LogWarning($"The Tile: {tileToMoveOn.Coords} is not in reach.");

                return false;
            }

            var previousAthleteTile = athlete.CurrentTile;

            tileToMoveOn.Athlete = athlete;
            athlete.CurrentTile = tileToMoveOn;

            previousAthleteTile.Athlete = null;

            return true;
        }

        public bool IsMovePossible(AthleteBehaviour athlete, TileBehaviour tileToMoveOn)
        {
            if (tileToMoveOn.IsOccupied)
            {
                Debug.LogWarning($"The Tile: {tileToMoveOn.Coords} is occupied.");
                return false;
            }

            if (IsInReach(athlete, tileToMoveOn)) return true;

            Debug.LogWarning($"The Tile: {tileToMoveOn.Coords} is not in reach.");
            return false;
        }

        public bool IsInReach(AthleteBehaviour athleteA, AthleteBehaviour athleteB)
        {
            return IsInReach(athleteA, athleteB.CurrentTile);
        }

        private bool IsInReach(AthleteBehaviour athlete, TileBehaviour tileToMoveOn)
        {
            return GetTilesAround(athlete.CurrentTile, 3).Contains(tileToMoveOn);
        }

        public void SetBallToAthlete(AthleteBehaviour athlete)
        {
            SetBallToAthlete(athlete, _ball);
        }

        public void SetBallToAthlete(AthleteBehaviour athlete, BallBehaviour ball)
        {
            if (_currentAthleteWithBall != null)
            {
                _currentAthleteWithBall.Ball = null;
                _currentAthleteWithBall.HasTheBall = false;
            }

            _currentAthleteWithBall = athlete;
            _currentAthleteWithBall.HasTheBall = true; // Note: This might prove useful in queries. will see...
            _currentAthleteWithBall.Ball = ball;
        }

        public AthleteBehaviour GetAthleteWithTheBall()
        {
            var athleteWithBall = _athletesOnThePitch.FirstOrDefault(athlete => athlete.HasTheBall);
            return athleteWithBall;
        }

        //TODO: This might be better handled by a "AthletesManager" that manages athletes on the pitch. Here is fine by now.
        public AthleteBehaviour GetRandomAthlete()
        {
            var rand = new Random();
            var randomAthlete = _athletesOnThePitch.ElementAt(rand.Next(_athletesOnThePitch.Count));
            return randomAthlete;
        }

        public TileBehaviour GetRandomTile()
        {
            int xIndex = UnityEngine.Random.Range(0, _tileBehaviours.GetLength(0));
            int yIndex = UnityEngine.Random.Range(0, _tileBehaviours.GetLength(1));

            return GetTileAt(new Vector2Int(xIndex, yIndex));
        }

        public List<TileBehaviour> GetRandomNonAdyacentTiles(int amountOfTiles, bool[,] area = null )
        {
            var randomTilesToReturn = new List<TileBehaviour>();
            var forbiddenTiles = new List<TileBehaviour>();

            if (area != null)
            {
                for (int i = 0; i < area.GetLength(0); i++) //Being a mirrored layout, could we get through the list in half of the length?
                {
                    for (int j = 0; j < area.GetLength(1); j++)
                    {
                        if (area[i, j] is true) continue;

                        forbiddenTiles.Add(GetTileAt(new Vector2Int(i, j)));
                    }
                }
            }

            while (randomTilesToReturn.Count < amountOfTiles)
            {
                var randomTile = GetRandomTile();

                if (!forbiddenTiles.Contains(randomTile) && !randomTilesToReturn.Contains(randomTile) &&
                    !randomTile.IsOccupied)
                {
                    randomTilesToReturn.Add(randomTile);
                    forbiddenTiles.AddRange(randomTile.Neighbours);
                }
            }

            return randomTilesToReturn;
        }

        public TileBehaviour GetTileAt(Vector2Int coords)
        {
            if (ArrayUtils.ExistsIndexOf(coords, ref _tileBehaviours)) 
                return _tileBehaviours[coords.x, coords.y];
            
            //Debug.LogWarning("The tile doesn't exist.");
            return null;
        }

        public List<TileBehaviour> GetTilesAt(List<Vector2Int> coords)
        {
            return coords.Select(GetTileAt).Where(tile => tile != null).ToList();
        }
        
        public List<TileBehaviour> GetTilesWithingRange(Vector2Int center, float range)
        {
           return _tileBehaviours.Cast<TileBehaviour>().Where(tile => Vector2Int.Distance(center, tile.Coords) <= range).ToList();
        }
        
        public TileBehaviour GetTileFrom(Vector2Int coords, GridDirection direction)
        {
            Vector2Int tileCoords = new Vector2Int();
            
            switch(direction)
            {
                case GridDirection.Left:
                    tileCoords = new Vector2Int(0, -1) + coords;
                    break;
                case GridDirection.Right:
                    tileCoords = new Vector2Int(0, 1) + coords;
                    break;
                case GridDirection.Up:
                    tileCoords = new Vector2Int(1, 0) + coords;
                    break;
                case GridDirection.Down:
                    tileCoords = new Vector2Int(-1, 0) + coords;
                    break;
                case GridDirection.UpRight:
                    tileCoords = new Vector2Int(0, 1) + new Vector2Int(1,0) + coords;
                    break;
                case GridDirection.UpLeft:
                    tileCoords = new Vector2Int(0, -1) + new Vector2Int(1,0) + coords;
                    break;
                case GridDirection.DownRight:
                    tileCoords = new Vector2Int(0, 1) + new Vector2Int(-1,0) + coords;
                    break;
                case GridDirection.DownLeft:
                    tileCoords = new Vector2Int(0, -1) + new Vector2Int(-1,0) + coords;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(direction), direction, null);
            }
            
            if (ArrayUtils.ExistsIndexOf(tileCoords, ref _tileBehaviours)) 
                return _tileBehaviours[tileCoords.x, tileCoords.y];
            
            Debug.LogWarning("The tile doesn't exist.");
            return null;
        }
        
        // TODO: Find cleaner way
        public List<TileBehaviour> GetTilesBehind(AthleteBehaviour athlete, int i)
        {
            var backTiles = new List<TileBehaviour>();

            TileBehaviour backUp = null;
            TileBehaviour backDown = null;
            TileBehaviour back = null;

            if (athlete.Owner.CurrentFieldSide == FieldSide.Left)
            {
                back = GetTileAt(athlete.CurrentTile.Coords + Vector2Int.down);
                backUp = GetTileAt(athlete.CurrentTile.Coords + Vector2Int.down + Vector2Int.right);
                backDown = GetTileAt(athlete.CurrentTile.Coords + Vector2Int.down + Vector2Int.left);
            }
            if (athlete.Owner.CurrentFieldSide == FieldSide.Right)
            {
                back = GetTileAt(athlete.CurrentTile.Coords + Vector2Int.up);
                backUp = GetTileAt(athlete.CurrentTile.Coords + Vector2Int.up + Vector2Int.right);
                backDown = GetTileAt(athlete.CurrentTile.Coords + Vector2Int.up + Vector2Int.left);
            }

            if (back != null)
                backTiles.Add(back);
            if (backUp != null)
                backTiles.Add(backUp);
            if (backDown != null)
                backTiles.Add(backDown);

            return backTiles;
        }
      
        // TODO: Find cleaner way
        public List<TileBehaviour> GetTilesAhead(AthleteBehaviour athlete, int i)
        {
            var backTiles = new List<TileBehaviour>();

            TileBehaviour frontUp = null;
            TileBehaviour frontDown = null;
            TileBehaviour front = null;

            if (athlete.Owner.CurrentFieldSide == FieldSide.Left)
            {
                front = GetTileAt(athlete.CurrentTile.Coords + MatrixUtils.Right(1));
                frontUp = GetTileAt(athlete.CurrentTile.Coords + MatrixUtils.Right(1) + MatrixUtils.Up(1));
                frontDown = GetTileAt(athlete.CurrentTile.Coords + MatrixUtils.Right(1)+ MatrixUtils.Down(1));
            }
            if (athlete.Owner.CurrentFieldSide == FieldSide.Right)
            {
                front = GetTileAt(athlete.CurrentTile.Coords + MatrixUtils.Left(1));
                frontUp = GetTileAt(athlete.CurrentTile.Coords + MatrixUtils.Left(1) + MatrixUtils.Up(1));
                frontDown = GetTileAt(athlete.CurrentTile.Coords + MatrixUtils.Left(1)+ MatrixUtils.Down(1));
            }

            if (front != null)
                backTiles.Add(front);
            if (frontUp != null)
                backTiles.Add(frontUp);
            if (frontDown != null)
                backTiles.Add(frontDown);

            return backTiles;
        }

        public List<TileBehaviour> GetTilesAroundInShape(TileBehaviour center, int radius, IGridShape gridShape)
        {
            var tilesAround = new List<TileBehaviour>();
            List<Vector2Int> points;
            
            switch (gridShape)
            {
                case Crux crux:
                    points = _shapeProvider.GetCrux(center.Coords, radius).ToList();
                    foreach (var point in points)
                        tilesAround.Add(GetTileAt(point));
                    tilesAround.RemoveAll(tile => tile == null || tile.Coords == center.Coords);
                    return tilesAround;
                case Circle circle:
                    points = _shapeProvider.GetCircle(center.Coords, radius).ToList();
                    foreach (var point in points)
                        tilesAround.Add(GetTileAt(point));
                    tilesAround.RemoveAll(tile => tile == null || tile.Coords == center.Coords);
                    return tilesAround;
                case Square square:
                    points = _shapeProvider.GetSquare(center.Coords, radius).ToList();
                    foreach (var point in points)
                        tilesAround.Add(GetTileAt(point));
                    tilesAround.RemoveAll(tile => tile == null || tile.Coords == center.Coords);
                    return tilesAround;
                default:
                    throw new ArgumentOutOfRangeException(nameof(gridShape));
            }
        }
        
        public List<TileBehaviour> GetTilesAround(TileBehaviour center, int radius)
        {
            var tilesAround = new List<TileBehaviour>();
            List<Vector2Int> points;
            
            switch (radius)
            {
                /*
                case 1:
                {
                    points = _shapeProvider.GetSquare(center.Coords, 1).ToList();
                    foreach (var point in points)
                        tilesAround.Add(GetTileAt(point));
                    tilesAround.RemoveAll(tile => tile == null || tile.Coords == center.Coords);
            
                    return tilesAround;
                }*/
                case 1:
                {
                    points = _shapeProvider.GetCrux(center.Coords, 1).ToList();
                    foreach (var point in points)
                        tilesAround.Add(GetTileAt(point));
                    tilesAround.RemoveAll(tile => tile == null || tile.Coords == center.Coords);
            
                    return tilesAround;
                }
                case 2:
                {
                    points = _shapeProvider.GetCrux(center.Coords, 2).ToList();
                    foreach (var point in points)
                        tilesAround.Add(GetTileAt(point));
                    tilesAround.RemoveAll(tile => tile == null || tile.Coords == center.Coords);
            
                    return tilesAround;
                }
                case 3:
                {
                    points = _shapeProvider.GetCircle(center.Coords, 2).ToList();
                    foreach (var point in points)
                        tilesAround.Add(GetTileAt(point));
                    tilesAround.RemoveAll(tile => tile == null || tile.Coords == center.Coords);
            
                    return tilesAround;
                }
                default:
                    return null;
            }
        }
        
        public List<TileBehaviour> GetRangeTiles(TileBehaviour center, int radius)
        {
            var tilesAround = GetTilesAround(center, radius);
            tilesAround.Add(center);
            return tilesAround;
        }
        
        public List<TileBehaviour> GetTilesBetween(TileBehaviour from, TileBehaviour to)
        {
            return gridCollisionDetector.GetTilesBetween(from, to);
        }

        public List<AthleteBehaviour> GetAthletesBetween(TileBehaviour from, TileBehaviour to)
        {
            var tilesBetween = gridCollisionDetector.GetTilesBetween(from, to);
            return (from tile in tilesBetween where tile.IsOccupied select tile.Athlete).ToList();
        }

        public List<AthleteBehaviour> GetOpponentAthletesBetween(TileBehaviour from, TileBehaviour to,
            LocalPlayer player)
        {
            return GetAthletesBetween(from, to).Where(athlete => athlete.Owner != player).ToList();
        }
        
        public AthleteBehaviour GetAthleteAt(Vector2Int coords)
        {
            // TODO: This method is not safe at all.
            var athlete = _tileBehaviours[coords.x, coords.y].Athlete;

            return athlete != null ? athlete : null;
        }

        public TileBehaviour GetShortestPathToMovementAreaOf(AthleteBehaviour athlete)
        {
            var closestAreaTile = GetTileAt(movementAreas.GetClosestMovementAreaPointOf(athlete));

            return GetShortestPath(athlete.CurrentTile, closestAreaTile);
        }
        
        public TileBehaviour GetShortestPathToPositioningAreaOf(AthleteBehaviour athlete)
        {
            var closestAreaTile = GetTileAt(movementAreas.GetClosestPositioningAreaPointOf(athlete));

            return GetShortestPath(athlete.CurrentTile, closestAreaTile);
        }
        
        public TileBehaviour GetShortestPathToInfluenceAreaOf(AthleteBehaviour athlete)
        {
            var closestAreaTile = GetTileAt(movementAreas.GetClosestInfluenceAreaPointOf(athlete));

            return GetShortestPath(athlete.CurrentTile, closestAreaTile);
        }
        
        public TileBehaviour GetShortestPathToBall(TileBehaviour from) => 
            GetShortestPath(from, GetAthleteWithTheBall().CurrentTile);
        
        public TileBehaviour GetShortestPath(TileBehaviour from, TileBehaviour to)
        {
            // TODO: Implementing an A* pathfinding. and returning a Queue

            if (from == null || to == null)
            {
                Debug.LogWarning("Imposible Path");
                return null;
            }
            
            //TODO: What if all the tiles around are occupied?
            return GetTilesAround(from, 1)
                .Where(tile => !tile.IsOccupied)
                .OrderBy(tile => Vector2Int.Distance(tile.Coords, to.Coords))
                .FirstOrDefault();
        }

        
        public bool IsInsideOwnMovementArea(AthleteBehaviour athlete)
        {
            return movementAreas.IsInsideMovementArea(athlete);
        }

        public bool IsTileInsideAthleteArea(AthleteBehaviour athlete, TileBehaviour tileToCheck)
        {
            return movementAreas.IsPointInsideArea(athlete, tileToCheck.Coords);
        }
        
        public TileBehaviour GetPathInsideAreaTo(AthleteBehaviour athleteOnArea, AthleteBehaviour to)
        {
            bool isInsideArea = movementAreas.IsPointInsideArea(athleteOnArea, to.CurrentTile.Coords);

            if (isInsideArea)
                return GetShortestPath(athleteOnArea.CurrentTile, to.CurrentTile);

            var closestCoord = movementAreas.GetClosestTileInsideAreaTo(athleteOnArea, to);
            return _tileBehaviours[closestCoord.x, closestCoord.y];
        }

        public TileBehaviour GetPathInsideAreaTo(AthleteBehaviour athleteOnArea, TileBehaviour to)
        {
            bool isInsideArea = movementAreas.IsPointInsideArea(athleteOnArea, to.Coords);

            if (isInsideArea)
                return GetShortestPath(athleteOnArea.CurrentTile, to);

            var closestCoord = movementAreas.GetClosestTileInsideAreaTo(athleteOnArea, to);
            return GetShortestPath(athleteOnArea.CurrentTile, _tileBehaviours[closestCoord.x, closestCoord.y]);
        }
        
        public TileBehaviour GetClosestTileInsideAreaTo(AthleteBehaviour athleteOnArea, TileBehaviour to)
        {
            var closestCoord = movementAreas.GetClosestTileInsideAreaTo(athleteOnArea, to);
            return _tileBehaviours[closestCoord.x, closestCoord.y];
        }
        
        public TileBehaviour GetPathInsideAreaTo(AthleteBehaviour athleteOnArea, AthleteBehaviour to, int reach)
        {
            var closestTile = GetPathInsideAreaTo(athleteOnArea, to);
           
            return GetTilesAround(athleteOnArea.CurrentTile, 1)
                .Where(tile => movementAreas.IsPointInsideArea(athleteOnArea, tile.Coords))
                .OrderBy(tile => Vector2.Distance(tile.Coords,closestTile.Coords))
                .FirstOrDefault();
        }

        public bool IsEnableToCross(AthleteBehaviour athlete)
        {
            return movementAreas.IsEnableToCross(athlete);
        }

        public bool IsEnableToAssist(AthleteBehaviour athlete)
        {
            return movementAreas.IsEnableToAssist(athlete);
        }

        public bool IsInShootingRange(AthleteBehaviour athlete)
        {
            return movementAreas.IsInShootingRange(athlete);
        }
        
        public void ResetAllAthletesInitialPositions(LocalPlayer player)
        {
            foreach (var athlete in _athletesOnThePitch)
            {
                // NOTE: Right now is solved by TryPositionAthletes
            }
        }
        
        /*
        public async Task TryPositionAthletes(Dictionary<AthleteBehaviour, Vector2Int > squad )
        {
            var canPositionAthletes = await _fieldFieldGridProvider.TrySetAthletesPositions(squad);

            if (canPositionAthletes)
            {
                SetAthletesPositions(squad);
            }
        }
        */
        
        public void TryPositionAthletes(Dictionary<AthleteBehaviour, Vector2Int > squad )
        {
            SetKickOffPositions(squad);
        }
        private void SetKickOffPositions(Dictionary<AthleteBehaviour, Vector2Int > squad )
        {
            // TODO: The Athletes should solve their own position by a method. SetPosition por example. That will also perform the movement.
            foreach (var (key, value) in squad)
            {
                if (key.CurrentTile != null)
                    key.CurrentTile.Athlete = null;
                
                // Note: Assign athlete to Grid
                _tileBehaviours[value.x, value.y].Athlete = key;
                
                // Note: Assign the Tile to the Athlete.
                key.CurrentTile = _tileBehaviours[value.x, value.y];

                if (!_athletesOnThePitch.Contains(key))
                    _athletesOnThePitch.Add(key);

                key.KickOffTile = key.CurrentTile;
            }
        }

        private async Task BuildInGameGrid()
        {
            var fieldSize = await _fieldFieldGridProvider.GetFieldSize();

            var tilesParent = new GameObject("Tiles");
            
            _tileBehaviours = new TileBehaviour[fieldSize.x, fieldSize.y];
            
            for (int i = 0; i < fieldSize.x; i++)
            {
                for (int j = 0; j < fieldSize.y; j++)
                {
                    // TODO: Use a pooling system.
                    var newTile = Instantiate(fieldGridPrefab, new Vector3(i, 0, j),quaternion.identity).
                        GetComponent<TileBehaviour>();

                    newTile.Init(new Vector2Int(i,j));

                    if (_matchSettings.showGrid)
                        newTile.Show();
                    
                    newTile.transform.SetParent(tilesParent.transform);
                    _tileBehaviours[i, j] = newTile;
                }    
            }
            
            SetKickOffTiles(); // TODO: Remove this and make it happen in the init, to do that this method needs to be awaitable.
            SetTilesNeighbours();
        }

        private void SetKickOffTiles()
        {
            KickOffTileLocal = GetTileAt(new Vector2Int(3,5));
            KickOffTileVisitor = GetTileAt(new Vector2Int(3,6));
        }


        public List<AthleteBehaviour> GetClosestOpponentAthletesTo(TileBehaviour tile, LocalPlayer player)
        {
            return _athletesOnThePitch.OrderBy(athlete => Vector2.Distance(athlete.CurrentTile.Coords, tile.Coords))
                .Where(athlete => athlete.Owner != player).ToList();
        }
        public List<AthleteBehaviour> GetClosestAthletesTo(TileBehaviour tile)
        {
            return _athletesOnThePitch.OrderBy(athlete => Vector2.Distance(athlete.CurrentTile.Coords, tile.Coords)).ToList();
        }
        
        public AthleteBehaviour GetClosestAthleteToBall(LocalPlayer owner) =>
             GetClosestAthletesToBall(owner).FirstOrDefault();
        
        public List<AthleteBehaviour> GetClosestAthletesToBall(LocalPlayer owner)
        {
            var athleteWithBall = GetAthleteWithTheBall();

            var closestOnes = _athletesOnThePitch.Where(athlete => athlete.Owner.Equals(owner))
                .OrderBy(t => Vector2.Distance(t.CurrentTile.Coords, athleteWithBall.CurrentTile.Coords))
                .ToList();

            return closestOnes;
        }

        public AthleteBehaviour GetClosestOpponentAthleteTo(AthleteBehaviour athleteBehaviour) =>
            GetClosestOpponentAthletesTo(athleteBehaviour).FirstOrDefault();
        
        public List<AthleteBehaviour> GetClosestOpponentAthletesTo(AthleteBehaviour athleteBehaviour)
        {
            var closestOnes = _athletesOnThePitch.Where(athlete => athlete.Owner != athleteBehaviour.Owner)
                .OrderBy(t => Vector2.Distance(t.CurrentTile.Coords, athleteBehaviour.CurrentTile.Coords))
                .ToList();

            return closestOnes;
        }
        
        public AthleteBehaviour GetOpponentGoalKeeper(LocalPlayer owner)
        {
            return _athletesOnThePitch.FirstOrDefault(athlete => athlete.Owner != owner && athlete.Data.Role == AthleteRole.Goalkeeper);
        }

        public GoalBehaviour GetOpponentGoal(LocalPlayer owner)
        {
            return goals.FirstOrDefault(goal => goal.Goalkeeper.Owner != owner);
        }

        //TODO: Best case scenario the distance returned is measured in amount of movements with an int.
        public float GetAthleteDistanceToBall(AthleteBehaviour athleteBehaviour) =>
            Vector2.Distance(athleteBehaviour.CurrentTile.Coords, _currentAthleteWithBall.CurrentTile.Coords);


        public Vector3 GetRandomOutOfFieldPosition(GoalBehaviour goal)
        {
            return goal.GetRandomOutFieldPosition();
        }
        
        public void ClearGrid()
        {
            foreach (var tile in _tileBehaviours)
            {
                if (tile.Athlete != null)
                {
                    tile.Athlete.CurrentTile = null;
                    tile.Athlete = null;
                }
                tile.IsSelectable = false;
            }
        }

        public bool IsAthleteInsidePressureAreaOf(AthleteBehaviour athleteWithArea, AthleteBehaviour athleteToCheck)
        {
            return movementAreas.IsAthleteInsidePressureAreaOf(athleteWithArea, athleteToCheck);
        }
        
        public bool IsAthleteInsidePositioningAreaOf(AthleteBehaviour athleteWithArea, AthleteBehaviour athleteToCheck)
        {
            return movementAreas.IsAthleteInsidePositioningAreaOf(athleteWithArea, athleteToCheck);
        }
        
        public bool IsAthleteInsideInfluenceAreaOf(AthleteBehaviour athleteWithArea, AthleteBehaviour athleteToCheck)
        {
            return movementAreas.IsAthleteInsideInfluenceAreaOf(athleteWithArea, athleteToCheck);
        }

        public TileBehaviour GetFieldCorner(FieldCorner corner)
        {
            //TODO: Refactor to get array bounds
            switch (corner)
            {
                case FieldCorner.UpperLeft:
                    return GetTileAt(new Vector2Int(0, 0));
                case FieldCorner.UpperRight:
                    return GetTileAt(new Vector2Int(0, 11));
                case FieldCorner.LowerLeft:
                    return GetTileAt(new Vector2Int(6, 0));
                case FieldCorner.LowerRight:
                    return GetTileAt(new Vector2Int(6, 11));
                default:
                    throw new ArgumentOutOfRangeException(nameof(corner), corner, null);
            }
        }

        /// <summary>
        /// Returns the freest tiles in descending order.
        /// </summary>
        /// <param name="athleteWithArea"></param>
        /// <returns></returns>
        public List<TileBehaviour> GetFreestTilesInMovementArea(AthleteBehaviour athleteWithArea)
        {
            var owner = athleteWithArea.Owner;
            var tilesCoords = movementAreas.GetMovementAreaCoords(athleteWithArea);
            var areaTiles = new List<TileBehaviour>();

            foreach (var coord in tilesCoords)
                areaTiles.Add(GetTileAt(coord));

            return areaTiles.OrderByDescending(tile => tile.GetNumberOfOpponentsAround(owner)).ToList();
        }
        
        public TileBehaviour GetFieldCenter()
        {
            return GetTileAt(new Vector2Int(3, 6)); //TODO: Better approximate
        }
        
        private void SetTilesNeighbours()
        {
            foreach (var tile in _tileBehaviours)
            {
                tile.Neighbours = new List<TileBehaviour>();
                
                var tilesAround = GetTilesAroundInShape(tile, 1, ScriptableObject.CreateInstance<Circle>());
                
                foreach (var neighbour in tilesAround)
                    tile.Neighbours.Add(neighbour);
            }
        }

        public TileBehaviour GetClosestEmptyTile(AthleteBehaviour tackleReceiver)
        {
            var anyEmptyTileAround = tackleReceiver.CurrentTile.Neighbours.Any(t => !t.IsOccupied);

            if (anyEmptyTileAround)
            {
                Debug.LogWarning("There is an empty Tile.");
                return tackleReceiver.CurrentTile.Neighbours.FirstOrDefault(t => !t.IsOccupied);
            }

            return null;
        }
    }
}