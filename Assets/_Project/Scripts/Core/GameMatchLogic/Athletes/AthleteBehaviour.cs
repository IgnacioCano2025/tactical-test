using System;
using System.Collections;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.GameMatchLogic.Ball;
using TS._Project.Scripts.Core.GameMatchLogic.Grid;
using TS._Project.Scripts.Core.GameMatchLogic.PathSystem;
using TS._Project.Scripts.Core.GameMatchLogic.PowerUps;
using UnityEngine;

namespace TS._Project.Scripts.Core.GameMatchLogic.Athletes
{
    //TODO: This class do not support queue updates on the fill var. Won't be necessary right now, but is worth to considere it in the future. 

    public enum AthleteFacingDirection
    {
        Left,
        Right
    }

    public class AthleteBehaviour : MonoBehaviour
    {
        [Button("Select")]
        public void TestSelection()
        {
            IsSelected = !IsSelected;
        }

        [Header("Dependencies")]
        [SerializeField] private AthleteAnimationsController animationsController;
        [SerializeField] private AthleteMaterialsController athleteMaterialsController;
        [SerializeField] private UIEnergyBarBehaviour energyBar;
        [SerializeField] private Transform ballPivotParent;
        [SerializeField] private Transform ballPivot;
        [SerializeField] private Transform receiveHighBallPivot;
        [SerializeField] private Transform receiveLowBallPivot;
        [SerializeField] private Transform selectedPositionPivot;
        [SerializeField] private float movementSpeed;

        [Header("Settings")]
        [SerializeField] private AthleteBehaviourSettings settings;
        [SerializeField] private bool showsEnergyBar;

        public event Action<AthleteBehaviour> OnBallPossessed;
        public event Action<AthleteBehaviour, bool> OnSelectionChange;

        public LocalPlayer Owner { get; private set; }

        public AthleteMaterialsController MaterialController => athleteMaterialsController;

        private bool _hasTheBall;
        public bool HasTheBall
        {
            get => _hasTheBall;
            set
            {
                _hasTheBall = value;
                if (_hasTheBall)
                    OnBallPossessed?.Invoke(this);
            }
        }

