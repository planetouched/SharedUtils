using System;
using System.Collections.Generic;
using SharedUtils.DI.Interfaces;

namespace SharedUtils.DI
{
    public class DefaultInstanceLocatorContainer : IInstanceLocatorContainer
    {
        private readonly Dictionary<Type, object> _instances = new Dictionary<Type, object>();
        private readonly Dictionary<Type, Func<object>> _factories = new Dictionary<Type, Func<object>>();
        private bool _suspended;

        public T Add<T>() where T : class, new()
        {
            if (_factories.ContainsKey(typeof(T)))
            {
                throw new Exception("Type is already registered in factories");
            }
            
            var obj = new T();
            _instances.Add(typeof(T), obj);
            return obj;
        }

        public void Add<T>(Func<object> factory) where T : class
        {
            if (_instances.ContainsKey(typeof(T)))
            {
                throw new Exception("Type is already registered in instances");
            }
            
            _factories.Add(typeof(T), factory);
        }

        public void Add(object instance)
        {
            var type = instance.GetType();
            
            if (_factories.ContainsKey(type))
            {
                throw new Exception("Type is already registered in factories");
            }
            
            _instances.Add(type, instance);
        }

        public T Get<T>()
        {
            var type = typeof(T);
            
            if (_factories.ContainsKey(type))
            {
                return (T)_factories[type]();
            }

            return (T)_instances[type];
        }

        public bool Contains<T>()
        {
            var type = typeof(T);
            return _factories.ContainsKey(type) || _instances.ContainsKey(type);
        }

        public virtual IEnumerable<object> Destroy()
        {
            foreach (var instance in _instances.Values)
            {
                if (instance is IDestroyable destroyable)
                {
                    destroyable.Destroy();
                }

                yield return instance;
            }
            
            _instances.Clear();
            _factories.Clear();
        }

        public virtual IEnumerable<object> Suspend()
        {
            if (_suspended)
            {
                yield break;
            }
            
            _suspended = true;
            
            foreach (var instance in _instances.Values)
            {
                if (instance is ISuspendable suspendable)
                {
                    suspendable.Suspend();
                }

                yield return instance;
            }
        }

        public virtual IEnumerable<object> Resume()
        {
            if (!_suspended)
            {
                yield break;
            }

            foreach (var instance in _instances.Values)
            {
                if (instance is IResumable resumable)
                {
                    resumable.Resume();
                }

                yield return instance;
            }
            
            _suspended = false;
        }
    }
}