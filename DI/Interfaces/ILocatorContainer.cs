using System;

namespace SharedUtils.DI.Interfaces
{
    public interface ILocatorContainer
    {
        T Register<T>() where T : class, new();
        void Register<T>(Func<T> factory) where T : class;
        void Register(object instance);
        T Get<T>();
        void Unregister<T>(bool destroy = true) where T : class;
        bool Contains<T>() where T : class;
        void Destroy();
    }
}