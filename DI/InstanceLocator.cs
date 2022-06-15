using System;
using System.Collections.Generic;
using SharedUtils.DI.Interfaces;

namespace SharedUtils.DI
{
    public static class InstanceLocator
    {
        private static readonly Dictionary<Type, IInstanceLocatorContainer> _containers = new Dictionary<Type, IInstanceLocatorContainer>();
        private static readonly Dictionary<string, IInstanceLocatorContainer> _namedContainers = new Dictionary<string, IInstanceLocatorContainer>();
        public static IInstanceLocatorContainer Global { get; private set; }

        public static void RemoveAllLocals(bool destroy = true)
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
        
        public static void RemoveGlobal(bool destroy = true)
        {
            if (destroy)
            {
                Global?.Destroy();
            }

            Global = null;
        }

        public static void SetGlobal(IInstanceLocatorContainer container, bool destroyPrevious = true)
        {
            RemoveGlobal(destroyPrevious);
            Global = container;
        }

        #region manage
        public static void Add(IInstanceLocatorContainer container)
        {
            _containers.Add(container.GetType(), container);
        }

        public static bool Contains<T>() where T : IInstanceLocatorContainer
        {
            return _containers.ContainsKey(typeof(T));
        }

        public static T Get<T>() where T : IInstanceLocatorContainer
        {
            return (T) _containers[typeof(T)];
        }

        public static void Remove<T>(bool destroy = true) where T : IInstanceLocatorContainer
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
        
        public static void Add(string id, IInstanceLocatorContainer container)
        {
            _namedContainers.Add(id, container);
        }

        public static bool Contains(string id)
        {
            return _namedContainers.ContainsKey(id);
        }

        public static IInstanceLocatorContainer Get(string id)
        {
            return _namedContainers[id];
        }

        public static void Remove(string id, bool destroy = true)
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
        
        public static T Resolve<T>(bool searchGloballyFirst = true) where T : class
        {
            if (searchGloballyFirst)
            {
                if (Global != null && Global.Contains<T>())
                {
                    return Global.Get<T>();
                }

                return ResolveInner<T>();
            }
            
            var instance = ResolveInner<T>();
                
            if (instance != null)
            {
                return instance;
            }
                
            if (Global != null && Global.Contains<T>())
            {
                return Global.Get<T>();
            }

            return null;
        }
    }
}