using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions.ActionButtons
{
    [RequireComponent(typeof(Button))]
    public class UIAthleteActionButton: MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI txtActionName;
        [SerializeField] private UIAthleteActionButtonSettings settings;
        [SerializeField] private Image icon;
        [SerializeField] private Image buttonImage;
        [SerializeField] private Sprite enableSprite;
        [SerializeField] private Sprite disableSprite;
        
        protected Button _button;

        public event Action OnActionSelected;

        public void Init()
        {
            _button = GetComponent<Button>();
        }
        
        private void OnEnable()
        {
            if (_button == null)
                _button = GetComponent<Button>();
           
            _button.onClick.AddListener(ButtonPressed);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(ButtonPressed);
        }

        public void ButtonPressed()
        {
            OnActionSelected?.Invoke();
        }

        public void ClearCallbacks()
        {
            OnActionSelected = null;
        }

        public void SetInteractable(bool isInteractable)
        {
            if (_button == null)
            { 
                Debug.LogWarning("Button is null", gameObject);
                return;
            }
            
            //_button.interactable = isInteractable;
            if (!isInteractable)
            {
                _button.transition = Selectable.Transition.None;
                buttonImage.sprite = disableSprite;
                txtActionName.fontMaterial = settings.inactiveTextMaterial;
                icon.color = Color.gray;
                return;
            }
            
            _button.transition = Selectable.Transition.SpriteSwap;
            buttonImage.sprite = enableSprite;
            txtActionName.fontMaterial = settings.activeTextMaterial;
            icon.color = Color.white;
        }
    }
}