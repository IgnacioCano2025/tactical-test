using System;

namespace TS._Project.Scripts.Core.GameMatchLogic.MatchState
{
    public interface IMatchTimer
    {
        public event Action<int> OnEachTransformedSecond;
        public event Action<int> OnEachTransformedMinute;
        public float GameSecond { get;}
        public float GameMinute { get;}
        public int GetSeconds();
        public float GetMillisecond();
        public float GetRawTime();
        public void ResetFrom(int seconds);
        public void StartTimer();
        public void StopTimer();
        public void SubscribeNewTimeStamp(float stampTimeInMilliseconds, Action onTimeStampReached);
        public void SubscribeNewCountdown(int durationInSeconds, Action onCountdownFinished, object owner);
        public void EraseLastCountdown();
        public void ClearCountdownsOf(object owner);
    }
}