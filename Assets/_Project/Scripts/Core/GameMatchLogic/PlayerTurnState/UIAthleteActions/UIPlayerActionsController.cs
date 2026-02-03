using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.GameMatchLogic.AthleteActionsSystem.AthleteActions;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions.ActionButtons;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions
{
    public class UIPlayerActionsController: MonoBehaviour
    {
        [Header("Bindings")]
        [SerializeField] private List<UIAthleteActionButton> actionButtons;
        [SerializeField] private Camera mainCamera;
        [SerializeField] private Canvas actionsCanvas;
        [SerializeField] private CanvasGroup buttonsPanel;
        [SerializeField] private RectTransform panel;
        [SerializeField] private GraphicRaycaster graphicRaycaster;
        
        [Header("Settings")] 
        [SerializeField] private UIAthleteRadialMenuSettings[] settings;
        [SerializeField] private UIAthleteRadialMenuSettings confirmSettings;
       
        [Title("Text Settings")]
        [SerializeField] private RectTransform insufficientEnergyText;
        [SerializeField] private CanvasGroup insufficientEnergyCanvasGroup;
        [SerializeField] private int energyTextYOffset;
        [SerializeField] private float energyTextYSpeedPopUp;
        [SerializeField] private Ease energyTextEase;
        
        private UIAthleteActionButton _confirmButton;
        private UIAthleteActionButton _cancelButton;

        private PointerEventData _pointerEventData;
        private bool isMenuHiding;

        private void Start()
        {
            mainCamera = Camera.main;
            _pointerEventData = new PointerEventData(EventSystem.current);
            
            insufficientEnergyCanvasGroup.alpha = 0;
        }

        public void Initialize()
        {
            _confirmButton = actionButtons.FirstOrDefault(t => t is UIConfirmButton);
            _cancelButton = actionButtons.FirstOrDefault(t => t is UICancelButton);

            foreach (var button in actionButtons)
            {
                button.gameObject.SetActive(false);
                button.Init();
            }

            actionButtons.RemoveAll(t => t is UIConfirmButton || t is UICancelButton);

            if (actionButtons.Count == 0)
                Debug.LogWarning("There are no actions buttons loaded. Please check the bindings.");
        }

        public bool IsPointerOverUIElement(Vector2 pointerPosition)
        {
            _pointerEventData.position = pointerPosition;
            var raycastResults = new List<RaycastResult>();
            
            graphicRaycaster.Raycast(_pointerEventData, raycastResults);

            return raycastResults.Count > 0;
        }

        public GraphicRaycaster GraphicRaycaster => graphicRaycaster;
        
        public UIAthleteActionButton GetConfirmButton() => 
            _confirmButton;
        
        public UIAthleteActionButton GetCancelButton() => 
            _cancelButton;
        
        public void ShowConfirmActionsMenu(AthleteBehaviour selectedAthlete)
        {
            ShowConfirmActionsMenu(selectedAthlete.transform.position);
        }

        public void ShowConfirmActionsMenu(Vector3 center)
        {
            var worldPosition = center;
            var screenPosition = mainCamera.WorldToScreenPoint(worldPosition);

            panel.position = screenPosition;

            var confirmActionButtons = new List<UIAthleteActionButton>() {_cancelButton, _confirmButton};

            TurnOffButtons();
            
            _confirmButton.gameObject.SetActive(true);
            _cancelButton.gameObject.SetActive(true);

            StartCoroutine(AnimateMenuOpening(confirmActionButtons, confirmSettings));
        }
        
        public void HideConfirmActionsMenu()
        {
            _cancelButton.gameObject.SetActive(false);
            _confirmButton.gameObject.SetActive(false);
        }

        public void ShowMenu(AthleteBehaviour selectedAthlete)
        {
            var worldPosition = selectedAthlete.transform.position;
            var screenPosition = mainCamera.WorldToScreenPoint(worldPosition);

            panel.position = screenPosition;
            
            var currentActiveButtons = actionButtons
                .Where(t => t.gameObject.activeSelf).ToList();

            int buttonsAmount = Mathf.Max(currentActiveButtons.Count - 1,0);
            var currentSettings = settings[buttonsAmount];
            
            StartCoroutine(AnimateMenuOpening(currentActiveButtons,currentSettings));
        }

        private IEnumerator AnimateMenuOpening(List<UIAthleteActionButton> buttonsToShow, UIAthleteRadialMenuSettings currentSettings)
        {
            Vector2[] points = Utilities.Math.Math3d.GetCircularDistribution( Vector2.zero, buttonsToShow.Count(), currentSettings.radius, currentSettings.clamp, currentSettings.rotation);

            buttonsPanel.DOFade(1, settings[0].fadeSpeed);
            
            for (int i = 0; i < buttonsToShow.Count; i++)
            {
                float x = points[i].x + currentSettings.centerOffset.x;
                float y = points[i].y + currentSettings.centerOffset.y;

                buttonsToShow[i].GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 0, 0);
                buttonsToShow[i].GetComponent<RectTransform>().DOLocalMove(new Vector3(x, y, 0), settings[0].showingSpeed)
                    .SetEase(settings[0].showingEaseType);
            }
            
            yield break;
        }
        
        public void HideMenu()
        {
            for (int i = 0; i < actionButtons.Count; i++)
            {
                actionButtons[i].GetComponent<RectTransform>().DOLocalMove(new Vector3(0, 0, 0), settings[0].hidingSpeed)
                    .SetEase(settings[0].hidingEaseType);;
            }
            buttonsPanel.DOFade(0, settings[0].fadeSpeed);
            TurnOffButtons();
        }

        private void TurnOffButtons()
        {
            foreach (var button in actionButtons)
                button.gameObject.SetActive(false);
            _confirmButton.gameObject.SetActive(false);
            _cancelButton.gameObject.SetActive(false);
        }   
        
        public UIActionMenuBuilder BuildMenu()
        {
            return new UIActionMenuBuilder(actionButtons);
        }

        public void DisableButton(AthleteAction action)
        {
            GetUIButtonByActionType(action).SetInteractable(false);
        }

        public void EnableButton(AthleteAction action)
        {
            GetUIButtonByActionType(action).SetInteractable(true);
        }

        public void EnableAllButtons()
        {
            foreach (var button in actionButtons)
            {
                button.SetInteractable(true);
            }   
        }
        
        private bool isTextBeingShown;
        public void ShowInsufficientEnergyText(AthleteAction action)
        {
            if (isTextBeingShown)
                return;
            
            var position = GetUIButtonByActionType(action).GetComponent<RectTransform>().anchoredPosition;

            isTextBeingShown = true;
            insufficientEnergyText.anchoredPosition = position;
            insufficientEnergyCanvasGroup.alpha = 1;
            
            insufficientEnergyText.DOLocalMoveY(insufficientEnergyText.anchoredPosition.y + energyTextYOffset, energyTextYSpeedPopUp)
                .SetEase(energyTextEase).SetSpeedBased()
                .OnComplete(() => insufficientEnergyCanvasGroup.DOFade(0,0.2f).SetDelay(0.75f)
                    .OnComplete(() => isTextBeingShown = false));
        }

        public UIAthleteActionButton GetUIButtonByActionType(AthleteAction action)
        {
            switch (action)
            {
                case InitialPass initialPass:
                    return actionButtons.FirstOrDefault(t => t is UIShortPassButton);
                case KeepPosition keepPosition:
                    return actionButtons.FirstOrDefault(t => t is UIKeepPositionButton);
                case LongPass longPass:
                    return actionButtons.FirstOrDefault(t => t is UILongPassButton);
                case LowPass lowPass:
                    return actionButtons.FirstOrDefault(t => t is UIShortPassButton);
                case Mark mark:
                    return actionButtons.FirstOrDefault(t => t is UIMarkButton);
                case MoveAthlete moveAthlete:
                    return actionButtons.FirstOrDefault(t => t is UIMoveAthleteButton);
                case MoveAthleteWithBall moveAthleteWithBall:
                    return actionButtons.FirstOrDefault(t => t is UIMoveAthleteWithBallButton);
                case Shoot shoot:
                    return actionButtons.FirstOrDefault(t => t is UIShootButton);
                case Tackle tackle:
                    return actionButtons.FirstOrDefault(t => t is UITackleButton);
                default:
                    throw new ArgumentOutOfRangeException(nameof(action));
            }
        }
    }

    public class UIActionMenuBuilder
    {
        private readonly List<UIAthleteActionButton> _actionButtons;
        private readonly UIAthleteActionButton _currentActionButton;
        
        public UIActionMenuBuilder(List<UIAthleteActionButton> actionButtons)
        {
            _actionButtons = actionButtons;
            foreach (var button in actionButtons)
            {
                button.ClearCallbacks();
                button.gameObject.SetActive(false);
            }
        }

        public UIAthleteActionButton WithShortPass()
        {
            var currentActionButton = _actionButtons.FirstOrDefault(actionButton => actionButton is UIShortPassButton);
                currentActionButton.GameObject().SetActive(true);

            return currentActionButton;
        }

        public UIAthleteActionButton WithLongPass()
        {
            var currentActionButton = _actionButtons.FirstOrDefault(actionButton => actionButton is UILongPassButton);
            currentActionButton.GameObject().SetActive(true);

            return currentActionButton;
        }
        
        public UIAthleteActionButton WithShoot()
        {
            var currentActionButton = _actionButtons.FirstOrDefault(actionButton => actionButton is UIShootButton);
            currentActionButton.GameObject().SetActive(true);

            return currentActionButton;
        }
        
        public UIAthleteActionButton WithMoveWithBall()
        {
            var currentActionButton = _actionButtons.FirstOrDefault(actionButton => actionButton is UIMoveAthleteWithBallButton);
            currentActionButton.GameObject().SetActive(true);

            return currentActionButton;
        }
        
        public UIAthleteActionButton WithMove()
        {
            var currentActionButton = _actionButtons.FirstOrDefault(actionButton => actionButton is UIMoveAthleteButton);
            currentActionButton.GameObject().SetActive(true);

            return currentActionButton;
        }
                
        public UIAthleteActionButton WithTackle()
        {
            var currentActionButton = _actionButtons.FirstOrDefault(actionButton => actionButton is UITackleButton);
            currentActionButton.GameObject().SetActive(true);

            return currentActionButton;
        }

        public UIAthleteActionButton WithKeepPosition()
        {
            var currentActionButton = _actionButtons.FirstOrDefault(actionButton => actionButton is UIKeepPositionButton);
            currentActionButton.GameObject().SetActive(true);

            return currentActionButton;
        }

        public UIAthleteActionButton WithMarkPosition()
        {
            var currentActionButton = _actionButtons.FirstOrDefault(actionButton => actionButton is UIMarkButton);
            currentActionButton.GameObject().SetActive(true);

            return currentActionButton;
        }

        public UIAthleteActionButton WithCross()
        {
            var currentActionButton = _actionButtons.FirstOrDefault(actionButton => actionButton is UICrossButton);
            currentActionButton.GameObject().SetActive(true);

            return currentActionButton;
        }
        
        public UIAthleteActionButton WithAssist()
        {
            var currentActionButton = _actionButtons.FirstOrDefault(actionButton => actionButton is UIAssistButton);
            currentActionButton.GameObject().SetActive(true);

            return currentActionButton;
        }
    }
}