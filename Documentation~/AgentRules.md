## FlowIoC

These rules apply only while FlowIoC is installed. If `Packages/manifest.json` contains no
`com.birrstudio.flowioc.core` and `Packages/FlowIoC/` does not exist, ignore this block and delete it
from `AGENTS.md`.

FlowIoC is a signal-driven IoC framework for Unity. A game is split into modules that own
their state, logic and presentation. Modules never reference one another; they are wired
together declaratively by Connectors. Nothing in the C# type system enforces any of this,
so follow the rules below deliberately.

**This block is what you need before you know which task you are on.** A rule here is its short form.
The reasons, the worked examples and the failure modes are in the skill for that kind of work - see
*Where the detail lives* at the end - so read that skill before you start on it. What no skill covers
is under *Deeper documentation*.

### Rules that are not negotiable

#### Modules, and what crosses between them

- A module never reaches into another module. No type from `Modules.A` appears in
  `Modules.B`, and the only crossing point is a Connector. The three exceptions that
  follow are the whole list.
- **A Service crosses directly.** Reference the Service module's assembly and inject its
  interface, the way `OpenMatchBoardScreenCommand` injects `ICounterService`. Being
  usable this way is the point of a Service.
- **A sub-module reads the module it lives in, and only its data.** A screen or sub module may
  reference its parent's `.Shared` assembly, never its `.Signals`: what a parent and its child say
  to each other crosses a Connector like any other traffic. The direction is one way: a module
  never knows what sits in its own `zScreenModules` or `zSubModules`.
- **A test module reaches anything.** Everything under `zTestModules` is test code, so it
  may reference any module in the project. In exchange, every script in it is wrapped in
  `#if UNITY_EDITOR`, and its asset folders - `Prefabs`, `Resources`, `Scriptables`, `Art` - sit
  under `Editor/`, so none of them reaches a build; `Scenes/`, `Scripts/` and a folder holding
  Addressables entries stay at its root.
- **A module's sample is its test module; its unit tests live outside it.** There is no assembly of
  tests under a module's `Scripts/`. A game that wants unit tests for its own modules keeps them in a
  test assembly outside every module folder, such as `Assets/Tests/`. FlowIoC and the ready-made
  modules it installs are not tested from a game.
- **A versioned module's test module stays as it shipped.** Where the card of a module installed from
  the Module Library carries a `Version:` line, a game does not restyle its test scene or test
  screens. An install-once module - `Update: never` on its card - is the game's to rewrite.
- A Connector gets signal holders, it never binds them:
  `InjectionBinderCrossContext.GetInstance<PlayerSignals>()` in `Setup`, never `Bind`. Failing to
  get one is the report that the module's Root is not in the scene - put the Root back rather than
  binding around it.
- **The Connector translates, it does not decide.** One module's announcement joined to another
  module's order is a crossing. A list of consequences hung off one announcement is not: what
  follows an announcement is a decision, and it belongs where the deciding happens.

#### Commands and flows

- **A decision belongs in a Command, wherever it would otherwise be taken.** A Context declares
  bindings and nothing else, a View and a Mediator hold no `if` about game rules, and a System type
  holds no method that does work: dispatch, and let a Command read the conditions and decide. What
  needs no decision is not a decision: a close button that always closes is the Mediator calling
  `_view.Hide()`.
- A Command does one unit of work, holds no state between runs, and returns no value. It
  injects models and services, mutates state, and dispatches outgoing signals.
- **A Command is a step in a flow; a Function is called from inside one**, and both live in
  `Controllers/`. A Function is not a step in the Flow Console, so a step you want to see there is a
  Command. A step a Service ships for other modules to bind is nested in its interface:
  `IHapticService.Commands.Play`.
- **A flow is read from one Context.** Somebody should see what an operation does by reading the
  sequence it is bound to, without opening a Command or crossing to the Connector. So a Command
  whose only job is to dispatch is not written - bind `SignalDispatchCommand<T>` - and a step that
  orders another module about is dispatched from the sequence.
- **A Command that ends its own step calls `Retain()` first - to stop as much as to carry on**, in a
  synchronous Command too: `Retain(); Stop();`. A `Release()` or a `Stop()` without it is refused
  and the sequence runs on.
