using System.Collections.Generic;
using UnityEngine;

namespace TS._Project.Scripts.SelectionSystem
{
    public interface ISelector
    {
        bool TrySelection(Vector2 screenPosition, out ISelectable selectable);
        bool TrySelection(Vector2 screenPosition, out List<ISelectable> selectables);
    }
}