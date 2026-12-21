# Audio

## Purpose
Plays the game's sound - effects, music with crossfade, 3D sound at a point - from sound banks the modules that play them own, and keeps the player's music and sound settings.

## Concepts
audio, sound, sfx, music, crossfade, mixer, snapshot, ducking, volume, mute, bank, AudioKey, CD_AudioBank, IAudioService

## Decisions
- **Audio knows no game feature.** HitNPoP's Audio module held every key in one `AudioConstants`,
  mapped a gameplay enum to them through a switch, and wired about eleven other modules' signals
  in its own context. Here the module that plays a sound owns it: its keys, its clips, and the step
  that plays them (owner, 2026-09-24).
- **Keys are parts of one partial struct.** A module adds `Scripts/AudioKeys/AudioKey.<Module>.cs`
  with a `Modules.Audio.Shared.asmref` beside it, the trick `FlowModule`'s parts use; the file sits in
  the module and compiles into Audio's Shared assembly, so `AudioKey.` lists every module's keys.
  Not an enum - an enum cannot be split across modules, and Unity stores it as a number. Not a
  plain string - `Play` takes an `AudioKey`, so a typo does not compile. The id,
  `<Module>/<Name>`, says which bank the sound loads from. The `Scripts/Generated/` folder is not
  reused: its asmref points at FlowIoC's core, which cannot see `AudioKey`, and it is machine-written.
- **Banks live in the module that plays them**, at `Resources/Audio/CD_AudioBank.asset`, found by
  `Resources.LoadAll` - no list anywhere names them. A bank is a table of Addressables references,
  so finding it loads no clip; `PreloadAtBoot` or the `LoadBank` step does. A bank row picks its
  key from the declared keys; at start, outside a release build, a key with no row, a row with no
  key and a row with no clip are each reported.
- **The test module's bank is under `Editor/`, its clips are not.** A test module keeps its assets
  under `Editor/`, so `AudioTestModule`'s bank is at `Editor/Resources/Audio`, where
  `Resources.LoadAll` still finds it in the Editor. Its clips stay in `Art/Audio` at the test
  module's root: they are Addressables entries, and Addressables takes no asset from an Editor
  folder. Module Scanner leaves a folder holding an entry where it is.
- **An update of Audio never meets the game's content.** Nothing the game authors sits in this
  folder: keys and banks are in the consumer modules, and the game's own mixer and settings are
  filed on the AudioServiceRoot in its scene, overriding the prefab. The updater's hashes then
  see only the package's own files. What the game's files depend on - `AudioKey`'s name,
  namespace and constructor, the asmref's target `Modules.Audio.Shared`, `CD_AudioBank`'s fields -
  is kept stable; a change to it is a breaking change with `[FormerlySerializedAs]`/`[MovedFrom]`.
- **Addressables directly, not `IAssetService`.** A Service depends on nothing but packages. A
  bank that arrives with an installed module brings clips no Addressables group has heard of, so
  `AudioBankAddressables` gives them an entry in an `Audio` group when the bank is imported - the
  way FlowIoC registers a screen's prefab.
- **The player's levels are the buses' exposed volumes; snapshots move the groups under
  them.** A snapshot does not reach an exposed parameter, so `MusicBus`/`SfxBus` carry the setting
  and `Music`, `Sfx`, `Ui`, `Ambient` carry `Default`, `Ducked` and `Paused`. Stored in PlayerPrefs
  under `flowioc.audio.*`, the way Haptic keeps its choice.
- **Master and Ambient are levels a mixer may have.** A settings menu commonly offers four
  volumes, so `AudioBus` has `Master` and `Ambient` beside `Music` and `Sfx`, written to
  `CD_AudioSettings.MasterVolumeParameter` and `AmbientVolumeParameter`. Both are empty by
  default: an empty one means the mixer has no such level and is passed over without a warning,
  so the shipped mixer and settings behave as before. The Ambient channel follows the Ambient level
  where one is named and the sound effects level otherwise (`CD_AudioSettings.BusOf`). An effect
  starts only while Master and its own level are on.
- **Settings arrive on Incoming.** A settings screen and an ad reach the module through a
  Connector, so `SetMusicEnabled`, `SetSfxVolume`, `Mute`, `Unmute` are signals; the Service's own
  setters dispatch the same signals, so a call and a toggle take one road. Playing is a step, not a
  signal.
- **Mute is `AudioListener.pause`, counted**, so an ad holds the music where it was and two Mutes
  need two Unmutes. It is not stored.
