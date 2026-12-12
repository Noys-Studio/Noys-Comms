# Noys Comms

ScriptableObject-based communication for Unity, built for and used in Crafted Mayhem's games.

Written by Ramis Lao.

Systems talk to each other through assets instead of direct references. A coin doesn't need to know about the score, the UI or the sound manager: it sends an event through a "coin collected" channel, and whoever cares listens. Scenes and prefabs stay independent, and you can wire, test and debug the connections in the Inspector.

![Generating a Variable type: the window checks the type before writing any file](Docs~/generator-window.gif)

## Features

- **Event channels.** An asset that carries an event, with or without a value. Any script can send an event through it; any script can listen.
- **Variables.** An asset that holds a shared value (the score, the current player) and tells listeners when it changes. Each Variable has an **Initial Value**, set in the Inspector, and a separate runtime **Value**, so playing the game never changes your asset.
- **RuntimeSets.** An asset that holds a list of objects: the enemies alive right now, the pickups in the level, or a fixed catalog of items.
- **Components that need no code.** Add a GameObject to a set on OnEnable and remove it on OnDisable, put a component into a Variable, or invoke a UnityEvent when an event comes through a channel or at a chosen lifecycle moment.
- **Generator windows.** Type a type name (`float`, `Vector3`, `List<int>`, your own class) and get the typed channel, Variable or set classes written for you.
- **Inspectors for Play Mode.** Send an event through any channel, with a value, see who is listening, watch and edit a Variable's live value, and copy or clear a set.
- **Event Channel Monitor.** A window that lists every channel in the project and its listeners, live while playing.
- **Optional logging.** Log every event with who sent it, the value and the listeners, in the editor only.
- **Safe with fast Enter Play Mode.** Works with domain reload and scene reload turned off: Variables return to their Initial Value, and listeners left over from the last session are cleared when Play stops.

## Requirements

- Unity 6000.0 or newer.
- No other packages.

## Installation

In Unity, open **Window > Package Manager**, click **+**, choose **Install package from git URL** and enter:

```
https://github.com/Noys-Studio/Noys-Comms.git
```

You can also copy the repository into your project's `Assets` or `Packages` folder.

## Try the sample

1. In **Package Manager**, select **Noys Comms**, open the **Samples** tab and click **Import** next to **Basic Usage**.
2. Open the **BasicUsage** scene and press **Play**.

The scene has three coins, a score keeper and an on-screen panel. None of them reference each other:

- Collecting a coin sends an event with the coin's value through the channel `EC_int_SampleCoinCollected`.
- The score keeper listens to it and writes the Variable `V_int_SampleScore`.
- The panel reads the score, and lists the coins through the RuntimeSet `RS_SampleCoins`. Each coin adds and removes itself with the `AddToSampleCoinSet` and `RemoveFromSampleCoinSet` components.
- **Reset** sends an event through `EC_void_SampleResetRequested`. The score keeper resets the score in code, and the *Coin Restorer* turns the coins back on through a UnityEvent wired only in the Inspector.

While it plays, select the assets in the sample's `Data` folder to see the live values and listeners in the Inspector.

## Quick start

### 1. Make the types you need

Channels, Variables and sets are generic classes, and Unity needs one concrete class per type to create assets. Open one of:

- **Noys > NoysComms > EventChannel > Create New**
- **Noys > NoysComms > Variable > Create New**
- **Noys > NoysComms > RuntimeSet > Create New**

Type a type (for example `float`, `UnityEngine.Vector3`, `List<int>` or `Enemy`), pick a folder and click **Generate**. The window checks that the type exists and shows the files it will write. For `float`, the event channel window writes:

```csharp
[CreateAssetMenu(menuName = "NoysComms/Event Channels/float", fileName = "EC_float_")]
public class EventChannelFloat : EventChannel<float> {}
```

For components, the Variable window also writes `AddToVariable…`, and the RuntimeSet window also writes `AddToRuntimeSet…` and `RemoveFromRuntimeSet…`.

A void channel, `EventChannelVoid`, is included.

### 2. Create the assets

Right-click in the Project window and choose **Create > NoysComms**, then the channel, Variable or set you generated.

### 3. Event channels

