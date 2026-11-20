# The Binder System

**Navigation:** [Documentation home](README.md) · **Previous:** [Recipes](Recipes.md) · **Next:** [TweenSystem.md](TweenSystem.md)

Binders are components that **read** from variables and automatically update scene objects whenever the variable changes. This guide covers all 50+ binder types and shows you how to use them.

---

## What Is a Binder?

A **Binder** watches a variable and pushes its value into a component (UI text, image fill, animator parameter, etc.). You assign the variable in the inspector—no code required.

### How It Works

1. You add a binder component to a GameObject
2. You assign a variable in the inspector
3. The binder subscribes to the variable
4. Whenever the variable changes, the binder updates the target component
5. That's it!

```
Variable (FloatVariable: Health = 75)
    ↓
  [Binder reads value]
    ↓
  [Updates target: Image.fillAmount = 0.75]
```

---

## Update Modes

Every binder exposes an **Update Mode** dropdown with two options:

### Subscribe Mode (Default)

- Binder reacts to variable change events
- **Zero overhead** when the variable isn't changing
- Ideal for normal use cases
- Fires once per value change

**Use when:** Variable changes occasionally (player takes damage, score updates, etc.)

### Poll Mode

- Binder reads the value every frame. All polled binders are run from one shared update, so binders in Subscribe mode cost nothing per frame
- Use when a **Tween** or **Driver** is silently pushing values each frame
- Pairs with driver **Silent Updates** for efficiency

**Use when:**
- A `TweenableNumerical` is smoothly interpolating a variable
- A driver with **Silent Updates** enabled is writing per-frame
- You need continuous monitoring regardless of events

---

## Numerical Binders

Binders that work with any `INumericalVariable` (FloatVariable, IntVariable, DoubleVariable).

### NumericalTextBinder

Display a number as text with optional formatting.

<img src="images/binder-numerical-text.png" width="400" alt="Numerical Text Binder component">

*Numerical Text Binder.*

**Add to:** TextMeshPro or Text component

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | ScriptableVariable | Int or Float variable to display. |
| **Format** | String | Format string using {0} as placeholder (e.g. 'HP: {0:F0}/100', '{0}%', '${0:F2}'). |
| **Display As Int** | Bool | Round the value to a whole number before formatting. |
| **Multiplier** | Float | Optional multiplier applied before display (e.g. 100 to show 0-1 as percentage). |
| **Offset** | Float | Optional offset added after multiplier. |

**Example Setup:**
```
TextMeshPro object:
├─ Component: TextMeshProUGUI
└─ Component: NumericalTextBinder
   ├─ Variable: FloatVariable (PlayerHealth)
   └─ Format: "Health: {0:F0}"
```

**Result:** Displays "Health: 75" as the variable changes.

### NumericalFillBinder

Bind a numerical variable to an Image component's `fillAmount` (0 to 1).

<img src="images/binder-numerical-fill.png" width="400" alt="Numerical Fill Binder component">

*Numerical Fill Binder.*

**Add to:** Image component

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | ScriptableVariable | The numeric variable to bind (IntVariable or FloatVariable). |
| **Min Value** | Float | The minimum value from the variable that maps to 0 fill. |
| **Max Value** | Float | The maximum value from the variable that maps to 1 (full) fill. |
| **Invert Fill** | Bool | Whether to invert the fill (max value = 0 fill, min value = full fill). |
| **Smooth Fill** | Bool | Whether to smoothly interpolate fill changes. |
| **Fill Speed** | Float | Fill speed for smooth interpolation (0-1 per second). |

**Example Setup:**
```
Health Bar (Image):
├─ Component: Image (fillAmount = 0.5)
└─ Component: NumericalFillBinder
   ├─ Variable: FloatVariable (PlayerHealth)
   ├─ Max Value: 100
   └─ Invert Fill: Off
```

**Result:** Fills from 0 (empty) to 1 (full) as health goes from 0 to 100.

### NumericalPositionBinder

Bind a numerical variable to move a GameObject along a single axis.

**Add to:** Any GameObject with Transform

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | ScriptableVariable | The numerical ScriptableVariable to drive the position. |
| **Start Position** | Vector3 | Starting position (0-value in the range). |
| **End Position** | Vector3 | Ending position (max-value in the range). |
| **Use Local Position** | Bool | If true, use localPosition; if false, use world position. |
| **Min Value** | Float | Minimum value in the range (maps to start position). |
| **Max Value** | Float | Maximum value in the range (maps to end position). |
| **Smooth** | Bool | Enable smooth position interpolation. |
| **Speed** | Float | Speed of interpolation (higher = faster). |
| **Curve** | AnimationCurve | Animation curve for non-linear interpolation. |

**Example:** Move an elevator up as a progress variable goes from 0 to 100.

### NumericalRotationBinder

Bind a numerical variable to rotate a GameObject around a single axis.

