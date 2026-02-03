using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TS._Project.Scripts.Core.Inputs
{
    public class CursorControls : MonoBehaviour, IInputProvider
    {
        [SerializeField] private float _pointerPositionPollingRate;
        
        public event Action<Vector2> OnPointerMoves;
        public event Action<Vector2> OnTouchPerformed;
        public event Action OnSpaceBarPerformed;
        public event Action OnTabPerformed;
        public event Action OnRightClickPerformed;
        public event Action OnQPressed;

        private UserInputs _userInputs;

        private float _timeSinceLastPoll;
        
        public void Init(UserInputs userInputs)
        {
            _userInputs = userInputs;
            _userInputs.Enable();
            
            userInputs.PlayerMouseControls.Click.performed += ClickPressed;
            userInputs.PlayerMouseControls.SpacebarPressed.performed += OnSpaceBarPressed;
            userInputs.PlayerMouseControls.TabPressed.performed += TabPressed;
            userInputs.PlayerMouseControls.RightClick.performed += RightClickPressed;
            userInputs.PlayerMouseControls.QPressed.performed += QPressed;
        }

        private void Update()
        {
            if (_timeSinceLastPoll >= _pointerPositionPollingRate)
            {
                OnPointerMoves?.Invoke(_userInputs.PlayerMouseControls.Position.ReadValue<Vector2>());
                _timeSinceLastPoll = 0;
            }

            _timeSinceLastPoll += Time.deltaTime;
        }

        private void QPressed(InputAction.CallbackContext obj)
        {
            OnQPressed?.Invoke();
        }

        private void TabPressed(InputAction.CallbackContext obj)
        {
            OnTabPerformed?.Invoke();
        }

        private void OnSpaceBarPressed(InputAction.CallbackContext obj)
        {
            OnSpaceBarPerformed?.Invoke();
        }

        private void ClickPressed(InputAction.CallbackContext obj)
        {
            OnTouchPerformed?.Invoke(_userInputs.PlayerMouseControls.Position.ReadValue<Vector2>());
        }

        private void RightClickPressed(InputAction.CallbackContext obj)
        {
            OnRightClickPerformed?.Invoke();
        }
    }
}
