# Independent releases

Each component has a separate tag and asset. Check the status of each record before use. Never select a release by the repository-wide latest tag. Keep the two component versions independent. Do not treat map data as a plugin.

Before publishing, build from the exact reviewed tag. Package only the target DLL under BepInEx/plugins plus documentation, the license and any applicable notices. Provide the matching buildable source for each binary. The digests identify the exact ZIP and DLL files. Recompute the ZIP hash if packaging or licensing changes. A draft or missing ZIP digest must never authorize installation. The existing Battle Hardened updater and its release source remain external.
