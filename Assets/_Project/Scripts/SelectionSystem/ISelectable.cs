using System;

namespace TS._Project.Scripts.SelectionSystem
{
    public interface ISelectable
    {
        bool IsSelectable { get; set; }
        void Select();
        void Deselect();
        event Action OnRelease;
    }
}