**Add to:** Any GameObject with Transform

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | ScriptableVariable | The numeric variable to bind (IntVariable or FloatVariable). |
| **Min Value** | Float | The minimum value from the variable that maps to minAngle. |
| **Max Value** | Float | The maximum value from the variable that maps to maxAngle. |
| **Rotation Axis** | RotationAxis | The axis to rotate around. |
| **Min Angle** | Float | The rotation angle in degrees when value equals minValue. |
| **Max Angle** | Float | The rotation angle in degrees when value equals maxAngle. |
| **Use Local Rotation** | Bool | Whether to use local rotation instead of world rotation. |
| **Smooth Rotation** | Bool | Whether to smoothly interpolate rotation changes. |
| **Rotation Speed** | Float | Rotation speed for smooth interpolation (degrees per second). |
| **Use Shortest Path** | Bool | Use shortest path for angle interpolation (recommended for dials). |

**Example:** Spin a steering wheel as an input variable changes.

### NumericalScaleBinder

Bind a numerical variable to scale a GameObject.

**Add to:** Any GameObject with Transform

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | ScriptableVariable | The numeric variable to bind (IntVariable or FloatVariable). |
| **Min Value** | Float | The minimum value from the variable that maps to minScale. |
| **Max Value** | Float | The maximum value from the variable that maps to maxScale. |
| **Scale Mode** | ScaleMode | How to apply the scale transformation. |
| **Min Scale** | Vector3 | The scale when value equals minValue. |
| **Max Scale** | Vector3 | The scale when value equals maxValue. |
| **Smooth Scale** | Bool | Whether to smoothly interpolate scale changes. |
| **Scale Speed** | Float | Scale interpolation speed. |
| **Curve** | AnimationCurve | Animation curve for scale interpolation (optional). |

**Example:** Grow a health orb as its size variable increases.

### NumericalAnimatorBinder

Bind a numerical variable to an Animator parameter (float, int, or trigger).

**Add to:** GameObject with Animator component

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | ScriptableVariable | Int or Float variable written to the Animator parameter. |
| **Parameter Name** | String | Name of the Animator parameter to drive. |
| **Set As Integer** | Bool | Write to an integer parameter instead of a float parameter. |
| **Use Damping** | Bool | Whether to use Animator's built-in damping for smooth transitions. |
| **Damp Time** | Float | Damping time for smooth transitions (only when useDamping is true). |

**Example:** Drive animation speed from a velocity variable.

### NumericalAudioBinder

Bind a numerical variable to AudioSource volume or pitch.

**Add to:** GameObject with AudioSource

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | ScriptableVariable | Int or Float variable that drives the audio property. |
| **Target Property** | AudioProperty | Which AudioSource property the variable drives. |
| **Min Value** | Float | Variable value that maps to the minimum output. |
| **Max Value** | Float | Variable value that maps to the maximum output. |
| **Min Output** | Float | AudioSource value when variable equals minValue. |
| **Max Output** | Float | AudioSource value when variable equals maxValue. |
| **Smooth** | Bool | Ease toward the new value instead of snapping to it. |
| **Smooth Speed** | Float | How fast the value eases toward its target. Higher is faster. |

**Example:** Fade audio out as distance to player increases.

### NumericalMaterialBinder

Bind a numerical variable to a material shader property.

**Add to:** Renderer component (MeshRenderer, SkinnedMeshRenderer)

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | ScriptableVariable | The numeric variable to bind (IntVariable or FloatVariable). |
| **Target Renderer** | Renderer | The renderer containing the material. Uses this object's renderer if not set. |
| **Material Index** | Int | Material index if renderer has multiple materials. |
| **Use Shared Material** | Bool | Use shared material (affects all instances) or instance material. |
| **Property Type** | PropertyType | The type of shader property to modify. |
| **Property Name** | String | The shader property name (e.g., '_Dissolve', '_EmissionIntensity'). |
| **Min Value** | Float | The minimum variable value. |
| **Max Value** | Float | The maximum variable value. |
| **Min Property Value** | Float | Shader value when variable equals minValue. |
| **Max Property Value** | Float | Shader value when variable equals maxValue. |
| **Min Color** | Color | Color when variable equals minValue. |
| **Max Color** | Color | Color when variable equals maxValue. |
| **Min Vector** | Vector4 | Vector when variable equals minValue. |
| **Max Vector** | Vector4 | Vector when variable equals maxValue. |
| **Smooth** | Bool | Whether to smoothly interpolate changes. |
| **Smooth Speed** | Float | Interpolation speed. |

**Example:** Adjust a material's metallic value based on a quality variable.

### NumericalParticleBinder

Bind a numerical variable to a Particle System emission rate or velocity.

**Add to:** GameObject with ParticleSystem

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | ScriptableVariable | Int or Float variable that drives the particle property. |
| **Target Property** | ParticleProperty | Which Particle System property the variable drives. |
| **Min Value** | Float | Variable value that maps to the minimum output. |
| **Max Value** | Float | Variable value that maps to the maximum output. |
| **Min Output** | Float | Particle property value when variable equals minValue. |
| **Max Output** | Float | Particle property value when variable equals maxValue. |

**Example:** Increase particle emission as damage is taken.

### NumericalNavMeshBinder

Bind a numerical variable to a NavMeshAgent's desired speed.

