# NEXUS Godot C# prototype

This folder starts a separate real-time 3D gameplay path while keeping the existing Visual Studio/C# solution. It targets Godot 4.8 .NET and is included in the solution file.

## Current playable slice

- Third-person camera with mouse look and shoulder offset.
- Continuous WASD movement, sprint, jump, dodge, and a three-step melee combo.
- One enemy that approaches, attacks, receives hits, and can be defeated.
- A lit outdoor test area with a few environmental forms and a basic HUD.

## Run

Install the Godot 4.8 .NET editor and .NET 10 SDK, open `project.godot`, then press F6/F5. Open the solution in Visual Studio to edit the C# source. Godot is not vendored into this repository.

## Art status

The current character, enemy, trees and rocks are temporary blockout meshes made in code so the movement/combat loop can be tried before art is selected. This is not GTA/God of War level art. Reaching a polished look needs imported, licensed 3D character/creature models, PBR texture sets, rigged animation, sound, and authored environments. Keep imported art in `Assets/Models`, `Assets/Textures`, and `Assets/Animations`; prefer glTF 2.0 (.glb) for models and preserve each asset's license.

The creature catalogs, capture/taming loop, multiple worlds, missions, and full animation combat are planned follow-on work; they are not implemented by this starter slice.
