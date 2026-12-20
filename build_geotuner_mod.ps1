param(
    [string]$GameDir = $env:ONI_GAME_DIR
)

$ErrorActionPreference = 'Stop'
if (-not $GameDir) {
    throw 'Pass -GameDir or set ONI_GAME_DIR to the Oxygen Not Included folder.'
}
$managed = Join-Path $GameDir 'OxygenNotIncluded_Data\Managed'
$references = @('Assembly-CSharp.dll', 'Assembly-CSharp-firstpass.dll', 'netstandard.dll',
    '0Harmony.dll', 'UnityEngine.dll', 'UnityEngine.CoreModule.dll', 'UnityEngine.UI.dll')
foreach ($reference in $references) {
    if (-not (Test-Path -LiteralPath (Join-Path $managed $reference))) {
        throw "Missing game assembly: $reference"
    }
}

$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    throw 'The Windows .NET Framework C# compiler was not found.'
}
$source = Join-Path $PSScriptRoot 'src\geotuner_research_reserve.cs'
$buildDir = Join-Path $PSScriptRoot 'bin'
New-Item -ItemType Directory -Force $buildDir | Out-Null
$output = Join-Path $buildDir 'GeotunerResearchReserve.dll'
$arguments = @('/nologo', '/target:library', '/optimize+', "/out:$output")
$arguments += $references | ForEach-Object { "/reference:$(Join-Path $managed $_)" }
$arguments += $source
& $compiler @arguments
if ($LASTEXITCODE -ne 0) { throw "Compilation failed: $LASTEXITCODE" }
$versionLine = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'mod\mod_info.yaml') |
    Where-Object { $_ -match '^version:\s*\S+' } | Select-Object -First 1
if (-not $versionLine) { throw 'Missing version in mod_info.yaml.' }
$version = ($versionLine -replace '^version:\s*', '').Trim()
if ($version -notmatch '^\d+\.\d+\.\d+$') { throw "Invalid mod version: $version" }
$modDir = Join-Path $PSScriptRoot 'mod'
$versioned = Join-Path $modDir ("GeotunerResearchReserve_v{0}.dll" -f $version)
Get-ChildItem -LiteralPath $modDir -Filter 'GeotunerResearchReserve_v*.dll' |
    Where-Object { $_.FullName -ne $versioned } | ForEach-Object {
        Move-Item -LiteralPath $_.FullName -Destination (Join-Path $buildDir ("previous_{0}_{1}" -f [guid]::NewGuid(), $_.Name))
    }
Copy-Item -LiteralPath $output -Destination $versioned -Force
Write-Output "Built $versioned"
