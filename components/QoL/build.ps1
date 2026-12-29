param(
    [string]$Game = 'C:\Program Files (x86)\Steam\steamapps\common\Easy Red 2',
    [switch]$Install
)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$be = Join-Path $Game 'BepInEx'
if (-not (Test-Path $be)) { throw "BepInEx not found: $be" }
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'The .NET SDK (net6.0 build support) is not installed or not in PATH. This script does not download anything.'
}
$searchFolders = @((Join-Path $be 'core'), (Join-Path $be 'interop'))
$names = @('BepInEx.Core.dll', 'BepInEx.Unity.IL2CPP.dll', '0Harmony.dll',
           'Il2CppInterop.Runtime.dll', 'Assembly-CSharp.dll',
           'PhotonRealtime.dll', 'PhotonUnityNetworking.dll', 'Photon3Unity3D.dll', 'UnityEngine.IMGUIModule.dll', 'UnityEngine.UI.dll', 'UnityEngine.UIModule.dll', 'UnityEngine.TextRenderingModule.dll',
           'UnityEngine.CoreModule.dll', 'UnityEngine.PhysicsModule.dll',
           'UnityEngine.VehiclesModule.dll', 'Il2Cppmscorlib.dll')
$missing = @()
$refs = @()
foreach ($name in $names) {
    $found = $null
    foreach ($folder in $searchFolders) {
        if (Test-Path $folder) {
            $item = Get-ChildItem -LiteralPath $folder -Filter $name -File -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1
            if ($item) { $found = $item.FullName; break }
        }
    }
    if (-not $found) { $missing += $name; continue }
    $refs += [pscustomobject]@{ Name = [IO.Path]::GetFileNameWithoutExtension($name); Path = $found }
}
if ($missing.Count -gt 0) {
    throw "Missing assemblies: $($missing -join ', '). Your BepInEx interop generation may not have completed."
}
$xml = New-Object System.Xml.XmlDocument
$project = $xml.CreateElement('Project')
[void]$xml.AppendChild($project)
$group = $xml.CreateElement('ItemGroup')
[void]$project.AppendChild($group)
foreach ($r in $refs) {
    $reference = $xml.CreateElement('Reference')
    $reference.SetAttribute('Include', $r.Name)
    $hint = $xml.CreateElement('HintPath')
    $hint.InnerText = $r.Path
    [void]$reference.AppendChild($hint)
    [void]$group.AppendChild($reference)
}
$props = Join-Path $root 'References.local.props'
$xml.Save($props)
Write-Host "Found $($refs.Count) game/BepInEx references."
Push-Location $root
try {
    & dotnet build '.\ER2_PersonalModpack_QoL.csproj' --configuration Release --nologo
    if ($LASTEXITCODE -ne 0) { throw "Build failed with code $LASTEXITCODE" }
    $dll = Join-Path $root 'bin\Release\net6.0\ER2_PersonalModpack_QoL.dll'
    if (-not (Test-Path $dll)) { throw "Build reported success, DLL missing: $dll" }
    Write-Host "Built: $dll" -ForegroundColor Green
    if ($Install) {
        throw 'This experimental package never auto-installs. Verify the build and use the separate guarded installation block.'
    }
} finally { Pop-Location }
