# Architectural & Serialization Guardrails for Call-Of-Golf

This repository is a legacy Unity C# project (migrated from UnityScript/Boo). **Preserving Unity Scene (`.unity`) and Prefab (`.prefab`) YAML serialization is the #1 hard constraint.**

---

## 1. Immutable Unity Serialization Rules (ZERO TOLERANCE)
- **Never Move or Rename Legacy Scripts:** Do NOT move existing `MonoBehaviour` or `ScriptableObject` `.cs` files into new folders, do NOT rename their classes, and do NOT wrap existing legacy scripts in new `.asmdef` files. Moving scripts across assemblies alters Unity `.meta` assembly references and wipes Inspector bindings.
- **Keep Legacy Scripts in `Assembly-CSharp`:** All existing scene/prefab scripts must remain in the default `Assembly-CSharp` assembly.
- **Never Alter Serialized Fields:** On existing `MonoBehaviour` or `ScriptableObject` classes, **NEVER rename, delete, change the access modifier (`public` -> `private`), or change the data type** of any existing `public` or `[SerializeField]` field—even if it appears unused or holds legacy UI/engine types (`Texture2D`, `GUIText`, `GUIStyle`, `GameObject`).
- **No Namespace Changes on Existing `MonoBehaviour`s:** Do not add or change `namespace` declarations on existing `MonoBehaviour` or `ScriptableObject` classes, as Unity serializes components by namespace + class name.

---

## 2. The Humble Object Extraction Pattern (How to Refactor Safely)
Instead of rewriting legacy scripts in place, hollow them out into pure C# domain models:
1. **Create New Pure C# Files in `Assets/Scripts/Core/`:** Only *brand-new*, non-`MonoBehaviour` C# classes and interfaces belong inside `Assets/Scripts/Core/` (which uses `CallOfGolf.Core.asmdef` with `noEngineReferences: true`).
2. **Zero Engine Dependencies in `Core`:** Files inside `Assets/Scripts/Core/` must NEVER reference `UnityEngine`, `UnityEngine.UI`, `GameObject`, `Texture2D`, `GUIText`, or scene singletons.
3. **Treat Legacy `MonoBehaviour`s as Thin Serialization Shells:** Keep the legacy `MonoBehaviour` as an Inspector-binding shell that passes its existing `public`/`[SerializeField]` values into a `Core` instance during `Awake()` or `Start()` and delegates logic calls to it.

---

## 3. Anti-Shortcut & Threat-Model Rules (Strictly Enforced)
- **No Visibility Escalation:** Do NOT change `private` or `internal` members to `public` to bypass boundaries. Expose behavior through narrow C# interfaces (`I...`) in `Assets/Scripts/Core/Interfaces/`.
- **No Reflection or Global Lookup Hacks:** Do NOT introduce `System.Reflection`, `FindObjectOfType`, `Object.FindFirstObjectByType`, `GameObject.Find`, or `SendMessage`. When replacing existing `GameObject.Find()` calls, inject interfaces via explicit initialization methods (`Initialize(IGameStateReader state)`).
- **No Circular Dependencies:** Never introduce bidirectional references between parent and child DOM nodes or between `Core` and `Assembly-CSharp`. Pass state down via interfaces or C# events/actions.
- **No Silencing Compiler Warnings:** Never add `#pragma warning disable`, suppress nullability warnings (`!`), or delete/weaken existing unit tests to force a green build.
- **Keep `OnGUI` Isolated:** Do not mix new domain logic into legacy `OnGUI()` methods; read state from `Core` interfaces instead.

---

## 4. Execution Protocol (One Step per Prompt)
- **Scope Limit:** Refactor **only one class or leaf subsystem per prompt**. Never refactor God-classes (`GameWorld`, `AiNPC`, `rotateAroundCam`) until their leaf dependencies are extracted.
- **Two-Pass Separation:** Never refactor architecture and add new gameplay features in the same prompt.
- **Verification Checklist:** Before finishing any edit, verify that:
  1. Zero `.meta` files for existing `MonoBehaviour` scripts were moved or deleted.
  2. Every original `public` and `[SerializeField]` signature on modified `MonoBehaviour` scripts is 100% identical to `HEAD`.
  3. Everything in `Assets/Scripts/Core/` compiles without `using UnityEngine;`.
