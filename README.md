# SlopShotVR

A standalone VR carnival shooting gallery for the Meta Quest 2, built with
Unity 6.7 LTS, OpenXR, XR Interaction Toolkit and URP.

The player stands behind a counter and uses motion-tracked cartoon pistols to
shoot moving and stationary targets in a colourful, low-poly arcade booth.

## Purpose: a Generative AI research project

This project is research into what Generative AI can do when used for
game development with **local inference** — specifically, **Glimmer 1.5**
accessed through **VS Code** (GitHub Copilot). It is an experiment in
AI-assisted development: how much of a working Unity/VR prototype can be
designed, generated, built, and playtested with a locally-run model, and
where that approach breaks down.

It is **not** a polished, release-ready VR game. Expect rough edges,
incomplete features, placeholder-quality art and audio, and behaviour that
has only been verified through limited physical headset playtesting. The
value of the project is in the process and the working prototype it
produced, not in a finished product.

## Screenshots

Headset captures from playtesting are collected in the
[Screenshots/](Screenshots/) directory.

## Controls

| Input | Action |
| --- | --- |
| Aim with controller | Aim the pistol |
| Trigger (pull / hold) | Fire (up to 4 shots per second) |
| Headset / controller tracking | Standard OpenXR 6DoF tracking |

## Current status

**Milestone 2 — minimal functional prototype: complete and playtested.**

- Shooting gallery scene with a counter, backdrop and three targets:
  two stationary targets (10 points each) and one moving target (25 points).
- Controller-mounted pistols that fire raycasts from the muzzle, with
  muzzle flash, procedural shot/hit audio and haptic feedback.
- Targets flash, pop and respawn after a hit.
- In-environment score display (score, shots fired, hits).
- Runs at 72 FPS on Quest 2.

Not yet implemented: rounds/timers, persistent high scores, additional
target types, scenery and effects (planned for later milestones).

## Project layout

```
Assets/SlopShotVR/
  Runtime/   Game scripts (Pistol, Target, MovingTarget, ScoreManager,
             ScoreDisplay, ProceduralAudio)
  Editor/    SceneGenerator.cs (builds the scene via the Editor API),
             ApkBuilder.cs (batch-mode Android build)
  Scenes/    ShootingGallery.unity (generated — do not edit by hand)
Tools/      Shell scripts for generation, build, install and log capture
```

Generated assets live under `Assets/SlopShotVR/` and are kept separate from
the original template assets. Scenes and prefabs are created with Unity C#
Editor scripts — serialized scene/prefab YAML is never edited by hand.

## Build and test

Prerequisites: Unity 6.7.1f1, Android SDK/NDK/JDK (supplied by Unity),
ADB, and an authorized Quest 2 connected over USB. The Unity Editor must
be closed before running the batch-mode scripts.

```bash
Tools/generate_scene.sh   # regenerate ShootingGallery.unity
Tools/build_apk.sh        # build Builds/SlopShotVR.apk (ARM64)
Tools/install_apk.sh      # install the APK on the connected headset
Tools/get_logs.sh [secs]  # capture Unity runtime logs from the headset
```

Environment overrides are defined in `Tools/common.sh`
(`SLOPSHOT_UNITY`, `SLOPSHOT_ADB`, `SLOPSHOT_APK`, `SLOPSHOT_PACKAGE`, ...).

The APK is ARM64-only: Unity 6.7 removed x86_64 Android builds, so the
Android emulator can only run the game with an ARM64 system image
(see the header of `Tools/run_emulator.sh`). The emulator has no OpenXR
runtime, so it is a launch/render smoke test only — VR tracking and
trigger input can only be verified on the headset.

## Development notes

- The XR Origin rig is the XR Interaction Toolkit Starter Assets
  "XR Origin (XR Rig)" prefab. Controllers are nested under
  "Camera Offset", and controller forward is `+Z`.
- Trigger input is polled from the sibling `NearFarInteractor`'s
  `selectInput` reader (the rig uses `InputActionReference` bindings,
  not `ActionBasedController`).
- The first enabled scene in `EditorBuildSettings` is the startup scene;
  `SceneGenerator` inserts `ShootingGallery` at index 0.
- A successful compilation or APK installation does not establish that
  VR gameplay works correctly — physical headset playtesting is required.
# SlopShotVR
