using System.Collections;
using Sirenix.OdinInspector;
using TS._Project.Scripts.Core.Audio;
using TS._Project.Scripts.Core.GameMatchLogic;
using TS._Project.Scripts.Utilities.Dependencies;
using UnityEngine;
using UnityEngine.UI;

namespace TS._Project.Scripts
{
    public class LoadSceneMenuController : MonoBehaviour
    {
        [Header("Dependencies")] 
        [SerializeField] private GameMatchSettings gameMatchSettings;
        [SerializeField] private Button buttonPlay;
        [SerializeField] private Button buttonExit;
        [SerializeField] private Toggle toggleAI;

        [Button("Load Main Scene")]
        public void LoadMainScene()
        {
            StartCoroutine(WaitToLoadScene());
        }

        private IEnumerator WaitToLoadScene()
        {
            yield return new WaitForSeconds(1f);
            ServiceLocator.Instance.GetService<ISceneLoader>().LoadScene(1);
        }
        
        public void ExitApp()
        {
            Application.Quit();
        }

        private void OnEnable()
        {
            buttonPlay.onClick.AddListener(LoadMainScene);
            buttonExit.onClick.AddListener(ExitApp);
            toggleAI.onValueChanged.AddListener(SwitchAI);
        }

        private void OnDisable()
        {
            buttonPlay.onClick.RemoveListener(LoadMainScene);
            buttonExit.onClick.RemoveListener(ExitApp);
            toggleAI.onValueChanged.RemoveListener(SwitchAI);
        }

        private void SwitchAI(bool isAIEnabled)
        {
            gameMatchSettings.PlayerUsesAutomaticActions = isAIEnabled;
        }
    }
}