- **Every path out of a retained Command ends in `Release()` or `Stop()`, and an `await` has three
  of them**: the work came back, it came back with nothing, it threw. A `Retain()` that is never
  resolved hangs the group for ever, and after 10 seconds one warning names the Command. A step that
  waits longer on purpose carries `[LongRetain(seconds)]`, or `[LongRetain]` when its wait has no
  bound.
- **A Command that waits without `Retain()` fails on its own line.** It goes back to its pool the
  moment its step ends, and in the Editor and a Development Build a pooled Command holds none of its
  injections.
- **Work that runs every frame is a Command sequence too, never a System hooked to the frame.** A
  tick is an internal signal, created with `hideCommandLog: true` and bound to one Command per job -
  move, judge, draw. The controllers skill has the two loops that dispatch it and how each one ends.
- The binding phases declare, `Setup` initialises, `Launch` starts. `Setup` runs once **every** Root
  in the scene has finished binding, so it is where a module readies its Models, and the only phase
  that may reach across modules. `Launch` runs after every `Setup` and dispatches the module's first
  signal.
- **Initialize Order runs from `-100` to `100`**, and the number decides binding order and the order
  of the `Setup` and `Launch` passes. It is not what makes crossing modules safe: the barrier before
  `Setup` is. Author the Hierarchy in the same order as the numbers.

#### Models

- A Model owns the module's state and its data, and the rules that keep both valid. It knows
  nothing about Views, Commands, or any other module.
- A Model never subscribes to a signal. Nothing reaches in and changes its state: an
  incoming signal runs a Command, and the Command calls the Model.
- A Model may dispatch its own module's outgoing signals to announce that a value it
  holds has changed. Announcing is allowed; listening is not.
- **A Model holds one record per thing it keeps**, found under one key: a plain `VO` holding the
  `CVO` and the `SVO` entries themselves. Never parallel lists or dictionaries sharing a key or an
  index; a second collection is an index onto the same records.

#### Services and Systems

- **Which of the three a module is, is something you can see.** A Service has files under
  `Services/`; a screen module has a context deriving from `ScreenSubContext<TView, TMediator>`;
  everything else is a System.
- A Service is a self-contained unit of work. It is not specific to the game it sits in and
  depends on nothing outside itself: it answers the input it is given. A countdown, a
  parser, a storage wrapper.
- A System is specific to this game. It may lean on other Systems and Services - waiting on
  a signal they raise, or working from data they share - which is exactly what a Service
  may not do. What it may not do is reference another module's assembly: two Systems in separate
  modules talk through signals wired in a Connector, like any other cross-module traffic.

#### Views and screens

- A View holds scene references and raw input, and translates raw input into the action it already
  offers: a swipe left calls the same `NextMapClicked()` the button does.
- A Mediator drives exactly one View. It listens to signals and dispatches them. It acts on the
  view itself only where nothing is being decided, and dispatches wherever something is.
- **A View sits on a child of its Root, never on the Root's own GameObject.** A view looks for its
  Context from `view.transform.parent` upwards, so one authored on the Root itself finds none.
  Nothing is logged, and its Mediator never runs.
- **A view that found no Context is a hierarchy to fix, not a `ContextSource` to change.** The other
  two sources, a selected Root and a Root named by string, are the escape hatch for a view that
  genuinely cannot be authored under its Root - a screen the screen service instantiates under a
  layer.
- **A screen is pooled**, so the same instance opens many times. Everything that follows from that -
  where a View wires its buttons, where a Mediator subscribes, what resets a screen between
  openings, and why an animation has to report that it finished - is in the screens skill, and
  getting any of it wrong fails silently.
- **A screen is filled by the Command that opened it**, from data already published - its Model, a
  Shared asset - read before `Show<T>()` and set on the view it returns. A screen never asks for its
  data. A signal reaches an open screen only for a value that changes while it is up.
- A screen module belongs to the module whose feature it shows, so it lives in the
  `zScreenModules` of a main or a sub module and never under another screen module. **A screen
  made only for a test module lives in that test module's `zScreenModules`.**
- A screen dispatches its module's **Outgoing** for what leaves it and its **internal** holder for
  what stays.
- **An overlay canvas exists only through the ScreenManager.** No Root, module or Shared Mono
  carries a Screen Space Overlay canvas of its own. A test scene is the one exception, and even
  there the ScreenManager is used where it can be.
