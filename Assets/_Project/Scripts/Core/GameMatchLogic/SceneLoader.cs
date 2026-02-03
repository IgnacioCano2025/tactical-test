using System;
using System.Collections;
using TS._Project.Scripts.Core.Installers;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TS._Project.Scripts.Core.GameMatchLogic
{
    public class SceneLoader: MonoBehaviour, ISceneLoader, IServiceInstaller
    {
        public event Action OnSceneLoaded;

        private bool _loading;
        
        public void Install()
        {
            Debug.LogWarning("Scene Loader Installed");
            ServiceLocator.Instance.RegisterService<ISceneLoader>(this);
        }

        public void LoadScene(int buildIndex)
        {
            if (_loading)
                return;
            
            StartCoroutine(LoadSceneCoroutine(buildIndex));
        }

        private IEnumerator LoadSceneCoroutine(int buildIndex)
        {
            var loadOperation = SceneManager.LoadSceneAsync(buildIndex, LoadSceneMode.Single);
            
            _loading = true;
            while (!loadOperation.isDone)
            {
                yield return null;
            }

            OnSceneLoaded?.Invoke();
            _loading = false;
        }
    }

    public interface ISceneLoader
    {
        public event Action OnSceneLoaded;
        public void LoadScene(int buildIndex);
    }
}