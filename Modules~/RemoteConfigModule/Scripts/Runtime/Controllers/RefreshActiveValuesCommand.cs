using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.RemoteConfigModule.Models;
using Modules.RemoteConfigModule.Signals;

namespace Modules.RemoteConfigModule.Controllers
{
    /// <summary>
    /// Reads the provider's active values, puts the editor values on top, and announces Activated
    /// when the set differs from the one held.
    /// </summary>
    internal class RefreshActiveValuesCommand : Command
    {
        private const int ROW_VALUE_LENGTH = 120;

        [Inject] private IRemoteConfigModel _model { get; set; }
        [InjectSignal] private RemoteConfigSignals _signals { get; set; }

        public override void Execute()
        {
            IReadOnlyDictionary<string, string> providerValues = null;

            if (_model.Provider != null && _model.ProviderReady)
            {
                try
                {
                    providerValues = _model.Provider.ActiveValues;
                }
                catch (Exception exception)
                {
                    FlowLogger.LogError($"Refresh - '{_model.Provider.Name}' threw reading its values: {exception.Message}");
                }
            }

            if (!_model.SetActiveValues(_model.Compose(providerValues)))
                return;

            FlowLogger.Log($"Refresh - {_model.ActiveValues.Count} active value(s)");
            _signals.Outgoing.Activated.Dispatch();
            _signals.Outgoing.ActiveValuesText.Dispatch(Describe(_model.ActiveValues));
        }

        private string Describe(IReadOnlyDictionary<string, string> values)
        {
            if (values.Count == 0)
                return "none";

            var text = new StringBuilder();

            foreach (KeyValuePair<string, string> pair in values.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            {
                string value = pair.Value.Replace("\n", " ");

                if (value.Length > ROW_VALUE_LENGTH)
                    value = value.Substring(0, ROW_VALUE_LENGTH) + "…";

                if (text.Length > 0)
                    text.Append('\n');

                text.Append(pair.Key).Append(" = ").Append(value);
            }

            return text.ToString();
        }
    }
}