- **A module with no screen never reaches a canvas.** UI that stands over something in the world is
  drawn by a screen of the module that owns the object, through `IWorldPointerService`.
- **UI that keeps moving for as long as it is up sits on a ScreenManager layer with a canvas of its
  own**, `Layer_3` by convention: a pointer following a unit, a bar over a head. The game adds that
  canvas as an override on its scene's ScreenManager instance; the shipped prefab stays one canvas. An
  animation that plays and stops needs none.

#### Signals

- A Signal is a name and a payload. `Incoming` is what the module accepts, `Outgoing` is
  what it announces. A module's signals are its public surface, together with the interface of a
  Service, which is the one thing another module may reference directly.
- The public signal holder lives in `Scripts/Signals/`, an assembly of its own. **Only a Connector
  references another module's `.Signals` assembly**, and a test module, which may reference
  anything: the compiler is what keeps a cross-module `Dispatch` inside a Connector. The holder is not
  in Shared, because a System or a screen may reference a neighbour's Shared assembly to read what it
  publishes.
- `Scripts/Runtime/Signals/` holds the module's **internal** holder, `PlayerInternalSignals`: what
  the module says to its own commands, with no `Incoming` and no `Outgoing`. Its Context binds it
  with `InjectionBinder.Bind`, never across contexts: only the public holder and a Service interface
  are bound where another module can reach them.
- **A holder whose announcements are as many as an asset lists creates them by key**, through a
  method on its `Outgoing` half - `Outgoing.Selected("shop")` - so a Connector still wires one
  edge per item with no `if`. A method on an `Outgoing` half is that shape, not a breach; the
  connectors skill has the naming and the `Launch` check that go with it.

#### Shared data and test scenes

- **A shared asset is filed once, on one Root.** A ScriptableObject other modules read goes in the
  *Shared Scriptables* of one Root's adapter, a scene component in its *Shared Monos*. A reader
  injects `ISharedDataModel` and calls `GetScriptable<RD_Match>()` or
  `GetMonoBehaviour<ArenaBounds>("Arena")` - never a second copy dragged onto its own adapter. The
  module's own two slots are read by its Model off the adapter, and a Command asks the Model.
- **A test scene's state is a copy of the data asset, never a field on its test Root**, and never an
  edit to the original: `SD_Player_Test` in the test module's `Scriptables/`, filed on the scene's
  Roots in place of `SD_Player`. **A scene that files an `SD_` copy ticks `IsTest` on its
  `LocalSaveServiceRoot`**: without it the save file is read over the copy and the copy's values are
  written into the developer's save.

#### Cards, scenes and tools

- **Read `Assets/Plugins/FlowIoC/MODULES.md` before working in a module**, and find there which
  module the work belongs to. Then open only that module's `MODULE.md` - not all of them.
  `MODULES.md` is a generated cache that is not committed: if it is absent, the project has not been
  opened in Unity since it was cloned, so find the cards with `find . -name MODULE.md` instead.
- A `MODULE.md` is a module's card: what the module is for, the words to search for when work
  belongs to it, the decisions whose reasons are not in the code, and the gaps its author knows
  about. Inside its `FLOWIOC` block everything is generated - never edit there, and if a merge
  conflicts inside it take either side, because the next compile writes the correct one.
- Items under a card's `Known gaps` are information. Do not act on them unless asked.
- A GameObject a module needs in the scene - an EventSystem, an adapter - goes under that module's
  Root, which is the module's one presence in the scene.
- A module adds nothing to the `Tools/FlowIoC` menu: whatever it hands the reader ships inside the
  module instead. **A panel a module ships goes under `Tools/FlowIoC-Modules/<Module>/`**, derives
  from `ModulePanel`, and never edits a Model's values.
- **A diagnostic points at the code that caused it, never at the guard that noticed.** A warning or
  an error is read by double-clicking it, and what has to open is the Command that released without
  retaining or the View with no Context above it - not the framework's `if`.
- **A tool unwires a thing from everywhere it is referenced, then deletes.** Warning and leaving a
  broken project behind is not the answer. The one line a tool never crosses is saving somebody's
  open scene: a scene that is open is changed and left dirty, because whatever else is unsaved in
  it belongs to whoever opened it.

