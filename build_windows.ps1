# ArkRounds - build for Windows (Steam, with r2modman or a manual BepInEx install)
#
# Run from this folder:
#   powershell -ExecutionPolicy Bypass -File .\build_windows.ps1 -Install
#
# Options:
#   -Install             copy the built DLL into BepInEx\plugins
#   -Profile <name>      r2modman profile to use (default: "Default", else the first with UnboundLib)
#   -GameDir <path>      ROUNDS folder, if it isn't found automatically
#
# The built DLL is written to .\dist\ArkRounds.dll

param(
    [switch]$Install,
    [string]$Profile = "",
    [string]$GameDir = ""
)

$ErrorActionPreference = "Stop"

function Fail($message) {
    Write-Host "ERROR: $message" -ForegroundColor Red
    exit 1
}

# ---------------------------------------------------------------- .NET SDK
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue) -or -not (dotnet --list-sdks)) {
    Fail "The .NET SDK is missing. Run:  winget install Microsoft.DotNet.SDK.8  then open a new terminal."
}

# ---------------------------------------------------------------- game folder
if (-not $GameDir) {
    $steam = (Get-ItemProperty "HKCU:\Software\Valve\Steam" -ErrorAction SilentlyContinue).SteamPath
    if (-not $steam) { $steam = "${env:ProgramFiles(x86)}\Steam" }

    # Steam libraries can be on other drives; they're listed in libraryfolders.vdf
    $libraries = @($steam)
    $vdf = Join-Path $steam "steamapps\libraryfolders.vdf"
    if (Test-Path $vdf) {
        foreach ($match in (Select-String -Path $vdf -Pattern '"path"\s+"([^"]+)"')) {
            $libraries += $match.Matches[0].Groups[1].Value.Replace('\\', '\')
        }
    }
    foreach ($library in $libraries) {
        $candidate = Join-Path $library "steamapps\common\ROUNDS"
        if (Test-Path $candidate) { $GameDir = $candidate; break }
    }
}
if (-not $GameDir -or -not (Test-Path $GameDir)) { Fail "ROUNDS folder not found. Pass it with -GameDir `"D:\...\ROUNDS`"" }

$managed = Get-ChildItem $GameDir -Directory -Filter "*_Data" |
    ForEach-Object { Join-Path $_.FullName "Managed" } |
    Where-Object { Test-Path (Join-Path $_ "Assembly-CSharp.dll") } |
    Select-Object -First 1
if (-not $managed) { Fail "Assembly-CSharp.dll not found under $GameDir" }
Write-Host "==> Game assemblies: $managed"

# ---------------------------------------------------------------- BepInEx + UnboundLib
$roots = @()
$profiles = Join-Path $env:APPDATA "r2modmanPlus-local\ROUNDS\profiles"
if ($Profile) {
    $roots += Join-Path $profiles $Profile
} else {
    $roots += Join-Path $profiles "Default"
    if (Test-Path $profiles) { $roots += (Get-ChildItem $profiles -Directory).FullName }
    $roots += $GameDir   # manual install
}

$bepinex = ""
$unbound = $null
foreach ($root in $roots) {
    $candidate = Join-Path $root "BepInEx"
    if (-not (Test-Path (Join-Path $candidate "core\BepInEx.dll"))) { continue }
    $unbound = Get-ChildItem $candidate -Recurse -Filter "UnboundLib.dll" | Select-Object -First 1
    if ($unbound) { $bepinex = $candidate; break }
}
if (-not $bepinex) { Fail "BepInEx with UnboundLib not found. Install UnboundLib in r2modman and click 'Start modded' once." }
Write-Host "==> BepInEx: $bepinex"

# ---------------------------------------------------------------- generate project
$build = Join-Path $env:TEMP "arkrounds-build"
if (Test-Path $build) { Remove-Item $build -Recurse -Force }
New-Item -ItemType Directory $build | Out-Null
Copy-Item (Join-Path $PSScriptRoot "ArkRounds.cs") $build

# Single-quoted here-string: PowerShell expands nothing; paths come in via -p: properties.
@'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net472</TargetFramework>
    <AssemblyName>ArkRounds</AssemblyName>
    <RootNamespace>ArkRounds</RootNamespace>
    <LangVersion>latest</LangVersion>
    <DebugType>none</DebugType>
    <GenerateAssemblyInfo>false</GenerateAssemblyInfo>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.NETFramework.ReferenceAssemblies" Version="1.0.3" PrivateAssets="all" />
  </ItemGroup>
  <ItemGroup>
    <Reference Include="$(ManagedDir)\Assembly-CSharp*.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\UnityEngine*.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\Unity.*.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\Photon*.dll"><Private>false</Private></Reference>
    <Reference Include="$(CoreDir)\BepInEx.dll"><Private>false</Private></Reference>
    <Reference Include="$(CoreDir)\0Harmony.dll"><Private>false</Private></Reference>
    <Reference Include="$(UnboundDll)"><Private>false</Private></Reference>
  </ItemGroup>
</Project>
'@ | Set-Content (Join-Path $build "ArkRounds.csproj") -Encoding UTF8

# ---------------------------------------------------------------- build
Write-Host "==> Building"
dotnet build (Join-Path $build "ArkRounds.csproj") -c Release -o (Join-Path $build "out") `
    "-p:ManagedDir=$managed" "-p:CoreDir=$(Join-Path $bepinex 'core')" "-p:UnboundDll=$($unbound.FullName)"
if ($LASTEXITCODE -ne 0) { Fail "Build failed (see the messages above)." }

$dist = Join-Path $PSScriptRoot "dist"
New-Item -ItemType Directory $dist -Force | Out-Null
$dll = Join-Path $dist "ArkRounds.dll"
Copy-Item (Join-Path $build "out\ArkRounds.dll") $dll -Force
Write-Host "==> Done: $dll" -ForegroundColor Green

if ($Install) {
    $plugins = Join-Path $bepinex "plugins"
    $target = Join-Path $plugins "ArkRounds.dll"
    New-Item -ItemType Directory $plugins -Force | Out-Null
    Copy-Item $dll $target -Force
    Write-Host "==> Installed: $target"
    Get-ChildItem $plugins -Recurse -Filter "ArkRounds.dll" |
        Where-Object { $_.FullName -ne $target } |
        ForEach-Object { Write-Warning "Another copy exists, delete it: $($_.FullName)" }
}
