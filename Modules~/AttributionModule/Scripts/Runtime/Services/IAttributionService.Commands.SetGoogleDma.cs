using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.AttributionModule.Data.ValueObjects;

namespace Modules.AttributionModule.Services
{
    public partial interface IAttributionService
    {
        public static partial class Commands
        {
            /// <summary>
            /// Hands Google's DMA flags on, from the step before it with Release(dma) - a Connector's step
            /// that builds them from the consent answer.
            /// </summary>
            public class SetGoogleDma : Command<GoogleDmaVO>
            {
                [Inject] private IAttributionService _attribution { get; set; }

                public override void Execute(GoogleDmaVO dma) => _attribution.SetGoogleDma(dma);
            }
        }
    }
}