### Injection targets properties, never fields

`[Inject]`, `[InjectSignal]` and `[SignalParam]` all resolve **properties**. A plain field
is silently skipped - no error, no warning, just null at runtime. Always write:

```csharp
[Inject]       private IPlayerModel  _playerModel { get; set; }
[InjectSignal] private PlayerSignals _signals     { get; set; }
[SignalParam]  private double        _amount      { get; set; }
```

A signal's payload arrives through `[SignalParam]` and not through `Execute`. A `Command<int>`
bound to a `Signal<int>` reports `Execute signature mismatch` and does not run.

### Where code goes

Do not create module folders by hand. Use `Tools/FlowIoC/Create New Module`; the code
generators and the namespace tools both depend on the exact shape it produces:

```
Modules/
└── PlayerModule/
    ├── MODULE.md                # the module's card - what it is for, and its generated block
    ├── Modules.Player.asmdef
    ├── Prefabs/
    ├── Resources/
    ├── Scenes/
    └── Scripts/
        ├── Editor/             # a panel and its [MenuItem], under #if UNITY_EDITOR
        ├── Runtime/
        │   ├── Constants/
        │   ├── Controllers/        # commands and functions
        │   ├── Data/
        │   │   ├── UnityObjects/   # ScriptableObjects: CD_, RD_, SD_, ED_, DD_
        │   │   └── ValueObjects/   # plain data: VO, CVO, RVO, SVO, EVO, DVO
        │   ├── Entities/
        │   ├── Enums/
        │   ├── Models/
        │   ├── RootsContexts/
        │   ├── Services/            # optional - self-contained, reusable; Sub/ when it splits
        │   ├── Signals/             # PlayerInternalSignals - the module's own traffic
        │   ├── Systems/             # optional - specific to this game; Sub/ when it splits
        │   └── ViewsMediators/
        ├── Shared/                  # Modules.Player.Shared.asmdef - optional, unticked
        │   ├── Constants/
        │   ├── Data/
        │   │   ├── UnityObjects/
        │   │   └── ValueObjects/
        │   └── Enums/
        └── Signals/                 # Modules.Player.Signals.asmdef - optional, ticked
            PlayerSignals            # the module's public surface
```

**Driving `Create Module` from a terminal, copy the call from the scaffolding skill - open it again
even if it was read earlier in the session.** A call rebuilt from memory, from the package source or
from a summary of an earlier one leaves a module half made.

Do not rename a module in the Project window either. `Tools/FlowIoC/Edit Module/Rename Module` carries
the name to everything it reaches, and a folder renamed by hand leaves all of it pointing at the old
name.

`Create Command`, `Create Function`, `Create Model` and `Create View` place their files correctly on
their own. Prefer them over writing files by hand.

### A module's three assemblies

A module carves itself into three, and which of the three a reader references is what the
architecture actually enforces:

| Folder | Assembly | Holds | Who references it |
|---|---|---|---|
| `Scripts/Runtime/` | `Modules.Player` | Models, Commands, Views, Systems, the internal signal holder | the module itself, and its test module |
| `Scripts/Shared/` | `Modules.Player.Shared` | the data the module publishes, and the enums and constants that data needs | anyone who reads that data |
| `Scripts/Signals/` | `Modules.Player.Signals` | `PlayerSignals`, and nothing else | a Connector, and the module's own test module |

No Model, no Command and no View goes in `Scripts/Shared/` - and not the signal holder. Whoever reads
that data references `Modules.Player.Shared` and never `Modules.Player`.

Both folders are ticks in `Create Module`, and a test module is offered neither. `Scripts/Shared/`
starts unticked, until the module publishes something. `Scripts/Signals/` starts ticked, and **a module
without it is finished, not unfinished** - except a screen module, which cannot leave it off: the
holder is the only way anything reaches a screen. For a module that already exists, use
`Tools/FlowIoC/Edit Module/Add Shared or Signals` rather than making the folders by hand.

### Data types

Data lives in two folders, and its name says which kind it is. `Data/UnityObjects/` holds the
ScriptableObject assets, prefixed by where their contents come from. `Data/ValueObjects/` holds
the plain `[Serializable]` classes those assets are built out of, suffixed to match.

