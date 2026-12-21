# AweDev Level Sequence

Reusable level definition, ordered sequence navigation, and editor validation tools for Unity projects.

Use this package when a project needs a small ScriptableObject-based level list, predictable next-level navigation, Build Settings checks, and replaceable scene loading without bringing in a larger progression framework.

<table>
<tr>
<td width="50%" valign="top"><img src="Documentation~/images/level-sequence-inspector.png" alt="LevelSequence inspector with Build Settings check, health status and an ordered list of 17 levels"><br><sub><b><code>LevelSequence</code></b> in production in Pixel Break: 17 ordered levels, a build start override, a Build Settings drift warning and one-click sync.</sub></td>
<td width="50%" valign="top"><img src="Documentation~/images/level-definition-reference.png" alt="LevelDefinition inspector with level ID, display name, scene reference and a captured reference image of the Pixel Break hub"><br><sub><b><code>LevelDefinition</code></b>: a stable ID, display name and scene reference, plus a reference image captured from the game camera (here, the Pixel Break hub).</sub>
<br><br>
<img src="Documentation~/images/build-sync-prompt.png" alt="Build prompt warning that the Level Sequence is out of sync with Build Settings"><br><sub><b>Build prompt</b>: the optional check that catches the same drift before a build goes out.</sub></td>
</tr>
</table>

## Key Features

- `LevelDefinition` assets for stable level IDs, display names, scene references, and optional reference images.
- `LevelSequence` assets for ordering levels and choosing an optional build start level.
- Optional `LevelGroup` assets for organizing levels into chapters without changing gameplay order.
- `LevelSequenceNavigator` and `LevelSequenceNavigatorBehaviour` for runtime navigation.
- Replaceable scene loading through `ILevelSceneLoader`.
- Inspector validation for duplicate IDs, null entries, missing scene paths, and Build Settings drift.
- Explicit Build Settings sync from the `LevelSequence` inspector.
- Optional build prompt and strict build blocking through Project Settings.
- Reference image capture from the active game camera.
- Minimal `Basic Level Flow` sample under `Samples~`.

## Installation

Install from Git URL in Unity Package Manager:

1. Open `Window > Package Manager`.
2. Click `+` and choose `Add package from git URL...`.
3. Enter:

```text
https://github.com/AweGuider/AweDev-Level-Sequence.git
```

For a tagged release, append the tag:

```text
https://github.com/AweGuider/AweDev-Level-Sequence.git#v0.3.0
```

## Quick Start

1. Create one `LevelDefinition` asset per scene from `Assets > Create > AweDev > Level Sequence > Level Definition`.
2. Assign a stable level ID, display name, and scene asset on each `LevelDefinition`.
3. Create a `LevelSequence` asset and order the levels.
4. Add `LevelSequenceNavigatorBehaviour` to a scene and assign the `LevelSequence`.
5. Open the `LevelSequence` asset and click `Sync Build Settings`.
6. Call `MoveToNextLevel`, `SetLevel`, or `SetLevelById` from UI, triggers, or code.

## Inspect adjacent levels

Choose the active sequence in `Project Settings > AweDev > Level Sequence`, then select a level definition. The header shows its position in the full list, including any hub entries. Click the sequence name to inspect its order or use the arrow buttons to select neighboring assets without loading their scenes. See [Inspect sequence position](Documentation~/level-sequence.md#inspect-sequence-position) for details.

## Optional level groups

Existing sequences work without groups. To organize levels into chapters for a menu, keep the gameplay order in `LevelSequence` and assign groups on the level definitions.

1. Choose `Assets > Create > AweDev > Level Sequence > Level Group` for each chapter.
2. Set **Display Name** and **Order**. A blank name falls back to the asset name. **Group ID** is an optional stable key for external tools. Membership uses the asset reference.
3. Assign the asset to **Group** on each `LevelDefinition`. A level can belong to one group, shared across every sequence that uses that definition.
4. Open the sequence Inspector. **Sequence** shows gameplay order with group highlights. **Group preview** shows the same levels by chapter, with their original sequence positions.
5. Select a group to review **Assigned levels**. Choose a sequence to filter the list or clear the filter to see all assignments. **Accent Color** controls the group's highlights in the Editor.

For example, if the sequence is A, B, C and A and C share a chapter, the chapter lists A and C together. Moving forward from A still loads B.

For a custom menu, use `sequence.GetGroups()` to list groups in ascending order. Ties follow first appearance in the sequence. Use `sequence.GetLevelsInGroup(group)` for the levels in each group, in gameplay order. Pass `null` to get ungrouped levels. The host project supplies the UI and progression rules.

## Sample

Import `Basic Level Flow` from Package Manager to get a small menu scene, two level scenes, trigger scripts, and sample `LevelDefinition` / `LevelSequence` assets.

After importing the sample:

1. Open `LS_Sample_LevelSequence`.
2. Click `Sync Build Settings` in the inspector.
3. Open `Sample Menu`.
4. Enter Play Mode and use the buttons or colored trigger zones to move through the sample flow.

The sample uses built-in Unity text components and does not require TextMesh Pro.

## Basic Runtime Usage

`UnitySceneLoader` is the default loader. It loads by scene name, so the target scenes must be enabled in Build Settings.

```csharp
using AweDev.LevelSequence;
using UnityEngine;

public sealed class NextLevelButton : MonoBehaviour
{
    [SerializeField] private LevelSequenceNavigatorBehaviour _navigator;

    public void LoadNextLevel()
    {
        _navigator.MoveToNextLevel();
    }
}
```

Host projects can replace scene loading by implementing `ILevelSceneLoader` for addressables, loading screens, fades, additive scenes, save gates, or tests.

## Detailed Documentation

See [Documentation~/level-sequence.md](Documentation~/level-sequence.md) for the full workflow, Project Settings, Build Settings validation, reference image capture, custom scene loaders, troubleshooting, and extension points.

## Known Limitations

- `UnitySceneLoader` requires level scenes to be enabled in Build Settings.
- Build Settings sync mutates Build Settings only when explicitly invoked.
- Build blocking and build-sync prompts are opt-in editor tools.
- Project Settings configure editor tooling; runtime navigation uses the `LevelSequence` assigned in scene components or code.
- Reference image capture is editor-only and writes PNG files under the host project's `Assets` folder.
- Addressables and custom transition flows require a custom `ILevelSceneLoader`.

## License

MIT. See [LICENSE.md](LICENSE.md).
