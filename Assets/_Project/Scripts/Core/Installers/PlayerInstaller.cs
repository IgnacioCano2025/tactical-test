using System;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using TS._Project.Scripts.Core.Inputs;
using TS._Project.Scripts.SelectionSystem;
using TS._Project.Scripts.SelectionSystem.Selectors;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;
using Logger = TS._Project.Scripts.Utilities.Logger;

namespace TS._Project.Scripts.Core.Installers
{
    public class PlayerInstaller : MonoBehaviour, IServiceInstaller
    {
        [Header("Dependencies")]
        [SerializeField] private CursorControls cursorControls;
        [SerializeField] private RaycastSelector selector;
        [SerializeField] private Logger logger;
        
        [Header("Settings")] 
        [SerializeField] LayerMask _selectorLayerMask;
        [SerializeField] float _selectorMaxRayDistance;
        
        private UserInputs _userInputs;
        private IInputProvider _inputs;
        
        public void Install()
        {
            cursorControls.Init(new UserInputs());
            ServiceLocator.Instance.RegisterService<IInputProvider>(cursorControls);
            
            selector.Init(Camera.main, _selectorMaxRayDistance, _selectorLayerMask, logger);
            ServiceLocator.Instance.RegisterService<ISelector>(selector);
        }

        private void Start()
        {
            //TODO: This will be initiated in the lateinit so the camera is reached
            // NOTE: If we dont do this right now, there is not Main.Camera to catch due the bootstraping.
            selector.Init(Camera.main, _selectorMaxRayDistance, _selectorLayerMask, logger);
        }
    }
}
