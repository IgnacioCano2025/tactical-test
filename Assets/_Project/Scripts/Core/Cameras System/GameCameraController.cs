using System;
using System.Collections.Generic;
using Cinemachine;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.GameMatchLogic;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;

namespace TS._Project.Scripts.Core.Cameras_System
{
    public class GameCameraController : MonoBehaviour, IGameObjectInitializer, IGameCameraController
    {
        [Title("Dependencies")]
        [SerializeField] private CinemachineVirtualCamera pitchFieldCamera;
        [SerializeField] private CinemachineVirtualCamera followTargetCamera;
        [SerializeField] private Transform cameraTarget;
        
        [Title("Settings")] 
        [SerializeField] private Vector3 targetOffset;

        [SerializeField] private LocalPlayer player;

        private Vector3 _targetInitialPosition;
        
        public void Initialize()
        {
            ServiceLocator.Instance.RegisterService<IGameCameraController>(this);
            _targetInitialPosition = cameraTarget.position;
        }

        private void Start()
        {
            var playerAthletes = player.GetAthletesOnThePitch();

            foreach (var athlete in playerAthletes)
            {
                athlete.OnSelectionChange += AthleteSelectionChange;
            }
            
        }

        private void AthleteSelectionChange(AthleteBehaviour athlete, bool isSelected)
        {
            if (isSelected)
            {
                ChangeCamera(CameraType.FollowTargetCamera);
                SetTargetPosition(athlete.CurrentTile.WorldPosition);
                return;
            }
            ChangeCamera(CameraType.SimplePitchCamera);
            SetTargetPosition(_targetInitialPosition);
        }

        [Button("Pitch Camera")]
        public void ChangeToPitchCamera()
        {
            ChangeCamera(CameraType.SimplePitchCamera);
        }
        
        [Button("Follow Camera")]
        public void ChangeToFollowCamera()
        {
            ChangeCamera(CameraType.FollowTargetCamera);
        }
        
        public void ChangeCamera(CameraType cameraType)
        {
            switch (cameraType)
            {
                case CameraType.SimplePitchCamera:
                    pitchFieldCamera.gameObject.SetActive(true);
                    followTargetCamera.gameObject.SetActive(false);
                    break;
                case CameraType.FollowTargetCamera:
                    pitchFieldCamera.gameObject.SetActive(false);
                    followTargetCamera.gameObject.SetActive(true);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(cameraType), cameraType, null);
            }
        }

        public void SetTargetPosition(Vector3 worldPosition)
        {
            cameraTarget.position = worldPosition + targetOffset;
        }

        private void OnDestroy()
        {
            ServiceLocator.Instance.RemoveService<IGameCameraController>();
        }
    }

    public interface IGameCameraController
    {
        void ChangeCamera(CameraType type);
        void SetTargetPosition(Vector3 worldPosition);
    }

    // Note. An enum will do the trick for now, there is no need to utilize a more complex approach
    public enum CameraType
    {
        SimplePitchCamera,
        FollowTargetCamera
    }
}
