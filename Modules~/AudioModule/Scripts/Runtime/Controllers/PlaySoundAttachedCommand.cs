using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Function.Provider;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.AudioModule.Data.ValueObjects;
using Modules.AudioModule.Entities;
using Modules.AudioModule.Shared;

namespace Modules.AudioModule.Controllers
{
    /// <summary>
    /// Starts a sound effect where its Transform stands, by every rule StartSoundFunction keeps, and keeps the voice on the
    /// Transform until the sound ends or is stopped. Answers the handle of that copy on the request, the empty one when the
    /// sound did not start or the Transform is gone. It must not Retain: AudioService.PlayAttached reads the handle as the
    /// signal's dispatch returns, which a step that ends at once makes the end of this command.
    /// </summary>
    internal class PlaySoundAttachedCommand : Command
    {
        [SignalParam] private AttachedSoundVO _request { get; set; }

        [Inject] private IFunctionProvider _functions { get; set; }

        public override void Execute()
        {
            _request.Handle = default;
            if (_request.Target == null)
                return;

            AudioVoice voice = _functions.Call<StartSoundFunction>().AddParams(_request.Key, true, _request.Target.position)
                .ExecuteAndGetResult<AudioVoice>();
            if (voice == null)
                return;

            voice.Follow(_request.Target);
            _request.Handle = new AudioHandle(voice.Index, voice.Generation);
        }
    }
}
