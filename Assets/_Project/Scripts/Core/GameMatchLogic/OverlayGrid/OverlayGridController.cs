using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Utilities;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.OverlayGrid
{
    public interface IOverlayGrid
    {
        public void ShowTiles(List<TileBehaviour> tiles, TileStatus status = TileStatus.None);
        public void ShowTileAt(Vector2Int coords, TileStatus status = TileStatus.None);
        public void HighlightTileAt(Vector2Int coords);
        public void HideAll();
    }

    public class OverlayGridController : MonoBehaviour, IOverlayGrid, ILateGameObjectInitializer
    {
        [Header("Dependencies")]
        [SerializeField] private OverlayTile tileToSpawn;
        [SerializeField] private Transform originPivot;
        [SerializeField] private OverlayTileSettings tileSettings;
        
        private IFieldGridProvider _fieldFieldGridProvider;
        private OverlayTile[,] tiles;

        private OverlayTile _currentHighlightedTile;

        public void LateInitialize()
        {
            Initialize();
        }
        
        public async void Initialize()
        {
            _fieldFieldGridProvider = ServiceLocator.Instance.GetService<IFieldGridProvider>();
            
            await SetUpGrid();
            
            ServiceLocator.Instance.RegisterService<IOverlayGrid>(this);
        }

        private void OnDestroy()
        {
            ServiceLocator.Instance.RemoveService<IOverlayGrid>();
        }

        private async Task SetUpGrid()
        {
            var fieldSize = await _fieldFieldGridProvider.GetFieldSize();

            tiles = new OverlayTile[fieldSize.x, fieldSize.y];

            for (int i = 0; i < tiles.GetLength(0); i++)
            {
                for (int j = 0; j < tiles.GetLength(1); j++)
                {
                    var newTile = Instantiate(tileToSpawn, originPivot);

                    newTile.Initialize(new Vector2Int(i,j), tileSettings);
                    
                    tiles[i, j] = newTile;
                }
            }
        }

        public void ShowTiles(List<TileBehaviour> tiles, TileStatus status = TileStatus.None)
        {
            var tilePositions = new List<Vector2Int>();
            
            foreach (var tile in tiles)
                tilePositions.Add(new Vector2Int(tile.Coords.x, tile.Coords.y));
            
            ShowTiles(tilePositions, status);
        }
        
        public void ShowTiles(List<Vector2Int> tilesPosition, TileStatus status = TileStatus.None)
        {
            if (tileSettings.ShowAllTilesAtOnce)
            {
                StartCoroutine(ShowTilesCoroutine(tilesPosition, status));
                return;
            }

            foreach (var index in tilesPosition)
            {
                ShowTileAt(index, status);
            }
        }

        private IEnumerator ShowTilesCoroutine(List<Vector2Int> tilesPosition, TileStatus status = TileStatus.None)
        {
            var center = new Vector2Int(3, 4);
            var orderedTiles = tilesPosition.OrderBy(position => Vector2Int.Distance(center, position)).ToList();

            HideAll();
            
            foreach (var tile in orderedTiles)
            {
                ShowTileAt(tile, status);
                yield return new WaitForSeconds(tileSettings.DelayBetweenTiles);
            }
        }

        public void ShowTileAt(Vector2Int coords, TileStatus status = TileStatus.None)
        {
            if (!ArrayUtils.ExistsIndexOf(coords, ref tiles))
                return; 
            
            tiles[coords.x, coords.y].Show();
            tiles[coords.x, coords.y].Status = status;
        }

        public void HideAll()
        {
            for (int i = 0; i < tiles.GetLength(0); i++)
            {
                for (int j = 0; j < tiles.GetLength(1); j++)
                {
                    tiles[i, j].Hide();
                    tiles[i, j].Status = TileStatus.None;
                }
            }

            if (_currentHighlightedTile != null)
                UnhighlightTileAt(_currentHighlightedTile.Coords); 
        }
        
        [Button("Reset Settings")]
        public void ResetSettings()
        {
            for (int i = 0; i < tiles.GetLength(0); i++)
            {
                for (int j = 0; j < tiles.GetLength(1); j++)
                {
                    tiles[i, j].ChangeSettings(tileSettings);
                }
            }
        }
        
        private bool ExistsTile(Vector2Int coords)
        {
            if (tiles.GetLowerBound(0) <= coords.x && tiles.GetUpperBound(0) >= coords.x &&
                (tiles.GetLowerBound(1) <= coords.y && tiles.GetUpperBound(1) >= coords.y)) return true;
            
            Debug.LogWarning("The index doesn't exists");
            return false;
        }

        public void HighlightTileAt(Vector2Int coords)
        {
            if (_currentHighlightedTile != null)
                UnhighlightTileAt(_currentHighlightedTile.Coords);
            
            _currentHighlightedTile = tiles[coords.x, coords.y];
            _currentHighlightedTile.Highlight(true);
        }

        private void UnhighlightTileAt(Vector2Int coords)
        {
            tiles[coords.x,coords.y].Highlight(false);
        }
    }
}