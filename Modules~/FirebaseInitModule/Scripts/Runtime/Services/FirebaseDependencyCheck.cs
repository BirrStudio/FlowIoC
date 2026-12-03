#if FLOWIOC_FIREBASE_APP
using System;
using System.Threading.Tasks;
using Firebase;
using Firebase.Extensions;
using FlowIoC.ConsoleModule;
using Modules.FirebaseInitModule.Data.ValueObjects;
using Modules.FirebaseInitModule.Enums;

namespace Modules.FirebaseInitModule.Services
{
    /// <summary>
    /// FirebaseApp.CheckAndFixDependenciesAsync, then the default app created, both answered on the
    /// main thread. A call Firebase refuses - a faulted task, or a throw, while another check runs -
    /// is Refused, which the command asks again; a status other than Available is Unavailable.
    /// </summary>
    internal class FirebaseDependencyCheck : IFirebaseDependencyCheck
    {
        public void Check(Action<FirebaseCheckResultVO> done)
        {
            done = Once(done);
            Task<DependencyStatus> check;

            try
            {
                check = FirebaseApp.CheckAndFixDependenciesAsync();
            }
            catch (Exception exception)
            {
                check = Task.FromException<DependencyStatus>(exception);
            }

            check.ContinueWithOnMainThread(task =>
            {
                try
                {
                    if (!task.IsCompletedSuccessfully)
                    {
                        done(new FirebaseCheckResultVO(FirebaseCheckOutcome.Refused,
                            task.Exception?.GetBaseException().Message ?? "the check did not complete"));
                        return;
                    }

                    if (task.Result != DependencyStatus.Available)
                    {
                        done(new FirebaseCheckResultVO(FirebaseCheckOutcome.Unavailable, task.Result.ToString()));
                        return;
                    }

                    try
                    {
                        _ = FirebaseApp.DefaultInstance;
                    }
                    catch (Exception exception)
                    {
                        done(new FirebaseCheckResultVO(FirebaseCheckOutcome.Refused, exception.Message));
                        return;
                    }

                    done(new FirebaseCheckResultVO(FirebaseCheckOutcome.Available));
                }
                catch (Exception exception)
                {
                    // A continuation that throws ends inside the task it returns, where nobody looks.
                    done(new FirebaseCheckResultVO(FirebaseCheckOutcome.Unavailable, exception.Message));
                }
            });
        }

        public void After(int milliseconds, Action then) =>
            Task.Delay(milliseconds).ContinueWithOnMainThread(_ =>
            {
                try
                {
                    then();
                }
                catch (Exception exception)
                {
                    FlowLogger.LogError($"Check - the retry threw: {exception}");
                }
            });

        private Action<T> Once<T>(Action<T> callback)
        {
            bool called = false;

            return value =>
            {
                if (called) return;
                called = true;
                callback(value);
            };
        }
    }
}
#endif
