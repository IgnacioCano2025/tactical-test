using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.OverlayGrid
{
    [CreateAssetMenu(menuName = "Tactical Strikers/Graphics/OverLay Grid/Tile Settings", fileName = "Overlay Tile Settings", order = 0)]
    public class OverlayTileSettings: ScriptableObject
    {
        [Header("General Settings")] 
        public bool ShowAllTilesAtOnce;

        [ShowIf("ShowAllTilesAtOnce"), Range(0f, 1f)]
        public float DelayBetweenTiles;
        
        [Header("PopUp Settings")] 
        public Ease MovementEaseType;
        public float MovementDuration;
        public Ease ScaleEaseType;
        public float ScaleDuration;
        public float ScaleDelay;

        [Header("Color Settings")] 
        public Material BaseMaterial;
        public Material HighlightedMaterial;
       
        public Material SelectableMaterial;
        public Material NonSelectableMaterial;
        public Material OccupiedMaterial;
    }
}