**Add to:** GameObject with NavMeshAgent

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | ScriptableVariable | Int or Float variable that drives the agent property. |
| **Target Property** | NavMeshProperty | Which NavMeshAgent property the variable drives. |
| **Min Value** | Float | Variable value that maps to the minimum output. |
| **Max Value** | Float | Variable value that maps to the maximum output. |
| **Min Output** | Float | Agent property value when variable equals minValue. |
| **Max Output** | Float | Agent property value when variable equals maxValue. |

**Example:** Speed up an NPC as they become more alert.

### NumericalPositionSpeedBinder

Smoothly move toward a target based on a speed variable.

**Add to:** GameObject with Transform

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | ScriptableVariable | The numeric variable to bind (IntVariable or FloatVariable). |
| **Start Position** | Vector3 | The starting position (reached when moving at negative speed). |
| **End Position** | Vector3 | The ending position (reached when moving at positive speed). |
| **Use Local Position** | Bool | Whether to use local position instead of world position. |
| **Min Value** | Float | The variable value that maps to maximum speed toward start position. |
| **Max Value** | Float | The variable value that maps to maximum speed toward end position. |
| **Max Speed** | Float | Maximum movement speed in units per second. |
| **Dead Zone** | Float | Values within this threshold from center will be treated as zero (no movement). |
| **Clamp To Endpoints** | Bool | If true, object stops at start/end positions. If false, wraps around. |
| **Smooth Acceleration** | Bool | Smoothly accelerate/decelerate instead of instant speed change. |
| **Acceleration Rate** | Float | Acceleration rate when smoothAcceleration is enabled. |
| **_is Paused** | Bool | Avoid Position Control |
| **Draw Gizmos** | Bool | Draw start/end position gizmos in the scene view. |
| **Gizmo Radius** | Float | Radius of the endpoint gizmo spheres. |

**Example:** Chase player at variable speed.

### NumericalRotationSpeedBinder

Smoothly rotate toward a target based on a speed variable.

**Add to:** GameObject with Transform

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | ScriptableVariable | The numeric variable to bind (IntVariable or FloatVariable). |
| **Min Value** | Float | The variable value that maps to maximum speed in the negative direction. |
| **Max Value** | Float | The variable value that maps to maximum speed in the positive direction. |
| **Rotation Axis** | RotationAxis | The axis to rotate around. |
| **Max Rotation Speed** | Float | Maximum rotation speed in degrees per second. |
| **Use Local Rotation** | Bool | Whether to use local rotation instead of world rotation. |
| **Use Angle Limits** | Bool | Whether to clamp rotation to angle limits. |
| **Min Angle** | Float | Minimum angle limit in degrees. |
| **Max Angle** | Float | Maximum angle limit in degrees. |
| **Dead Zone** | Float | Values within this threshold from center will be treated as zero. |
| **Enable Debug Logs** | Bool | Whether to log rotation debug info. |
| **_is Paused** | Bool | Avoid Rot Control |
| **Draw Gizmos** | Bool | Draw the rotation axis and angle-limit arc in the scene view. |
| **Gizmo Radius** | Float | Radius of the angle-limit arc. |

**Example:** Look at player at variable turn speed.

---

## Boolean Binders

Binders that bind `BoolVariable` to visual or functional states.

### GameObjectActiveBinder

Show/hide a GameObject based on a bool variable.

<img src="images/binder-gameobject-active.png" width="400" alt="GameObject Active Binder component">

*GameObject Active Binder. With no Target Object it switches its own GameObject.*

**Add to:** Any GameObject

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | BoolVariable | The BoolVariable that controls the active state. |
| **Target Object** | GameObject | The target GameObject to activate/deactivate. Defaults to this GameObject if not set. |
| **Invert** | Bool | Invert the boolean value before applying. |

**Example:** Show/hide a pause menu based on `isPaused` variable.

### EnableComponentBinder

Enable/disable a component based on a bool variable.

**Add to:** Any GameObject with a component to control

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | BoolVariable | The BoolVariable that controls the enabled state. |
| **Target Component** | Behaviour | The target Behaviour to enable/disable. |
| **Invert** | Bool | Invert the boolean value before applying. |

**Example:** Disable a collider when `isPhasing` is true.

### BoolToggleBinder

Bind a bool variable to a Toggle (UI).

**Add to:** GameObject with Toggle component

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | BoolVariable | The bool variable to bind. |
| **Objects To Toggle** | GameObject[] | GameObjects to enable when true, disable when false. |
| **Behaviours To Toggle** | Behaviour[] | Behaviours (scripts) to enable when true, disable when false. |
| **Colliders To Toggle** | Collider[] | Colliders to enable when true, disable when false. |
| **Renderers To Toggle** | Renderer[] | Renderers to enable when true, disable when false. |
| **Invert** | Bool | Invert the boolean value (true becomes false, false becomes true). |
| **Set On Enable** | Bool | Set initial state on enable based on current variable value. |
| **On True** | UnityEvent | Called when the value changes to true (after invert if applicable). |
| **On False** | UnityEvent | Called when the value changes to false (after invert if applicable). |
| **On Value Changed** | UnityEvent<bool> | Called whenever the value changes. Parameter is the new value (after invert). |

**Example:** Sync a settings toggle with a game state boolean.

### BoolAnimatorBinder

Bind a bool variable to an Animator parameter.

