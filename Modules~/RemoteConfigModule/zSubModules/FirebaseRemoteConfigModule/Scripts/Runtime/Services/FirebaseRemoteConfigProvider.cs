using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase;
using Firebase.Extensions;
using Firebase.RemoteConfig;
using FlowIoC.ConsoleModule;
using Modules.RemoteConfigModule.Enums;
using Modules.RemoteConfigModule.Services;

namespace Modules.RemoteConfigModule.FirebaseRemoteConfigModule.Services
{
    /// <summary>
    /// Firebase Remote Config behind the socket, compiled against SDK 14.2.0. The bring-up is the
    /// SDK's dependency check, then EnsureInitializedAsync, so the values activated on an earlier
    /// launch are readable before anything is fetched. Only values the backend set are handed on:
    /// Firebase answers a key it never received with a static default ("", false, 0), and the
    /// module reads that as no value, so the caller keeps its own default.
    /// </summary>
    public class FirebaseRemoteConfigProvider : IRemoteConfigProvider
    {
        private const int DEPENDENCY_CHECK_ATTEMPTS = 20;
        private const int DEPENDENCY_CHECK_RETRY_MILLISECONDS = 500;

        private FirebaseRemoteConfig _config;

        public string Name => "Firebase";

        public IReadOnlyDictionary<string, string> ActiveValues
        {
            get
            {
                var values = new Dictionary<string, string>();

                if (_config == null)
                    return values;

                foreach (KeyValuePair<string, ConfigValue> pair in _config.AllValues)
                    if (pair.Value.Source == ValueSource.RemoteValue)
                        values[pair.Key] = pair.Value.StringValue;

                return values;
            }
        }

        public void Initialize(Action<bool> ready) => CheckDependencies(Once(ready), 1);

        // The same bounded retry as the Firebase Analytics plug: another Firebase SDK running its
        // own dependency check at boot makes a concurrent call fault, or throw, until it is over.
        private void CheckDependencies(Action<bool> ready, int attempt)
        {
            Task<DependencyStatus> check;

            try
            {
                check = FirebaseApp.CheckAndFixDependenciesAsync();
            }
            catch (Exception exception)
            {
                check = Task.FromException<DependencyStatus>(exception);
            }

            check.ContinueWithOnMainThread(task => Guard(() =>
            {
                if (!task.IsCompletedSuccessfully && attempt < DEPENDENCY_CHECK_ATTEMPTS)
                {
                    FlowLogger.Log($"Initialize - the dependency check faulted, attempt {attempt}; asking again: " +
                                   (task.Exception?.GetBaseException().Message ?? "no message"));
                    Task.Delay(DEPENDENCY_CHECK_RETRY_MILLISECONDS)
                        .ContinueWithOnMainThread(_ => Guard(() => CheckDependencies(ready, attempt + 1), () => ready(false)));
                    return;
                }

                if (!task.IsCompletedSuccessfully || task.Result != DependencyStatus.Available)
                {
                    string reason = task.IsCompletedSuccessfully
                        ? task.Result.ToString()
                        : task.Exception?.GetBaseException().Message ?? "the dependency check did not complete";
                    FlowLogger.LogError($"Initialize - Firebase is not available after {attempt} attempt(s): {reason}");
                    ready(false);
                    return;
                }

                EnsureInitialized(ready, attempt);
            }, () => ready(false)));
        }

