# SlopShotVR — Development Instructions

## Environment

- Linux development workstation.
- Unity 6.7 LTS.
- Standalone Meta Quest 2 target.
- Android ARM64, OpenXR, XR Interaction Toolkit and URP.
- ADB is installed and the headset is authorized.
- The project is based on a working Unity VR template.

## Development rules

- Inspect the existing project and installed package versions before writing code.
- Preserve the existing XR Origin, tracking configuration and controller input bindings.
- Do not upgrade Unity or its packages without permission.
- Use Unity C# Editor scripts to create and configure scenes, materials, prefabs and other assets.
- Do not manually construct or modify serialized Unity scene or prefab YAML.
- Keep generated assets separate from the original template assets.
- Preserve Unity .meta files.
- Do not introduce external dependencies unnecessarily.
- Use procedural geometry, materials and audio where practical.
- Target a consistent minimum of 72 FPS on Quest 2.
- Avoid unnecessary real-time lighting, expensive shaders and excessive draw calls.

## Build and testing

Create reusable shell scripts for:

- Generating game assets and scenes using Unity batch mode.
- Compiling and building an Android APK.
- Installing the APK using ADB.
- Retrieving Unity runtime logs from the headset.

Inspect compiler and build logs after each significant change. Resolve errors before proceeding.

Do not run a second Unity Editor instance against a project that is already open.

The human operator will perform physical VR playtesting. Do not claim that headset functionality has been verified without feedback from the operator.

## Version control

- Preserve the original working template commit.
- Commit successful development milestones.
- Never discard unrelated changes or perform destructive Git operations.

## Game objective

Create a standalone VR carnival shooting gallery called SlopShotVR.

The player stands behind a counter and uses motion-tracked cartoon pistols to shoot moving and stationary targets. The environment should have a colourful, low-poly arcade aesthetic.

Implement the game incrementally, beginning with a minimal functional prototype before adding scenery, effects or additional gameplay mechanics.