**Add to:** GameObject with Animator

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | BoolVariable | Variable written to the Animator parameter. |
| **Parameter Name** | String | Name of the Animator parameter to drive. |
| **Use Trigger Mode** | Bool | Use trigger mode instead of bool (fires trigger on true). |
| **Invert** | Bool | Treat true as false and false as true. |

**Example:** Play death animation when `isDead` becomes true.

### BoolCanvasGroupBinder

Show/hide a UI element by controlling CanvasGroup alpha and interactability.

**Add to:** Canvas element with CanvasGroup

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | BoolVariable | Variable that shows or hides the Canvas Group. |
| **Visible Alpha** | Float | Alpha when the variable is true. |
| **Hidden Alpha** | Float | Alpha when the variable is false. |
| **Control Interactable** | Bool | Also switch Interactable on the Canvas Group. |
| **Control Blocks Raycasts** | Bool | Also switch Blocks Raycasts on the Canvas Group. |
| **Smooth Fade** | Bool | Fade the alpha over time instead of switching it at once. |
| **Fade Speed** | Float | Fade speed (alpha per second). |
| **Invert** | Bool | Treat true as false and false as true. |

**Example:** Fade UI panel in/out smoothly.

### BoolParticleBinder

Play/stop a Particle System based on a bool variable.

**Add to:** GameObject with ParticleSystem

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | BoolVariable | Variable that plays or stops the Particle System. |
| **Invert** | Bool | Invert the boolean (true = stop, false = play). |
| **Clear On Stop** | Bool | Remove existing particles when stopping. |
| **Include Children** | Bool | Also play and stop child Particle Systems. |

**Example:** Emit healing particles when `isHealing` is true.

---

## Color Binders

Binders that bind `ColorVariable` to visual elements.

### ColorImageBinder

Bind a color variable to an Image component's color.

**Add to:** Image component

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Color Variable** | ColorVariable | The ColorVariable to bind to the image's color. |
| **Smooth Transition** | Bool | Whether to smoothly interpolate color changes. |
| **Transition Speed** | Float | Speed of color interpolation (higher = faster transition). |
| **Include Alpha** | Bool | Whether to also update the alpha channel from the variable. |

**Example:** Change button color based on state.

### ColorSpriteBinder

Bind a color variable to a SpriteRenderer's color.

**Add to:** GameObject with SpriteRenderer

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Color Variable** | ColorVariable | The ColorVariable to bind to the sprite's color. |
| **Smooth Transition** | Bool | Whether to smoothly interpolate color changes. |
| **Transition Speed** | Float | Speed of color interpolation (higher = faster transition). |
| **Include Alpha** | Bool | Whether to also update the alpha channel from the variable. |

**Example:** Tint an enemy red when taking damage.

### ColorLineRendererBinder

Bind a color variable to a LineRenderer's color.

**Add to:** GameObject with LineRenderer

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Color Variable** | ColorVariable | The ColorVariable to bind to the LineRenderer. |
| **Set Start Color** | Bool | Apply color to the start of the line. |
| **Set End Color** | Bool | Apply color to the end of the line. |
| **Smooth** | Bool | Enable smooth color interpolation. |
| **Speed** | Float | Speed of color interpolation. |

**Example:** Change a laser beam color based on charge level.

### ColorTextMeshProBinder

Bind a color variable to TextMeshPro text color.

**Add to:** TextMeshPro object

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Color Variable** | ColorVariable | The ColorVariable to bind. |
| **Text Component** | TMP_Text | The TMP_Text component to update. Uses this object's component if not set. |
| **Smooth** | Bool | Whether to smoothly interpolate color changes. |
| **Speed** | Float | Color interpolation speed. |
| **Include Alpha** | Bool | Whether to include alpha channel in color changes. |

**Example:** Warn player with red text when health is low.

### GradientSamplerBinder

Sample a Gradient based on a numerical variable (0 to 1) and apply the sampled color.

**Add to:** Any visual element (SpriteRenderer, Image, etc.)

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | ScriptableVariable | Int or Float variable that picks the point on the gradient. |
| **Gradient** | Gradient | The gradient to sample from. Can be set inline or use a GradientVariable. |
| **Gradient Variable** | GradientVariable | Optional GradientVariable (overrides inline gradient if set). |
| **Min Value** | Float | The variable value that maps to gradient time 0. |
| **Max Value** | Float | The variable value that maps to gradient time 1. |
| **Color Target** | ColorTarget | Which kind of component receives the sampled color. |
| **Target Image** | Image | Image to color when Color Target is Image. Uses the one on this object if empty. |
| **Target Sprite** | SpriteRenderer | Sprite Renderer to color when Color Target is Sprite Renderer. Uses the one on this object if empty. |
| **Target Renderer** | Renderer | Renderer whose material is colored when Color Target is Material. Uses the one on this object if empty. |
| **Smooth** | Bool | Ease toward the new value instead of snapping to it. |
| **Smooth Speed** | Float | How fast the value eases toward its target. Higher is faster. |

**Example:** Color-code a progress bar (red → yellow → green).

---

## Transform Binders

Binders that bind vectors to transform properties.

### Vector3PositionBinder

