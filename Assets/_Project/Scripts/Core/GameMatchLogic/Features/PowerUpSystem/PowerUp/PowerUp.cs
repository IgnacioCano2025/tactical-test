using System;
using UnityEngine;
using TS._Project.Scripts.Core.Factory;

namespace TS._Project.Scripts.Core.GameMatchLogic.PowerUps
{
    public abstract class PowerUp : RecyclableObject, OptionFactoryIdentifiable<PID>
    {
        [SerializeField] private PID id;

        public bool ItsInUse { get; protected set; }

        public PID Id => id;

        internal override void Init()
        {
            isRecycled = false;
        }

        internal override void Release()
        {
            isRecycled = true;
        }

        public virtual void DoRecycle()
        {
            Recycle(); //Can play an animations before set active false.
        }

        internal override abstract void InjectDependencies();
        public abstract void UpdatePerTurn();
    }

    [Serializable]
    public struct PID //no problem if later we change from string to int or to an enum...
    {
        public string id;

        public override string ToString()
        {
            return id;
        }
    }
}
