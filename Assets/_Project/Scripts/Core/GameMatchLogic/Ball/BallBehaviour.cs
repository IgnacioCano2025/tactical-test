using System;
using System.Collections;
using System.Threading.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.Audio;
using TS._Project.Scripts.Utilities.Dependencies;
using TS._Project.Scripts.Utilities.Math;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Ball
{
    public class BallBehaviour: MonoBehaviour
    {
        [Header("Settings")] 
        [SerializeField] private BallSettings settings;
        [SerializeField] private Transform ballTransform;
        [SerializeField] private BallGraphicsController graphicsController;
        
        [SerializeField] private EasingFunction.EaseType rotationEase; // TODO: This is a quick solution. If possible find something more flexible.
        
        public BallGraphicsController GraphicsController => graphicsController;
        private Transform _movementPivot;
        private Coroutine _moveWithThePivotCoroutine;
        private SoundManager _soundManager;

        private float _currentSpeedValueInUse;
        private Coroutine _rotationCoroutine;
        
        private void Start()
        {
            _soundManager = ServiceLocator.Instance.GetService<ISoundManager>() as SoundManager;
        }

        public void AttachToPivot(Transform pivot)
        {
            _movementPivot = pivot;
            _moveWithThePivotCoroutine = StartCoroutine(MoveWithThePivot());
        }

        public void DetachFromPivot()
        {
            if (_moveWithThePivotCoroutine != null)
                StopCoroutine(_moveWithThePivotCoroutine);
           
            if (_movementPivot != null)
                ballTransform.position = _movementPivot.position;
            
            _movementPivot = null;
        }
        
        private IEnumerator MoveWithThePivot()
        {
            while (_movementPivot != null)
            {
                ballTransform.position = _movementPivot.position;
                yield return null;
            }
        }
        
        public void SetPosition(Vector3 destination)
        {
           ballTransform.position = destination;
        }

        public async Task ExecuteLowPass(Vector3 destination) //TODO: Rename to PlayLowPassAsync?
        {
            _currentSpeedValueInUse = settings.LowPassSpeed;
            graphicsController.SetTrail(TrailMode.Pass);
            
            bool isMoving = true;
            StopAllCoroutines(); // Note: Of course this might be unnecessary in the future.
            
            DoLowPass(destination, () => isMoving = false);
            await Utilities.AsyncUtils.WaitWhile(() => isMoving);
        }
        
        public void ExecuteLowPass(Vector3 destination, Action onComplete)
        {
            _currentSpeedValueInUse = settings.LowPassSpeed;
            graphicsController.SetTrail(TrailMode.Pass);
            
            StopAllCoroutines(); // Note: Of course this might be unnecessary in the future.
            DoLowPass(destination, onComplete);
        }
        
        private void DoLowPass(Vector3 destination, Action onComplete)
        {
            _soundManager.PlaySound(settings.BallKickSoft);
            
            var planarMovement = destination - transform.position;
            planarMovement = new Vector3(planarMovement.x, 0, planarMovement.z);

            var verticalMovement = new Vector3(0, settings.LowPassVerticalMovementAmount, 0);
            
            ballTransform.DOBlendableMoveBy(planarMovement, settings.LowPassSpeed).SetSpeedBased()
                .SetEase(settings.LowPassEaseType)
                .OnComplete(() => PassCompleted(onComplete));

            ballTransform.DOBlendableMoveBy(verticalMovement, settings.LowPassYMoveTime)
                .SetEase(settings.LowPassYCurve);

            // Note: Handle Rotation
            var moveDirection = planarMovement.normalized;
            var rotationX = Vector3.Cross(moveDirection, -Vector3.up);

            RotateAroundAxis(rotationX, GetTimeToDestination(destination), settings.LowPassRotation);

            void PassCompleted(Action onComplete)
            {
                onComplete?.Invoke();
                graphicsController.SetTrail(TrailMode.None);
            }
        }
        
        public void ExecuteHighPass(Vector3 destination, Action onComplete)
        {
            _currentSpeedValueInUse = settings.HighPassSpeed;
            graphicsController.SetTrail(TrailMode.Pass);
            
            StopAllCoroutines(); // Note: Of course this might be unnecessary in the future.
            HighPass(destination, onComplete);
        }
        
        public async Task ExecuteHighPass(Vector3 destination)
        {
            _currentSpeedValueInUse = settings.HighPassSpeed;
            graphicsController.SetTrail(TrailMode.Pass);
            
            bool isMoving = true;
            StopAllCoroutines(); // Note: Of course this might be unnecessary in the future.
            
            HighPass(destination, () => isMoving = false);
            
            await Utilities.AsyncUtils.WaitWhile((() => isMoving));
            
            await Task.Yield();
            
            Vector3 direction = (destination - transform.position).normalized;
            isMoving = true;
            DoBounce(destination, direction, 1f, () => isMoving = false);
            await Utilities.AsyncUtils.WaitWhile(() => isMoving);
        }
        
        private void HighPass(Vector3 destination, Action onComplete)
        {
            _soundManager.PlaySound(settings.BallKickMedium);
            
            // Note: Handle Rotation
            var planarMovement = destination - transform.position;
            planarMovement = new Vector3(planarMovement.x, 0, planarMovement.z);
            
            var moveDirection = planarMovement.normalized;
            var rotationX = Vector3.Cross(moveDirection, -Vector3.up);
            RotateAroundAxis(rotationX, GetTimeToDestination(destination)*1.35f, settings.HighPassRotation);
            
            var initialPosition = ballTransform.position;

            var waypointsA = new Vector3[3];
            waypointsA[0] = initialPosition;
            waypointsA[1] = Vector3.Lerp(initialPosition, destination, 0.5f) + Vector3.up * settings.HighPassBaseVerticalMovement;
            waypointsA[2] = destination;

            if (settings.HighPassUseCustomCurve)
            {
                ballTransform.DOPath(waypointsA, settings.HighPassSpeed, PathType.CatmullRom, PathMode.Full3D, 12)
                    .SetSpeedBased()
                    .SetEase(settings.HighPassEaseCurve)
                    .OnComplete(() => PassCompleted(onComplete));
                return;
                
            }
            
            ballTransform.DOPath(waypointsA, settings.HighPassSpeed, PathType.CatmullRom, PathMode.Full3D, 12)
                .SetSpeedBased()
                .SetEase(settings.HighPassEaseType)
                .OnComplete(() => PassCompleted(onComplete));

            void PassCompleted(Action onComplete)
            {
                graphicsController.SetTrail(TrailMode.None);
                onComplete?.Invoke();
            }
        }
        
        public async Task ExecuteShoot(Vector3 destination)
        {
            _currentSpeedValueInUse = settings.ShootSpeed;
            graphicsController.SetTrail(TrailMode.Shoot);
            
            bool isMoving = true;

            StopAllCoroutines(); // Note: Of course this might be unnecessary in the future.
            DoShoot(destination, () => isMoving = false);
            await Utilities.AsyncUtils.WaitWhile(() => isMoving);
        }

        public async Task ExecuteShootWithBounce(Vector3 destination)
        {
            _currentSpeedValueInUse = settings.ShootSpeed;
            graphicsController.SetTrail(TrailMode.Shoot);
            
            bool isMoving = true;

            Vector3 direction = (destination - transform.position).normalized;
            
            StopAllCoroutines(); // Note: Of course this might be unnecessary in the future.
            DoShoot(destination, () => isMoving = false);
            await Utilities.AsyncUtils.WaitWhile(() => isMoving);

            await Task.Yield();
            
            isMoving = true;
            DoBounce(destination, direction, 1f, () => isMoving = false);
            await Utilities.AsyncUtils.WaitWhile(() => isMoving);
        }

        private void DoShoot(Vector3 destination, Action onComplete)
        {
            _soundManager.PlaySound(settings.BallKickStrong);
            
            Vector3 planarMovement = destination - transform.position;

            ballTransform.DOBlendableMoveBy(planarMovement, settings.ShootSpeed).SetSpeedBased()
                .SetEase(settings.ShootEaseCurve)
                .OnComplete(() => ShootCompleted(onComplete));
            
            Debug.LogWarning($"Destination: {destination}");
            
            Vector3 rotationX = Vector3.zero;
            Vector3 moveDirection = planarMovement.normalized;
            rotationX = Vector3.Cross(moveDirection, -Vector3.up);
            
            RotateAroundAxis(rotationX, GetTimeToDestination(destination), settings.ShootRotation);
            
            void ShootCompleted(Action onComplete)
            {
                graphicsController.SetTrail(TrailMode.None);
                onComplete?.Invoke();
            }
        }
        
        private void DoBounce(Vector3 from, Vector3 prevDirection, float strength, Action onComplete)
        {
            _soundManager.PlaySound(settings.BallKickSoft);

            Vector3 resultVector = -prevDirection * strength;
            Vector3 destination = resultVector + transform.position;
            destination = new Vector3(destination.x, 0.15f, destination.z);

            var waypointsA = new Vector3[3];
            waypointsA[0] = from;
            waypointsA[1] = Vector3.Lerp(from, destination, 0.5f) + new Vector3(resultVector.x, 0, resultVector.z)/4;
            waypointsA[2] = destination;
            
            ballTransform.DOPath(waypointsA, settings.HighPassSpeed, PathType.CatmullRom, PathMode.Full3D, 12)
                .SetSpeedBased()
                .SetEase(settings.HighPassEaseType)
                .OnComplete(() => onComplete?.Invoke());
            
            Vector3 rotationX = Vector3.zero;
            Vector3 moveDirection = destination.normalized;
            rotationX = Vector3.Cross(moveDirection, -Vector3.up);
            
            RotateAroundAxis(rotationX, GetTimeToDestination(destination), settings.BounceRotation);
        }

        [Button("Rotate")]
        public void RotateAroundAxis(Vector3 axis, float rotationTime, float degrees)
        {
            if (_rotationCoroutine != null)
                StopCoroutine(_rotationCoroutine);
            
            _rotationCoroutine = StartCoroutine(RotateAroundAxisCoroutine(axis, rotationTime,degrees ));
        }

        
        private IEnumerator RotateAroundAxisCoroutine(Vector3 axis, float rotationTime, float degrees)
        {
            var easeFunction = EasingFunction.GetEasingFunction(rotationEase);
            float elapsedTime = 0;

            yield return null;
            while (elapsedTime <= rotationTime)
            {
                var rotationPercentage = Mathf.InverseLerp(0, rotationTime, elapsedTime);
                var rotationMultiplier = easeFunction(1, 0, rotationPercentage);
                    
                transform.RotateAround(transform.position,axis, degrees * Time.deltaTime * rotationMultiplier);
                
                elapsedTime += Time.deltaTime;
                yield return null;
            }
        }

        // TODO: Now only works for the shoot
        public float GetTimeToDestination(Vector3 destination)
        {
            float time = Vector3.Distance(this.transform.position, destination) / _currentSpeedValueInUse;
            return time;
        }

        public float GetTimeToDestinationWhenShooting(Vector3 destination)
        {
            float time = Vector3.Distance(this.transform.position, destination) / settings.ShootSpeed;
            return time;
        }
    }
}