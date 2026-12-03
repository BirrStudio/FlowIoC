using System;
using Modules.FirebaseInitModule.Enums;

namespace Modules.FirebaseInitModule.Models
{
    internal interface IFirebaseInitModel
    {
        FirebaseReadiness Readiness { get; }

        void BeginCheck();

        /// <summary>Holds a caller until the check is over. Each is answered exactly once.</summary>
        void AddWaiter(Action<bool> ready);

        /// <summary>Settles the outcome and answers every held caller, in the order they asked.</summary>
        void Answer(bool available);
    }
}
