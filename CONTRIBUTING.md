# Contributing to ReactiveVars

Thank you for helping improve ReactiveVars. This document covers how the package is laid out, how to run tests, and what tooling the code expects.

## Project layout

| Path | Purpose |
|------|---------|
| `Runtime/` | Core library (`Shababeek.ReactiveVars` assembly) |
| `Editor/` | Inspectors, graph tooling (`Shababeek.ReactiveVars.Editor`), **Reactive Vars** window (`ReactiveVarsEditorWindow`) |
| `Tests/Runtime/` | Play Mode tests for binders, drivers, tweens and utilities (`Shababeek.ReactiveVars.Tests`) |
| `Tests/Editor/` | Edit Mode tests (`Shababeek.ReactiveVars.EditorTests`) |
| `Documentation~/` | User-facing Markdown (Unity hides `~` folders from the asset database). Start at [Documentation~/README.md](Documentation~/README.md). |

## Assemblies

- **Runtime** — `Runtime/Shababeek.ReactiveVars.asmdef`  
  References **TextMeshPro** and optionally the **Input System** (see below).

- **Editor** — `Editor/Shababeek.ReactiveVars.Editor.asmdef`  
  References the Runtime assembly and Editor APIs.

- **Tests** — `Tests/*.asmdef` files reference Runtime and/or Editor as appropriate for the test type.

`InternalsVisibleTo` is used so editor code and the test assemblies can access internal APIs.

## Dependencies

- **Unity UI** — `com.unity.ugui`, declared in `package.json`. It includes TextMeshPro.

- **No Rx library.** `Subject<T>`, `Subscribe`, `AddTo` and the few operators the package uses live in `Runtime/Rx` under the namespace `Shababeek.ReactiveVars.Rx`.

- **Input System (optional)** — When the project includes `com.unity.inputsystem`, the Runtime asmdef sets scripting define **`REACTIVE_VARS_INPUT_SYSTEM`**, enabling input action drivers. No manual define is required if the Input System package is installed.

## Running tests

1. Open the Unity project that references this package.
2. **Window > General > Test Runner**
3. Run the **Edit Mode** and **Play Mode** tests under assemblies named like `Shababeek.ReactiveVars.*`.

Add or extend tests next to related features (`Tests/Editor`, `Tests/Runtime`). Prefer Edit Mode for pure logic (variables, serialization) when no scene is required.

Binder and driver tests derive from `BinderTestBase` (`Tests/Runtime/BinderTestKit.cs`). It creates the object inactive, sets the serialized fields by name with `Set(component, "fieldName", value)`, then activates it, so `Awake` and `OnEnable` see the same values the Inspector would have given them. Everything it creates is destroyed after each test.

## Code guidelines

- Match existing naming, serialization patterns, and inspector attributes.
- Keep XML documentation small and accurate; avoid duplicate or nested `<summary>` tags on the same member.
- Prefer focused changes: fix the issue without unrelated refactors.

## Pull requests

- Describe the behavior change and any migration notes.
- If you fix a bug, add or adjust a test when practical.
- Ensure the project still compiles in Unity 6000.0+ with dependencies restored from `package.json`.
