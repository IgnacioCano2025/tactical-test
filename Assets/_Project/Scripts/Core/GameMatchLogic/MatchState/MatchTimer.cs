using System;
using System.Collections.Generic;
using System.Linq;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.MatchState
{
    public class MatchTimer : MonoBehaviour, IMatchTimer, IGameObjectInitializer
    {
        [Header("Dependencies")] 
        [SerializeField] private MatchStateSettings settings;
        
        [SerializeField] private List<TimeStamp> _timeStamps;
        [SerializeField] private List<Countdown> _countdowns;
        
        [Tooltip("Only for debugging purposes. Should be set to false in release mode.")]
        [SerializeField] private bool updatesValuesEachTick;
        
        public event Action<int> OnEachTransformedSecond;
        public event Action<int> OnEachTransformedMinute;
        public event Action<int> OnEachRealSecond;
        
        /// <summary>
        /// The real value of a second in the Game Match Scale.
        /// </summary>
        public float GameSecond { get; private set; }
        
        /// <summary>
        /// The real value of a second in the Game Match Scale.
        /// </summary>
        public float GameMinute { get; private set; }
        
        private bool _timerActive;

        private int _currentTransformedSecond;
        private float _nextSecondThreshold;
        
        private int _currentTransformedMinute;
        private float _nextMinuteThreshold;
        
        private float _currentRawTime;
        private float _currentTimeInMilliseconds;
        private float _currentTimeInSeconds;

        private float elapsedSecond;
        
        public void Initialize()
        {
            ServiceLocator.Instance.RegisterService<IMatchTimer>(this);
            GameSecond = settings.HalfTimeDurationInMinutes / 45f;
            GameMinute = GameSecond * 60;
        }

        private void OnDestroy()
        {
            ServiceLocator.Instance.RemoveService<IMatchTimer>();
        }

        public void Update()
        {
            if (!_timerActive)
                return;
            
            _currentRawTime += Time.deltaTime;
            elapsedSecond = _currentRawTime;

            if (elapsedSecond >= 1f)
            {
                elapsedSecond = 0;
                OnEachRealSecond?.Invoke((int) _currentRawTime);
            }
            
            //CheckSecondsEvent();
            CheckMinutesEvent();
            CheckTimeStamps();
            CheckCountdowns();
            
            if (!updatesValuesEachTick)
                return;
           
            _currentTimeInMilliseconds = Truncate(_currentRawTime, 2);
            _currentTimeInSeconds = (int) _currentRawTime;
        }

        private void CheckSecondsEvent()
        {
            if (!(_nextSecondThreshold <= _currentRawTime)) return;
            
            _nextSecondThreshold = _currentRawTime + GameSecond;
            _currentTransformedSecond++;
            OnEachTransformedSecond?.Invoke(_currentTransformedSecond);
        }

        private void CheckMinutesEvent()
        {
            if (!(_nextMinuteThreshold <= _currentRawTime)) return;
            
            _nextMinuteThreshold = _currentRawTime + GameMinute;
            _currentTransformedMinute++;
            OnEachTransformedMinute?.Invoke(_currentTransformedMinute);
        }

        public void ResetFrom(int seconds)
        {
            _countdowns.Clear();
            _timeStamps.Clear();
            _currentRawTime = seconds;
            
            _nextMinuteThreshold = _currentRawTime + GameMinute;
            
            StartTimer();
        }
        
        //TODO: Much better if non monobehaviour, just a serialized class. This way we avoid unnecesary checks in the update.
        public void StartTimer()
        {
            _timerActive = true;
        }

        public void StopTimer()
        {
            _timerActive = false;
        }
        
        public int GetSeconds() => (int) _currentRawTime;
        public float GetMillisecond() => Truncate(_currentRawTime, 2);
        public float GetRawTime() => _currentRawTime;
        
        /// <summary>
        /// Adds a new Time Stamp. Time stamps are going to be called whenever a certain global time mark is reached.
        /// </summary>
        /// <param name="stampTime">Time stamp value in milliseconds.</param>
        /// <param name="onTimeStampReached">Called when the time stamp is reached.</param>
        public void SubscribeNewTimeStamp(float stampTime, Action onTimeStampReached)
        {
            var timeStampToAdd = new TimeStamp(stampTime);
            timeStampToAdd.OnTimeStampReached += onTimeStampReached;

            _timeStamps.Add(timeStampToAdd);

            _timeStamps = _timeStamps.OrderBy(_ => _.timeInMilliseconds).ToList();
            
            Debug.LogWarning("New Time Stamp");
        }

        /// <summary>
        /// This will start a countdown timer that will return a callback when finished. This is independent of the current global time.
        /// </summary>
        /// <param name="duration">Duration in seconds.</param>
        /// <param name="onCountdownFinished">Called when the countdown has ended.</param>
        public void SubscribeNewCountdown(int duration, Action onCountdownFinished, object owner)
        {
            var countdownToAdd = new Countdown(duration, _currentRawTime, owner);
            countdownToAdd.OnCountdownReached += onCountdownFinished;
            _countdowns.Add(countdownToAdd);

            _countdowns = _countdowns.OrderBy(_ => _.timeThreshold).ToList();
            Debug.Log("New Countdown");
        }

        public void EraseLastCountdown()
        {
            if (_countdowns.Count <= 0)
                return;

            _countdowns.RemoveAt(0);
        }

        public void ClearCountdownsOf(object owner)
        {
            if (_countdowns.Count <= 0)
                return;

            _countdowns.RemoveAll(t => t.Owner == owner);
        }

        private void CheckTimeStamps()
        {
            if (_timeStamps.Count <= 0) return;
            if (!(_currentRawTime >= _timeStamps[0].timeInMilliseconds)) return;
            
            _timeStamps[0].TimeStampReached();
            _timeStamps.Remove(_timeStamps[0]);
        }
        
        private void CheckCountdowns()
        {
            if (_countdowns.Count <= 0) return;
            if (!(_currentRawTime >= _countdowns[0].timeThreshold)) return;

            _countdowns[0].CountdownReached();
            _countdowns.Remove(_countdowns[0]);
        }
        
        private float Truncate(float value, int digits)
        {
            var mult = Math.Pow(10.0, digits);
            var result = Math.Truncate( mult * value ) / mult;
            return (float) result;
        }

    }

    [System.Serializable]
    internal class TimeStamp
    {
        public TimeStamp(float timeInMilliseconds)
        {
            this.timeInMilliseconds = timeInMilliseconds;
        }

        public void TimeStampReached() =>
            OnTimeStampReached?.Invoke();
        
        public event Action OnTimeStampReached;
        
        public readonly float timeInMilliseconds;
    }
    
    [System.Serializable]
    internal class Countdown
    {
        public Countdown(float durationInMilliseconds, float rawTimeWhenCreated, object owner)
        {
            timeThreshold = rawTimeWhenCreated + durationInMilliseconds;
            Owner = owner;
        }

        public void CountdownReached() =>
            OnCountdownReached?.Invoke();
        
        public event Action OnCountdownReached;
        
        public float timeThreshold;
        public object Owner;
    }
}