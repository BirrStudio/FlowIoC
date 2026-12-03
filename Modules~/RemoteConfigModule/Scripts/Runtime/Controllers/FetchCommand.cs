using System;
using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.RemoteConfigModule.Data.ValueObjects;
using Modules.RemoteConfigModule.Enums;
using Modules.RemoteConfigModule.Models;
using Modules.RemoteConfigModule.Services;
using Modules.RemoteConfigModule.Signals;

namespace Modules.RemoteConfigModule.Controllers
{
    /// <summary>
    /// Fetches and activates through the provider, holding the sequence until it answers, then
    /// records the outcome and announces Fetched. A fetch with no provider, or with one that did
    /// not come up, ends at once. The launch fetch respects the cache interval of CD_RemoteConfig.
    /// </summary>
    [LongRetain(60)]
    internal class FetchCommand : Command
    {
        [Inject] private IRemoteConfigModel _model { get; set; }
        [InjectSignal] private RemoteConfigSignals _signals { get; set; }

        protected virtual TimeSpan Interval(RemoteConfigSettingsCVO settings) => settings.MinimumFetchInterval;

        public override void Execute()
        {
            IRemoteConfigModel model = _model;
            RemoteConfigSignals signals = _signals;
            IRemoteConfigProvider provider = model.Provider;

            if (provider == null)
            {
                Record(model, signals, RemoteConfigFetchResult.NoProvider, false);
                return;
            }

            if (!model.ProviderReady)
            {
                FlowLogger.LogWarning($"Fetch - '{provider.Name}' is not up; nothing fetched.");
                Record(model, signals, RemoteConfigFetchResult.Failed, false);
                return;
            }

            Retain();
            TimeSpan interval = Interval(model.Settings);
            FlowLogger.Log($"Fetch - {provider.Name}, minimum interval {interval.TotalSeconds:0}s");
            bool answered = false;

            try
            {
                provider.FetchAndActivate(interval, model.Settings.FetchTimeout, result =>
                {
                    if (answered) return;
                    answered = true;
                    Record(model, signals, result, true);
                    Release();
                });
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"Fetch - '{provider.Name}' threw: {exception.Message}");

                if (answered) return;
                answered = true;
                Record(model, signals, RemoteConfigFetchResult.Failed, true);
                Release();
            }
        }

        /// <summary>The time moves only for a fetch that was handed to the provider.</summary>
        private void Record(IRemoteConfigModel model, RemoteConfigSignals signals, RemoteConfigFetchResult result, bool attempted)
        {
            DateTime? time = attempted ? DateTime.UtcNow : model.Status.LastFetchTimeUtc;
            var status = new RemoteConfigStatusVO(time, result);
            model.SetStatus(status);
            FlowLogger.Log($"Fetch - {status}");
            signals.Outgoing.Fetched.Dispatch(result == RemoteConfigFetchResult.Succeeded);
            signals.Outgoing.StatusText.Dispatch(status.ToString());
        }
    }
}