Bind a Vector3 variable to a GameObject's position.

**Add to:** Any GameObject with Transform

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | Vector3Variable | Variable holding the position to apply. |
| **Target** | Transform | The transform to move. Uses this object's transform if not set. |
| **Use Local Position** | Bool | Apply to the local position instead of the world position. |
| **Smooth** | Bool | Ease toward the new value instead of snapping to it. |
| **Speed** | Float | How fast the value eases toward its target. Higher is faster. |
| **Interpolation Mode** | InterpolationMode | How the position eases toward its target when Smooth is on. |

**Example:** Move a camera to a target position variable.

### QuaternionRotationBinder

Bind a Quaternion variable to a GameObject's rotation.

**Add to:** Any GameObject with Transform

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | QuaternionVariable | Variable holding the rotation to apply. |
| **Target** | Transform | The transform to rotate. Uses this object's transform if not set. |
| **Use Local Rotation** | Bool | Apply to the local rotation instead of the world rotation. |
| **Smooth** | Bool | Ease toward the new value instead of snapping to it. |
| **Speed** | Float | How fast the value eases toward its target. Higher is faster. |

**Example:** Rotate a turret toward a target rotation variable.

### TransformBinder

Bind separate variables to position and rotation simultaneously.

**Add to:** Any GameObject with Transform

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Bind Position** | Bool | Enable position binding from the variable. |
| **Position Variable** | Vector3Variable | The Vector3Variable to bind to the position. |
| **Use Local Position** | Bool | If true, use localPosition; if false, use world position. |
| **Position Offset** | Vector3 | Offset added to the position variable value. |
| **Bind Rotation** | Bool | Enable rotation binding from the variable. |
| **Rotation Mode** | RotationMode | Mode for rotation binding (Euler, Quaternion, or Direction2D). |
| **Euler Variable** | Vector3Variable | The Vector3Variable for Euler angle rotation. |
| **Quaternion Variable** | QuaternionVariable | The QuaternionVariable for quaternion rotation. |
| **Direction Variable** | Vector2Variable | The Vector2Variable for 2D direction-based rotation. |
| **Direction Plane** | RotationPlane | The plane for 2D direction rotation (XY, XZ, or YZ). |
| **Angle Offset** | Float | Angle offset applied to direction-based rotation (degrees). |
| **Use Local Rotation** | Bool | If true, use localRotation; if false, use world rotation. |
| **Bind Scale** | Bool | Enable scale binding from the variable. |
| **Scale Mode** | ScaleMode | Scale mode (Vector3 for per-axis, Uniform for single multiplier). |
| **Scale Vector** | Vector3Variable | The Vector3Variable for per-axis scale. |
| **Uniform Scale** | ScriptableVariable | The ScriptableVariable for uniform scale multiplier. |
| **Base Scale** | Vector3 | Base scale applied when using uniform scale mode. |
| **Min Scale** | Float | Minimum allowed scale value. |
| **Smooth** | Bool | Enable smooth interpolation of position, rotation, and scale. |
| **Speed** | Float | Interpolation speed (higher = faster). |

**Example:** Sync a networked player position and rotation.

### TransformFollowerBinder

Smoothly follow a target's position and rotation at variable speed.

**Add to:** Any GameObject with Transform

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | TransformVariable | Variable holding the transform to follow. |
| **Follow Position** | Bool | Copy the target position. |
| **Follow Rotation** | Bool | Copy the target rotation. |
| **Follow Scale** | Bool | Copy the target scale. |
| **Position Offset** | Vector3 | Offset added to the target position. |
| **Local Offset** | Bool | Whether the offset is in local space of the target. |
| **Smooth** | Bool | Ease toward the new value instead of snapping to it. |
| **Position Speed** | Float | How fast the position catches up when Smooth is on. |
| **Rotation Speed** | Float | How fast the rotation catches up when Smooth is on. |
| **Scale Speed** | Float | How fast the scale catches up when Smooth is on. |

**Example:** Camera smoothly follows player.

### Vector2SpaceBinder

Bind a Vector2 variable to world or screen space position.

**Add to:** GameObject (often UI)

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Input Variable** | Vector2Variable | The Vector2Variable to bind. |
| **Target** | Transform | The transform to move. Uses this object's transform if not set. |
| **Center Position** | Vector3 | The center position of the movement space. |
| **Use Local Space** | Bool | Whether to use local space instead of world space. |
| **Bounds Type** | SpaceBoundsType | The shape of the movement bounds. |
| **Rectangle Size** | Vector2 | Size of rectangle bounds. |
| **Circle Radius** | Float | Radius of circle bounds. |
| **Plane** | Plane2D | Which 2D plane to map the Vector2 input to. |
| **Movement Mode** | SpaceMovementMode | How to apply the input to movement. |
| **Velocity Multiplier** | Float | Speed multiplier for Velocity mode. |
| **Smooth Time** | Float | Smooth time for SmoothDamp mode. |

**Example:** Position UI element based on touch input variable.

---

## Physics Binders

Binders that control physics bodies.

### Rigidbody3DBinder

Bind a Vector3 variable to a Rigidbody's velocity.

