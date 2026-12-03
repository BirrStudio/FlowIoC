using System;
using System.Collections.Generic;
using FlowIoC.ConsoleModule;
using Modules.FirebaseInitModule.Enums;

namespace Modules.FirebaseInitModule.Models
{
    /// <summary>
    /// The check's outcome and the callers waiting on it. The outcome is settled once; a caller
    /// that throws is reported and the callers after it are still answered.
    /// </summary>
    internal class FirebaseInitModel : IFirebaseInitModel
    {
        private readonly List<Action<bool>> _waiters = new();

        public FirebaseReadiness Readiness { get; private set; } = FirebaseReadiness.Unknown;

        public void BeginCheck()
        {
            if (Readiness == FirebaseReadiness.Unknown)
                Readiness = FirebaseReadiness.Checking;
        }

        public void AddWaiter(Action<bool> ready)
        {
            if (ready != null)
                _waiters.Add(ready);
        }

        public void Answer(bool available)
        {
            if (Readiness is FirebaseReadiness.Available or FirebaseReadiness.Unavailable)
                return;

            Readiness = available ? FirebaseReadiness.Available : FirebaseReadiness.Unavailable;

            Action<bool>[] waiters = _waiters.ToArray();
            _waiters.Clear();

            foreach (Action<bool> waiter in waiters)
            {
                try
                {
                    waiter(available);
                }
                catch (Exception exception)
                {
                    FlowLogger.LogError($"WhenReady - a caller threw on the answer: {exception}");
                }
            }
        }
    }
}
