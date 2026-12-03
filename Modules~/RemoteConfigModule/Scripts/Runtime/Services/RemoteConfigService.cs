using System;
using System.Collections.Generic;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.RemoteConfigModule.Data.ValueObjects;
using Modules.RemoteConfigModule.Models;
using Modules.RemoteConfigModule.Signals;

namespace Modules.RemoteConfigModule.Services
{
    /// <summary>
    /// The reads come from the model; every call hands itself to a command through the internal
    /// signals, so it is a step the Flow Console shows.
    /// </summary>
    internal class RemoteConfigService : IRemoteConfigService
    {
        [Inject] private IRemoteConfigModel _model { get; set; }
        [InjectSignal] private RemoteConfigInternalSignals _signals { get; set; }

        private readonly RemoteConfigValueParser _parser = new();

        public string GetString(string key) =>
            key != null && _model.ActiveValues.TryGetValue(key, out string value) ? value : null;

        public bool TryGetBool(string key, out bool value) => _parser.TryParseBool(GetString(key), out value);

        public bool TryGetLong(string key, out long value) => _parser.TryParseLong(GetString(key), out value);

        public bool TryGetDouble(string key, out double value) => _parser.TryParseDouble(GetString(key), out value);

        public IReadOnlyDictionary<string, string> ActiveValues => _model.ActiveValues;

        public RemoteConfigStatusVO Status => _model.Status;

        public bool HasFetched => _model.HasFetched;

        public TimeSpan FetchTimeout => _model.Settings.FetchTimeout;

        public void FetchNow(Action<bool> done = null) => _signals.FetchNow.Dispatch(done);

        public void Plug(IRemoteConfigProvider provider) => _signals.Plug.Dispatch(provider);

        public void Unplug(IRemoteConfigProvider provider) => _signals.Unplug.Dispatch(provider);
    }
}
