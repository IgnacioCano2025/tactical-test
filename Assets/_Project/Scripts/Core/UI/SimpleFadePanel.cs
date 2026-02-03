using DG.Tweening;
using TMPro;
using UnityEngine;

namespace TS._Project.Scripts.Core.UI
{
    public class SimpleFadePanel: MonoBehaviour
    {
        [SerializeField] private CanvasGroup _fadePanel;
        [SerializeField] private TextMeshProUGUI _text;

        public void SetText(string text)
        {
            _text.text = text;
        }
        
        public void Show()
        {
            _fadePanel.DOFade(0.995f, 1f);
        }
        
        public void Hide()
        {
            _fadePanel.DOFade(0f, 2);
        }
    }
}