using System;

namespace SharedUtils.DI.Interfaces
{
    public interface ILocatorContainer
    {
        bool IsActive { get; }
        T Register<T>() where T : class, new();
        void Register<T>(Func<object> factory) where T : class;
        void Register(object instance);
        T Get<T>();
        void Unregister<T>(bool destroy = true) where T : class;
        bool Contains<T>() where T : class;
        object[] Destroy();
        object[] Suspend();
        object[] Resume();
    }
}