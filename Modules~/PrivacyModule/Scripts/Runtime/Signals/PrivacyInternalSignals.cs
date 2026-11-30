using FlowIoC.BaseModule.Signals;

namespace Modules.PrivacyModule.Signals
{
    /// <summary>
    /// What the module says to its own commands. None of these leave the module, so they sit apart
    /// from the public holder in Scripts/Signals/ rather than widening what the module offers.
    ///
    /// There is no Incoming and no Outgoing here. Those two halves say what a module accepts and
    /// what it announces across a boundary, and an internal signal never crosses one.
    /// </summary>
    internal class PrivacyInternalSignals : ISignalHolder
    {
        /// <summary>The module launched, ahead of every SDK: a deletion left unfinished is finished first.</summary>
        public Signal Launched = new();

        /// <summary>The module launched: the saved choices go to the SDKs before any of them starts.</summary>
        public Signal ApplyChoices = new();
    }
}
