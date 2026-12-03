using System;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.FirebaseInitModule.Enums;
using Modules.FirebaseInitModule.Models;

namespace Modules.FirebaseInitModule.Services
{
    public class FirebaseInitService : IFirebaseInitService
    {
        [Inject] private IFirebaseInitModel _model { get; set; }

        public FirebaseReadiness Readiness => _model.Readiness;

        public void WhenReady(Action<bool> ready)
        {
            if (ready == null)
                return;

            switch (_model.Readiness)
            {
                case FirebaseReadiness.Available:
                    ready(true);
                    return;
                case FirebaseReadiness.Unavailable:
                    ready(false);
                    return;
                default:
                    _model.AddWaiter(ready);
                    return;
            }
        }
    }
}
