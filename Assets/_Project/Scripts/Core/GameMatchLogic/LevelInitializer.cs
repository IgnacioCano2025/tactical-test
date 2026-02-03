using TS._Project.Scripts.Core.Installers;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;
using Logger = TS._Project.Scripts.Utilities.Logger;

namespace TS._Project.Scripts.Core.GameMatchLogic
{
    public class LevelInitializer : MonoBehaviour, ILevelInstaller
    {
        [SerializeField] private Logger logger;
        
        public void Install()
        {
            InitializeObjects();
            LateInitializeObjects();
        }
        
        private void InitializeObjects()
        {
            var initializers = InterfaceHelper.FindObjects<IGameObjectInitializer>();

            if (initializers == null) return;

            foreach (var initializer in initializers)
                initializer.Initialize();

            logger.Log($"A total of {initializers.Count} Level Initializer where successfully installed");
        }
        
        private void LateInitializeObjects()
        {
            var installers = InterfaceHelper.FindObjects<ILateGameObjectInitializer>();

            if (installers == null) return;

            foreach (var initializer in installers)
                initializer.LateInitialize();

            logger.Log($"A total of {installers.Count} late initialized where Installed.");
        }
    }

    public interface IGameObjectInitializer
    {
        public void Initialize();
    }

    public interface ILateGameObjectInitializer
    {
        public void LateInitialize();
    }
}
