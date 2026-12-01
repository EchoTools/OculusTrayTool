param(
    [string]$Configuration = 'Release',
    [string]$OutputDir,
    [string]$Tag,
    [string]$Suffix
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem

$repo = Split-Path $PSScriptRoot -Parent
$bin = Join-Path $repo "src\OculusTrayTool\bin\$Configuration\net48"
$exe = Join-Path $bin 'OculusTrayTool.exe'
if (-not (Test-Path $exe)) { throw "$exe not found; build the solution first." }

$version = [Reflection.AssemblyName]::GetAssemblyName($exe).Version.ToString(3)
if ($Tag -and $Tag -ne "v$version") { throw "Tag $Tag does not match the app version $version. Update AssemblyVersion in src\OculusTrayTool\Properties\AssemblyInfo.cs." }

if (-not $OutputDir) { $OutputDir = Join-Path $repo 'artifacts' }
New-Item -ItemType Directory -Force $OutputDir | Out-Null
$name = "OculusTrayTool-$version$Suffix"
$zipPath = Join-Path (Resolve-Path $OutputDir).Path "$name.zip"
if (Test-Path $zipPath) { Remove-Item $zipPath }

$root = (Resolve-Path $bin).Path.TrimEnd('\') + '\'
$files = Get-ChildItem $bin -Recurse -File | Where-Object { $_.Extension -ne '.pdb' } | Sort-Object FullName
$zip = [IO.Compression.ZipFile]::Open($zipPath, 'Create')
try {
    foreach ($file in $files) {
        $entry = "$name/" + $file.FullName.Substring($root.Length).Replace('\', '/')
        [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $file.FullName, $entry, 'Optimal')
    }
}
finally {
    $zip.Dispose()
}
$zipPath
