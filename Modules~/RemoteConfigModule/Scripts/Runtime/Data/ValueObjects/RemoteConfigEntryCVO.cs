using System;
using UnityEngine;

namespace Modules.RemoteConfigModule.Data.ValueObjects
{
    /// <summary>One key and the value it answers with in the Editor. JSON goes in as text.</summary>
    [Serializable]
    public class RemoteConfigEntryCVO
    {
        public string Key;

        [TextArea(1, 8)]
        public string Value;
    }
}
