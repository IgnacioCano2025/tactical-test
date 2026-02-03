using System;
using UnityEngine;

namespace TS._Project.Scripts.Core.Inputs
{
    public interface IInputProvider
    {
        event Action<Vector2> OnPointerMoves;
        event Action<Vector2> OnTouchPerformed;
        event Action OnSpaceBarPerformed;
        event Action OnTabPerformed;
        event Action OnRightClickPerformed;
        event Action OnQPressed;
    }
}
