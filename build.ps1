$framework="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$refs=@("/r:$framework\WPF\WindowsBase.dll","/r:$framework\WPF\PresentationCore.dll","/r:$framework\WPF\PresentationFramework.dll","/r:System.Xaml.dll")
Push-Location $PSScriptRoot
try {
    & "$framework\csc.exe" /nologo /target:winexe @refs /out:SwitchDisplay.exe Display.cs Switcher.cs
    if ($LASTEXITCODE -ne 0) { throw "Compilation failed." }
} finally {
    Pop-Location
}
