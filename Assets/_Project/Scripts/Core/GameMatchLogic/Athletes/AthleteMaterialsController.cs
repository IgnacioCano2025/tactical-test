using DG.Tweening;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Athletes
{
    public class AthleteMaterialsController : MonoBehaviour
    { 
        [SerializeField] private float defaultWidth;
        [SerializeField] private float highlightWidth;
        [SerializeField] private QuickOutline _outline;

        private Color _currentColor;
        private Color _highlightColor;
        private Color _defaultDefaultColor;
        
        public void SetDefaultColor(Color defaultColor)
        {
            _defaultDefaultColor = defaultColor;
            _currentColor = defaultColor;
            _outline.OutlineColor = _currentColor;
        }

        public void ResetColor()
        {
            _outline.OutlineColor = _defaultDefaultColor;
        }

        public void SetColor(Color newColor)
        {
            _currentColor = newColor;
            _outline.OutlineColor = newColor;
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
            _outline.OutlineColor = _currentColor;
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