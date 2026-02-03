using System;
using Ara;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Ball
{
    public enum TrailMode
    {
        None,
        Pass,
        Shoot
    }
    
    public class BallGraphicsController : MonoBehaviour
    {
        [Title("Dependencies")]
        [SerializeField] private QuickOutline _outline;

        [Title("Settings")]
        [SerializeField] private float defaultWidth;
        [SerializeField] private float highlightWidth;

        [Title("Trails")] 
        [SerializeField] private AraTrail passTrail;
        [SerializeField] private AraTrail shootTrail;
        
        private Color _defaultColor;
        private Color _highlightColor;

        private void Start()
        {
            SetTrail(TrailMode.Pass);
        }

        public void SetTrail(TrailMode mode)
        {
            switch (mode)
            {
                case TrailMode.None:
                    passTrail.emit = false;
                    shootTrail.emit = false;
                    break;
                case TrailMode.Pass:
                    passTrail.emit = true;
                    shootTrail.emit = false;
                    break;
                case TrailMode.Shoot:
                    passTrail.emit = false;
                    shootTrail.emit = true;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(mode), mode, null);
            }
        }
        
        public void SetDefaultColor(Color defaultColor)
        {
            _defaultColor = defaultColor;
            _outline.OutlineColor = _defaultColor;
        }

        public void SetHighlightColor(Color highlightColor)
        {
            _highlightColor = highlightColor;
        }

        public void SetHighlightWidth(float width)
        {
            highlightWidth = width;
        }
        
        public void SetDefaultWidth(float width)
        {
            defaultWidth = width;
        }
        
        public void Highlight(bool isOn)
        {
            if (isOn)
            {
                _outline.OutlineColor = _highlightColor;
                DOTween.To(() => _outline.OutlineWidth, (val) => _outline.OutlineWidth = val, highlightWidth, 0.2f);
                return;
            }

            DOTween.To(() => _outline.OutlineWidth, (val) => _outline.OutlineWidth = val, defaultWidth, 0.2f);
            _outline.OutlineColor = _defaultColor;
        }
        
        public void SwitchOutline(bool isOn)
        {
            if (isOn)
            {
                DOTween.To(() => _outline.OutlineWidth, (val) => _outline.OutlineWidth = val, defaultWidth, 0.2f);
                return;
            }
            
            DOTween.To(() => _outline.OutlineWidth, (val) => _outline.OutlineWidth = val, 0, 0.2f);
        }
    }
}