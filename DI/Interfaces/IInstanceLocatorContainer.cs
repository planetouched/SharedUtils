using System;
using System.Collections.Generic;

namespace SharedUtils.DI.Interfaces
{
    public interface IInstanceLocatorContainer
    {
        bool IsActive { get; }
        T Add<T>() where T : class, new();
        void Add<T>(Func<object> factory) where T : class;
        void Add(object instance);
        T Get<T>();
        void Remove<T>(bool destroy = true) where T : class;
        bool Contains<T>() where T : class;
        IEnumerable<object> Destroy();
        IEnumerable<object> Suspend();
        IEnumerable<object> Resume();
    }
}