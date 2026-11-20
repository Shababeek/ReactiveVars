# ScriptableVariable\<T\> — Reference

**Navigation:** [Documentation home](README.md) · **Previous:** [FAQ.md](FAQ.md) · **Next:** [Reference.md](Reference.md)

## What Is a ScriptableVariable?

A ScriptableVariable is a shared value that lives as a project asset. Any component in any scene can read it, write to it, or react when it changes — without those components knowing about each other.

Think of it like a shared whiteboard: one system writes a number on it, and anyone else watching the whiteboard sees the update instantly.

## When to Use

Use a ScriptableVariable whenever two or more objects need to share a piece of data. Common examples: player health, current score, selected weapon index, UI toggle states, timer values.

## Creating variables

Right-click in the Project window: **Create > Shababeek > ReactiveVars > Variables** and pick a type (FloatVariable, IntVariable, BoolVariable, etc.). Give it a descriptive name like `PlayerHealth` or `CurrentScore`. You can also type the asset class name in the **Create** search box. A few legacy types appear under **Create > ReactiveVars > …** only — see [Glossary](Glossary.md).

<img src="images/variable-inspector.png" width="378" alt="Inspector of a FloatVariable named PlayerHealth">

*A FloatVariable in the Inspector.*

## API

| Member | Description |
|---|---|
| `T Value` | Get/set the stored value. Setting raises all events and notifies all subscribers. |
| `IObservable<T> OnValueChanged` | Typed reactive stream — fires with the new value on every change. |
| `IObservable<Unit> OnRaised` | Untyped notification — fires on any change (inherited from `GameEvent`). |
| `void SetValueWithoutNotify(T)` | Sets the value silently — no events, no subscribers notified. Use when a driver or tween is pushing values every frame and you want to avoid per-frame event overhead. Pair with Poll mode binders on the read side. |
| `void Raise()` | Manually notify all subscribers of the current value. |
| `void Raise(T data)` | Sets the value and notifies subscribers once. Same as assigning `Value`. |
| `void ResetToDefault()` | Sets the value to `default(T)` without raising events. |
| `PlayModeChanges PlayModeChanges` | Whether the editor reverts this variable when Play Mode ends. See below. |

`Init(T)`, `Reset(T)` and `Reset()` still compile but are obsolete: the first two did the same as `SetValueWithoutNotify`, and `Reset()` is now `ResetToDefault()`.

## Play Mode changes

Every variable has a **Play Mode Changes** setting in its Inspector.

| Option | What happens when you stop playing |
|---|---|
| **Revert** (default) | The value goes back to what it was when Play Mode started. Use it for game state: score, health, flags, the current step. |
| **Keep** | The value you ended with stays in the asset. Use it for values you tune while playing: speeds, colours, curves. |

This only concerns the editor. A build never writes variables to disk, so every launch starts from the saved value; Revert makes the editor behave the same way.

- The value reverted to is the one the asset held when you pressed Play, including edits you had not saved yet.
- Reverting is silent: no change events are raised.
- When Play Mode ends, every subscriber still attached to a variable or event is detached, whatever the setting. This matters when domain reload is turned off.
- Transform and GameObject variables always revert and do not show the setting, because a reference to an object from a finished play session is dead.
- If you write your own variable type and give it an `OnEnable`, declare it `protected override void OnEnable()` and call `base.OnEnable()`. Otherwise a variable that is first loaded during play is not reverted.

**Variable Resetter** is still the tool for restoring values in the middle of a game, for example when a scene unloads.

## Using a variable as its value

A variable converts implicitly to the type it stores, so it can go wherever the value is expected:

```csharp
public FloatVariable health;
public FloatVariable maxHealth;

float ratio = health / maxHealth;
float clamped = Mathf.Clamp(health, 0f, maxHealth);
if (health <= 0f) Die();
```

Three things to keep in mind:

- **`==` between two variables compares the assets**, not their values. Write `a.Value == b.Value` to compare values.
- **A variable that is not assigned throws** when it is used as a value. Check `variable != null` first where it can be empty.
- **`BoolVariable` is the exception.** `if (boolVariable)` and `!boolVariable` test whether the variable is assigned, as they do for every Unity object. Read `boolVariable.Value` for the stored bool.

