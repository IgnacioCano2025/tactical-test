using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

namespace TS._Project.Scripts.Core.Factory
{
    //PowerUpsLearning: https://thepowerups-learning.com/patrones-de-diseno-object-pool/
    public class ObjectPool
    {
        private readonly RecyclableObject _prefab;
        private readonly HashSet<RecyclableObject> _instantiateObjects;
        private Queue<RecyclableObject> _recycledObjects;

        public GameObject _objectConteiner;

        public ObjectPool(RecyclableObject prefab)
        {
            _prefab = prefab;
            _instantiateObjects = new();

            _objectConteiner = new GameObject($"PoolObject-{_prefab.name}");
        }

        public void Init(int numberOfInitialObjects)
        {
            _recycledObjects = new Queue<RecyclableObject>(numberOfInitialObjects);

            for (var i = 0; i < numberOfInitialObjects; i++)
            {
                var instance = InstantiateNewInstance(_objectConteiner.transform);
                instance.gameObject.SetActive(false);
                _recycledObjects.Enqueue(instance);
            }
        }

        private RecyclableObject InstantiateNewInstance(Transform transform)
        {
            var instance = Object.Instantiate(_prefab, transform.position, Quaternion.identity);
            instance.transform.SetParent(_objectConteiner.transform);
            instance.Configure(this);
            return instance;
        }

        public T Spawn<T>(Transform transform)
        {
            var recyclableObject = GetInstance(transform);
            _instantiateObjects.Add(recyclableObject);
            recyclableObject.gameObject.SetActive(true);
            recyclableObject.Init();
            return recyclableObject.GetComponent<T>();
        }

        private RecyclableObject GetInstance(Transform transform)
        {
            if (_recycledObjects.Count > 0)
            {
                var recycleObject = _recycledObjects.Dequeue();
                recycleObject.transform.position = transform.position;
                return recycleObject;
            }

            Debug.LogWarning($"Not enough recycled objets for {_prefab.name} consider increase the initial number of objets");
            var instance = InstantiateNewInstance(transform);
            return instance;
        }

        public void RecycleGameObject(RecyclableObject gameObjectToRecycle)
        {
            var wasInstantiated = _instantiateObjects.Remove(gameObjectToRecycle);
            //Assert.IsTrue(wasInstantiated, $"{gameObjectToRecycle.name} was not instantiate on {_prefab.name} pool");

            gameObjectToRecycle.gameObject.SetActive(false);
            gameObjectToRecycle.Release();
            _recycledObjects.Enqueue(gameObjectToRecycle);
        }
    }
}