        // A check that came back Available does not keep another SDK from starting its own check
        // right after, and while that one runs Remote Config's own calls are refused the same way.
        // So a refused initialize goes back through the check, from the same attempt budget: the
        // check waits out the other one, answers from Firebase's cached result, and the initialize
        // is asked again. Found on Android: Analytics, Remote Config and a game's Crashlytics gate
        // each checking at boot left a launch with no fetch.
        private void EnsureInitialized(Action<bool> ready, int attempt)
        {
            Task<ConfigInfo> initialize;

            try
            {
                _config = FirebaseRemoteConfig.DefaultInstance;
                initialize = _config.EnsureInitializedAsync();
            }
            catch (Exception exception)
            {
                initialize = Task.FromException<ConfigInfo>(exception);
            }

            initialize.ContinueWithOnMainThread(task => Guard(() =>
            {
                if (!task.IsCompletedSuccessfully)
                {
                    string reason = task.Exception?.GetBaseException().Message ?? "no message";
                    _config = null;

                    if (attempt < DEPENDENCY_CHECK_ATTEMPTS)
                    {
                        FlowLogger.Log($"Initialize - Remote Config was refused, attempt {attempt}; checking again: {reason}");
                        Task.Delay(DEPENDENCY_CHECK_RETRY_MILLISECONDS)
                            .ContinueWithOnMainThread(_ => Guard(() => CheckDependencies(ready, attempt + 1), () => ready(false)));
                        return;
                    }

                    FlowLogger.LogWarning($"Initialize - Remote Config did not initialize after {attempt} attempt(s): {reason}");
                    ready(false);
                    return;
                }

                FlowLogger.Log("Initialize - Firebase Remote Config is available.");
                ready(true);
            }, () => ready(false)));
        }

        public void FetchAndActivate(TimeSpan minimumInterval, TimeSpan timeout, Action<RemoteConfigFetchResult> done)
        {
            done = Once(done);
            FirebaseRemoteConfig config = _config;

            if (config == null)
            {
                done(RemoteConfigFetchResult.Failed);
                return;
            }

            var settings = new ConfigSettings
            {
                FetchTimeoutInMilliseconds = (ulong) Math.Max(0, timeout.TotalMilliseconds),
                MinimumFetchIntervalInMilliseconds = (ulong) Math.Max(0, minimumInterval.TotalMilliseconds)
            };

            Action failed = () => done(RemoteConfigFetchResult.Failed);

            Run(() => config.SetConfigSettingsAsync(settings))
                .ContinueWithOnMainThread(_ => Guard(() => Run(() => config.FetchAsync(minimumInterval))
                    .ContinueWithOnMainThread(fetch => Guard(() =>
                    {
                        if (!fetch.IsCompletedSuccessfully)
                        {
                            bool throttled = config.Info.LastFetchFailureReason == FetchFailureReason.Throttled;
                            FlowLogger.LogWarning("Fetch - " + (throttled ? "throttled by the backend" : "failed") + ": " +
                                                  (fetch.Exception?.GetBaseException().Message ?? "no message"));
                            done(throttled ? RemoteConfigFetchResult.Throttled : RemoteConfigFetchResult.Failed);
                            return;
                        }

                        Run(() => config.ActivateAsync()).ContinueWithOnMainThread(activate => Guard(() =>
                        {
                            if (!activate.IsCompletedSuccessfully)
                            {
                                FlowLogger.LogWarning("Fetch - fetched, but the values did not activate: " +
                                                      (activate.Exception?.GetBaseException().Message ?? "no message"));
                                done(RemoteConfigFetchResult.Failed);
                                return;
                            }

                            done(RemoteConfigFetchResult.Succeeded);
                        }, failed));
                    }, failed)), failed));
        }

        // A continuation that throws ends inside the task it returns, where nobody looks; the
        // module would then wait on a callback that never comes. Every body runs here instead,
        // and a throw answers the failure once.
        private void Guard(Action body, Action onThrow)
        {
            try
            {
                body();
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"Firebase Remote Config threw in a callback: {exception.Message}");
                onThrow();
            }
        }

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

        // A call the SDK refuses by throwing becomes a faulted task, so every path answers once.
        private Task Run(Func<Task> call)
        {
            try
            {
                return call() ?? Task.CompletedTask;
            }
            catch (Exception exception)
            {
                return Task.FromException(exception);
            }
        }
    }
}