- **A full channel takes its oldest voice by default** and stops it outright; `Reject` drops the
  new sound instead, and `LowestPriority` stops the least important voice - the highest
  `Priority` number, among equals one already fading out, then the oldest - unless every voice
  matters more than the new sound, which is then dropped. A loop takes an equal's voice only while
  that one fades out, so loops of one priority asked for again on a full channel do not take each
  other's voices in turn. Music has its own two voices so a crossfade never competes with effects.
- **A sound says how much it matters and how it varies.** Its bank row carries `Priority` (0 to
  256, 128 by default, also the AudioSource's own priority, so Unity's voice limit drops the same
  sounds), `MaxInstances` (0 sets no limit; a one-shot past it takes its oldest copy's voice, a
  loop past it is not started), `PitchSpread` (semitones either way, drawn per play) and `Rolloff`
  (Logarithmic, Unity's default, never quite reaches silence at Max Distance). Every default keeps
  a bank that leaves them alone where it was. `CD_AudioSettings.DopplerLevel` goes on every voice.
- **Stop fades out.** `Stop(AudioKey)` and its step fade out every copy of a sound over
  `CD_AudioSettings.StopFade`, which is how a loop ends without unloading its bank. A voice fading
  out to stop is no longer a copy of its sound: it neither counts against `MaxInstances` nor is
  stopped again.
- **One copy of a sound can follow a Transform.** `PlayAttached` plays an effect where a
  Transform stands and keeps its voice there through a `PositionConstraint` on the voice, made the
  first time it follows, until the sound ends or is stopped, and answers an `AudioHandle`: the
  voice and which of its sounds, since a voice counts the sounds it plays. `Stop(AudioHandle)`
  fades out that copy alone and `IsPlaying` tells whether a full channel took its voice; a handle
  kept after its sound ended names nothing. The Service needs the handle back, so
  `PlaySoundAttachedCommand` answers on the request object the Service hands it, read as the
  dispatch returns: the command must never Retain. A voice lets go of its Transform as a one-shot
  ends and as a sound starts fading out to stop, since the Transform may be destroyed after it.
- **An effect loop may start anywhere in its clip.** A row's `RandomStart` starts each copy at a
  random point, so copies started together do not play in step and sound as one. It is off by
  default, so a loop starts at its beginning, as before; music always does.
- **`Play`, `PlayAt` and `PlayAttached` hide their runs from the Flow Console**, as a tick does. A
  busy scene plays dozens of sounds a second, and a logged run cost about 1 ms and 20 KB of
  garbage in the Editor, against about 3 µs and 130 bytes, the signal's payload, unlogged
  (measured on Unity 6000.6). A warning inside one still names its step; `Stop` is still shown.

## Known gaps
- The button click sound watches the Input System's pointer, or the legacy mouse where only the
  Input Manager is on; touch arrives through the Input System's pointer. It has been pressed with
  a simulated mouse in the Editor, not yet on a phone.
- `Play` and `PlayAt` answer no handle: only a sound `PlayAttached` started can be stopped alone,
  and only it follows a Transform.
- With no `MasterVolumeParameter`, the Master switch only keeps new effects from starting: music,
  and what already plays, go on.
- A loop asked for while its level is switched off does not start, and switching the level on
  again does not start it: the next request does.
- The steal is per channel; there is no voice budget for a group of sounds.
- No per-call volume.
- A bank still loading cannot be unloaded; `UnloadBank` reports it and leaves the bank.
- Removing the Audio module leaves every consumer's `Scripts/AudioKeys/` pointing at an assembly
  that is gone; the delete tool does not unwire them yet.

Version: 1.2.0

<!-- FLOWIOC:BEGIN version=1 hash=48d86858 | generated by Tools/FlowIoC/Module Scanner - do not edit inside this block -->
**Kind** Main · **Assemblies** Modules.Audio, Modules.Audio.Shared, Modules.Audio.Signals
**Root** AudioServiceRoot → AudioServiceContext
**Incoming** Mute() · SetAmbientEnabled(bool) · SetAmbientVolume(float) · SetMasterEnabled(bool) · SetMasterVolume(float) · SetMusicEnabled(bool) · SetMusicVolume(float) · SetSfxEnabled(bool) · SetSfxVolume(float) · Unmute()
**Publishes** AudioBus, AudioChannel, AudioClipCVO, AudioHandle, AudioKey, AudioKeyIdAttribute, AudioSnapshot, CD_AudioBank
**Services** IAudioService
**Sub modules** AudioTestModule (Test)
<!-- FLOWIOC:END -->
