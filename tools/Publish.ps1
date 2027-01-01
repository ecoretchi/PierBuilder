[CmdletBinding()]
param(
    [switch]$Publish,
    # Only the page of the mod: pictures, description and links. No new version, the files of the mod stay as they are.
    [switch]$PageOnly,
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
$command = if ($PageOnly) { 'Update' } elseif ($modId) { 'NewVersion' } else { 'Publish' }
# What the last release said about itself. An update of the page sends its version and its changelog again, or the listing would lose them.
$lastRelease = Join-Path $root 'docs\store\published.json'
if ($PageOnly) {
    if (-not $modId) { throw 'The mod has no ModId yet: publish it first.' }
    if ($Changelog -or $GameVersion) { throw '-PageOnly repeats the changelog and the game version of the last release, do not pass others.' }
    if (-not (Test-Path -LiteralPath $lastRelease)) { throw "No record of the last release: $lastRelease" }
    $last = Get-Content -LiteralPath $lastRelease -Raw -Encoding UTF8 | ConvertFrom-Json
    if ($last.version -ne $version) { throw "The project is at $version, the last release is $($last.version). The cover would show a version nobody can download: publish it first." }
    $Changelog = $last.changelog
    $GameVersion = $last.gameVersion
}
# What is new comes from the section of this version, the same way the store editor reads it.
if (-not $PageOnly -and -not $Changelog) {
    $news = Join-Path $root 'docs\store\whats-new.md'
    if (Test-Path -LiteralPath $news) {
        foreach ($part in @([regex]::Split((Get-Content -LiteralPath $news -Raw -Encoding UTF8).Replace("`r`n", "`n"), '(?m)^## ') | Select-Object -Skip 1)) {
            $title, $text = $part -split "`n", 2
            if ($title.Trim() -eq $version) { $Changelog = "$text".Trim(); break }
        }
    }
}
$config.Publish.ModVersion.SetAttribute('Value', $version)
if ($GameVersion) { $config.Publish.GameVersion.SetAttribute('Value', $GameVersion) }
if ($Changelog) { $config.Publish.ChangeLog.SetAttribute('Value', $Changelog) }
if (($Publish -or $PageOnly) -and $modId -and -not $Changelog) { throw "Write what is new in docs/store/whats-new.md, section ## $version." }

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

# Checked before the build, so that a wrong picture is found at once.
# The cover carries the version of the project, so it is drawn anew every time.
# A card with a logo of another version stops the publishing: only the editor can build the cards.
$cover = Join-Path $root 'tools\store-editor\cover.mjs'
Invoke-Checked 'node' @($cover, 'check')
Invoke-Checked 'node' @($cover)
$thumbnail = Join-Path $root 'images\PierBuilder-logo-version.png'
$shots = @(Get-ChildItem -LiteralPath (Join-Path $root 'docs\store') -File | Where-Object { $_.Extension -eq '.jpg' } | Sort-Object Name)
foreach ($picture in @(Get-Item -LiteralPath $thumbnail) + $shots) {
    if ($picture.Length -gt 2MB) { throw "Publishing image exceeds 2 MB: $($picture.FullName)" }
}

$publisher = if ($Publish) { Resolve-Publisher }
Push-Location $root
try {
    if (-not $PageOnly) {
        Invoke-Checked 'dotnet' @('build', $project, '-c', 'Release')
        Invoke-Checked 'dotnet' @('run', '--project', (Join-Path $root 'Tests'))
        # The tests draw the very panel that goes into the game, built from UI/panel.
        $panel = Join-Path $root 'bin\ui'
        Invoke-Checked 'node' @('tools/BuildPanel.mjs', $panel)
        $env:PANEL = Join-Path $panel 'PierBuilder.mjs'
        try { Invoke-Checked 'node' @('Tests/UI.mjs') } finally { $env:PANEL = $null }
        Invoke-Checked 'node' @('Tests/Words.mjs')
    }

    # Fresh staging on every run: never publish stale files or backups.
    $stage = Join-Path $root ('bin\paradox\{0}-{1}-{2}' -f $version, (Get-Date -Format 'yyyyMMdd-HHmmss'), ([guid]::NewGuid().ToString('N').Substring(0,8)))
    $content = Join-Path $stage 'content'
    $properties = Join-Path $stage 'Properties'
    $images = Join-Path $content 'images\pierbuilder'
    New-Item -ItemType Directory -Path $images, $properties -Force | Out-Null

    # The publisher asks for the folder even for a page, but does not read it then.
    if (-not $PageOnly) {
        $build = Join-Path $root 'bin\Release\netstandard2.1'
        foreach ($name in @('PierBuilder.dll', 'Clipper2Lib.dll', 'Clipper2-LICENSE.txt', '0Harmony.dll', 'Harmony-LICENSE.txt')) {
            Copy-Required (Join-Path $build $name) (Join-Path $content $name)
        }
        foreach ($name in @('PierBuilder.mjs', 'PierBuilderKnotGrain.mjs', 'PierBuilder.css')) {
            Copy-Required (Join-Path $panel $name) (Join-Path $content $name)
        }
        Get-ChildItem -LiteralPath (Join-Path $root 'images\pierbuilder') -Filter '*.svg' -File | ForEach-Object {
            Copy-Required $_.FullName (Join-Path $images $_.Name)
        }
        foreach ($name in @('woodFine.jpg', 'woodOak.jpg', 'pierLogo.png')) {
            Copy-Required (Join-Path $root "images\pierbuilder\$name") (Join-Path $images $name)
        }
    }

    Copy-Required $thumbnail (Join-Path $properties 'Thumbnail.png')
    # The listing gets exactly the pictures of the folder, in the order of their names.
    foreach ($old in @($config.SelectNodes('/Publish/Screenshot'))) { [void]$old.ParentNode.RemoveChild($old) }
    $after = $config.SelectSingleNode('/Publish/Thumbnail')
    $number = 0
    foreach ($shot in $shots) {
        $number++
        $name = 'Screenshot{0:00}{1}' -f $number, $shot.Extension.ToLowerInvariant()
        Copy-Required $shot.FullName (Join-Path $properties $name)
        $element = $config.CreateElement('Screenshot')
        $element.SetAttribute('Value', "Properties/$name")
        $after = $config.Publish.InsertAfter($element, $after)
    }
    $publishConfig = Join-Path $properties 'PublishConfiguration.xml'
    $config.Save($publishConfig)

    Write-Host "Prepared PierBuilder $version for game $($config.Publish.GameVersion.GetAttribute('Value'))"
    Write-Host "Package: $content"
    Write-Host "Configuration: $publishConfig"
    if ($shots.Count) { Write-Host "Screenshots, replacing all on the listing: $(($shots | ForEach-Object Name) -join ', ')" }
    else { Write-Host 'docs/store has no JPG pictures: the screenshots of the listing stay as they are.' }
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
        if (-not $PageOnly) {
            $record = [ordered]@{ version = $version; gameVersion = $config.Publish.GameVersion.GetAttribute('Value'); changelog = $config.Publish.ChangeLog.GetAttribute('Value') }
            [IO.File]::WriteAllText($lastRelease, (($record | ConvertTo-Json) + "`n"))
        }
        # Only a note for the comparison in the editor, so a failure here does not make the sending a failure.
        & node (Join-Path $root 'tools\store-editor\listing.mjs') 'sent' $stage
        if ($LASTEXITCODE -ne 0) { Write-Warning 'The sent page was not recorded in docs/store/published-page.json.' }
        if (-not $modId) { Write-Host 'Record the returned ModId in Properties/PublishConfiguration.xml before your next upload.' }
        Write-Host 'Check the listing and visibility at https://mods.paradoxplaza.com/.'
    } else {
        Write-Host 'No upload performed. Run with -Publish to upload to Paradox Mods.'
    }
} finally {
    Pop-Location
}