**Add to:** GameObject with Rigidbody

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Rb** | Rigidbody | The Rigidbody to apply velocity/forces to. |
| **Input Mode** | VelocityInputMode | Input mode for velocity (Vector3, Vector2XY, Vector2XZ, Vector2YZ, Vector2PlusFloat, FloatDirection). |
| **Vector3 Input** | Vector3Variable | The Vector3Variable for velocity input. |
| **Vector2 Input** | Vector2Variable | The Vector2Variable for velocity input. |
| **Float Input** | FloatVariable | The FloatVariable for magnitude or single axis input. |
| **Direction** | Vector3 | Direction vector for FloatDirection input mode. |
| **Application Mode** | VelocityApplicationMode | How to apply velocity (SetVelocity, AddForce, or AddAcceleration). |
| **Use Local Space** | Bool | If true, apply in local space; if false, use world space. |
| **Multiplier** | Float | Multiplier for the velocity value. |
| **Continuous** | Bool | If true, continuously apply velocity; if false, apply only once per change. |

**Example:** Move a physics object based on input variable.

### Rigidbody2DBinder

Bind a Vector2 variable to a Rigidbody2D's velocity.

**Add to:** GameObject with Rigidbody2D

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Rb** | Rigidbody2D | The Rigidbody2D to apply velocity/forces to. |
| **Input Mode** | Velocity2DInputMode | Input mode for velocity (Vector2, TwoFloats, or FloatDirection). |
| **Vector2 Input** | Vector2Variable | The Vector2Variable for velocity input. |
| **Float X** | FloatVariable | Float variable for X velocity component. |
| **Float Y** | FloatVariable | Float variable for Y velocity component. |
| **Float Magnitude** | FloatVariable | Float variable for magnitude in direction mode. |
| **Direction** | Vector2 | Direction vector for FloatDirection mode. |
| **Application Mode** | Velocity2DApplicationMode | How to apply velocity (SetVelocity, AddForce, or AddForceImpulse). |
| **Use Local Space** | Bool | If true, apply in local space; if false, use world space. |
| **Multiplier** | Float | Multiplier for the velocity value. |
| **Continuous** | Bool | If true, continuously apply velocity; if false, apply only once per change. |

**Example:** Move a 2D physics object based on input variable.

### AngularVelocityBinder

Bind a numerical variable to angular velocity (rotation speed).

**Add to:** GameObject with Rigidbody or Rigidbody2D

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Rb3 D** | Rigidbody | The 3D Rigidbody to apply angular velocity to. |
| **Rb2 D** | Rigidbody2D | The 2D Rigidbody to apply angular velocity to. |
| **Input Mode** | AngularInputMode | Input mode for angular velocity (Vector3, Vector2XY, Vector2XZ, FloatSingleAxis). |
| **Vector3 Input** | Vector3Variable | The Vector3Variable for angular velocity input. |
| **Vector2 Input** | Vector2Variable | The Vector2Variable for angular velocity input. |
| **Float Input** | FloatVariable | The FloatVariable for single-axis angular velocity. |
| **Rotation Axis** | Vector3 | The axis to rotate around in FloatSingleAxis mode. |
| **Set Velocity** | Bool | If true, set angular velocity; if false, apply as torque. |
| **Use Local Space** | Bool | If true, apply in local space; if false, use world space. |
| **Multiplier** | Float | Multiplier for the angular velocity value. |
| **Continuous** | Bool | If true, continuously apply angular velocity; if false, apply only once per change. |

**Example:** Spin a physics object at variable speed.

---

## UI Binders (Two-Way)

These binders can both read **and** write, useful for UI controls that need to sync with variables.

### SliderBinder

Bidirectional sync between a Slider and a numerical variable.

<img src="images/binder-slider.png" width="400" alt="Slider Binder component">

*Slider Binder.*

**Add to:** GameObject with Slider

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Variable** | ScriptableVariable | Int or Float variable linked to the slider. |
| **Binding Mode** | BindingMode | Direction of the link between the slider and the variable. |
| **Use Value Mapping** | Bool | Map variable value to slider range. If false, uses variable value directly. |
| **Min Variable Value** | Float | Variable value that maps to slider min. |
| **Max Variable Value** | Float | Variable value that maps to slider max. |
| **Round To Int** | Bool | Round the slider value to a whole number before writing it to the variable. |

**Example:**
- Moving slider writes to variable
- Code changing variable updates slider

### InputFieldBinder

Bidirectional sync between an InputField and a text variable.

**Add to:** GameObject with InputField

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Text Variable** | TextVariable | The TextVariable to bind to the input field. |

**Example:** Player name input syncs with a TextVariable.

### DropdownBinder

Bidirectional sync between a Dropdown and an int variable (selected index).

**Add to:** GameObject with Dropdown

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Dropdown Value** | IntVariable | The IntVariable to bind to the dropdown's selected index. |

**Example:** Difficulty selector syncs with difficulty level variable.

### StringListDropdownBinder

Dropdown bound to a StringListVariable for dynamic options.

**Add to:** GameObject with Dropdown

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | StringListVariable | Variable holding the options shown in the dropdown. |
| **Preserve Selection** | Bool | Whether to preserve the current selection index when the list updates. |
| **Default Index** | Int | Default selection index when the list is populated (-1 for none). |

