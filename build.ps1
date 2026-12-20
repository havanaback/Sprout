$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$f = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
New-Item -ItemType Directory -Force bin | Out-Null
$res = 0..8 | ForEach-Object { "/resource:assets\p$_.png,p$_.png" }
& "$f\csc.exe" /nologo /r:Microsoft.CSharp.dll /optimize+ /target:winexe /platform:x64 /out:bin\Sprout.exe /resource:docs\guide.pdf,manual.pdf /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:System.Runtime.Serialization.dll /reference:$f/WPF/PresentationCore.dll /reference:$f/WPF/PresentationFramework.dll /reference:$f/WPF/WindowsBase.dll /reference:$f/System.Xaml.dll $res src\Sprout.cs src\Reminders.cs src\Startup.cs
if ($LASTEXITCODE) { throw "Compilation failed" }


