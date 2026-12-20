# GitHub Copilot Instructions for Poppi (Continued) Mod

## Mod Overview and Purpose
Poppi (Continued) is a RimWorld mod that adds the adorable Poppi as a new animal to your colony. Poppi serves as a lovable mascot and provides several benefits:

1. **Insulating Fur**: Poppi's fur offers excellent insulation, making it an ideal material for creating soft, golden apparel.
2. **Oil for Chemfuel**: Poppi's oil can be collected to produce small amounts of chemfuel.
3. **Friendly Nature**: Poppi are easy to train and reproduce quickly, making them ideal for a poppi farm.
4. **Exploding Adaptation**: While Poppi can explode, their oil doesn't start fires, and they won't explode under the effects of anesthetics.
5. **Versatile Combat**: Poppi are ferocious fighters with powerful legs that allow them to leap short distances.
6. **Wide Biome Availability**: Poppi can be found in most biomes but are more common in warm climates.

## Key Features and Systems
- **Poppi Animal**: A new animal with unique traits and abilities.
- **Leather and Wool Production**: Poppi's fur provides materials for apparel.
- **Milk Production**: Poppi can produce milk for various uses.
- **Oil Collection**: Poppi's oil can be collected for chemfuel production.
- **Harmony Patches**: Mod uses Harmony to patch existing RimWorld code.

## Coding Patterns and Conventions
1. **C# Files**: The mod primarily uses C# to define components, properties, and behaviors for the Poppi animal.
   - **CompLeaper.cs**: Handles the leaping ability of Poppi.
   - **CompMilkable_CompInspectStringExtra.cs**: Adds inspection strings for milkable components.
   - **HarmonyPatches.cs**: Contains Harmony patches to modify existing RimWorld behavior.

2. **XML Integration**: XML files define various aspects of the Poppi animal, such as its appearance, behaviors, and properties.
   - **Defs/Motes/MoteDefs.xml**: Defines mote effects.
   - **Defs/Pawn/Damages.xml**: Defines damage types.
   - **Defs/Pawn/Poppi.xml**: Defines the Poppi animal and its associated properties.
   - **Defs/Resources/Poppi_Resources.xml**: Defines resource-related properties.

## Harmony Patching
Harmony is used to patch existing RimWorld code to integrate Poppi's unique behaviors and properties. Key patches include:
- **CompLeaper.cs**: Modifies the movement and attack mechanics to include Poppi's leaping ability.
- **CompMilkable_CompInspectStringExtra.cs**: Adds inspection strings to milkable components for better user feedback.
- **HarmonyPatches.cs**: Contains multiple patches to ensure Poppi's behaviors align with RimWorld's existing systems.

## Suggestions for Copilot
1. **Component Development**: If you're working on new components for Poppi, Copilot can help generate the structure and methods required for the component.
   - Example: `CompProperties_Leaper.cs` defines properties for the leaping component, and Copilot can help generate similar structures for other components.

2. **XML Defs**: When creating or modifying XML definitions, Copilot can help ensure that the XML structure is correct and aligns with RimWorld's standards.
   - Example: `Poppi.xml` defines the Poppi animal's properties, and Copilot can help generate similar XML blocks for other animals or resources.

3. **Harmony Patches**: If you're working on Harmony patches, Copilot can help generate the patch structure and ensure that it aligns with existing RimWorld code.
   - Example: `HarmonyPatches.cs` contains patches for the leaping and milkable components, and Copilot can help generate similar patches for other behaviors.

4. **Error Handling**: If you encounter errors related to Poppi or its components, Copilot can help generate error handling code to ensure the mod runs smoothly.
   - Example: `CompLeaper.cs` includes methods like `canHitTargetFrom` and `leapAttack`, and Copilot can help generate similar error handling for other methods.

5. **Mod Integration**: If you're integrating Poppi with other RimWorld mods, Copilot can help generate code to ensure compatibility and proper load order.
   - Example: `About.xml` includes information about dependencies, and Copilot can help generate similar information for other mods.

By following these guidelines and utilizing GitHub Copilot, you can efficiently develop and maintain the Poppi (Continued) mod for RimWorld.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- Use SonarQubeMCP to query SonarQube issues and quality gates for this project before addressing SonarQube findings.
- Use RimworldMCP to inspect RimWorld logs, exceptions, loaded mods, and game definitions when relevant.
- Use ModIssuesMCP's `get_mod_issues` tool to retrieve this mod's Trello issues when requested. Pass the absolute mod root containing `About\About.xml` as `mod_path`, not the `Source` folder; if unsure, ask the user. Check the freshness metadata; cached issues may not be current.
- MCP tools may require enabling or approval in Visual Studio. Report unavailable tools or errors rather than guessing results.

