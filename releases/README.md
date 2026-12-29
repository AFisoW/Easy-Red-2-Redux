# Independent releases

[Current downloads](../README.md#downloads) · [Component history](../CHANGELOG.md)

| Release title | Tag prefix | Updater manifest |
|---|---|---|
| Redux Minimap | `minimap-v` | [minimap.json](minimap.json) |
| Redux Control Center | `configurator-v` | [configurator.json](configurator.json) |
| Personal Modpack QoL | `qol-v` | [qol.json](qol.json) |
| Redux Combat Feed | `combatfeed-v` | [combatfeed.json](combatfeed.json) |
| Map Data Pack | `mapdata-v` | Separate data download |

Use the component name followed by a vertical bar and its version, for example **Redux Control Center | 0.7.1**. Start the notes with the download and a short description. Avoid repeating the title. Keep tag prefixes, ZIP filenames and plugin IDs stable. GitHub’s repository-wide “Latest” label cannot identify the current version of every component.

Before publishing, build from the exact reviewed tag. Package only the target DLL under BepInEx/plugins plus documentation, the license and any applicable notices. Provide the matching buildable source for each binary. The digests identify the exact ZIP and DLL files. Recompute the ZIP hash if packaging or licensing changes. A draft or missing ZIP digest must never authorize installation.

Verify each public ZIP before updating its manifest and the main README together. Check the [GobbyLab Plugin Updater](https://github.com/AFisoW/GobbyLab-Plugin-Updater) test fixtures before retiring an older download.
