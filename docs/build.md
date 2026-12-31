# Build and test

## Redux Minimap and Redux Control Center

Use the .NET 6 SDK and local Easy Red 2 BepInEx IL2CPP core and generated interop assemblies. Tested offline with SDK 6.0.428. Run from the repository root in PowerShell. Substitute your own installation path.

```powershell
$refs = 'C:\Program Files (x86)\Steam\steamapps\common\Easy Red 2\BepInEx'
dotnet build components/minimap/map -c Release -p:DebugType=None -p:BepInExDir="$refs"
dotnet build components/configurator/config -c Release -p:DebugType=None -p:Refs="$refs"
dotnet run --project components/minimap/map-tests
dotnet run --project components/minimap/route-tests
dotnet run --project components/configurator/tests -p:Refs="$refs" -- components/configurator/config/ReduxPlugins.txt
dotnet run --project components/configurator/guard-tests
```

Install ER2.ReduxMinimap.dll or Redux.ModConfigurator.dll from the respective project's bin/Release directory. Redux Control Center embeds the four profile text files at build time. Keep them alongside its project file.

The 0.6.9 minimap profile embedded in Control Center is intentionally retained. The test suite also checks the unchanged set of 63 settings against Minimap 0.6.10.

The route and keyboard guard suites simulate external APIs. Verify actual IL2CPP hooks in the game. Test a clean map install without Immersive HUD, then with an existing cache. Check a flank order and radio loss in solo and co-op play.

## Personal Modpack QoL

Use SDK 8 with .NET 6 targeting support and your generated BepInEx files. From the repository root in PowerShell, with $refs as above, run

```powershell
$Game = Split-Path -Parent $refs
& ./components/QoL/build.ps1 -Game $Game
dotnet run --project components/hook-tests
```

QoL generates local reference paths. Keep References.local.props out of Git. The hook tests use synthetic types by default.

Run `dotnet run --project components/QoL-tests` for the Player Names and Redeploy tests with simulated Unity and Photon objects. Use a C# 11-capable compiler and the .NET 6 targeting pack. For SDK 6.0.428, set `$env:LangVersion = 'preview'` in the build shell for the existing list pattern in PropHook. The released QoL DLL retains its internal “player names test 2” log label to preserve the tested binary.

## Redux Combat Feed

Use the same local BepInEx references as above. The timeline tests require no game files.

```powershell
dotnet build components/combatfeed/src -c Release -p:DebugType=None -p:Refs="$refs"
dotnet run --project components/combatfeed/tests
```

Install only ER2.ReduxCombatFeed.dll from bin/Release. Verify names, roles, friendly fire and live settings in the game before release.

### Backup cleanup tests

The Control Center test project exercises retention, repeated saves, changed files and a failing recycle operation using disposable configurations. Restore tests cover value previews, changed files, safety copies and plugin rejection. The Windows shell operation is a separate manual test. Check that the selected backup appears in the Windows Recycle Bin and that active files and retained backups stay in place.
