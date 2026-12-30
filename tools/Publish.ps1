[CmdletBinding()]
param(
    [switch]$Publish,
    [string]$GameVersion,
    [string]$Changelog,
    [string]$PublisherPath
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$project = Join-Path $root 'PierBuilder.csproj'
$template = Join-Path $root 'Properties\PublishConfiguration.xml'
$version = ([xml](Get-Content -LiteralPath $project -Raw)).Project.PropertyGroup.Version
if ($version -notmatch '^\d+\.\d+\.\d+(?:[-+][\w.-]+)?$') { throw 'Invalid project version.' }

[xml]$config = Get-Content -LiteralPath $template -Raw -Encoding UTF8
$modId = $config.Publish.ModId.GetAttribute('Value').Trim()
if ($modId -and $modId -notmatch '^[1-9]\d*$') { throw 'ModId must be empty or a positive numeric Paradox Mods ID.' }
$command = if ($modId) { 'NewVersion' } else { 'Publish' }
$config.Publish.ModVersion.SetAttribute('Value', $version)
if ($GameVersion) { $config.Publish.GameVersion.SetAttribute('Value', $GameVersion) }
if ($Changelog) { $config.Publish.ChangeLog.SetAttribute('Value', $Changelog) }
if ($Publish -and $modId -and -not $Changelog) { throw 'Specify -Changelog for a new version.' }

function Invoke-Checked([string]$Executable, [string[]]$Arguments) {
    & $Executable @Arguments
    if ($LASTEXITCODE -ne 0) { throw "$Executable failed with exit code $LASTEXITCODE" }
}

function Copy-Required([string]$Source, [string]$Destination) {
    if (-not (Test-Path -LiteralPath $Source -PathType Leaf)) { throw "Missing required file: $Source" }
    Copy-Item -LiteralPath $Source -Destination $Destination
}

function Resolve-Publisher {
    $managed = ([xml](Get-Content -LiteralPath $project -Raw)).Project.PropertyGroup.Managed
    $gameRoot = Split-Path (Split-Path $managed -Parent) -Parent
    $bundled = Join-Path $gameRoot 'Cities2_Data\Content\Game\.ModdingToolchain\ModPublisher\ModPublisher.dll'
    if ($PublisherPath) { $candidates = @($PublisherPath) }
    else {
        $candidates = @($env:CSII_MODPUBLISHERPATH, [Environment]::GetEnvironmentVariable('CSII_MODPUBLISHERPATH', 'User'))
        foreach ($toolPath in @($env:CSII_TOOLPATH, [Environment]::GetEnvironmentVariable('CSII_TOOLPATH', 'User'))) {
            if ($toolPath) { $candidates += Join-Path $toolPath 'ModPublisher\ModPublisher.dll' }
        }
        $candidates += $bundled
    }
    foreach ($candidate in $candidates) {
        if ($candidate -and (Test-Path -LiteralPath $candidate -PathType Leaf)) {
            return (Resolve-Path -LiteralPath $candidate).Path
        }
    }
    throw 'ModPublisher not found. Install the CSII modding toolchain, or specify -PublisherPath.'
}

$publisher = if ($Publish) { Resolve-Publisher }
Push-Location $root
try {
    Invoke-Checked 'dotnet' @('build', $project, '-c', 'Release')
    Invoke-Checked 'dotnet' @('run', '--project', (Join-Path $root 'Tests'))
    Invoke-Checked 'node' @('Tests/UI.mjs')

    # Fresh staging on every run: never publish stale files or backups.
    $stage = Join-Path $root ('bin\paradox\{0}-{1}-{2}' -f $version, (Get-Date -Format 'yyyyMMdd-HHmmss'), ([guid]::NewGuid().ToString('N').Substring(0,8)))
    $content = Join-Path $stage 'content'
    $properties = Join-Path $stage 'Properties'
    $images = Join-Path $content 'images\pierbuilder'
    New-Item -ItemType Directory -Path $images, $properties -Force | Out-Null

    $build = Join-Path $root 'bin\Release\netstandard2.1'
    foreach ($name in @('PierBuilder.dll', 'Clipper2Lib.dll', 'Clipper2-LICENSE.txt', '0Harmony.dll', 'Harmony-LICENSE.txt')) {
        Copy-Required (Join-Path $build $name) (Join-Path $content $name)
    }
    foreach ($name in @('PierBuilder.mjs', 'PierBuilderKnotGrain.mjs', 'PierBuilder.css')) {
        Copy-Required (Join-Path $root "UI\$name") (Join-Path $content $name)
    }
    Get-ChildItem -LiteralPath (Join-Path $root 'images\pierbuilder') -Filter '*.svg' -File | ForEach-Object {
        Copy-Required $_.FullName (Join-Path $images $_.Name)
    }
    foreach ($name in @('woodFine.jpg', 'woodOak.jpg', 'pierLogo.png')) {
        Copy-Required (Join-Path $root "images\pierbuilder\$name") (Join-Path $images $name)
    }

    $media = [ordered]@{
        'Thumbnail.png'     = 'images\PierBuilder-logo-blue.png'
        'Pier.jpg'          = 'docs\readme\pier.jpg'
        'Marina.jpg'        = 'docs\readme\marina-game.jpg'
        'MarinaTown.jpg'    = 'docs\readme\marina-town.jpg'
        'PanelDetailed.png' = 'docs\readme\panel-detailed.png'
        'PanelCompact.png'  = 'docs\readme\panel-compact.png'
        'Texture.png'       = 'docs\readme\texture.png'
        'Entrances.png'     = 'docs\readme\entrances.png'
    }
    foreach ($name in $media.Keys) {
        $target = Join-Path $properties $name
        Copy-Required (Join-Path $root $media[$name]) $target
        if ((Get-Item -LiteralPath $target).Length -gt 2MB) { throw "Publishing image exceeds 2 MB: $target" }
    }
    foreach ($element in $config.SelectNodes('/Publish/Thumbnail | /Publish/Screenshot')) {
        $path = Join-Path $stage $element.GetAttribute('Value')
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Missing configured image: $path" }
    }
    $publishConfig = Join-Path $properties 'PublishConfiguration.xml'
    $config.Save($publishConfig)

    Write-Host "Prepared PierBuilder $version for game $($config.Publish.GameVersion.GetAttribute('Value'))"
    Write-Host "Package: $content"
    Write-Host "Configuration: $publishConfig"
    Write-Host "Action: $command (ModId: $modId)"

    if ($Publish) {
        $previousRollForward = $env:DOTNET_ROLL_FORWARD
        Push-Location $stage
        try {
            $env:DOTNET_ROLL_FORWARD = 'Major'
            $arguments = @($command, $publishConfig, '-c', $content, '-v')
            if ([IO.Path]::GetExtension($publisher) -ieq '.dll') {
                Invoke-Checked 'dotnet' (@($publisher) + $arguments)
            } else {
                Invoke-Checked $publisher $arguments
            }
        } finally {
            $env:DOTNET_ROLL_FORWARD = $previousRollForward
            Pop-Location
        }
        if (-not $modId) { Write-Host 'Record the returned ModId in Properties/PublishConfiguration.xml before your next upload.' }
        Write-Host 'Check the listing and visibility at https://mods.paradoxplaza.com/.'
    } else {
        Write-Host 'No upload performed. Run with -Publish to upload to Paradox Mods.'
    }
} finally {
    Pop-Location
}
