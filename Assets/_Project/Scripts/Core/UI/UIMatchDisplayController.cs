using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using TS._Project.Scripts.Core.GameMatchLogic;
using TS._Project.Scripts.Core.GameMatchLogic.MatchState;
using TS._Project.Scripts.Utilities.Dependencies;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace TS._Project.Scripts.Core.UI
{
    public class UIMatchDisplayController : MonoBehaviour, ILateGameObjectInitializer
    {
        [Header("Settings")] 
        [SerializeField] private MatchStateSettings matchStateSettings;
        [SerializeField] private GameMatchSettings gameSettings;

        [Title("UI Bindings")] 
        [SerializeField] private SimpleFadePanel _fadePanel;
        [SerializeField] private CanvasGroup canvasGroupTimer;
        [SerializeField] private CanvasGroup canvasGroupScoreBoard;
        [SerializeField] private CanvasGroup canvasGroupInteractable;
        
        [Header("Texts")]
        [SerializeField] private TextMeshProUGUI txtTimerMinutes;
        [SerializeField] private TextMeshProUGUI txtTimerSeconds;
        [SerializeField] private TextMeshProUGUI txtLeftScore;
        [SerializeField] private TextMeshProUGUI txtRightScore;
        [SerializeField] private TextMeshProUGUI txtPlayerTurnTimer;
        [SerializeField] private TextMeshProUGUI txtOpponentTurnTimer;
        
        [Header("Images & Others")]
        [SerializeField] private Image imgTimerFillBar;
        [SerializeField] private Button btnEndTurn;

        [Header("Instance Screens")] 
        [SerializeField] private GameObject planningScreen;
        [SerializeField] private GameObject resolutionScreen;
        [SerializeField] private GameObject goalScreen;
        
        private GameMatchController _matchController;
        private MatchStateController _matchStateController;
        private LocalPlayer _player;
        private IMatchTimer _timer;

        private Dictionary<IPlayer, int> _playersScore;

        private int _turnCountdownInSeconds;
        private float _elapsedTime;
        private bool _isTimeCounting;
        
        public void LateInitialize()
        {
            Initialize();
        }
        
        private void Initialize()
        {
            _matchController = ServiceLocator.Instance.GetService<IGameMatchController>() as GameMatchController;
            _matchStateController = ServiceLocator.Instance.GetService<IMatchStateController>() as MatchStateController;
            _player = _matchController.GetPlayer();    
            
            _timer = ServiceLocator.Instance.GetService<IMatchTimer>();
            _timer.OnEachTransformedMinute += UpdateMinute;
            
            _playersScore = _matchController.GetScores();
            
            HideUI();
            
            _matchStateController.OnResolutionStarted += ResolutionStarted;
            _matchStateController.OnHalfTimeBreakReached += HalfTimeBreakReached; 
            //matchStateController.OnHalfTimeBreakEnded += HalfTimeBreakEnded;

            _matchController.OnMatchEnded += HideAll;
            _matchController.OnPlayerScored += PlayerScored;
            
            btnEndTurn.onClick.AddListener(TryEndTurn);

            if (!gameSettings.PlayAgainstAI) return;
            
            _matchStateController.OnPlayerTurnBegins += ShowPlanningText;
            _matchStateController.OnPlayerTurnEnds += PlayerTurnEnds;
        }

        private void OnDisable()
        {
            _timer.OnEachTransformedMinute -= UpdateMinute;
            
            _matchStateController.OnResolutionStarted -= ResolutionStarted;
            _matchController.OnPlayerScored -= PlayerScored;
            _matchStateController.OnHalfTimeBreakReached -= HalfTimeBreakReached;
            //matchStateController.OnHalfTimeBreakEnded -= HalfTimeBreakEnded;

            _matchController.OnMatchEnded -= HideAll;

            btnEndTurn.onClick.RemoveListener(TryEndTurn);

            if (!gameSettings.PlayAgainstAI) return;
           
            _matchStateController.OnPlayerTurnBegins -= ShowPlanningText;
            _matchStateController.OnPlayerTurnEnds -= PlayerTurnEnds;
        }

        private void HideAll(GameMatchResult result)
        {
            canvasGroupTimer.DOFade(0f, 0.25f);
            canvasGroupScoreBoard.DOFade(0f, 0.25f);
            canvasGroupTimer.DOFade(0f, 0.25f);
        }
        
        private void HideUI()
        {
            canvasGroupTimer.DOFade(0, 0.25f);
            canvasGroupInteractable.DOFade(0, 0.25f);
            canvasGroupInteractable.interactable = false;
            canvasGroupInteractable.blocksRaycasts = false;
            canvasGroupInteractable.ignoreParentGroups = false;
            
            planningScreen.SetActive(false);
            goalScreen.SetActive(false);
            resolutionScreen.SetActive(false);
        }

        private void ShowUI()
        {
            canvasGroupTimer.DOFade(1, 0.25f);
            canvasGroupInteractable.DOFade(1, 0.25f);
            canvasGroupInteractable.interactable = true;
            canvasGroupInteractable.blocksRaycasts = true;
            canvasGroupInteractable.ignoreParentGroups = true;
        }
        
        private void PlayerTurnEnds()
        {
            if (FillTimerBarCoroutine != null)
                StopCoroutine(FillTimerBarCoroutine);
            
            canvasGroupTimer.alpha = 0;
            
            
            imgTimerFillBar.fillAmount = 1;
        }

        private void UpdateMinute(int currentMinute)
        {
            int minutes = currentMinute;
            string formatedTimeMinutes = string.Format("{0:00}", minutes);
            
            txtTimerMinutes.text = formatedTimeMinutes;

            if (ShowGameSecondsCoroutine != null)
                StopCoroutine(ShowGameSecondsCoroutine); 

            ShowGameSecondsCoroutine = StartCoroutine(ShowingGameSeconds());
            
            string formatedTimeSeconds = string.Format("00");
            // txtTimerSeconds.text = formatedTimeSeconds;
        }
        
        private Coroutine ShowGameSecondsCoroutine;
        
        private IEnumerator ShowingGameSeconds()
        {
            float elapsedTime = 0;
            int currentSecond = 0;
            
            while (elapsedTime <= _timer.GameMinute)
            {
                currentSecond = (int)Mathf.Lerp(0, 60,elapsedTime /_timer.GameMinute);
                
                var secondsWithFormat = $"{currentSecond:00}";
                txtTimerSeconds.text = secondsWithFormat;
                elapsedTime += Time.deltaTime;
                yield return null;
            }
        }

        private void ResolutionStarted()
        {
            HideUI();
            ShowResolutionText(0);
        }
        
        private void ShowPlanningText(int turnDuration)
        {
            canvasGroupTimer.alpha = 1;

            planningScreen.SetActive(true);
            
            ShowUI();
            
            StopAllCoroutines();
            _timer.ClearCountdownsOf(this);
            
            StartTimerTextCountdown(txtPlayerTurnTimer, turnDuration);
        }
        
        private void ShowResolutionText(int turnDuration)
        {
            HideUI();

            resolutionScreen.SetActive(true);
        }
        
        private void StartTimerTextCountdown(TextMeshProUGUI timerTextToUpdate, int turnDuration)
        {
            _timer.SubscribeNewCountdown(turnDuration, StopTimerCountdown, this);

            StartCoroutine(CountSeconds(timerTextToUpdate, turnDuration));
        }
        
        private IEnumerator CountSeconds(TextMeshProUGUI timerTextToUpdate, int turnDuration)
        {
            _isTimeCounting = true;
            _turnCountdownInSeconds = turnDuration;
            
            timerTextToUpdate.text = _turnCountdownInSeconds.ToString();
            StarTimerBar(turnDuration);
            while (_isTimeCounting)
            {
                _elapsedTime += Time.deltaTime;
                yield return null;

                if (!(_elapsedTime >= 1f)) continue;
                
                _turnCountdownInSeconds -= 1;
                _elapsedTime = 0;

                timerTextToUpdate.text = _turnCountdownInSeconds.ToString();
            }
            timerTextToUpdate.text = _turnCountdownInSeconds.ToString();
            _elapsedTime = 0;
        }

        
        private void StarTimerBar(float duration)
        {
            //timerFillGameObject.SetActive(true);
            if (FillTimerBarCoroutine != null)
                StopCoroutine(FillTimerBarCoroutine);

            FillTimerBarCoroutine = StartCoroutine(FillTimerBar(duration));
        }

        private Coroutine FillTimerBarCoroutine;
        private IEnumerator FillTimerBar(float duration)
        {
            float elapsedTime = 0;
            imgTimerFillBar.fillAmount = 1;
            
            while(elapsedTime <= duration)
            {
                elapsedTime += Time.deltaTime;
                imgTimerFillBar.fillAmount = Mathf.Lerp(1, 0, elapsedTime / duration);
                yield return null;
            }

            imgTimerFillBar.fillAmount = 0;
        }
        
        private void StopTimerCountdown()
        {
            _elapsedTime = 0;
            _turnCountdownInSeconds = 0;
            _isTimeCounting = false;
            imgTimerFillBar.fillAmount = 1;
        }
        
        private async void HalfTimeBreakReached()
        {
            //TODO: Only for the prototype
            _fadePanel.SetText("HalfTime");
            StopTimerCountdown();
            
            ChangeScoreLabels();
            
            await Task.Delay(1000);
            _fadePanel.Show();
            HalfTimeBreakEnded();
        }
        
        private async void HalfTimeBreakEnded()
        {
            await Task.Delay(TimeSpan.FromSeconds(3));
            _fadePanel.Hide();
        }
        
        private void PlayerScored(IPlayer scorer, int goals)
        {
            if (!_playersScore.ContainsKey(scorer))
                return;

            _playersScore[scorer] = goals;
            
            
            // TODO: Refactor
            switch (scorer.CurrentFieldSide) //TODO: This is wrong. Basically the field side changes in the game, but the label reference stays "pointing" to the wrong player
            {
                case FieldSide.Left:
                {
                    txtLeftScore.text = goals.ToString();
                    break;
                }
                case FieldSide.Right:
                {
                    txtRightScore.text = goals.ToString();
                    break;
                }
                default:
                {
                    throw new ArgumentOutOfRangeException();
                }
            }

            StartCoroutine(GoalScreen());
            
            IEnumerator GoalScreen()
            {
                yield return new WaitForSeconds(1.25f);
                goalScreen.SetActive(true);
                yield return new WaitForSeconds(3f);
                goalScreen.SetActive(false);
            }
        }

        private void ChangeScoreLabels() //TODO: Hot fix. A better solution would be to... get a scoreboard from the GameMathController.
        {
            var tempLabel = txtLeftScore;
            txtLeftScore = txtRightScore;
            txtRightScore = tempLabel;
        }
        
        private void TryEndTurn()
        {
            _player.TryEndTurnCommandPerformed();
        }
    }
}
