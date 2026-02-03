using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using UnityEngine;

namespace TS._Project.Scripts
{
    public class GridCollisionDetector : MonoBehaviour
    {
        private TileBehaviour currentFrom;
        private TileBehaviour currentTo;

        [Header("Settings")] 
        [SerializeField] private float radius;

        
        [SerializeField] private bool showEditorSettings;
        
        [ShowIf("showEditorSettings")]
        [SerializeField] [Range(10, 100)]private int sphereCastLevelOfDetail;
        
        //TODO: Remove after proper testing
        [Button("Get Tiles Between")]
        public void Test()
        {
            //GetAllTilesInTrajectory(currentFrom, currentTo);
            var tiles = GetTilesBetween(currentFrom, currentTo);

            foreach (var tile in tiles)
            {
                Debug.LogWarning($"Tile: {tile.gameObject.name}", tile);
            }
        }

        public List<TileBehaviour> GetTilesBetween(TileBehaviour from, TileBehaviour to)
        {
            return GetAllTilesInTrajectory(from, to).Where(tile => tile != from && tile != to).ToList();
        }
        
        public List<TileBehaviour> GetAllTilesInTrajectory(TileBehaviour from, TileBehaviour to)
        {
            var tilesBetween = new List<TileBehaviour>();
            Vector3 direction = (to.WorldPosition - from.WorldPosition).normalized;
            float distance = Vector3.Distance(from.WorldPosition, to.WorldPosition);
            
            RaycastHit[] results = new RaycastHit[20];
            var size = Physics.SphereCastNonAlloc(from.WorldPosition, radius, direction, results, distance);
            
            for (int i = 0; i < size; i++)
            {
                var tile = results[i].collider.GetComponent<TileBehaviour>();
                if (tile != null)
                    tilesBetween.Add(tile);        
            }

            return tilesBetween;
        }
        
        
        void OnDrawGizmos()
        {
            if (!gameObject.activeSelf || !Application.isPlaying) return;
            if (currentFrom == null || currentTo == null)
                return;

            Gizmos.color = Color.red;
                    
            for (int i = 0; i < sphereCastLevelOfDetail; i++)
            {
                Vector3 currentSpherePosition =
                    Vector3.Lerp(currentFrom.WorldPosition, currentTo.WorldPosition, i / (float)sphereCastLevelOfDetail);
                Gizmos.DrawSphere(currentSpherePosition, radius);
            }
        }
    }
}
