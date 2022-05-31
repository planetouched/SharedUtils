using System;
using System.Collections.Generic;

namespace SharedUtils.DI.Interfaces
{
    public interface IInstanceLocatorContainer
    {
        T Add<T>() where T : class, new();
        void Add<T>(Func<object> factory) where T : class;
        void Add(object instance);
        T Get<T>();
        bool Contains<T>();
        IEnumerable<object> Destroy();
        IEnumerable<object> Suspend();
        IEnumerable<object> Resume();
    }
}