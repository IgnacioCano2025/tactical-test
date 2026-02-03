using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using TS._Project.Scripts.Core.GameMatchLogic;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;
using UnityEngine.UI;

namespace TS._Project.Scripts.Core.UI
{
    public class UIEndMatchWindow: MonoBehaviour, ILateGameObjectInitializer
    {
        [Title("UI Bindings")] 
        [SerializeField] private CanvasGroup canvasGroupBackground;
        [SerializeField] private CanvasGroup canvasGroupResultWindow;
        [SerializeField] private Image imgResult;
        [SerializeField] private Button btnBackToMainMenu;
        [SerializeField] private TextMeshProUGUI txtPlayerScore;
        [SerializeField] private TextMeshProUGUI txtOpponentScore;

        [Title("Settings")] 
        [SerializeField] private Sprite spriteWin;
        [SerializeField] private Sprite spriteDraw;
        [SerializeField] private Sprite spriteLose;
        
        private GameMatchController _gameMatchController;
        private ISceneLoader _sceneLoader;
        
        public void LateInitialize()
        {
            _gameMatchController = ServiceLocator.Instance.GetService<IGameMatchController>() as GameMatchController;
            _sceneLoader = ServiceLocator.Instance.GetService<ISceneLoader>();
            
            btnBackToMainMenu.onClick.AddListener(() => _sceneLoader.LoadScene(0));

            canvasGroupBackground.interactable = false;
            canvasGroupBackground.blocksRaycasts = false;
            
            canvasGroupBackground.ignoreParentGroups = false;
            canvasGroupResultWindow.interactable = false;
            canvasGroupResultWindow.blocksRaycasts = false;
            _gameMatchController.OnMatchEnded += ShowEndMatchWindow;
        }

        private void OnDestroy()
        {
            if (_gameMatchController != null)
                _gameMatchController.OnMatchEnded -= ShowEndMatchWindow;
        }

        private void ShowEndMatchWindow(GameMatchResult result)
        {
            canvasGroupBackground.DOFade(1, 0.25f);
            canvasGroupResultWindow.DOFade(1, 0.25f).SetDelay(0.1f);
            canvasGroupBackground.ignoreParentGroups = true;
            canvasGroupResultWindow.interactable = true;
            canvasGroupResultWindow.blocksRaycasts = true;
            
            txtPlayerScore.text = result.playerGoals.ToString();
            txtOpponentScore.text = result.opponentGoals.ToString();

            imgResult.sprite = result.resultType switch
            {
                MatchResultType.Win => spriteWin,
                MatchResultType.Lose => spriteLose,
                MatchResultType.Draw => spriteDraw,
                _ => throw new ArgumentOutOfRangeException()
            };
        }


    }
}