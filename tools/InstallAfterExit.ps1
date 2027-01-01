$ErrorActionPreference="Stop"
$root=Split-Path $PSScriptRoot -Parent
Set-Location $root
$dest="$env:USERPROFILE\AppData\LocalLow\Colossal Order\Cities Skylines II\Mods\PierBuilder"
$build="$root\bin\Release\netstandard2.1"
$stage="$root\bin\install-stage"
$log="$root\bin\install.log"
try{
 dotnet build -c Release
 if($LASTEXITCODE -ne 0){throw "Build failed"}
 node "$root\tools\BuildPanel.mjs" "$root\bin\ui"
 if($LASTEXITCODE -ne 0){throw "Panel build failed"}
 $version=([xml](Get-Content "$root\PierBuilder.csproj")).Project.PropertyGroup.Version
 if(-not $version){$version="current"}
 if(Test-Path $stage){Remove-Item $stage -Recurse -Force}
 New-Item -ItemType Directory -Force -Path "$stage\images\pierbuilder" | Out-Null
 foreach($name in @("PierBuilder.dll","Clipper2Lib.dll","Clipper2-LICENSE.txt","0Harmony.dll")){
  $source="$build\$name"
  if(!(Test-Path $source)){throw "Missing $source"}
  Copy-Item $source "$stage\$name"
 }
 Copy-Item "$root\bin\ui\PierBuilder.mjs" "$stage\PierBuilder.mjs"
 Copy-Item "$root\bin\ui\PierBuilderKnotGrain.mjs" "$stage\PierBuilderKnotGrain.mjs"
 Copy-Item "$root\bin\ui\PierBuilder.css" "$stage\PierBuilder.css"
 Copy-Item "$root\images\pierbuilder\*.svg" "$stage\images\pierbuilder"
 Copy-Item "$root\images\pierbuilder\woodFine.jpg","$root\images\pierbuilder\woodOak.jpg","$root\images\pierbuilder\pierLogo.png" "$stage\images\pierbuilder"
 $files=@(Get-ChildItem "$stage\images\pierbuilder" | Where-Object { $_.Extension -in ".svg",".jpg",".png" } | ForEach-Object {"images\pierbuilder\$($_.Name)"})+@("Clipper2-LICENSE.txt","Clipper2Lib.dll","0Harmony.dll","PierBuilder.css","PierBuilder.mjs","PierBuilderKnotGrain.mjs","PierBuilder.dll")
 $hash=@{}
 $before=@{}
 foreach($file in $files){
  $hash[$file]=(Get-FileHash "$stage\$file").Hash
  if(Test-Path "$dest\$file"){$before[$file]=(Get-FileHash "$dest\$file").Hash}
 }
 "Waiting for Cities2 to exit - $version ($($files.Count) files)" | Set-Content $log
 while(Get-Process Cities2 -ErrorAction SilentlyContinue){Start-Sleep -Milliseconds 600}
 foreach($file in $files){
  if((Get-FileHash "$stage\$file").Hash -ne $hash[$file]){throw "Stage changed $file"}
  $target="$dest\$file"
  if(Test-Path $target){
   $old=(Get-FileHash $target).Hash
   if($old -eq $hash[$file]){continue}
   if($before.ContainsKey($file) -and $old -ne $before[$file]){throw "Unexpected change $file"}
  }
  $parent=Split-Path $target -Parent
  if(!(Test-Path $parent)){New-Item -ItemType Directory -Force -Path $parent | Out-Null}
  Copy-Item "$stage\$file" "$target.new"
  if(Test-Path $target){Remove-Item $target -Force}
  [IO.File]::Move("$target.new",$target)
  if((Get-FileHash $target).Hash -ne $hash[$file]){throw "Verification failed $file"}
 }
 "Installed and verified $version ($($files.Count) files)" | Set-Content $log
} catch { $_.Exception.Message | Set-Content $log; exit 1 }
