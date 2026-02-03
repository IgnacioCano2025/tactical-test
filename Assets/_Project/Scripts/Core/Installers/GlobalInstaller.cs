using System.Linq;
using TS._Project.Scripts.Core.GameMatchLogic;
using TS._Project.Scripts.Utilities;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;
using Logger = TS._Project.Scripts.Utilities.Logger;

namespace TS._Project.Scripts.Core.Installers
{
    public class GlobalInstaller : MonoBehaviour
    {
        [SerializeField] private Logger logger;
        
        private void Awake() => 
            Initialize();

        [SerializeField] private bool forceInstallObjects;
        
        private void Initialize()
        {
            ServiceLocator.Instance.RegisterService<IDebug>(logger);
            
            logger.Log("Global Installer Initialize");
            
            InitializeServices();

            ServiceLocator.Instance.GetService<ISceneLoader>().OnSceneLoaded += SceneLoaded;

            if (!forceInstallObjects)
                return;

            InitializeLevelInstallers();
        }

        private void SceneLoaded()
        {
            InitializeLevelInstallers();
        }

        private void InitializeServices()
        {
            var installers = InterfaceHelper.FindObjects<IServiceInstaller>();

            if (installers == null) return;

            foreach (var installer in installers)
                installer.Install();

            logger.Log($"A total of {installers.Count} dependency installers where successfully installed");
        }
        
        private void InitializeLevelInstallers()
        {
            var installers = InterfaceHelper.FindObjects<ILevelInstaller>();

            if (installers == null) return;

            foreach (var installer in installers)
                installer.Install();

            logger.Log($"A total of {installers.Count} Level Installer where Installed.");
        }
    }
}