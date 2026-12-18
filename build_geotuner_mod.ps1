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
$output = Join-Path $PSScriptRoot 'mod\GeotunerResearchReserve.dll'
$arguments = @('/nologo', '/target:library', '/optimize+', "/out:$output")
$arguments += $references | ForEach-Object { "/reference:$(Join-Path $managed $_)" }
$arguments += $source
& $compiler @arguments
if ($LASTEXITCODE -ne 0) { throw "Compilation failed: $LASTEXITCODE" }
Write-Output "Built $output"
