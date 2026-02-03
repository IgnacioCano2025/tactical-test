using System;
using DG.Tweening;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.OverlayGrid
{
    public enum TileStatus
    {
        None,
        Selectable,
        NonSelectable,
        Occupied
    }
    
    public class OverlayTile: MonoBehaviour
    {
        [SerializeField] private Renderer myRenderer;
        [SerializeField] private Transform myTransform;
        
        private OverlayTileSettings _settings;
        
        public Vector2Int Coords { get; private set; }

        private TileStatus _status;
        public TileStatus Status
        {
            get => _status;

            set
            {
                _status = value;

                switch (_status)
                {
                    case TileStatus.None:
                        myRenderer.material = _settings.NonSelectableMaterial;
                        break;
                    case TileStatus.Selectable:
                        myRenderer.material = _settings.SelectableMaterial;
                        break;
                    case TileStatus.NonSelectable:
                        myRenderer.material = _settings.NonSelectableMaterial;
                        break;
                    case TileStatus.Occupied:
                        myRenderer.material = _settings.OccupiedMaterial;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }
        
        private Vector3 _initialPosition;
        private Vector3 _defaultLocalScale;
        
        public void Initialize(Vector2Int coords, OverlayTileSettings settings)
        {
            Coords = coords;
            _settings = settings;
            
            _initialPosition = new Vector3(coords.x, -1f, coords.y);
            myTransform.localPosition = _initialPosition;
            _defaultLocalScale = myTransform.localScale;
            
            myRenderer.material = _settings.BaseMaterial;
            
            Hide();
        }
        
        public void Show()
        {
            myTransform.position = _initialPosition;
            myRenderer.enabled = true;
            
            PopUp();
        }
        
        private void PopUp()
        {
            var endPosition = _initialPosition + Vector3.up;
            var endScale = _defaultLocalScale;
            
            myTransform.localScale = Vector3.one * 0.05f; //TODO: Here we could use a Custom Handler
            
            transform.DOLocalMove(endPosition, _settings.MovementDuration).SetEase(_settings.MovementEaseType);
            transform.DOScale(endScale, _settings.ScaleDuration).SetEase(_settings.ScaleEaseType).SetDelay(_settings.ScaleDelay);
        }
        
        public void Hide()
        {
            myRenderer.enabled = false;
        }

        public void Highlight(bool isHighlighted)
        {
            myRenderer.material = isHighlighted? _settings.HighlightedMaterial : _settings.BaseMaterial;

            if (isHighlighted == false) //TODO: Workaround to default to its previous material.
                Status = _status;
            
        }
        
        public void ChangeSettings(OverlayTileSettings tileSettings)
        {
            _settings = tileSettings;
        }
    }
}