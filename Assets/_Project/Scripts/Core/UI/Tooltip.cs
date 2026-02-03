using UnityEngine;
using UnityEngine.UI;
using TMPro;
using TS._Project.Scripts.Core.Inputs;
using TS._Project.Scripts.Utilities.Dependencies;

namespace TS._Project.Scripts.Core.UI
{
    public class Tooltip : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI textBox;

        public static Tooltip instance;

        private static RectTransform _rectTransform;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                instance.textBox = textBox;
                _rectTransform = instance.gameObject.GetComponent<RectTransform>();
                instance.gameObject.SetActive(false);
                DontDestroyOnLoad(this);
            }
            else
            {
                Destroy(this.gameObject);
            }
        }

        public static void ShowWith(string text, Vector3 touchPosition)
        {
            _rectTransform.position = touchPosition;
            instance.textBox.text = text;
            instance.gameObject.SetActive(true);
        }

        public static void Hide()
        {
            instance.gameObject.SetActive(false);
        }
    }
}
