using System;
using System.Collections;
using System.Threading.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.Inputs;
using TS._Project.Scripts.Utilities;
using TS._Project.Scripts.Utilities.Dependencies;
using TS._Project.Scripts.Utilities.Math;
using UnityEngine;
using UnityEngine.UI;
using Logger = TS._Project.Scripts.Utilities.Logger;

namespace TS._Project.Scripts.Core.GameMatchLogic.ClashMechanic
{
    public class PrecisionBarMechanic: MonoBehaviour
    {
        [Header("Bindings")] 
        [SerializeField] private RectTransform _leftPivot;   
        [SerializeField] private RectTransform _rightPivot;   
        [SerializeField] private Image header;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Image imgTimerFillBar;
        [SerializeField] private GameObject attackerText;
        [SerializeField] private GameObject defenderText;
        [Space]        
        [SerializeField] private RectTransform panel; // Note: Success Percentage Panel
        [SerializeField] private TextMeshProUGUI txtBaseSuccessPercentage; // Note: Success Percentage Panel
        [SerializeField] private TextMeshProUGUI txtAddedSuccessPercentage; // Note: Success Percentage Panel
        
        // TODO: Add a SO setting
        [Header("Settings")]
        [Range(1,20)] [SerializeField] private float timeThreshold;
        [Range(0,10)] [SerializeField] private float difficultyLevel;
        [Range(0,1)] [SerializeField] private float successValue;

        [Title("Color Settings")] 
        [SerializeField] private Color positiveTextColor;
        [SerializeField] private Color negativeTextColor;

        [Title("Text Settings")] 
        [SerializeField][Range(0f,2f)] private float popUpDuration;
        [SerializeField][Range(0f,200f)] private float yDisplacement;
        [SerializeField]private Ease popUpFunction;
        
        [SerializeField] private bool showAdvanceSettings;

        // TODO: Just a fast way to deal with it.
        [ShowIf("showAdvanceSettings")] 
        [SerializeField] private EasingFunction.EaseType transformationFunction;
        [Range(0,1)][SerializeField] private float maxValueMultiplier;
        [Range(-1,0)][SerializeField] private float minValueMultiplier;
        [SerializeField] private float finalValueMultiplier;
        [Range(0,1)][SerializeField] private float finalValuePenalty;
        private EasingFunction.Function _function;
        
        private IInputProvider _inputProvider;
        
        private bool _isRunning;
        private float _headerValue;

        private LocalPlayer _localPlayer;
        private LocalPlayer _opponentPlayer;
        private Logger _debug;

        private Coroutine runTimerCoroutine;
        private Camera _mainCamera;

        private float _successPercentage;
        private float _successPercentageModifier;

        private AthleteBehaviour _currentShooter;
        private AthleteBehaviour _currentGoalkeeper;

        private Vector2 modifierTextInitialPosition;
        
        [Button("Play")]
        public async void Test()
        {
            Init(null, null, null);
            float value = await Execute(null, null, 0f);
            Debug.LogWarning($"The value is {value}");
        }

        public void Init(LocalPlayer localPlayer, LocalPlayer opponentPlayer, Logger debug)
        {
            _localPlayer = localPlayer;
            _opponentPlayer = opponentPlayer;
            _inputProvider = ServiceLocator.Instance.GetService<IInputProvider>();
            _debug = debug;
            
            _mainCamera = Camera.main;
            _function = EasingFunction.GetEasingFunction(transformationFunction);
            
            canvasGroup.alpha = 0;

            modifierTextInitialPosition = txtAddedSuccessPercentage.rectTransform.anchoredPosition;
        }

        /// <summary>
        /// Executes the mechanic and returns a percentage of success.
        /// </summary>
        /// <returns></returns>
        public async Task<float> Execute(AthleteBehaviour shooter, AthleteBehaviour goalkeeper, float successPercentage)
        {
            // TODO: Only works for the shooter right now.
            _successPercentage = successPercentage;
            
            attackerText.SetActive(shooter.Owner == _localPlayer);
            defenderText.SetActive(shooter.Owner != _localPlayer);

            _currentShooter = shooter;
            _currentGoalkeeper = goalkeeper;
                
            _inputProvider.OnTouchPerformed += TouchPerformed;

            header.rectTransform.anchoredPosition = _leftPivot.anchoredPosition;
            canvasGroup.DOFade(1, 0.35f);
            await Task.Delay(TimeSpan.FromSeconds(0.45f));

            // TODO: This is only a WIP. We need to define a proper text percentage value to show, and also the addon text.
            ShowTextPercentageOverAthlete(shooter);
            
            StartCoroutine(MoveHeader());
            runTimerCoroutine = StartCoroutine(RunTimer());
            await AsyncUtils.WaitWhile(() => _isRunning, 25, -1);
            
            var finalObtainedValue = GetSuccessPercentageModifier();
            
            _debug.Log($"Final Success Percentage = {finalObtainedValue}");
            ShowTextPercentageModifierOverAthlete(finalObtainedValue);

            ModifierTextPopUp();
                
            await Task.Delay(TimeSpan.FromSeconds(1));
            canvasGroup.DOFade(0, 0.35f);
            return finalObtainedValue;
        }
/*
        [Button("InitPop")]
        public void TestIni()
        {
            modifierTextInitialPosition = txtAddedSuccessPercentage.rectTransform.anchoredPosition;
        }
  */      
    //    [Button("PopUp")]
        private void ModifierTextPopUp()
        {
            txtAddedSuccessPercentage.rectTransform.anchoredPosition =
                modifierTextInitialPosition - new Vector2(0, yDisplacement);
            
            txtAddedSuccessPercentage.rectTransform.DOLocalMoveY(modifierTextInitialPosition.y, popUpDuration)
                .SetEase(popUpFunction);
        }
        
