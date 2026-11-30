using FlowIoC.BaseModule.Root;

namespace Modules.PublishingConnectorModule.RootsContexts
{
    /// <summary>
    /// The Publishing Modules' wiring, a Connector of its own beside the game's ConnectorRoot. It
    /// lists one consent sub-context - UmpConsentConnectorSubContext or MaxConsentConnectorSubContext,
    /// whichever matches the Consent plug - with AdsConnectorSubContext and PrivacyConnectorSubContext.
    /// Initialize Order 97, just under the game's ConnectorRoot at 98.
    /// </summary>
    public class PublishingConnectorRoot : Root<PublishingConnectorContext>
    {
    }
}