```csharp
using Noys.Comms;

public class Coin : MonoBehaviour
{
    [SerializeField] private EventChannelInt _coinCollected;
    [SerializeField] private int _value = 5;

    public void Collect()
    {
        _coinCollected.Invoke(_value);
    }
}

public class ScoreKeeper : MonoBehaviour
{
    [SerializeField] private EventChannelInt _coinCollected;

    private void OnEnable() => _coinCollected.AddListener(OnCoinCollected);
    private void OnDisable() => _coinCollected.RemoveListener(OnCoinCollected);

    private void OnCoinCollected(int value) { /* ... */ }
}
```

Add listeners in `OnEnable` and remove them in `OnDisable`, so a destroyed object is never called.

### 4. Variables

```csharp
[SerializeField] private VariableInt _score;

_score.Value += 10;                    // listeners hear the new value
_score.AddListener(OnScoreChanged);    // and RemoveListener in OnDisable
```

- Setting the same value again doesn't notify anyone.
- When Play starts, and when the game starts in a build, `Value` goes back to the Initial Value. `ResetToInitialValue()` does the same from code.
- If a save system writes your Variables when the game loads, it writes on top of the Initial Value, which then only matters for a new game.

### 5. RuntimeSets

```csharp
[SerializeField] private RuntimeSetEnemy _enemiesAlive;

foreach (Enemy enemy in _enemiesAlive.Items) { /* ... */ }
_enemiesAlive.AddListener(OnEnemiesChanged);
```

To fill the set without code, put `AddToRuntimeSetEnemy` (set to **OnEnable**) and `RemoveFromRuntimeSetEnemy` (set to **OnDisable**) on the enemy prefab.

Each set has a **Clear On Play** checkbox:

- **On** for lists filled while playing (enemies alive). The set is emptied when Play starts and stops, so it never keeps objects from another session.
- **Off** for fixed lists filled in the editor (an item catalog). The set is never emptied automatically.

## Components

| Component | What it does |
|---|---|
| `AddToRuntimeSet<T>` / `RemoveFromRuntimeSet<T>` | Adds or removes this GameObject's `T` component from a set, at the chosen moments. |
| `AddToVariable<T>` | Puts this GameObject's `T` component into a Variable (for example "the current player"). |
| `InvokeUnityEventOnRaiseFlag` | Invokes a UnityEvent at the chosen moments. |
| `InvokeUnityEventOnEventChannelInvoked` | Invokes a UnityEvent every time an event comes through a void channel. |

The first three and `InvokeUnityEventOnRaiseFlag` share the **Raise Event** setting: Awake, OnEnable, Start, OnDisable and/or OnDestroy.

## Editor tools

- **Event channel Inspector:** a **Raise Event** button, with a value field for common types (numbers, `bool`, `string`, vectors, colors, enums and object references), and the list of current listeners.
- **Variable Inspector:** during Play, the live value, editable, and an **Invoke OnChanged** button.
- **RuntimeSet Inspector:** **Copy From** another set, and **Clear**.
- **Noys > NoysComms > Event Channel Monitor:** every channel in the project with its listeners. Filter to the channels that have listeners, and select a channel with one click.
- **Logging:** create **Create > NoysComms > Variables > DebugEventChannels** in a `Resources` folder, keep the name `V_bool_DebugEventChannels`, and tick its Initial Value. Each channel with **Event Is Debuggable** on then logs every event sent through it. Logging is compiled out of builds.

## NoysAction

`NoysAction` and `NoysAction<T>` are plain C# events for code that doesn't need an asset, with `AddListener`, `RemoveListener`, `Invoke` and `RemoveAllListeners`. In the editor, every NoysAction drops its listeners when Play stops, for the same reason as the channels.

## Tests

EditMode tests live in `Tests` and cover Variables, event channels, RuntimeSets and their components, NoysAction, and the type parsing and script writing behind the generator windows. They need Unity's Test Framework package.

Open **Window > General > Test Runner**, choose **EditMode** and click **Run All**. If you installed Noys Comms from a git URL, first add it to `testables` in your project's `Packages/manifest.json` so the tests show up:

```json
"testables": [ "com.noysstudio.comms" ]
```

## Background

The approach follows Ryan Hipple's Unite Austin 2017 talk, *Game Architecture with Scriptable Objects*.

## License

MIT License. See [LICENSE.md](LICENSE.md).
