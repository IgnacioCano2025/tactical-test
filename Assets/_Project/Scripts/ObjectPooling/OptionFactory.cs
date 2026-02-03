using System.Collections.Generic;
using UnityEngine;

namespace TS._Project.Scripts.Core.Factory
{
    public class OptionFactory<T, ID>
    {
        private readonly OptionFactoryConfigurator<T> _configurator;
        private bool _isGameObject;
        private Dictionary<ID, ObjectPool> _pools = new();
        private Dictionary<ID, T> _idToInstance = new();

        /// <summary>
        /// It is used to create objects of the same type. These objects can be prefabs (recyclable in a pool) or not
        /// </summary>
        /// <param name="configurator">Options settings, must implement PoolConfigurator interface.</param> 
        /// <param name="isGameObject">If true, the GameObject will be instantiated in a object's pool. If false, it will only return the instance of the class stored in a dictionary.</param>
        public OptionFactory(OptionFactoryConfigurator<T> configurator, bool isGameObject)
        {
            _isGameObject = isGameObject;
            _configurator = configurator;

            if (isGameObject)
            {
                foreach (var recyclable in configurator.Options)
                {
                    var objectPool = new ObjectPool(recyclable as RecyclableObject);
                    var identifiable = recyclable as OptionFactoryIdentifiable<ID>;

                    objectPool.Init(configurator.PoolObjectCount);
                    _pools.Add(identifiable.Id, objectPool);
                }
            }
            else
            {
                foreach (var _instance in _configurator.Options)
                {
                    var identifiable = _instance as OptionFactoryIdentifiable<ID>;

                    _idToInstance.Add(identifiable.Id, _instance);
                }
            }
        }

        //By probabilities, by random
        public T CreateById(OptionFactoryIdentifiable<ID> identifiable, Transform spawnTransform = null)
        {
            if (_isGameObject)
            {
                var objectPool = _pools[identifiable.Id];

                return objectPool.Spawn<T>(spawnTransform);
            }
            else
            {
                if (!_idToInstance.TryGetValue(identifiable.Id, out var _option))
                {
                    throw new System.Exception($"Option with id {identifiable.Id} does not exit");
                }

                return _option;              
            }
        }
    }

    public interface OptionFactoryConfigurator<T>
    {
        T[] Options { get; }
        int PoolObjectCount { get; }
    }

    public interface OptionFactoryIdentifiable<ID>
    {
        ID Id { get; }
    }
}