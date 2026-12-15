# Notice Me!

**Notice Me!** adds *game feel* to your project in a few clicks: a button that bounces when hovered,
a screen that shakes on impact, a flash of color when something is picked up...

You stack **feedbacks** in a **Feedback Player**, then play it from a UI event, a `UnityEvent`
(such as `Button.onClick`) or from code. No feedback is tied to UI: they work on any GameObject.

## Installation

Requires **Unity 6.3** (6000.3) or newer.

1. Open **Window > Package Manager**.
2. Click **+ > Install package from git URL...**
3. Paste:

   ```
   https://github.com/azuchan0/Notice-Me.git?path=/com.azuchan0.noticeme
   ```

   To lock a version, add a tag or commit at the end: `...?path=/com.azuchan0.noticeme#v0.2.0`.

To try the demo, select **Notice Me!** in the Package Manager, open the **Samples** tab and import
**Button Feedbacks Demo** (instructions in its `README.md`).

## Quick start: a juicy button in 10 seconds

1. Select a `Button` in your scene.
2. In its `Button` component, open the ⋮ menu and choose **Notice Me! > Add Button Feedbacks**
   (or right-click it in the Hierarchy: **Notice Me! > Add Button Feedbacks**).
3. Press Play: the button bounces on hover, squashes when pressed, and flashes / wobbles on click.

This creates three child objects (*Feedback - Hover*, *Feedback - Press*, *Feedback - Click*) with a
`FeedbackPlayer` each, wired to a `FeedbackTrigger` on the button. Select them to tweak the values.

## Concepts

### Feedback Player

`Add Component > Notice Me! > Feedback Player`. Holds a list of feedbacks and plays them.

| Setting | Description | Default |
|---|---|---|
| Play Mode | **Parallel**: every feedback starts at the same time (after its own delay). **Sequential**: each feedback starts when the previous one ends. | Parallel |
| Time Mode | **Unscaled** keeps playing when `Time.timeScale` is 0 (pause menus). **Scaled** follows game time (slow motion). | Unscaled |
| Intensity | Global multiplier for every feedback (amplitude, punch, volume...). | 1 |
| Cooldown | Minimum time between two plays. Calls during the cooldown are ignored. | 0 |
| Play On Enable | Plays automatically when the component is enabled. | Off |
| Events | `On Play` and `On Complete` UnityEvents. | — |

Inspector features:

- **+ Add Feedback** opens a menu of every feedback type in the project, including your own.
- Each feedback has an on/off toggle, its timing (`+delay  duration`), ▲ ▼ to reorder, ✕ to remove and **Duplicate**.
- In Play Mode, **▶ Play** / **■ Stop** buttons preview the player; running feedbacks are underlined.
- The header shows the total duration of one play.

Playing again while already playing restarts cleanly: every feedback restores what it changed first,
so values never drift (no "growing button" bug).

### Common feedback settings

| Setting | Description |
|---|---|
| Active | Toggle in the header. Inactive feedbacks are skipped. |
| Label | Optional name shown in the inspector. |
| Delay | Seconds to wait before starting. |
| Duration | Length of the animation in seconds. 0 = instantaneous. |

### Built-in feedbacks

| Menu | Effect | Main settings |
|---|---|---|
| Transform / Scale Punch | Springy scale bounce, then back to the original scale. | Target, Punch (relative, 0.2 = +20%), Curve |
| Transform / Position Shake | Perlin-noise shake of the local position (pixels for UI). | Target, Amplitude, Frequency, Falloff |
| Transform / Rotation Shake | Wobble of the local rotation, in degrees. | Target, Amplitude, Frequency, Falloff |
| Camera / Camera Shake | Position shake applied to a camera (`Camera.main` by default). | Camera, Amplitude, Frequency, Falloff |
| Visual / Color Flash | Tints a UI `Graphic`, a `SpriteRenderer` or a `Renderer` towards a color. | Target, Color, Curve, Color Property |
| Visual / Canvas Group Fade | Animates a `CanvasGroup` alpha. | Target, Alpha, Curve |
| Visual / Particles | Plays a `ParticleSystem` or spawns a copy of a prefab. | Particles, Spawn Copy, Spawn Point, Burst |
| Audio / Play Sound | Plays a random clip with random volume and pitch. | Clips, Source, Volume, Pitch |
| Events / Unity Event | Invokes UnityEvents, to call any method without code. | On Play, On Complete |

When **Target** is empty, the feedback uses the GameObject of the player.

Shakes and punches are applied as **offsets**: the target can keep moving (animation, physics,
layout, another feedback) while it shakes, and several feedbacks can animate the same transform.

Curves are evaluated from 0 to 1 over the duration. Flash and fade curves go *0 → 1 → 0* by default
(effect then return). Use a *0 → 1* curve for a permanent change, for example a fade out.

