param([switch]$Test)
$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$f="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$dest="bin"
$options=@("/target:winexe")
if($Test){
    $dest="bin/test-"+[guid]::NewGuid().ToString("N")
    $options=@("/target:exe","/main:Tester","tests\Smoke.cs")
}
New-Item -Force -ItemType Directory $dest | Out-Null
$res=Get-ChildItem assets/stride.png,assets/inkcat.png,assets/seedy.png,assets/fireball.png,assets/null.png,assets/lion.png,assets/panda.png,assets/persian.png,assets/frog.png,assets/jackrussell.png | ForEach-Object {"/resource:$($_.FullName),$($_.Name)"}
foreach($slug in "naifrog","cozy-nailoong","cozy-goku-super-saiyan-pixel"){
    foreach($file in "spritesheet.webp","pet.json"){$res+="/resource:assets\$slug\$file,$slug.$file"}
}
$src=Get-ChildItem src/*.cs | ForEach-Object {$_.FullName}
& "$f\csc.exe" /nologo /optimize+ /platform:x64 /win32icon:assets\sprout.ico /out:$dest\Sprout.exe /resource:LICENSE,Sprout-MIT.txt /resource:assets\chat.txt,chat.txt /resource:vendor\LiquidGlass-LICENSE.txt,LiquidGlass-LICENSE.txt /resource:vendor\dwebp.exe,dwebp.exe /resource:vendor\WebP-LICENSE.txt,WebP-LICENSE.txt /r:Microsoft.CSharp.dll /r:System.Web.Extensions.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:System.Runtime.Serialization.dll /r:$f/WPF/PresentationCore.dll /r:$f/WPF/PresentationFramework.dll /r:$f/WPF/WindowsBase.dll /r:$f/System.Xaml.dll $res $options $src
if($LASTEXITCODE){throw "Build failed"}
if($Test){& "$dest/Sprout.exe";if($LASTEXITCODE){throw "Test failed"}}