| Prefix | Means | Value objects inside |
|---|---|---|
| `CD_` | Config data. Authored in the Editor, constant at runtime. | `MapCVO` |
| `RD_` | Runtime data. Produced during play, not persisted. | `MapRVO` |
| `SD_` | Saveable data. Loaded at startup, saved again whenever it changes. | `MapSVO` |
| `ED_` | Editor data. Read by editor tooling only. | `MapEVO` |
| `DD_` | Database data. Filled from an external backend. | `MapDVO` |

A plain `MapVO` is the right name when the data belongs to no one kind in particular. Which
prefixes and suffixes are legal is declared in `<Solution>.sln.DotSettings`.

**An asset file carries a prefix that says what the file is**, never where it is used: `TX_` a
texture a material samples, `SPR_` a sprite, `MT_` a material, `Shader_`, `PB_` and `PBV_` a prefab
and its variant, `SM_` a mesh with no rig and `RM_` a rigged one, `SND_` an audio clip, `Anim_` an
animation clip, `Pool_` a pool group. The whole table, and how the rest of the name is built, is in
the data types skill: read it before naming an asset.

### Naming

| Thing | Name |
|---|---|
| Signal container | `PlayerSignals`, with nested `PlayerSignalsIncoming` and `PlayerSignalsOutgoing` |
| Command | `AddCurrencyCommand`; a step a Service ships is nested in its interface, `IHapticService.Commands.Play` |
| Model | `IPlayerModel` and `PlayerModel` |
| Service | `ICounterService` and `CounterService` |
| Service module | `CounterModule`, named for what it does; its `CounterServiceRoot` and `CounterServiceContext` keep the suffix |
| System | `IMapSystem` and `MapSystem` |
| Sub service | `AssetLoadSubService`, `ScreenBuilderSubService` |
| Sub system | `MapLevelSubSystem` |
| Data asset | `CD_Maps`, `RD_Maps`, `SD_Maps` |
| Value object | `PlayerStateVO`, `MapCVO`, `MapRVO` |
| View and Mediator | `HudView` and `HudMediator` |
| Function | `CalculateDamageFunction` |
| Connector sub-context | `HeroConnectorSubContext` |
| Module panel | `LocalSavePanel`, deriving from `ModulePanel`, under `Tools/FlowIoC-Modules/Local Save/` |
| Screen context | `SettingsScreenContext`, deriving from `ScreenSubContext<SettingsScreenView, SettingsScreenMediator>` |
| Assembly definition | `Modules.Player.asmdef` |

Namespaces follow the folder. A value object under `Scripts/Shared/Data/ValueObjects/` is in
`Modules.PlayerModule.Shared.Data.ValueObjects`, which is why it cannot collide with the Runtime
type of the same name.

### The smallest complete flow

Signals - the module's whole public surface, in `Scripts/Signals/`:

```csharp
public class PlayerSignals : ISignalHolder
{
    public PlayerSignalsIncoming Incoming = new();
    public PlayerSignalsOutgoing Outgoing = new();
}

public class PlayerSignalsIncoming
{
    public Signal InitializePlayer = new();
    public Signal<double> AddCurrency = new();
}

public class PlayerSignalsOutgoing
{
    public Signal<double> CurrencyChanged = new();
}
```

Command - one unit of work, triggered by a signal:

```csharp
public class AddCurrencyCommand : Command
{
    [Inject]       private IPlayerModel  _playerModel { get; set; }
    [InjectSignal] private PlayerSignals _signals     { get; set; }

    [SignalParam]  private double _amount { get; set; }

    public override void Execute()
    {
        _playerModel.AddCurrency(_amount);
        _signals.Outgoing.CurrencyChanged.Dispatch(_playerModel.Currency);
    }
}
```

Context - bindings only - and the Root, normally an empty class:

```csharp
public class PlayerContext : Context
{
    private PlayerSignals _signals;

    public override void SignalBindings()
    {
        base.SignalBindings();
        _signals = InjectionBinderCrossContext.Bind<PlayerSignals>();
    }

    public override void InjectionBindings()
    {
        base.InjectionBindings();
        InjectionBinderCrossContext.Bind<IPlayerModel, PlayerModel>();
    }

    public override void CommandBindings()
    {
        base.CommandBindings();

        CommandBinder.Bind(_signals.Incoming.AddCurrency)
            .ToSequence<AddCurrencyCommand>()
            .ToSequence<SavePlayerCommand>();
    }

    public override void Launch()
    {
        base.Launch();
        _signals.Incoming.InitializePlayer.Dispatch();
    }
}

public class PlayerRoot : Root<PlayerContext> { }
```