### Feedback Trigger

`Add Component > Notice Me! > Feedback Trigger`, on any UI element that receives raycasts. Assign a
player to each event you need:

| Event | When |
|---|---|
| Pointer Enter / Exit | The mouse enters / leaves the element. |
| Pointer Down / Up | The element is pressed / released. |
| Click | A full click on the element. |
| Select / Deselect | Keyboard or gamepad navigation. |
| Submit | Enter or the gamepad "submit" button. |

With **Respect Interactable** on, nothing plays while the `Button` (or other `Selectable`) is not interactable.
The scene needs an `EventSystem`, as for any uGUI interaction.

You can also skip the trigger and call `FeedbackPlayer.Play` from any `UnityEvent`, such as `Button.onClick`.

## Scripting

```csharp
using Azuchan0.NoticeMe;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    [SerializeField] FeedbackPlayer pickupFeedback;

    void OnTriggerEnter(Collider other)
    {
        pickupFeedback.Play();          // default intensity
        // pickupFeedback.Play(2f);     // twice as strong, for this play only
    }
}
```

Build a player from code:

```csharp
var player = gameObject.AddComponent<FeedbackPlayer>();
player.PlayMode = FeedbackPlayMode.Sequential;

var punch = player.Add<ScalePunchFeedback>();
punch.punch = new Vector3(0.3f, 0.3f, 0f);

var flash = player.Add<ColorFlashFeedback>();
flash.color = Color.yellow;

player.OnCompleted.AddListener(() => Debug.Log("Done!"));
player.Play();
```

Main API of `FeedbackPlayer`: `Play()`, `Play(float intensity)`, `Stop()`, `IsPlaying`, `TotalDuration`,
`Feedbacks`, `Add<T>()`, `Get<T>()`, `PlayMode`, `TimeMode`, `Intensity`, `Cooldown`, `OnPlayed`, `OnCompleted`.

## Writing your own feedback

Derive from `Feedback`, mark the class `[Serializable]`, and it appears in the **Add Feedback** menu.

```csharp
using System;
using Azuchan0.NoticeMe;
using UnityEngine;

[Serializable, FeedbackMenu("Light/Intensity Flash")]
public class LightFlashFeedback : Feedback
{
    public Light light;
    public float boost = 3f;
    public AnimationCurve curve = BumpCurve();

    float original;

    protected override void OnPlay() => original = light.intensity;

    // t goes from 0 to 1 over the duration. Intensity is the player's intensity.
    protected override void OnUpdate(float t) =>
        light.intensity = original + boost * curve.Evaluate(t) * Intensity;

    // Called at the end, and (by default) when interrupted: restore the state.
    protected override void OnComplete() => light.intensity = original;
}
```

Lifecycle of a feedback:

| Method | When |
|---|---|
| `OnInitialize()` | Once, when the feedback is bound to its player. |
| `OnPlay()` | When the feedback starts, after its delay. Capture the original state here. |
| `OnUpdate(float t)` | Every frame while running, `t` from 0 to 1. |
| `OnComplete()` | When the duration is over. |
| `OnStop()` | When interrupted (Stop, restart, disable). Calls `OnComplete()` by default. |

Helpers: `Owner` (the player), `Intensity`, `IsRunning`, `ResolveTransform(target)`, and the default curves
`BumpCurve()`, `PunchCurve()`, `FalloffCurve()`. Override `Duration` for a computed duration.

## Tests

The package includes Edit Mode and Play Mode tests. To run them, add the package to the `testables`
of your project's `Packages/manifest.json`:

```json
"testables": [ "com.azuchan0.noticeme" ]
```

Then open **Window > General > Test Runner**.

## Technical details

### Requirements

- Unity 6000.3 (Unity 6.3) or newer.
- `com.unity.ugui` (installed automatically).

### Known limitations

- Camera Shake moves the camera transform. With Cinemachine, the brain overrides the position:
  shake the Cinemachine camera's target or use a Cinemachine impulse instead.
- Color Flash on a 3D `Renderer` uses a `MaterialPropertyBlock`, which breaks SRP Batcher batching while it plays.
- UI only works with uGUI (Canvas). UI Toolkit is not supported yet.

### Package contents

| Location | Description |
|---|---|
| `Runtime/Core` | `Feedback`, `FeedbackPlayer`, `FeedbackMenuAttribute`. |
| `Runtime/Feedbacks` | Built-in feedbacks. |
| `Runtime/Triggers` | `FeedbackTrigger`. |
| `Editor` | Custom inspector and menu items. |
| `Samples~/ButtonFeedbacks` | Demo sample. |
| `Tests` | Edit Mode and Play Mode tests. |