**Example:** Weapon selector with dynamic weapon list.

### ScrollRectBinder

Bidirectional sync for ScrollRect normalized position.

**Add to:** GameObject with ScrollRect

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Scroll Position** | FloatVariable | The FloatVariable to bind to the scroll position (0 to 1). |
| **Use Horizontal** | Bool | If true, use horizontal scroll; if false, use vertical scroll. |

**Example:** Save/restore scroll position in a list.

---

## Text Binders

Binders for text components.

### TextMeshProBinder

Bind a TextVariable to TextMeshPro text content.

**Add to:** TextMeshPro object

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Format** | String | Format string (e.g., 'X' for hex, 'F2' for 2 decimals, 'N0' for thousands separator) |
| **Variable** | ScriptableVariable | The ScriptableVariable to bind to the UI. |

**Example:** Display player name from a text variable.

---

## Visual Binders

Binders for rendering and visual elements.

### SpriteRendererBinder

Bind a SpriteVariable to a SpriteRenderer.

**Add to:** GameObject with SpriteRenderer

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | SpriteVariable | The SpriteVariable to bind. |

**Example:** Change character sprite based on equipment state.

### SpriteRendererFlipBinder

Bind a bool variable to SpriteRenderer flip X or Y.

**Add to:** GameObject with SpriteRenderer

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Update Mode** | Enum | Subscribe reacts to change events. Poll reads the value every frame. |
| **Variable** | BoolVariable | The BoolVariable controlling the flip state. |
| **Axis** | FlipAxis | Which axis to flip. |

**Example:** Flip sprite when character changes direction.

## Light & Camera Binders

Binders for lighting and camera control.

### LightBinder

Bind variables to light properties (intensity, range, color).

**Add to:** GameObject with Light component

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Intensity Variable** | ScriptableVariable | Numeric variable to control light intensity. |
| **Use Intensity Mapping** | Bool | Map variable range to intensity range. |
| **Min Intensity Value** | Float | Variable value for minimum intensity. |
| **Max Intensity Value** | Float | Variable value for maximum intensity. |
| **Min Intensity** | Float | Minimum light intensity output. |
| **Max Intensity** | Float | Maximum light intensity output. |
| **Color Variable** | ColorVariable | Color variable to control light color. |
| **Range Variable** | ScriptableVariable | Numeric variable to control light range. |
| **Use Range Mapping** | Bool | Map variable range to light range. |
| **Min Range Value** | Float | Variable value for minimum range. |
| **Max Range Value** | Float | Variable value for maximum range. |
| **Min Range** | Float | Minimum light range output. |
| **Max Range** | Float | Maximum light range output. |
| **Spot Angle Variable** | ScriptableVariable | Numeric variable to control spot angle. |
| **Use Spot Angle Mapping** | Bool | Map variable range to spot angle. |
| **Min Spot Angle Value** | Float | Variable value for minimum spot angle. |
| **Max Spot Angle Value** | Float | Variable value for maximum spot angle. |
| **Min Spot Angle** | Float | Minimum spot angle output. |
| **Max Spot Angle** | Float | Maximum spot angle output. |
| **Enabled Variable** | BoolVariable | Bool variable to control light enabled state. |
| **Invert Enabled** | Bool | Invert the enabled logic. |
| **Smooth Changes** | Bool | Smoothly animate property changes. |
| **Smooth Speed** | Float | Animation speed for smooth changes. |

**Example:** Pulse a warning light's intensity.

### CameraBinder

Bind variables to camera properties (field of view, position).

**Add to:** GameObject with Camera component

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Fov Variable** | ScriptableVariable | Numeric variable to control FOV (perspective mode only). |
| **Use Fov Mapping** | Bool | Map variable range to FOV range. |
| **Min Fov Value** | Float | Variable value for minimum FOV. |
| **Max Fov Value** | Float | Variable value for maximum FOV. |
| **Min Fov** | Float | Minimum FOV output. |
| **Max Fov** | Float | Maximum FOV output. |
| **Ortho Size Variable** | ScriptableVariable | Numeric variable to control orthographic size. |
| **Use Ortho Mapping** | Bool | Map variable range to orthographic size range. |
| **Min Ortho Value** | Float | Variable value for minimum ortho size. |
| **Max Ortho Value** | Float | Variable value for maximum ortho size. |
| **Min Ortho Size** | Float | Minimum orthographic size. |
| **Max Ortho Size** | Float | Maximum orthographic size. |
| **Near Clip Variable** | ScriptableVariable | Numeric variable to control near clip plane. |
| **Far Clip Variable** | ScriptableVariable | Numeric variable to control far clip plane. |
| **Background Color Variable** | ColorVariable | Color variable to control background color. |
| **Depth Variable** | ScriptableVariable | Numeric variable to control camera depth. |
| **Viewport Position Variable** | Vector2Variable | Vector2 variable for viewport position (x, y). |
| **Viewport Size Variable** | Vector2Variable | Vector2 variable for viewport size (width, height). |
| **Use Target Texture Variable** | BoolVariable | Bool variable to control whether camera renders to target texture. |
| **Target Texture** | RenderTexture | Render texture to use when useTargetTextureVariable is true. |
| **Enabled Variable** | BoolVariable | Bool variable to control camera enabled state. |
| **Invert Enabled** | Bool | Invert the enabled logic. |
| **Smooth Changes** | Bool | Smoothly animate property changes. |
| **Smooth Speed** | Float | Animation speed for smooth changes. |