Float comparisons are exact; use `Mathf.Approximately(a, b)` where rounding matters.

## Numerical Variables

`FloatVariable` and `IntVariable` extend `NumericalVariable<T>` and implement the `INumericalVariable` interface. This gives them type-agnostic numeric operations that binders and tweenables can use without knowing the concrete type:

| Member | Description |
|---|---|
| `float AsFloat` | Current value as a float. |
| `int AsInt` | Current value as an integer. |
| `void SetFromFloat(float)` | Set from a float (IntVariable rounds). |
| `void SetFromFloatWithoutNotify(float)` | Silent version — no events fired. Used by TweenableNumerical during interpolation. |
| `void Add(float)` | Add to the current value. |
| `void Subtract(float)` | Subtract from the current value. |
| `void Multiply(float)` | Multiply the current value. |
| `void Divide(float)` | Divide the current value (safe — warns on zero). |
| `void Clamp(float min, float max)` | Clamp to a range. |
| `float GetNormalized(float min, float max)` | Returns 0–1 position within the range. |
| `void SetFromNormalized(float, float min, float max)` | Sets from a 0–1 value within the range. |
| `void LerpTo(float target, float t)` | Interpolate toward a target. |
| `void MoveTowards(float target, float maxDelta)` | Move toward a target by a max step. |

## Example

```csharp
public FloatVariable playerHealth;

void Start()
{
    // React to changes
    playerHealth.OnValueChanged.Subscribe(hp => Debug.Log($"Health: {hp}"));
}

void TakeDamage(float amount)
{
    playerHealth.Value -= amount;  // All subscribers notified
}

void SilentReset()
{
    playerHealth.SetValueWithoutNotify(100f);  // No events — use Poll mode binders to read
}
```

## Inheritance

```
ScriptableObject
 └─ GameEvent                         OnRaised observable
     └─ GameEvent<T>                  typed event payload
         └─ ScriptableVariable        abstract base (ToString, SetValue, GetValue)
             └─ ScriptableVariable<T> Value, OnValueChanged, SetValueWithoutNotify
                  ├─ NumericalVariable<T> : INumericalVariable
                  │   ├─ FloatVariable
                  │   └─ IntVariable
                  ├─ BoolVariable
                  ├─ ColorVariable
                  ├─ Vector2Variable
                  ├─ Vector3Variable
                  ├─ Vector2IntVariable
                  ├─ QuaternionVariable
                  ├─ TextVariable
                  ├─ StringListVariable
                  ├─ EnumVariable
                  ├─ LayerMaskVariable
                  ├─ TransformVariable
                  ├─ GameObjectVariable
                  ├─ AudioVariable
                  ├─ AudioClipVariable
                  ├─ GradientVariable
                  ├─ AnimationCurveVariable
                  ├─ SpriteVariable
                  ├─ MaterialVariable
                  └─ DoubleVariable
```

## Related

- **[Documentation home](README.md)** — Full manual index
- **VariableReference\<T\>** — Dual-mode reference that can hold a constant value or point to a variable asset. Useful for prototyping with constants and swapping to shared variables later. See `VariableReference.cs`.
- **NumericalReference** — Numeric-only reference accepting Float or Int. See `NumericalReference.cs`.
- **VariableContainer** — Groups related variables into a single asset for organization, saving, loading, and bulk reset. See `VariableContainer.cs`.
- **VariableBinder\<T\>** — Base class for components that read from a variable and update scene objects. See `VariableBinder.cs`.
- **VariableDriver\<T\>** — Base class for components that write into a variable from external sources. See `VariableDriver.cs`.
- **TweenableNumerical** — Smoothly tweens any INumericalVariable over time. See `TweenableNumerical.cs`.
- **VariableExtensions** — Reactive extension methods (WhenTrue, WhenAbove, Throttled, etc.). See `VariableExtensions.cs`.
- **BranchCondition** — Used by the Sequencing System to evaluate variable comparisons for branching transitions. See `BranchCondition.cs`.
