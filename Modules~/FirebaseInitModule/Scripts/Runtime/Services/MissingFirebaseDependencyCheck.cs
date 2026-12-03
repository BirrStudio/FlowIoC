using System;
using Modules.FirebaseInitModule.Data.ValueObjects;
using Modules.FirebaseInitModule.Enums;

namespace Modules.FirebaseInitModule.Services
{
    /// <summary>Bound when com.google.firebase.app is not installed: Firebase is never available.</summary>
    internal class MissingFirebaseDependencyCheck : IFirebaseDependencyCheck
    {
        public void Check(Action<FirebaseCheckResultVO> done) =>
            done(new FirebaseCheckResultVO(FirebaseCheckOutcome.Missing,
                "the Firebase SDK is not in the project; install com.google.firebase.app"));

        public void After(int milliseconds, Action then) => then();
    }
}