        private bool _isSelected;

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                OnSelectionChange?.Invoke(this, _isSelected);
            }
        }

        private float _currentEnergy;
        public float CurrentEnergy
        {
            get => _currentEnergy;

            set
            {
                _currentEnergy = value;
                _currentEnergy = Mathf.Clamp(_currentEnergy, 0, _data.Energy);

                if (!showsEnergyBar || _data.Role == AthleteRole.Goalkeeper) return;

                energyBar.Show();
                energyBar.ChangeValue(value);
            }
        }

        public bool ActionAssignedThisTurn { get; set; }

        private AthleteFacingDirection _facingDirection;
        public AthleteFacingDirection FacingDirection
        {
            get => _facingDirection;
            set
            {
                _facingDirection = value;
            }
        }

        public BallBehaviour Ball { get; set; }

        public TileBehaviour CurrentTile { get; set; }
        public TileBehaviour KickOffTile { get; set; }


        public bool IsKickOffAthlete { get; set; }

        public Transform BallPivot => ballPivot; // TODO: Test if this is immutable.
        public Transform ReceiveHighBallPivot => receiveHighBallPivot; // TODO: Test if this is immutable.
        public Transform ReceiveLowBallPivot => receiveLowBallPivot; // TODO: Test if this is immutable.
        public Transform SelectedPositionPivot => selectedPositionPivot;

        public AthleteData Data => _data; //TODO: When get data, ask if has modifiers

        public bool PerformedLastTurn { get; set; }
        
        private AthleteData _data;
        private Quaternion _initialLookRotation;

        private bool _firstTurn; //TODO: Hot fix. Remove as soon as possible. won't be needed when animations uses 180 root rotations.
        
        public void Init(AthleteData dataProvider, LocalPlayer owner)
        {
            _firstTurn = true; //TODO: Hot fix. Remove as soon as possible. won't be needed when animations uses 180 root rotations.
            
            _data = dataProvider;
            Owner = owner;
            _initialLookRotation = this.transform.rotation;

            _currentEnergy = _data.Energy;
            
            energyBar.Init(_data.Energy);

            if(!showsEnergyBar || _data.Role  == AthleteRole.Goalkeeper)
            {
                energyBar.Hide();
            }
        }

        [Button("Test Turn Around")]
        public async Task TurnAround()
        {
            await animationsController.TurnAround();

            FacingDirection = FacingDirection switch
            {
                AthleteFacingDirection.Left => AthleteFacingDirection.Right,
                AthleteFacingDirection.Right => AthleteFacingDirection.Left,
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        //Use Athlete Outline Manager
        public void ApplySpecialEffects(float increasePercent)
        {
            athleteMaterialsController.SetColor(Color.black);
            _data.Shooting *= increasePercent;
        }

        public void UnapplySpecialEffects(float increasePercent)
        {
            athleteMaterialsController.ResetColor();
            _data.Shooting /= increasePercent;
        }

        //TODO: caja transformadora con tarjetas
        public void ApplyDefenseBuff(float increaseAmount)
        {
            athleteMaterialsController.SetColor(Color.blue);
            _data.Defense += increaseAmount;
        }

        public void UnapplyDefenseBuff(float increaseAmount)
        {
            athleteMaterialsController.ResetColor();
            _data.Defense -= increaseAmount;
        }

        public void ApplyPassBuff(float increaseAmount)
        {
            athleteMaterialsController.SetColor(Color.green);
            _data.LongPass += increaseAmount;
            _data.LowPass += increaseAmount; 
        }

        public void UnapplyPassBuff(float increaseAmount)
        {
            athleteMaterialsController.ResetColor();
            _data.LongPass -= increaseAmount;
            _data.LowPass -= increaseAmount;
        }

        public void TurnAroundRoot()
        {
            // TODO: Right now is not the root, bc the objects pivot is not centered. Fix that
            var athleteRoot = animationsController.transform;
            //athleteRoot.transform.Rotate(Vector3.up, 180, Space.Self);
            var localScale = athleteRoot.localScale;
            localScale = new Vector3(localScale.x, localScale.y,-localScale.z);
            athleteRoot.localScale = localScale;
            
            ballPivotParent.Rotate(Vector3.up, 180);
        }

        public void ResetRoot()
        {
            FacingDirection = AthleteFacingDirection.Left;
            var athleteRoot = animationsController.transform;
            var localScale = Vector3.one * 0.01f;
            athleteRoot.localScale = localScale;
            
            ballPivotParent.rotation = Quaternion.identity;
        }
        
        public void TurnIfWrongFacing()
        {
            if (!(FacingDirection == AthleteFacingDirection.Left && Owner.CurrentFieldSide == FieldSide.Left ||
                FacingDirection == AthleteFacingDirection.Right && Owner.CurrentFieldSide == FieldSide.Right))
                return;
            
            TurnAroundRoot();
        }

        public async Task PlayReceiveHighBall()
        {
            await animationsController.PlayReceiveHighBall();
        }
        
        public async Task PlayReceiveLowBall()
        {
            await animationsController.PlayReceiveLowBall();
        }
        
        public async Task SaveMovement(GoalkeeperSaveDirection direction)
        {
            await animationsController.MakeSaveMovement(direction);
        }
        
        public void Shoot(Action OnShootStrikeFrameReached)
        {
            animationsController.Shoot(OnShootStrikeFrameReached);
        }

        public async Task Shoot()
        {
            await animationsController.Shoot();
        }
        
        public void Kick(Action OnBallTouchedFrameReached)
        {
            animationsController.Kick(OnBallTouchedFrameReached);
        }
        
        public async Task Kick()
        {
            await animationsController.Kick();
        }
        
        public void Tackle()
        {
            animationsController.Tackle();
        }

        public async Task FollowPath(SimpleWaypointsPath path)
        {
            foreach (var waypoint in path.pathWay)
            {
                await MoveToWithoutRotation(waypoint.WorldPosition);
            }
        }
        
        // Note: This is View logic.
        public void MoveTo(TileBehaviour tileToMoveOn, Action onMoveEnds)
        {
            StopAllCoroutines();
            StartCoroutine(Moving(tileToMoveOn, onMoveEnds));
        }
        
        public async Task MoveTo(TileBehaviour tileToMoveOn)
        {
            await MoveTo(tileToMoveOn.WorldPosition);
        }
        
        
        public async Task MoveTo(Vector3 position)
        {
            if(!_firstTurn) //TODO: Hot fix. Remove as soon as possible. won't be needed when animations uses 180 root rotations.
                TurnIfWrongFacing(); // TODO: Hot fix, needs to be handel in other way.
            
            var finalPosition = position;
            
            animationsController.Running(true);
            
            while (Vector3.Distance(transform.position,finalPosition) >= settings.stopDistance)
            {
                transform.position = Vector3.MoveTowards(transform.position, finalPosition, movementSpeed * Time.deltaTime);
                transform.LookAt(finalPosition);
                await Task.Yield();
            }

            transform.position = finalPosition;
            if(!_firstTurn) //TODO: Hot fix. Remove as soon as possible. won't be needed when animations uses 180 root rotations.
                TurnIfWrongFacing(); // TODO: Hot fix, needs to be handel in other way.
            
            if (Owner.CurrentFieldSide == FieldSide.Left)
                transform.LookAt(transform.position + Vector3.forward);
            if (Owner.CurrentFieldSide == FieldSide.Right)
                transform.LookAt(transform.position + Vector3.back);
            
            animationsController.Running(false);

            _firstTurn = false; //TODO: Hot fix. Remove as soon as possible. won't be needed when animations uses 180 root rotations.
        }

        private async Task MoveToWithoutRotation(Vector3 position)
        {
            var finalPosition = position;
            
            animationsController.Running(true);
            
            while (Vector3.Distance(transform.position,finalPosition) >= settings.stopDistance)
            {
                transform.position = Vector3.MoveTowards(transform.position, finalPosition, movementSpeed * Time.deltaTime);
                transform.LookAt(finalPosition);
                await Task.Yield();
            }

            transform.position = finalPosition;

            if (Owner.CurrentFieldSide == FieldSide.Left)
                transform.LookAt(transform.position + Vector3.forward);
            if (Owner.CurrentFieldSide == FieldSide.Right)
                transform.LookAt(transform.position + Vector3.back);
            
            animationsController.Running(false);
        }
        
        //TODO: Whe need to stick with one approach. Coroutines or async. At least in this class.
        public async Task MoveAndTackleTo(TileBehaviour tileToMoveOn, Action onComplete)
        {
            await MoveAndTackleTo(tileToMoveOn.WorldPosition, onComplete);
        }
        
        public async Task MoveAndTackleTo(TileBehaviour tileToMoveOn)
        {
            await MoveAndTackleTo(tileToMoveOn.WorldPosition, null);
        }

        private async Task MoveAndTackleTo(Vector3 position, Action onComplete)
        {
            StopAllCoroutines();
            TurnIfWrongFacing(); // TODO: Hot fix, needs to be handel in other way.
            
            var finalPosition = position;
            
            animationsController.Running(true);

            float distance = Vector3.Distance(transform.position,finalPosition);
            bool alreadyTackled = false;
            while (distance >= settings.stopDistance)
            {
                transform.position = Vector3.MoveTowards(transform.position, finalPosition, movementSpeed * Time.deltaTime);
                transform.LookAt(finalPosition);

                if (distance <= settings.distanceThresholdToTackle  && !alreadyTackled)
                {
                    alreadyTackled = true;
                    Tackle();
                }
                
                distance = Vector3.Distance(transform.position,finalPosition);
                await Task.Yield();
            }

            transform.position = finalPosition;

            if (Owner.CurrentFieldSide == FieldSide.Left)
                transform.LookAt(transform.position + Vector3.forward);
            if (Owner.CurrentFieldSide == FieldSide.Right)
                transform.LookAt(transform.position + Vector3.back);
            
            animationsController.Running(false);
            TurnIfWrongFacing(); // TODO: Hot fix, needs to be handel in other way.
            onComplete?.Invoke();
        }
        
        private IEnumerator Moving(TileBehaviour tileToMoveOn, Action onMoveEnds)
        {
            var finalPosition = tileToMoveOn.WorldPosition;
            
            animationsController.Running(true);
            
            while (Vector3.Distance(transform.position,finalPosition) >= settings.stopDistance)
            {
                transform.position = Vector3.MoveTowards(transform.position, finalPosition, movementSpeed * Time.deltaTime);
                transform.LookAt(tileToMoveOn.WorldPosition);
                yield return null;
            }

            transform.position = tileToMoveOn.WorldPosition;
         
            if (Owner.CurrentFieldSide == FieldSide.Left)
                transform.LookAt(transform.position + Vector3.forward);
            if (Owner.CurrentFieldSide == FieldSide.Right)
                transform.LookAt(transform.position + Vector3.back);
            
            animationsController.Running(false);

            onMoveEnds?.Invoke();
        }


        public void ShowEnergyBar()
        {
            if (!showsEnergyBar || _data.Role == AthleteRole.Goalkeeper)
                return;
            
            energyBar.Show();
        }

        public void HideEnergyBar()
        {
            energyBar.Hide();
        }
        
        public void ShowEnergyCostPreview(int movementEnergyCost)
        {
            if (!showsEnergyBar || _data.Role == AthleteRole.Goalkeeper)
                return;
            
            energyBar.ShowEnergyCostPreview(movementEnergyCost);
        }

        public void HidePreviewEnergyBar()
        {
            energyBar.HidePreviewEnergyBar();
        }



    }
}