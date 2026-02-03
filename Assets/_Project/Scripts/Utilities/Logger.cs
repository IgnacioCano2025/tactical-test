using UnityEngine;
using Object = UnityEngine.Object;

namespace TS._Project.Scripts.Utilities
{
    [AddComponentMenu("Tactical Strikers/Services/Logger")]
    public class Logger : MonoBehaviour, IDebug
    {
        [Header("Settings")] 
        [SerializeField] private bool _showLogs;

        [SerializeField] private string _prefix;

        [SerializeField] private Color _prefixColor;

        private string _hexColor;

        private void OnValidate() 
        {
            _hexColor = "#" + ColorUtility.ToHtmlStringRGB(_prefixColor);
        }

        public void Log(object message, Object sender = null)
        {
            ActualLog(message,sender);
        }

        [System.Diagnostics.Conditional("ENABLE_LOGS")]
        private void ActualLog(object message, Object sender = null)
        {
            if (!_showLogs) return;

            Debug.Log($"<color={_hexColor}>{_prefix}: {message}</color>",sender);
        }
        
        public void LogWarning(object message, Object sender = null)
        {
            if (!_showLogs) return;

            Debug.LogWarning($"<color={_hexColor}>{_prefix}: {message}</color>",sender);
        }
    }
}