### Crossing between modules

Two modules meet in a Connector sub-context and nowhere else. In `Setup` it gets both signal holders as
the modules bound them and wires one module's `Outgoing` to another's `Incoming`:

```csharp
_heroSignals.Outgoing.DecreaseCurrency
    .Connect(_playerProfileSignals.Incoming.DecreaseCurrency);
```

A sub-context is named after the one counterpart module, never after the pair, and its wiring is split
by direction: `IncomingSignals()` and `OutgoingSignals()`, undone by `UnbindIncomingSignals()` and
`UnbindOutgoingSignals()` in `DestroyContext`. The connectors skill has the whole class.

A public signal generic over a published type needs the Shared assembly that type lives in, referenced
by the holder's assembly and by the Connector; without it the compiler reports **CS0012**. A
Connector's reference list is therefore the longest in the project, and that is correct.

### Code style

The code style is declared in `<Solution>.sln.DotSettings` at the project root - naming rules,
prefixes and suffixes, spacing. Read it before writing C# and follow what it says.

**Methods that are alternatives to each other share a verb prefix.** Pressing `.` and typing the
verb then offers the whole set, and a reader who knows one of them finds the others without opening
the documentation. The function provider's three terminators are the worked example: `Execute()`,
`ExecuteAsync()` and `ExecuteAndGetResult<T>()` rather than `Run()`, `RunAsync()` and
`GetResult<T>()`, which reads better one name at a time and breaks the family in half. Weigh
discoverability above the prettiest individual name whenever a caller has to choose between the
members of a set.

**A signal bound to one step is bound on one line.**
`CommandBinder.Bind(_signals.Incoming.Save).ToSequence<SaveCommand>();` - only a chain of two or more
steps breaks, one step per line under the `Bind`, which is what makes a flow read top to bottom.
The same for `ToParallel`.

**Keep `static` to what the engine forces.** Static state cannot be reset between domain reloads,
cannot be substituted in a test, and hides the lifetime of whatever it caches. Write an ordinary
class with instance members and give it an owner that holds the instance. Unity forces a few entry
points - `[InitializeOnLoad]`, `[InitializeOnLoadMethod]`, `[MenuItem]`, and the
`ScriptableObject`/`EditorWindow` factory calls - and those stay as thin as they can be.

**Every enum value carries its number.** Write `Folder = 0, ViewsAndMediators = 1` rather than
letting the compiler count, because Unity serializes an enum as an int: a value inserted in the
middle, or a value deleted, silently renumbers everything below it and every asset already on disk
then reads back as the wrong thing. Numbered, a value can be deleted outright and a new one takes
the next free number. A number a deleted value used is never reused.

### Never hand-edit

`FlowModule` is generated from the modules present in the project. Change the modules, not the
file. `FlowModule.PlayerModule` is the module's name - the Flow Console logs on it as the channel,
and anything else that keys something by module reads the same constant. The generated part, under
`<Module>/Scripts/Generated/`, also carries the module's colour, picked from a palette by the module's
name; a `Colour: #RRGGBB` line directly above the generated block of the module's `MODULE.md` overrides
the pick, and a `Profile:` line beside it declares the tag on the front of the module's lines. Edit
those two lines by hand or through the Flow Console's Filters panel - never the generated part.

`<Solution>.sln.DotSettings` and the `*.csproj.DotSettings` files beside it are written by
`Tools/FlowIoC/Module Scanner`. Run the menu item rather than editing them.

### Logging

```csharp
FlowLogger.Log("Execute - AddCurrencyCommand");
FlowLogger.LogError("Currency went negative.");
```

**A log names no channel.** The compiler writes the file the call sits in into the call, and the
module is in the path, so a line copied into another module lands on that module by itself, and a test
module's files log on the module they test. Name the channel by hand only where the file is not the
module the line is about - a Connector reporting on the module it wires - and then with the module's
constant: `FlowLogger.Log(FlowModule.PlayerModule, "…")`. Two strings are channel then message, so
`FlowLogger.Log("Player", "…")` logs on a channel called `Player` that no module owns.

