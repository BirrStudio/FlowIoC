#if UNITY_EDITOR
using Modules.PrivacyModule.PrivacyChoicesScreenModule.ViewsMediators;
using FlowIoC.BaseModule.Attributes;
using FlowIoC.ScreenModule.RootsContexts;

namespace Modules.PrivacyModule.PrivacyChoicesScreenModule.PrivacyChoicesScreenTestModule.RootsContexts
{
    /// <summary>
    /// A screen's test context opens the screen and nothing else: the production context, listed
    /// as a sub-context on the test Root, brings the signals, the mediation and the ScreenCVO.
    /// </summary>
    [ExcludeFromContextWindow]
    public class PrivacyChoicesScreenTestContext : BaseScreenContext
    {
        public override void Launch()
        {
            base.Launch();
			_screenService.Open<PrivacyChoicesScreenView>().Show();

        }
    }
}
#endif
