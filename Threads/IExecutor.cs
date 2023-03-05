using System;
using FuturesV2._Base;

namespace SharedUtils.Threads
{
    public interface IExecutor
    {
        int TaskCount { get; }
        void Shutdown();
        IFuture Execute(Action<object> action, object state);
        IFuture Execute<TParam>(Action<TParam> action, TParam state);
        IFuture Execute<TRet>(Func<object, TRet> func, object state);
        IFuture Execute<TParam, TRet>(Func<TParam, TRet> func, TParam state);
        T Execute<T>(T future) where T : IFuture;
        void Join();
    }
}
