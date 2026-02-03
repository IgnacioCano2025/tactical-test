using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.Audio;
using TS._Project.Scripts.Utilities;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TS._Project.Scripts.Core.GameMatchLogic.Athletes
{
    public enum GoalkeeperSaveDirection
    {
        Left,
        Right
    }

    [RequireComponent(typeof(Animator))]
    public class AthleteAnimationsController: MonoBehaviour
    {
        [SerializeField] private AnimatorEventListener eventListener;
        [SerializeField] private AudioClip[] stepClips;
        [SerializeField] private AudioClip ballTouchSoft;    
        
        private readonly int _runningParameter = Animator.StringToHash("IsRunning");
        private readonly int _strikingParameter = Animator.StringToHash("Shoot");
        private readonly int _tackleParameter = Animator.StringToHash("Tackle");
        private readonly int _lowPassParameter = Animator.StringToHash("LowPass");
        private readonly int _highPassParameter = Animator.StringToHash("HighPass");
        private readonly int _saveParameter = Animator.StringToHash("Save");
        private readonly int _saveDirectionParameter = Animator.StringToHash("SaveDirection");
        private readonly int _receiveLowBallParameter = Animator.StringToHash("ReceiveLowBall");
        private readonly int _receiveHighBallParameter = Animator.StringToHash("ReceiveHighBall");
        private readonly int _turnAroundParameter = Animator.StringToHash("TurnAround");
        
        private Animator _animator;

        private SoundManager _soundManager;
        
        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _soundManager = ServiceLocator.Instance.GetService<ISoundManager>() as SoundManager;
            
            eventListener.GetEvent("Step").AddListener(HandleStep);
        }

        private void HandleStep()
        {
            int randomIndex = Random.Range(0, stepClips.Length - 1);
            
            _soundManager.PlaySound(stepClips[randomIndex]);
        }

        public void Running(bool isRunning)
        {
            _animator.SetBool(_runningParameter, isRunning);
        }

        public void Shoot(Action OnShootFrameReached)
        {
            eventListener.ClearEvents();
            
            _animator.SetTrigger(_strikingParameter);

            // TODO: Static string, and also this could be an async method. Much cleaner.
            eventListener.GetEvent("OnShootFrameReached").AddListener(() => OnShootFrameReached?.Invoke()); // 1 TODO: Make a standard for both names
        }
        
        public async Task Shoot()
        {
            eventListener.ClearEvents();
            
            bool shootFrameReached = false;
            _animator.SetTrigger(_strikingParameter);
            
            // TODO: Static string, and also this could be an async method. Much cleaner.
            eventListener.GetEvent("OnShootFrameReached").AddListener(() => shootFrameReached = true);
            
            await AsyncUtils.WaitWhile(() => !shootFrameReached, 25, -1);
        }
        
        public void Tackle()
        {
            _animator.SetTrigger(_tackleParameter);
        }
        public void Kick(Action OnBallTouchedFrameReached)
        {
            eventListener.ClearEvents();
            
            _animator.SetTrigger(_lowPassParameter);
            eventListener.GetEvent("OnBallTouchedFrameReached").AddListener(() => OnBallTouchedFrameReached?.Invoke()); // 2 TODO: Make a standard for both names
        }

        public async Task Kick()
        {
            eventListener.ClearEvents();
            
            bool ballTouchedFrameReached = false;

            _animator.SetTrigger(_lowPassParameter);
            eventListener.GetEvent("OnBallTouchedFrameReached").AddListener(() => ballTouchedFrameReached = true);

            await AsyncUtils.WaitWhile(() => !ballTouchedFrameReached, 25, -1);
        }

        [Button("Test")]
        public void TestSave()
        {
            MakeSaveMovement(GoalkeeperSaveDirection.Right);
        }
        
        public async Task MakeSaveMovement(GoalkeeperSaveDirection direction)
        {
            eventListener.ClearEvents();
            
            bool animationCompleted = false;
            
            _animator.SetTrigger(_saveParameter);
            _animator.SetInteger(_saveDirectionParameter, (int)direction);
           
            eventListener.GetEvent("OnComplete").AddListener(() => animationCompleted = true);

            await AsyncUtils.WaitWhile(() => !animationCompleted);
        }

        public async Task TurnAround()
        {
            eventListener.ClearEvents();

            bool animationCompleted = false;
            _animator.SetTrigger(_turnAroundParameter);
            eventListener.GetEvent("OnComplete").AddListener(() => animationCompleted = true);
            
            await AsyncUtils.WaitWhile(() => !animationCompleted);
        }

        public async Task PlayReceiveHighBall()
        {
            eventListener.ClearEvents();

            bool animationCompleted = false;
            _animator.SetTrigger(_receiveHighBallParameter);
            eventListener.GetEvent("OnComplete").AddListener(() => animationCompleted = true);
            eventListener.GetEvent("OnTouchBallFrameReached").AddListener(BallFrameReached);
            
            await AsyncUtils.WaitWhile(() => !animationCompleted);

            void BallFrameReached()
            {
                
            }
        }
        
        public async Task PlayReceiveLowBall()
        {
            eventListener.ClearEvents();

            bool animationCompleted = false;
            _animator.SetTrigger(_receiveLowBallParameter);
            eventListener.GetEvent("OnComplete").AddListener(() => animationCompleted = true);
            eventListener.GetEvent("OnTouchBallFrameReached").AddListener(BallFrameReached);
            
            await AsyncUtils.WaitWhile(() => !animationCompleted);

            void BallFrameReached()
            {
                _soundManager.PlaySound(ballTouchSoft); //TODO: Would be better in a gamesounddatasetting.
            }
        }
    }
}