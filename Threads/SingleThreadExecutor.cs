using System;
using System.Collections.Concurrent;
using System.Threading;
using FuturesV2._Base;
using FuturesV2.ThreadSafe;

namespace SharedUtils.Threads
{
    public class SingleThreadExecutor : IExecutor
    {
        public int TaskCount => _taskCount;
        
        private readonly ConcurrentQueue<IFuture> _tasks = new ConcurrentQueue<IFuture>();
        private readonly ManualResetEvent _manualResetEvent = new ManualResetEvent(false);
        private volatile bool _shutdown;
        private readonly Thread _thread;
        private volatile int _taskCount;

        public SingleThreadExecutor(ThreadPriority threadPriority = ThreadPriority.Normal)
        {
            _thread = new Thread(Work) { Priority = threadPriority, IsBackground = true };
            _thread.Start();
            
            var spinWait = new SpinWait();
            
            while (!_thread.IsAlive)
            {
                spinWait.SpinOnce();
            }
        }

        private void Work()
        {
            var spinWait = new SpinWait();
            
            while (!_shutdown)
            {
                _manualResetEvent.WaitOne();
                _manualResetEvent.Reset();
                
                while (!_tasks.IsEmpty)
                {
                    IFuture future;

                    for (;;)
                    {
                        if (_tasks.TryDequeue(out future))
                        {
                            break;
                        }
                        
                        spinWait.SpinOnce();
                    }

                    future.Run();
                    Interlocked.Decrement(ref _taskCount);
                }
            }
        }

        public void Shutdown()
        {
            _shutdown = true;
            _manualResetEvent.Set();
        }

        public T Execute<T>(T future) where T : IFuture
        {
            if (_shutdown)
            {
                throw new Exception("executor is shutdown");
            }

            Interlocked.Increment(ref _taskCount);
            _tasks.Enqueue(future);
            _manualResetEvent.Set();
            
            return future;
        }

        public IFuture Execute(Action<object> action, object state)
        {
            return Execute<object>(action, state);
        }
        
        public IFuture Execute<TParam>(Action<TParam> action, TParam state)
        {
            if (_shutdown)
            {
                throw new Exception("executor is shutdown");
            }

            var future = new FutureTask<TParam>(action, state);
            Interlocked.Increment(ref _taskCount);
            _tasks.Enqueue(future);
            _manualResetEvent.Set();
            
            return future;
        }

        public IFuture Execute<TRet>(Func<object, TRet> func, object state)
        {
            return Execute<object, TRet>(func, state);
        }
        
        public IFuture Execute<TParam, TRet>(Func<TParam, TRet> func, TParam state)
        {
            if (_shutdown)
            {
                throw new Exception("executor is shutdown");
            }

            var future = new FutureTask<TParam, TRet>(func, state);
            Interlocked.Increment(ref _taskCount);
            _tasks.Enqueue(future);
            _manualResetEvent.Set();

            return future;
        }

        public void Join()
        {
            _thread.Join();
        }
    }
}
