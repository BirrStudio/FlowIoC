using System;
using Modules.FirebaseInitModule.Enums;

namespace Modules.FirebaseInitModule.Services
{
    /// <summary>
    /// Firebase checked once for the whole app. Every Firebase user waits here instead of running
    /// FirebaseApp.CheckAndFixDependenciesAsync itself: Firebase refuses a check while another is
    /// running, and checks started side by side keep refusing each other.
    /// </summary>
    public interface IFirebaseInitService
    {
        /// <summary>
        /// Answers once, on the main thread: true when Firebase is available, false when it is not.
        /// Asked after the check is over, it answers at once.
        /// </summary>
        void WhenReady(Action<bool> ready);

        FirebaseReadiness Readiness { get; }
    }
}
