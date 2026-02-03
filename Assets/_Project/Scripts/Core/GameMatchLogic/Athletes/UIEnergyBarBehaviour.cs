using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TS._Project.Scripts.Core.GameMatchLogic.Athletes
{
    public class UIEnergyBarBehaviour : MonoBehaviour
    {
        [Header("Bindings")] 
        [SerializeField] private Transform canvasTransform;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Image imgFillBar;
        [SerializeField] private Image imgPreviewFillBar;
        [SerializeField] private Image imgPreviewFillBarMask;
        [SerializeField] private Color previewBarInitialColorVariant;
        [SerializeField] private Color previewBarColorVariant;
        
        [Header("Values Settings")]
        [SerializeField] private TextMeshProUGUI txtCurrentEnergyValue;
        [SerializeField] private TextMeshProUGUI txtIncreaseEnergyValue;
        [SerializeField] private TextMeshProUGUI txtDecreaseEnergyValue;
        [SerializeField] private CanvasGroup popUpCanvasGroup;
        [SerializeField] private float popUpYOffset;
        
        [Header("Settings")] 
        [Tooltip("The minimum value delta on which the fill animation will be performed. Suggested value: Lower than 0.1f")]
        [SerializeField] private float animationValueThreshold;
        [SerializeField] private Ease easeType;
        [SerializeField] private float easeSpeed;

        private float _currentAthleteEnergy;
        private float _maxAthleteEnergy;
        
        private float _fillValue;
        private float FillValue
        {
            get => _fillValue;
            
            set
            {
                _fillValue = value;
                _fillValue = Mathf.Clamp(_fillValue, 0, 1);

                if (Mathf.Abs(_previousFillValue - _fillValue) >= animationValueThreshold)
                    UpdateBarValue();
            }
        }

        private float _previousFillValue;

        private Vector2 popUpTextInitialPosition;
        
        private void LateUpdate()
        {
            canvasTransform.LookAt(transform.position + Camera.main.transform.forward);
        }

        public void Init(float maxAthleteEnergy)
        {
            _previousFillValue = 1;
            _fillValue = 1;
            imgFillBar.fillAmount = FillValue;
            _maxAthleteEnergy = maxAthleteEnergy;
            
            canvasGroup.alpha = 0;    

            popUpTextInitialPosition = txtIncreaseEnergyValue.rectTransform.anchoredPosition;
        }
        
        public void ChangeValue(float value)
        {
            var previousAthleteEnergy = _currentAthleteEnergy;
            
            _currentAthleteEnergy = value;
            _currentAthleteEnergy = Mathf.Clamp(_currentAthleteEnergy, 0, _maxAthleteEnergy);
            
            FillValue = _currentAthleteEnergy / _maxAthleteEnergy;
            PopUpText(_currentAthleteEnergy - previousAthleteEnergy);
        }
        
        public void Show()
        {
            canvasGroup.DOFade(1, 0.25f);    
        }

        public void Hide()
        {
            canvasGroup.DOFade(0, 0.1f).SetDelay(0.5f);
        }
        
        private void UpdateBarValue()
        {
            txtCurrentEnergyValue.text = ((int)_currentAthleteEnergy).ToString();
            imgFillBar.DOFillAmount(FillValue, easeSpeed).SetEase(easeType).SetSpeedBased(true)
                .SetDelay(0.5f)/*.OnComplete(Hide)*/;
        }

        private void PopUpText(float valueChangeAmount)
        {
            if (valueChangeAmount < 0)
            {
                txtIncreaseEnergyValue.gameObject.SetActive(false);
                txtDecreaseEnergyValue.gameObject.SetActive(true);

                txtDecreaseEnergyValue.text = $"{(int)valueChangeAmount}";
                
                popUpCanvasGroup.alpha = 1;
                
                txtDecreaseEnergyValue.rectTransform.anchoredPosition = popUpTextInitialPosition;
            
                txtDecreaseEnergyValue.rectTransform.DOLocalMoveY(txtDecreaseEnergyValue.rectTransform.anchoredPosition.y + popUpYOffset, 250)
                    .SetEase(Ease.OutBack).SetSpeedBased()
                    .OnComplete(() => popUpCanvasGroup.DOFade(0,0.2f).SetDelay(0.75f));
            }

            if (valueChangeAmount > 0)
            {
                txtDecreaseEnergyValue.gameObject.SetActive(false);
                txtIncreaseEnergyValue.gameObject.SetActive(true);
                
                txtIncreaseEnergyValue.text = $"+{(int)valueChangeAmount}";
                
                popUpCanvasGroup.alpha = 1;

                txtIncreaseEnergyValue.rectTransform.anchoredPosition = popUpTextInitialPosition;
            
                txtIncreaseEnergyValue.rectTransform.DOLocalMoveY(txtIncreaseEnergyValue.rectTransform.anchoredPosition.y + popUpYOffset, 250)
                    .SetEase(Ease.OutBack).SetSpeedBased()
                    .OnComplete(() => popUpCanvasGroup.DOFade(0,0.2f).SetDelay(0.75f));
            }
        }

        private Tween tween;
        public void ShowEnergyCostPreview(int energyCost)
        {
            imgPreviewFillBar.gameObject.SetActive(true);

            var fillPercentage = Mathf.Clamp(energyCost / _maxAthleteEnergy, 0, 1);

            fillPercentage += 1 - FillValue;
            
            imgPreviewFillBar.fillAmount = 0;

            imgPreviewFillBar.color = previewBarInitialColorVariant;

            tween?.Pause();
        
            imgPreviewFillBarMask.fillAmount = 1 - Mathf.Clamp(_currentAthleteEnergy / _maxAthleteEnergy, 0, 1);
            tween = imgPreviewFillBar.DOColor(previewBarColorVariant, 0.35f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
            imgPreviewFillBar.DOFillAmount(fillPercentage, easeSpeed).SetEase(easeType).SetSpeedBased(true);
        }

        public void HidePreviewEnergyBar()
        {
            imgPreviewFillBar.color = previewBarInitialColorVariant;
            imgPreviewFillBar.fillAmount = 0;
            imgPreviewFillBar.gameObject.SetActive(false);
            tween.Pause();
        }
    }
}