**Example:** Zoom camera based on focus variable.

---

## Animation & Audio Binders

Binders for animation and sound control.

### EventAnimatorBinder

Trigger animator events (animation completion) and expose as variable changes.

**Add to:** GameObject with Animator

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Animator** | Animator | The Animator component. Uses this object's Animator if not set. |
| **Trigger Bindings** | TriggerBinding[] | Events that trigger animator parameters. |
| **Bool Bindings** | BoolBinding[] | Events that set animator bool parameters. |
| **Float Bindings** | FloatBinding[] | Numerical variables bound to animator float parameters. |
| **Int Bindings** | IntBinding[] | Numerical variables bound to animator integer parameters. |

**Example:** Detect when an animation finishes.

### AnimatorBinder

Bind variables to all animator parameters simultaneously.

**Add to:** GameObject with Animator

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Animator** | Animator | The Animator component. Uses this object's Animator if not set. |
| **Bool Bindings** | BoolParameterBinding[] | Bind BoolVariables directly to Animator bool parameters. |
| **Float Bindings** | FloatParameterBinding[] | Bind numeric variables to Animator float parameters. |
| **Int Bindings** | IntParameterBinding[] | Bind numeric variables to Animator int parameters. |
| **Trigger Bindings** | TriggerParameterBinding[] | Bind GameEvents to Animator triggers. |
| **Continuous Update** | Bool | Update parameters every frame (for smooth blending) vs only on change. |

**Example:** Sync entire animator state from variables.

### AudioSourceBinder

Control AudioSource volume, pitch, or playback.

**Add to:** GameObject with AudioSource

**Inspector Fields:**

| Field | Type | Purpose |
|-------|------|---------|
| **Audio Variable** | AudioVariable | The AudioVariable to bind to the AudioSource. |

**Example:** Fade music volume based on scene state.

---

## Creating Custom Binders

All built-in binders inherit from base classes in the framework. To create your own:

```csharp
using Shababeek.ReactiveVars;
using UnityEngine;

public class MyCustomBinder : VariableBinder<FloatVariable>
{
    [SerializeField] private FloatVariable health;
    [SerializeField] private MyComponent myComponent;

    protected override FloatVariable Variable => health;

    protected override void Bind()
    {
        // Called once when binding starts
        OnVariableChanged();
    }

    protected override void OnVariableChanged()
    {
        // Called whenever the variable changes
        myComponent.SetValue(health.Value);
    }
}
```

**Base Classes:**

| Base | Use For |
|------|---------|
| `VariableBinder<T>` | Single variable → single target |
| `NumericalVariableBinder` | Any INumericalVariable |
| `TwoWayVariableBinder<T>` | Bidirectional UI sync with recursion guards |
| `VariableBinder<T1, T2>` | Two variables → one target |
| `VariableBinder<T1, T2, T3>` | Three variables → one target |

See the source code for implementation details.

---

## Common Patterns

### Pattern 1: Health Bar with Text and Fill

```
Canvas
├─ HealthBar (Image)
│  └─ NumericalFillBinder → PlayerHealth
└─ HealthText (TextMeshPro)
   └─ NumericalTextBinder → PlayerHealth (format: "HP: {0:F0}")
```

### Pattern 2: UI Slider Synced with Settings

```
Settings Panel
└─ VolumeSlider (Slider)
   └─ SliderBinder → VolumeLevel (bidirectional sync)
```

When user moves slider, variable updates. When code changes variable, slider updates.

### Pattern 3: Animated Progress Bar with Color

```
ProgressBar (Image)
├─ NumericalFillBinder → ProgressAmount
├─ GradientSamplerBinder → ProgressAmount (gradient: red → yellow → green)
└─ NumericalTextBinder → ProgressAmount (format: "{0:P0}")
```

---

## Troubleshooting

### "Binder isn't updating when variable changes"

**Check:**
1. Are you using the **same variable asset** in code and binder?
2. Is the binder's **GameObject active**?
3. Is the binder's **component enabled**?
4. Is the **Update Mode** set correctly (Subscribe for events, Poll for tweens)?

### "The binder updates, but my tween doesn't work"

**Solution:** If using `TweenableNumerical`, set the binder's Update Mode to **Poll** so it reads silently-tweened values each frame.

### "Can I bind multiple variables to one binder?"

**Yes!** Use binders that accept multiple variables:
- `VariableBinder<T1, T2>` — for two variables
- `VariableBinder<T1, T2, T3>` — for three variables

Or create a custom binder.

---

## Next Steps

- **[GettingStarted.md](GettingStarted.md)** — Basic setup and first steps
- **[TweenSystem.md](TweenSystem.md)** — Smooth animation with tweens
- **[VariableContainer.md](VariableContainer.md)** — Organize variables
- **Main README** — Full system reference
