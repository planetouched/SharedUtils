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
        public static IInstanceLocatorContainer Local { get; private set; }

        public static void RemoveAllLocals(bool destroy = true)
        {
            Local = null;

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
            var type = typeof(T);
            var c = _containers[type];

            if (destroy)
            {
                c.Destroy();
            }

            _containers.Remove(type);

            if (Local == c)
            {
                Local = null;
            }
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
            var c = _namedContainers[id];

            if (destroy)
            {
                c.Destroy();
            }

            _namedContainers.Remove(id);

            if (Local == c)
            {
                Local = null;
            }
        }

        public static void Switch<T>()
        {
            Local?.Suspend();
            Local = _containers[typeof(T)];
            Local.Resume();
        }

        public static void Switch(string id)
        {
            Local?.Suspend();
            Local = _namedContainers[id];
            Local.Resume();
        }

        public static bool InstanceContains<T>()
        {
            if (Global != null && Global.Contains<T>())
            {
                return true;
            }

            if (Local != null && Local.Contains<T>())
            {
                return true;
            }

            return false;
        }

        public static T GetInstance<T>(bool searchGloballyFirst = true)
        {
            if (searchGloballyFirst)
            {
                if (Global != null && Global.Contains<T>())
                {
                    return Global.Get<T>();
                }

                if (Local != null && Local.Contains<T>())
                {
                    return Local.Get<T>();
                }
            }
            else
            {
                if (Local != null && Local.Contains<T>())
                {
                    return Local.Get<T>();
                }
                
                if (Global != null && Global.Contains<T>())
                {
                    return Global.Get<T>();
                }
            }

            throw new Exception($"Type: {typeof(T)} not found");
        }
    }
}