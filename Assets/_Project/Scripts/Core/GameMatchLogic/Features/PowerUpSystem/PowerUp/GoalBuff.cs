using System.Collections;
using UnityEngine;
using TS._Project.Scripts.Core.GameMatchLogic.Athletes;
using DG.Tweening;
using TS._Project.Scripts.Utilities.Dependencies;
using TS._Project.Scripts.Core.Inputs;
using System;
using TS._Project.Scripts.SelectionSystem;
using TS._Project.Scripts.Core.UI;

namespace TS._Project.Scripts.Core.GameMatchLogic.PowerUps
{
    public class GoalBuff : PowerUp, ISelectable
    {
        [SerializeField] private int turnsToDisabled = 2;
        [SerializeField] private float increasePercent = 1.2f;
        [SerializeField] private float initialPositionY = 2f;
        [SerializeField] private float scaleFinal = 1.5f;
        [SerializeField] private float timeScale = 1.5f;
        [SerializeField] private float postX = 0f;
        [SerializeField] private float rotY = 50f;
        [SerializeField] private float rotZ = 20f;
        [SerializeField] private float amplitude = 10f;
        [SerializeField, TextArea] private string tooltip = "Chances of scoring increase by 20%. The bottle's effect lasts 2 turns.";

        [SerializeField] private Transform renderTransform;
        [SerializeField] private BoxCollider boxCollider;

        private AthleteBehaviour _athlete;
        private IInputProvider _inputProvider;
        private ISelector _selector;
        private ISelectable _currentSelection;
        private Vector3 _touchPosition;
        private bool select = false;

        public event Action OnRelease;

        public bool IsSelectable { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        internal override void InjectDependencies()
        {
            _inputProvider = ServiceLocator.Instance.GetService<IInputProvider>();
            _selector = ServiceLocator.Instance.GetService<ISelector>();
            _inputProvider.OnPointerMoves += HandleTooltip;
        }

        private void HandleTooltip(Vector2 touchPosition)
        {
            _selector.TrySelection(touchPosition, out _currentSelection);
            _touchPosition = touchPosition;

            if (_currentSelection is GoalBuff selectedBuff)
            {
                selectedBuff.Select();
            }
            else
            {
                Deselect();
            }
        }

        private void OnEnable()
        {
            _athlete = null;

            initialPositionY = initialPositionY + scaleFinal;

            boxCollider.enabled = true;

            renderTransform.DOScale(scaleFinal, timeScale).startValue = Vector3.zero;

            renderTransform.DOScale(scaleFinal, timeScale);

            StartCoroutine(_RotateAnimation());
        }

        IEnumerator _RotateAnimation()
        {
            Vector3 newPosition = new Vector3();

            while (gameObject.activeSelf)
            {
                postX += (5 * Time.deltaTime);

                renderTransform.Rotate(0, rotY * Time.deltaTime, rotZ * Time.deltaTime);

                newPosition.y = (Mathf.Sin(postX) + initialPositionY) / amplitude;

                renderTransform.localPosition = newPosition;

                yield return null;
            }
        }

        public override void DoRecycle()
        {
            StartCoroutine(_Recycle());
        }

        IEnumerator _Recycle()
        {
            renderTransform.DOScale(Vector3.zero, timeScale);
            boxCollider.enabled = false;
            yield return new WaitForSeconds(timeScale);
            base.DoRecycle();
        }

        //TODO: this should not be implemented this way. Reformulate when there is pathfinding
        private void OnTriggerEnter(Collider other)
        {
            if (other.tag.Equals("Athlete"))
            {
                renderTransform.DOScale(Vector3.zero, timeScale);
                _athlete = other.GetComponent<AthleteBehaviour>();
                _athlete.ApplySpecialEffects(increasePercent);
                boxCollider.enabled = false;
                ItsInUse = true;
            }
        }

        public override void UpdatePerTurn()
        {
            turnsToDisabled--;

            if (turnsToDisabled <= 0)
            {
                ItsInUse = false;
                _athlete.UnapplySpecialEffects(increasePercent);
            }
        }

        public void Select()
        {
            if (select is not true)
            {
                Tooltip.ShowWith(tooltip, _touchPosition);
                select = true;
            }
        }

        public void Deselect()
        {
            select = false;
            Tooltip.Hide();
        }
    }
}
