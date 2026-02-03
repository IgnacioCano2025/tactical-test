using System;
using System.Collections;
using TS._Project.Scripts.Core.Factory;
using UnityEngine;
using UnityEngine.UI;

namespace TS._Project.Scripts.Core.GameMatchLogic.GlobalModifiers
{
    [Serializable]
    public class GlobalModifierView : MonoBehaviour
    {
        [SerializeField] private Transform globalModifierContainer;
        [SerializeField] private GlobalModifierCard prefab;
        [SerializeField] private Image timer;

        private ObjectPool _objectPool;
        private float _timer = 0;
        private float _totalSeconds = 0;
        private Action _OnTimeFinish;
        public bool selectedCard = false;

        public void Initialize()
        {
            _objectPool = new(prefab); 
            _objectPool.Init(0);
            _objectPool._objectConteiner = globalModifierContainer.gameObject;
            gameObject.SetActive(false);
        }

        public void Show() //ahora me podes vigilar :3
        {
            // Hello!
            SetPause(0);
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            SetPause(1);
            ClearAllCards();
            gameObject.SetActive(false);
        }

        public void CreateGlobalModifierCard(GlobalModifierCardData card, Action<GlobalModifierCardData> OnCardSelected)
        {
            var instance = _objectPool.Spawn<GlobalModifierCard>(globalModifierContainer);
            instance.Configure(card);
            instance.transform.localScale = Vector3.one;
            instance.OnCardSelected += OnCardSelected;
        }

        private void ClearAllCards()
        {
            foreach (Transform child in globalModifierContainer)
            {
                var card = child.GetComponent<GlobalModifierCard>();
                _objectPool.RecycleGameObject(card);
            }
        }

        public void StarTimer(int withSeconds, Action OnTimeFinish)
        {
            _timer = withSeconds;
            _totalSeconds = _timer;
            _OnTimeFinish += OnTimeFinish;
            StartCoroutine(Timer());
        }

        private IEnumerator Timer()
        {
            while (_timer > 0)
            {
                _timer--;
                StartCoroutine(Lerp());
                yield return new WaitForSecondsRealtime(1f);
            }

           if(selectedCard is false) _OnTimeFinish();
        }

        private IEnumerator Lerp()
        {
            float elapsedTime = 0;

            while (elapsedTime <= 1f)
            {
                timer.fillAmount = (Mathf.Lerp(_timer + 1, _timer, elapsedTime / 1))/_totalSeconds;
                elapsedTime += Time.fixedDeltaTime;
                yield return null;
            }
        }

        private void SetPause(int value)
        {
            Time.timeScale = value;
        }
    }
}
