using FlowIoC.BaseModule.Attributes;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.FirebaseInitModule.Data.ValueObjects;
using Modules.FirebaseInitModule.Enums;
using Modules.FirebaseInitModule.Models;
using Modules.FirebaseInitModule.Services;

namespace Modules.FirebaseInitModule.Controllers
{
    /// <summary>
    /// Firebase's one dependency check. A refused attempt - a game's own check still running at
    /// boot - is asked again after a short wait, a bounded number of times; once the other check is
    /// over, Firebase answers from its cached result at once. Every caller of WhenReady is answered
    /// with the outcome.
    /// </summary>
    [LongRetain(60)]
    internal class CheckFirebaseCommand : Command
    {
        private const int ATTEMPTS = 20;
        private const int RETRY_MILLISECONDS = 500;

        [Inject] private IFirebaseInitModel _model { get; set; }
        [Inject] private IFirebaseDependencyCheck _check { get; set; }

        public override void Execute()
        {
            Retain();

            IFirebaseInitModel model = _model;
            IFirebaseDependencyCheck check = _check;

            model.BeginCheck();
            Attempt(model, check, 1);
        }

        private void Attempt(IFirebaseInitModel model, IFirebaseDependencyCheck check, int attempt)
        {
            check.Check(result =>
            {
                switch (result.Outcome)
                {
                    case FirebaseCheckOutcome.Available:
                        FlowLogger.Log($"Check - Firebase is available, attempt {attempt}.");
                        Finish(model, true);
                        return;

                    case FirebaseCheckOutcome.Refused when attempt < ATTEMPTS:
                        FlowLogger.Log($"Check - refused, attempt {attempt}; asking again: {result.Reason}");
                        check.After(RETRY_MILLISECONDS, () => Attempt(model, check, attempt + 1));
                        return;

                    case FirebaseCheckOutcome.Missing:
                        FlowLogger.LogWarning($"Check - Firebase is not available: {result.Reason}");
                        Finish(model, false);
                        return;

                    default:
                        FlowLogger.LogError($"Check - Firebase is not available after {attempt} attempt(s): {result.Reason}");
                        Finish(model, false);
                        return;
                }
            });
        }

        private void Finish(IFirebaseInitModel model, bool available)
        {
            model.Answer(available);
            Release();
        }
    }
}