        private void TouchPerformed(Vector2 touchPosition)
        {
            Debug.LogWarning("Touch Performed here", this.gameObject);
            Stop();
        }

        [Button("Stop")]
        private void Stop()
        {
            if (!_isRunning)
                return;

            if (runTimerCoroutine != null)
                StopCoroutine(runTimerCoroutine);
            
            _isRunning = false;

            _inputProvider.OnTouchPerformed -= TouchPerformed;
            _headerValue = Mathf.Clamp(_headerValue, 0, 1);
        }
        
        private float GetSuccessPercentageModifier()
        {
            float percentage = 0f;
            
            if (_headerValue > successValue)
            {
                percentage = Mathf.InverseLerp(1, successValue, _headerValue);
             
                _debug.Log($"Raw Success Percentage = {percentage}");

                percentage = (_function(minValueMultiplier, maxValueMultiplier, percentage) * finalValueMultiplier) - finalValuePenalty;
                
                return percentage;
            }

            percentage = Mathf.InverseLerp(0, successValue, _headerValue);

            _debug.Log($"Raw Success Percentage = {percentage}");

            percentage = (_function(minValueMultiplier, maxValueMultiplier, percentage) * finalValueMultiplier) - finalValuePenalty;
            
            return percentage;
        }
        
        private IEnumerator MoveHeader()
        {
            _isRunning = true;
            _headerValue = 0;

            bool isGoingUp = true;

            while (_isRunning)
            {
                while (_headerValue <= 1 && isGoingUp && _isRunning)
                {
                    _headerValue += Time.deltaTime * difficultyLevel * Vector2Int.Distance(_currentShooter.CurrentTile.Coords, _currentGoalkeeper.CurrentTile.Coords);
                    
                    header.rectTransform.anchoredPosition = Vector2.Lerp(_leftPivot.anchoredPosition,
                        _rightPivot.anchoredPosition, _headerValue);
                    yield return null;

                    if (_headerValue > 1)
                        isGoingUp = false;
                }

                while (_headerValue > 0 && !isGoingUp && _isRunning)
                {
                    _headerValue -= Time.deltaTime * difficultyLevel  * Vector2Int.Distance(_currentShooter.CurrentTile.Coords, _currentGoalkeeper.CurrentTile.Coords);
                    header.rectTransform.anchoredPosition = Vector2.Lerp(_leftPivot.anchoredPosition,
                        _rightPivot.anchoredPosition, _headerValue);
                    yield return null;

                    if (_headerValue <= 0)
                        isGoingUp = true;
                }
            }
        }
        
        private IEnumerator RunTimer()
        {
            float elapsedTime = 0;
            imgTimerFillBar.fillAmount = 0;
            
            while(elapsedTime <= timeThreshold)
            {
                elapsedTime += Time.deltaTime;
                imgTimerFillBar.fillAmount = Mathf.Lerp(0, 1, elapsedTime / timeThreshold);
                yield return null;
            }

            imgTimerFillBar.fillAmount = 1;
            
            Stop();
        }

        private void ShowTextPercentageOverAthlete(AthleteBehaviour athlete)
        {
            panel.gameObject.SetActive(true);
            txtBaseSuccessPercentage.gameObject.SetActive(true);
            txtAddedSuccessPercentage.gameObject.SetActive(false);
            
            var worldPosition = athlete.transform.position;
            var screenPosition = _mainCamera.WorldToScreenPoint(worldPosition);

            panel.position = screenPosition;
            txtBaseSuccessPercentage.text =   $"{(int)(_successPercentage*100)}%" ;
        }

        private void ShowTextPercentageModifierOverAthlete(float barValueResult)
        {
            //TODO: Then we interpolate it
            txtAddedSuccessPercentage.gameObject.SetActive(true);

            if (barValueResult >= 0)
            {
                txtAddedSuccessPercentage.color = positiveTextColor;
                txtAddedSuccessPercentage.text = $"+{(int)(barValueResult*100)}%";
                return;
            }
            
            txtAddedSuccessPercentage.color = negativeTextColor;
            txtAddedSuccessPercentage.text = $"-{(int)(Mathf.Abs(barValueResult)*100)}%";
        }
    }
}