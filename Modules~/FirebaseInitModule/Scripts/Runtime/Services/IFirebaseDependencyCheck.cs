using System;
using Modules.FirebaseInitModule.Data.ValueObjects;

namespace Modules.FirebaseInitModule.Services
{
    /// <summary>
    /// The one place the Firebase SDK is called. It runs one attempt and answers once, on the main
    /// thread; whether to ask again is the command's decision.
    /// </summary>
    internal interface IFirebaseDependencyCheck
    {
        void Check(Action<FirebaseCheckResultVO> done);

        /// <summary>Calls back on the main thread after the given wait.</summary>
        void After(int milliseconds, Action then);
    }
}
