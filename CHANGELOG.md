# Changelog

All notable changes to Reactive Vars are recorded here.

## [Unreleased]

### Added
- `ActivityMonitor` (namespace `Shababeek.Diagnostics`): an editor-only journal of variable changes, raised events and sequence steps, for playtest tools. Nothing is kept or compiled in builds.
- `ReactiveAssets` (editor): finds or creates variables and events by name from code, without making duplicates.
- **Condition Action** and **Game Event Action**: complete a step when a variable matches a value, or when an event is raised.
- The Branching Sequence Inspector shows **Watch Conditions** and can reorder transitions.
- An Inspector for the Branching Sequence Behaviour, the same as for the Sequence Behaviour.
- `AbstractSequenceAction.Step` can be set from code, also while the action is enabled.
- **Comparison Driver**: compares a number with a threshold and writes a `BoolVariable` (health below 20 sets `IsLowHealth`).
- **Computed Number Driver**: combines two numbers (add, subtract, multiply, divide, percent, min, max, average) into an Int or Float variable.
- **Bool Logic Driver**: combines several `BoolVariable`s with All, Any, None or Exactly One.
- Play Mode tests for the Enable Component, Bool Canvas Group, Bool Toggle, Numerical Fill, Numerical Scale, Slider, Numerical Text, Color Image and Vector3 Position binders and the Transform, Distance and Velocity drivers.
- Tooltips on the 60 binder fields that had none, and summaries on the public members of `VariableContainer`, `AudioVariable`, `NumericalVariable` and the Rigidbody binders.
- **Built-in observable layer** in the namespace `Shababeek.ReactiveVars.Rx`: `Subject<T>`, lambda `Subscribe`, `Do`, `Where`, `Select`, `AsUnitObservable`, `Take`, `Merge`, `DistinctUntilChanged`, `ThrottleFirst`, `CompositeDisposable`, `AddTo`, `UnityEvent.AsObservable` and `Unit`. A subscriber that throws is logged and skipped while the others still receive the value. A subscriber whose object was destroyed without disposing its subscription is removed with a warning.
- **Play Mode Changes** setting on every variable (see Changed).

### Changed
- Transitions are edited the same way in the Inspector and in the graph, and described in one line, such as "Pressure > 0.8 → Repair".
- `AbstractSequenceAction.OnEnable` and `OnDisable` are protected and virtual. An action with its own must override them and call the base.
- New steps get a name that is not taken, and renaming a step saves once when you finish typing instead of on every key.
- `VariableContainer.ResetAllVariables` calls `ResetToDefault` instead of the obsolete `Reset`.
- **Variables revert when Play Mode ends.** Each variable has a **Play Mode Changes** setting, **Revert** by default, so play sessions no longer rewrite variable assets. Set it to **Keep** on the few assets whose Play Mode edits should stick. Existing assets get Revert. Transform and GameObject variables always revert.
- Subscribers left on variables and events are detached when Play Mode ends.
- `ScriptableVariable<T>.Raise(data)` now sets the value and notifies once. It used to notify twice, first with the old value and then with `data`, and never stored `data`.
- `Init(value)` and `Reset(value)` are obsolete in favour of `SetValueWithoutNotify`; `Reset()` is obsolete in favour of `ResetToDefault()`.
- Variable types with their own `OnEnable` must now override the base method and call it.
- **Variables convert implicitly to their value type**, so `floatVariable + 1f`, `Mathf.Lerp(a, floatVariable, t)` and `string s = textVariable` work without per-type operators.
- Because of the implicit conversion, passing a typed variable to a method that has one overload for the value type and another for `ScriptableVariable` or `Object` is ambiguous; cast the argument. `NumericalReference` gained `FloatVariable` and `IntVariable` constructors for this reason.
- `if (boolVariable)` still means "is assigned", like any Unity object, and so does converting a `BoolVariable` to `bool`. Read `.Value` for the stored bool.
- Binders set to **Poll** are now run from one shared update. Binders in **Subscribe** mode no longer have a per-frame update of their own.

### Fixed
- Steps and sequence components created from code no longer throw when a sequence starts. Their events were empty until the Inspector had drawn them.
- Steps of a sequence with an underscore in its name were shown with part of the sequence name in front.
- Adding an entry to a Step Event Listener logged errors and copied the calls of the entry above it.
- A missing step in a Branching Sequence could not be removed.
- The delay of a Sequence Behaviour was hidden unless it started by itself, although it always applies.
- `SetValue(object)` converts numbers and numeric text to the variable's type, so an int can be written to a `FloatVariable`. The error for values that do not fit names the variable.
- A sequence action without a step logs a warning when enabled. It used to throw.
- `Vector2Reference`, `Vector2IntReference` and `Vector3Reference` were missing `[Serializable]`.
- **Poll mode did nothing on about 20 binders.** Binders with their own `Update` for smoothing (the Color, Fill, Position, Rotation, Scale, Canvas Group and similar binders) hid the base class update that did the polling, so setting them to Poll had no effect.

### Removed
- **The per-type operators** on Float, Int, Bool, Enum, Vector, Color, Text and the other variable types (`==`, `!=`, arithmetic and logic). Arithmetic and comparisons with plain values keep working through the implicit conversion. **Behaviour changes:**
  - `a == b` on two variables compares the assets, not their values. Use `a.Value == b.Value`.
  - `variable == null` is Unity's normal null check again, including destroyed objects.
  - A null variable in arithmetic throws instead of counting as zero.
  - Dividing by zero is no longer turned into zero.
  - Float comparisons are exact; use `Mathf.Approximately` where needed.
  - `!boolVariable`, `a & b` and `boolVariable == true` test assignment, not the value. Use `.Value`.
- **The UniRx dependency.** Events are still plain `IObservable<T>`. **Migration:** replace `using UniRx;` with `using Shababeek.ReactiveVars.Rx;`. Scripts that keep UniRx and name the `Unit` type must add `using Unit = Shababeek.ReactiveVars.Rx.Unit;`.