**A log message spells names out. Never `nameof` inside one.** It is a real reference to the type, so
Find Usages and a plain search both answer the question *where is this Command used* with the command's
own logging lines. This is about the message text alone - `nameof` stays correct everywhere else.

Logging compiles only in the Editor and in a Development Build - a release build carries none of
it, and there is no scripting define to manage. The framework already
logs its own contexts, injections, signals and commands on built-in channels, so watching a
flow does not require adding log lines.

**An error is the exception, and it is logged exactly once.** `FlowLogger.LogError` carries no
`[Conditional]`, so an error reaches the console in a release build too. Never put a `Debug.LogError`
beside a `FlowLogger.LogError` for the same fault: `FlowLogger` forwards to `Debug` itself, so the pair
prints the error twice whenever logging is on.

**The flow is in the Flow Console, not in Unity's console - read it there.** A warning and an error
reach Unity's console whatever the Flow Console's switches say; a plain line - each signal, command and
injection - is recorded in `FlowLogger.Logs` in the Editor and reaches Unity's console only while its
mirror is on. So an empty Unity console says nothing about whether a flow ran. The controllers skill has
the snippet that reads it through the Editor's eval, and how to read a Development Build on a device.

**An agent playing an unfocused Editor sets `Application.runInBackground = true` through eval,
after entering Play.** With the project's *Run In Background* off, Unity stops advancing frames while it
is not the focused window, so a flow started from the terminal stalls at its first frame and reads as
broken. Never tick *Run In Background* in `PlayerSettings`: it outlives the test and is the developer's
setting. The Editor's auto-tick is a separate switch that an agent may turn on: it does not advance
Play, but it keeps compiles, commands and `delayCall` running in an unfocused Editor.

### Where the detail lives

The rules above are the whole of what is always true. Everything else FlowIoC has to say is in a
skill, installed under `.claude/skills`, and each one carries the worked examples, the failure modes
and the reasons this block leaves out. Read the one that covers the work in front of you.

| Working on | Skill |
|---|---|
| Creating, extending or deleting a module; where a file or an assembly goes; a module's sample, its unit tests, its panel | `flowioc-scaffolding` |
| A Command or a Function - which of the two, binding a sequence, resolving a `Retain`, a loop that runs every frame, following a flow | `flowioc-controllers` |
| A UI screen - its context and `ScreenCVO`, opening and filling it, animations, a Mediator's guard, UI over something in the world | `flowioc-screens` |
| Wiring two modules - a Connector sub-context, a signal per config key, a signal that never arrives | `flowioc-connectors` |
| A System or a Service - which of the two, sub systems, what a Service announces | `flowioc-systems-services` |
| A Model - how it holds its state, filling it from its config and save, what it hands out | `flowioc-models` |
| Where a Root sits, its Initialize Order, making it persistent, what its context takes back | `flowioc-root-order` |
| Naming a ScriptableObject, a value object or an asset file, and which prefix it takes; sharing an asset; a test scene's own values | `flowioc-data-types` |

The editor tooling explains itself in **Tools ▸ FlowIoC ▸ Wiki ▸ Editor Tools**: what each panel decides on your
behalf, and the setup steps that fail silently when skipped.

### Deeper documentation

| Topic | Where |
|---|---|
| Everything | https://github.com/BirrStudio/FlowIoC/blob/{VERSION}/README.md |
| Screens and popups | https://github.com/BirrStudio/FlowIoC/blob/{VERSION}/Runtime/ScreenModule/Documentation/ScreenModule.md |
| Object pooling | https://github.com/BirrStudio/FlowIoC/blob/{VERSION}/Runtime/PoolModule/Documentation/PoolModule.md |
| Addressables | https://github.com/BirrStudio/FlowIoC/blob/{VERSION}/Runtime/AssetModule/Documentation/AssetModule.md |
| Flow Console | https://github.com/BirrStudio/FlowIoC/blob/{VERSION}/Runtime/ConsoleModule/Documentation/FlowConsole.md |
| Code generators | https://github.com/BirrStudio/FlowIoC/blob/{VERSION}/Editor/CodeGenerator/Documentation.md |
