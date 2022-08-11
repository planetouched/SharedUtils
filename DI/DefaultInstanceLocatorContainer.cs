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
        private bool _destroyed;

        public bool IsActive => !(_suspended || _destroyed);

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
                return (T) _factories[type]();
            }

            return (T) _instances[type];
        }

        public void Remove<T>(bool destroy = true) where T : class
        {
            var type = typeof(T);
            if (_instances.ContainsKey(type))
            {
                if (destroy)
                {
                    if (_instances[type] is IDestroyable destroyable)
                    {
                        destroyable.Destroy();
                    }
                }

                _instances.Remove(type);
            }
            else if (_factories.ContainsKey(type))
            {
                _factories.Remove(type);
            }
        }

        public bool Contains<T>() where T : class
        {
            var type = typeof(T);
            return _factories.ContainsKey(type) || _instances.ContainsKey(type);
        }

        public object[] Destroy()
        {
            if (_destroyed)
            {
                return Array.Empty<object>(); 
            }
            
            _destroyed = true;

            var list = new List<object>();
            
            foreach (var instance in _instances.Values)
            {
                if (instance is IDestroyable destroyable)
                {
                    destroyable.Destroy();
                    list.Add(destroyable);
                }
            }

            _instances.Clear();
            _factories.Clear();

            return list.ToArray();
        }

        public object[] Suspend()
        {
            if (_suspended)
            {
                return Array.Empty<object>();
            }

            _suspended = true;

            var list = new List<object>();
            
            foreach (var instance in _instances.Values)
            {
                if (instance is ISuspendable suspendable)
                {
                    suspendable.Suspend();
                    list.Add(suspendable);
                }
            }
            
            return list.ToArray();
        }

        public object[] Resume()
        {
            if (!_suspended)
            {
                return Array.Empty<object>();
            }

            var list = new List<object>();
            
            foreach (var instance in _instances.Values)
            {
                if (instance is IResumable resumable)
                {
                    resumable.Resume();
                    list.Add(resumable);
                }
            }

            _suspended = false;
            return list.ToArray();
        }
    }
}