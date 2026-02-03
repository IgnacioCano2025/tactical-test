using System;
using System.Collections.Generic;
using System.Linq;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.SelectionSystem;
using TS._Project.Scripts.Utilities;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Grid
{
    public class TileBehaviour : MonoBehaviour, ISelectable
    {
        [SerializeField] private Renderer myRenderer;
        
        public event Action<TileBehaviour> OnSelected;
        public event Action OnRelease;

        public Vector2Int Coords { get; private set; }

        private AthleteBehaviour _athlete;
        public AthleteBehaviour Athlete
        {
            get => _athlete;
            set
            {
                _athlete = value;

                if (_athlete == null)
                {
                    IsOccupied = false;
                    return;
                }
                
                IsOccupied = true;
            }
        }
        public List<TileBehaviour> Neighbours { get; set; }
        public bool IsOccupied { get; private set; }
        public Vector3 WorldPosition => new Vector3(Coords.x, 0, Coords.y);
        public bool IsSelectable { get; set; }
        public bool IsWalkable { get; set; }
        
        private IDebug _debug;
        
        public void Init(Vector2Int coords)
        {
            Coords = coords;
            IsSelectable = true;
            IsWalkable = true;
            
            Hide();
            
            _debug = ServiceLocator.Instance.GetService<IDebug>();
        }
        
        public void Select()
        {
            if (!IsSelectable)
                return;
       
            _debug.Log($"TileSelected: { Coords } ");

            OnSelected?.Invoke(this);
        }

        public void Deselect()
        {
            _debug.Log($"TileDeselected: { Coords } ");

            OnRelease?.Invoke();
        }

        public void Show() =>
            myRenderer.enabled = true;
        public void Hide() =>
            myRenderer.enabled = false;

        public int GetNumberOfOpponentsAround(LocalPlayer player)
        {
            var occupiedNeighbours = Neighbours.Where(tile => tile.IsOccupied).ToList();
            return occupiedNeighbours.Count(neighbour => neighbour.Athlete.Owner != player);
        }
    }
}