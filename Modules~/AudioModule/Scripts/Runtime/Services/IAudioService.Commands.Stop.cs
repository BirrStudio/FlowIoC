using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.AudioModule.Shared;

namespace Modules.AudioModule.Services
{
    public partial interface IAudioService
    {
        public static partial class Commands
        {
            /// <summary>
            /// Fades out every copy of a sound still playing, named where the step is bound:
            /// <c>.ToSequence&lt;IAudioService.Commands.Stop&gt;(AudioKey.Gameplay.Ambience)</c>.
            /// The sequence goes on at once; it does not wait for the fade.
            /// </summary>
            public class Stop : Command<AudioKey>
            {
                [Inject] private IAudioService _audio { get; set; }

                public override void Execute(AudioKey key) => _audio.Stop(key);
            }
        }
    }
}
