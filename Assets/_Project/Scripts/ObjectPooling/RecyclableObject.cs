using UnityEngine;

namespace TS._Project.Scripts.Core.Factory
{
    //PowerUpsLearning: https://thepowerups-learning.com/patrones-de-diseno-object-pool/
    public abstract class RecyclableObject : MonoBehaviour
    {
        private ObjectPool _objectPool;

        protected bool isRecycled = false;

        internal void Configure(ObjectPool objectPool)
        {
            _objectPool = objectPool;
            InjectDependencies();
        }

        public void Recycle()
        {
            transform.SetParent(transform.root);
            _objectPool.RecycleGameObject(this);
        }

        internal abstract void Init();
        internal abstract void Release();
        internal abstract void InjectDependencies();
    }
}