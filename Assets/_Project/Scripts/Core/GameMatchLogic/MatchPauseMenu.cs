using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.Audio;
using TS._Project.Scripts.Core.GameMatchLogic.MatchState;
using TS._Project.Scripts.Core.Inputs;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;
using UnityEngine.UI;

namespace TS._Project.Scripts.Core.GameMatchLogic
{
    public class MatchPauseMenu : MonoBehaviour, ILateGameObjectInitializer
    {
        [Title("UI Bindings")]
        [SerializeField] private CanvasGroup panelPause;
        [SerializeField] private CanvasGroup panelButton;
        [SerializeField] private List<CanvasGroup> canvasGroupsToTurnOff;
        [SerializeField] private Button btnPauseMenu;
        [SerializeField] private Button btnRestart;
        [SerializeField] private Button btnResume;
        [SerializeField] private Button btnBackToMainMenu;
        
        private IInputProvider _controls;
        private GameMatchController _gameMatchController;
        private MatchStateController _matchStateController;
        private SoundManager _soundManager;

        private bool _isGamePaused;
        
        
        public void LateInitialize()
        {
            StartCoroutine(Initialize());
        }
        
        private IEnumerator Initialize()
        {
            yield return new WaitForSeconds(3f);
            _controls = ServiceLocator.Instance.GetService<IInputProvider>();
            _soundManager = ServiceLocator.Instance.GetService<ISoundManager>() as SoundManager;
            _gameMatchController = ServiceLocator.Instance.GetService<IGameMatchController>() as GameMatchController;
            _matchStateController = ServiceLocator.Instance.GetService<IMatchStateController>() as MatchStateController;
            
            _controls.OnSpaceBarPerformed += HandlePause;
            btnPauseMenu.onClick.AddListener(HandlePause);
            btnResume.onClick.AddListener(HandlePause);
            _controls.OnTabPerformed += Reset;

            _gameMatchController.OnMatchEnded += HideAll;
            _matchStateController.OnPlayerTurnBegins += ShowButton;
            _matchStateController.OnResolutionStarted += HideButton;
            
            btnBackToMainMenu.onClick.AddListener(BackToMainMenu);
            btnRestart.onClick.AddListener(RestartLevel);
        }

        private void OnDestroy()
        {
            _controls.OnSpaceBarPerformed -= HandlePause;
            btnPauseMenu.onClick.RemoveListener(HandlePause);
            btnResume.onClick.RemoveListener(HandlePause);
            _controls.OnTabPerformed -= Reset;

            if (_gameMatchController != null)
            {
                _gameMatchController.OnMatchEnded -= HideAll;
                _matchStateController.OnPlayerTurnBegins -= ShowButton;
                _matchStateController.OnResolutionStarted -= HideButton;
            }
            
            btnBackToMainMenu.onClick.RemoveListener(BackToMainMenu);
            btnRestart.onClick.RemoveListener(RestartLevel);
        }

        private void ShowButton(int obj)
        {
            panelButton.DOFade(1f, 0.25f);
            panelButton.interactable = true;
            panelButton.blocksRaycasts = true;
        }

        private void HideButton()
        {
            panelButton.DOFade(0f, 0.25f);
            panelButton.interactable = false;
            panelButton.blocksRaycasts = false;
        }
        
        private void RestartLevel()
        {
            Time.timeScale = 1;
            ServiceLocator.Instance.GetService<ISceneLoader>().LoadScene(2);
        }

        private void BackToMainMenu()
        {
            Reset();
        }

        private void Reset()
        {
            Time.timeScale = 1;
            _isGamePaused = false;
            ServiceLocator.Instance.GetService<ISceneLoader>().LoadScene(0);
        }
        
        private void HandlePause()
        {
            if (!_matchStateController.CanBePaused())
                return;
            
            _isGamePaused = !_isGamePaused;

            _soundManager.ChangeMasterVolume(_isGamePaused ? 0.2f : 1f);

            foreach (var canvasGroup in canvasGroupsToTurnOff)
                canvasGroup.alpha = _isGamePaused ? 0 : 1;
            
            Time.timeScale = _isGamePaused ? 0 : 1;
            panelPause.alpha = _isGamePaused ? 1 : 0;
            panelPause.interactable = _isGamePaused;
            panelPause.blocksRaycasts = _isGamePaused;
        }
        
        private void HideAll(GameMatchResult result)
        {
            panelPause.alpha = 0;
            panelPause.interactable = false;
            panelPause.blocksRaycasts = false;
            panelButton.DOFade(0f, 0.1f);
            panelButton.interactable = false;
            panelButton.blocksRaycasts = false;
        }

    }
}
