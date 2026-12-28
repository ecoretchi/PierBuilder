$ErrorActionPreference="Stop"
$root=Split-Path $PSScriptRoot -Parent
Set-Location $root
$dest="$env:USERPROFILE\AppData\LocalLow\Colossal Order\Cities Skylines II\Mods\PierBuilder"
$stage="$root\bin\release-0.9.4"
$backup="$root\bin\backup-before-0.9.4"
$log="$root\bin\install.log"
try{
 $files=@(Get-ChildItem "$stage\images\pierbuilder" -Filter *.svg|ForEach-Object {"images\pierbuilder\$($_.Name)"})+@("Clipper2-LICENSE.txt","Clipper2Lib.dll","PierBuilder.css","PierBuilder.mjs","PierBuilder.dll")
 $hash=@{}
 foreach($file in $files){$hash[$file]=(Get-FileHash "$stage\$file").Hash}
 "Waiting for Cities2 to exit - 0.9.4 ($($files.Count) files)"|Set-Content $log
 while(Get-Process Cities2 -ErrorAction SilentlyContinue){Start-Sleep -Milliseconds 600}
 foreach($file in $files){
    if((Get-FileHash "$stage\$file").Hash -ne $hash[$file]){throw "Stage changed $file"}
    if(Test-Path "$dest\$file"){
        $old=(Get-FileHash "$dest\$file").Hash
        if($old -eq $hash[$file]){continue}
        if(!(Test-Path "$backup\$file") -or $old -ne (Get-FileHash "$backup\$file").Hash){throw "Unexpected change $file"}
    }
    Copy-Item "$stage\$file" "$dest\$file.new"
    [IO.File]::Move("$dest\$file.new","$dest\$file",$true)
    if((Get-FileHash "$dest\$file").Hash -ne $hash[$file]){throw "Verification failed $file"}
 }
 "Installed and verified 0.9.4 ($($files.Count) files)" | Set-Content $log
} catch { $_.Exception.Message | Set-Content $log; exit 1 }
