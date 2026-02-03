using System.Collections.Generic;
using TS._Project.Scripts.Core.GameMatchLogic;
using TS._Project.Scripts.Utilities;
using UnityEngine;

namespace TS._Project.Scripts.SelectionSystem.Selectors
{
    // TODO: This could easly not be a Monobehaviour. Needs a workaround for the Gizmos though...
    public class RaycastSelector : MonoBehaviour, ISelector, IGameObjectInitializer
    {
        private LayerMask _detectionLayer;
        private Camera _camera;
        private RaycastHit[] _raycastHits = new RaycastHit[8];
        private float _maxRayDistance;

        private Vector2 lastTouchPosition;
        private IDebug _debug;

        // TODO: Apart from this being or not a Monobehaviour we could use a SO to configure the settings.
        public void Init(Camera camera, float maxRayDistance, LayerMask detectionLayer, IDebug debug)
        {
            _detectionLayer = detectionLayer;
            _camera = camera;
            _maxRayDistance = maxRayDistance;
            _debug = debug;
        }

        public void Initialize()
        {
            Debug.LogWarning("Touch Selector Initialized Again");
            _camera = FindObjectOfType<Camera>();
        }
        
        public bool TrySelection(Vector2 touchPosition, out ISelectable selectable)
        {
            var selectionFound = false;
            selectable = null;

            if (_camera == null)
            {
                _debug.LogWarning("There is no camera assigned");
                return false;
            }
            
            var ray = _camera.ScreenPointToRay(touchPosition);

            int hitsAmount = Physics.RaycastNonAlloc(ray, _raycastHits, _maxRayDistance, _detectionLayer);

            for (int i = 0; i < hitsAmount; i++)
            {
                var currentSelection = _raycastHits[i].collider.GetComponent<ISelectable>();
                currentSelection?.Select();

                if (currentSelection == null) continue;

                selectionFound = true;
                selectable = currentSelection;
            }

            return selectionFound;
        }

        public bool TrySelection(Vector2 touchPosition, out List<ISelectable> selectables)
        {
            var selectionFound = false;
            selectables = new List<ISelectable>();

            if (_camera == null)
            {
                _debug.LogWarning("There is no camera assigned");
                return false;
            }
            
            var ray = _camera.ScreenPointToRay(touchPosition);

            int hitsAmount = Physics.RaycastNonAlloc(ray, _raycastHits, _maxRayDistance, _detectionLayer);

            for (int i = 0; i < hitsAmount; i++)
            {
                var currentSelection = _raycastHits[i].collider.GetComponent<ISelectable>();
                currentSelection?.Select();

                if (currentSelection == null) continue;

                selectionFound = true;
                selectables.Add(currentSelection);
            }

            return selectionFound;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.DrawSphere(lastTouchPosition, 1f);
        }
    }
}