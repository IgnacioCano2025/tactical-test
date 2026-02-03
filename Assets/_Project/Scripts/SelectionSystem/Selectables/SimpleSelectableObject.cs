using System;
using UnityEngine;

namespace TS._Project.Scripts.SelectionSystem.Selectables
{
    public class SimpleSelectableObject: MonoBehaviour, ISelectable
    {
        [SerializeField] private bool _enableOnAwake;
        
        public event Action OnSelected;
        public event Action OnRelease;

        public bool IsSelectable
        {
            get => _isSelectable;
            set
            {
                _isSelectable = value;
                this.gameObject.SetActive(value);
            }
        }

        private bool _isSelectable;
        
        private void Awake()
        {
            IsSelectable = _enableOnAwake;
        }


        public void Select()
        {
            if (!IsSelectable)
                return;
            
            OnSelected?.Invoke();
        }

        public void Deselect()
        {
            OnRelease?.Invoke();
        }
    }
}