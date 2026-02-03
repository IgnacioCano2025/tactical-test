using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions.ActionButtons;
using Unity.VisualScripting;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.PlayerTurnState.UIAthleteActions
{
    // TODO: This whole class could be just a service. Might be better that way.
    public class UIPlayerActionsControllerD: MonoBehaviour
    {
        [Header("Bindings")]
        [SerializeField] private UIAthleteActionButton confirmButton;
        [SerializeField] private UIAthleteActionButton cancelButton;
        [SerializeField] private RectTransform actionsSelectionPanel;
        [SerializeField] private RectTransform confirmActionPanel;
        [SerializeField] private List<UIAthleteActionButton> actionButtons;
        
        [Header("Movement Settings")] 
        [SerializeField] private int hideYPosition;
        [SerializeField] private int showYPosition;

        public void Initialize()
        {
            actionsSelectionPanel.DOAnchorPos(new Vector2(0, hideYPosition), 0);
            
            confirmActionPanel.DOAnchorPos(new Vector2(0, hideYPosition), 0);
        }

        public UIAthleteActionButton GetConfirmButton() => 
            confirmButton;
        
        public UIAthleteActionButton GetCancelButton() => 
            cancelButton;

        public void ShowConfirmActionsMenu()
        {
            confirmActionPanel.DOAnchorPos(new Vector2(0, showYPosition), 0.20f).SetEase(Ease.OutCubic);
        }

        public void HideConfirmActionsMenu()
        {
            confirmActionPanel.DOAnchorPos(new Vector2(0, hideYPosition), 0.10f).SetEase(Ease.InCubic);
        }

        private bool isMenuHiding;
        
        public void HideMenu()
        {
            isMenuHiding = true;
            
            actionsSelectionPanel.DOAnchorPos(new Vector2(0, hideYPosition), 0.10f)
                .SetEase(Ease.InCubic)
                .OnComplete(TurnOffButtons);
            
            void TurnOffButtons()
            {
                /*
                foreach (var actionButton in actionButtons)
                {
                    actionButton.ClearCallbacks();
                    actionButton.gameObject.SetActive(false);
                }

                isMenuHiding = false;
                */
            }
        }

        public void ShowMenu()
        {
            actionsSelectionPanel.DOAnchorPos(new Vector2(0, showYPosition), 0.20f).SetEase(Ease.OutCubic);
        }

        public UIActionMenuBuilder BuildMenu()
        {
            return new UIActionMenuBuilder(actionButtons);
        }
    }
}