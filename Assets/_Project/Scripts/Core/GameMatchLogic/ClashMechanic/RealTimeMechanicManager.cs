using System;
using Sirenix.OdinInspector;
using UnityEngine;
using Logger = TS._Project.Scripts.Utilities.Logger;

namespace TS._Project.Scripts.Core.GameMatchLogic.ClashMechanic
{
    public class RealTimeMechanicManager: MonoBehaviour
    {
        [SerializeField] private Logger debug;
        [SerializeField] private LocalPlayer localPlayer;
        [SerializeField] private LocalPlayer opponentPlayer;
        
        public PrecisionBarMechanic precisionBarMechanic;

        private void Start()
        {
            precisionBarMechanic.Init(localPlayer, opponentPlayer, debug);
        }

        [Button("Play Precision Bar Mechanic")]
        private void TestPrecisionBar()
        {
            precisionBarMechanic.Execute(null, null, 0f);
        }
    }
}