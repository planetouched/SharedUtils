using System;
using System.Collections.Generic;
using SharedUtils.DI.Interfaces;

namespace SharedUtils.DI
{
    public static class Locator
    {
        private static readonly Dictionary<Type, ILocatorContainer> _containers = new ();
        private static readonly Dictionary<string, ILocatorContainer> _namedContainers = new();

        public static void UnregisterAll(bool destroy = true)
        {
            if (destroy)
            {
                foreach (var container in _containers.Values)
                {
                    container.Destroy();
                }
                
                foreach (var container in _namedContainers.Values)
                {
                    container.Destroy();
                }
            }
            
            _containers.Clear();
            _namedContainers.Clear();
        }

        #region manage
        public static void Register(ILocatorContainer container)
        {
            _containers.Add(container.GetType(), container);
        }

        public static bool Contains<T>() where T : ILocatorContainer
        {
            return _containers.ContainsKey(typeof(T));
        }

        public static T Get<T>() where T : ILocatorContainer
        {
            return (T) _containers[typeof(T)];
        }

        public static void Unregister<T>(bool destroy = true) where T : ILocatorContainer
        {
            if (!Contains<T>()) return;
            
            var type = typeof(T);
            var c = _containers[type];

            if (destroy)
            {
                c.Destroy();
            }

            _containers.Remove(type);
        }
        
        public static void Register(string id, ILocatorContainer container)
        {
            _namedContainers.Add(id, container);
        }

        public static bool Contains(string id)
        {
            return _namedContainers.ContainsKey(id);
        }

        public static ILocatorContainer Get(string id)
        {
            return _namedContainers[id];
        }

        public static void Unregister(string id, bool destroy = true)
        {
            if (!Contains(id)) return;
            
            var c = _namedContainers[id];

            if (destroy)
            {
                c.Destroy();
            }

            _namedContainers.Remove(id);
        }
        #endregion

        #region suspend
        public static void Suspend<T>()
        {
            _containers[typeof(T)].Suspend();
        }

        public static void Suspend(string id)
        {
            _namedContainers[id].Suspend();
        }
        
        public static void Resume<T>()
        {
            _containers[typeof(T)].Resume();
        }

        public static void Resume(string id)
        {
            _namedContainers[id].Resume();
        }
        #endregion

        private static T ResolveInner<T>() where T : class
        {
            foreach (var container in _containers.Values)
            {
                if (container.IsActive && container.Contains<T>())
                {
                    return container.Get<T>();
                }
            }
                
            foreach (var container in _namedContainers.Values)
            {
                if (container.IsActive && container.Contains<T>())
                {
                    return container.Get<T>();
                }
            }

            return null;
        }
        
        public static T Resolve<T>() where T : class
        {
            var instance = ResolveInner<T>();
                
            if (instance != null)
            {
                return instance;
            }

            return null;
        }
    }
}