using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;

namespace Modules.AdsModule.Services
{
    public partial interface IAdsService
    {
        public static partial class Commands
        {
            /// <summary>
            /// Hands the US do-not-sell choice on by itself, given where the step is bound or by the
            /// step before it with Release(doNotSell): <c>.ToSequence&lt;IAdsService.Commands.SetDoNotSell&gt;(true)</c>.
            /// The call to use with a TCF consent form, which SetConsent would override.
            /// </summary>
            public class SetDoNotSell : Command<bool>
            {
                [Inject] private IAdsService _ads { get; set; }

                public override void Execute(bool doNotSell) => _ads.SetDoNotSell(doNotSell);
            }
        }
    }
}
