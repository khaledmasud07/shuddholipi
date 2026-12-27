# Builds dist\ShuddhoLipi.exe with the C# compiler that ships with Windows.
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
New-Item -ItemType Directory -Force dist | Out-Null
if (-not (Test-Path app.ico)) {
  Add-Type -AssemblyName System.Drawing
  $b = New-Object Drawing.Bitmap 256,256; $g = [Drawing.Graphics]::FromImage($b); $g.SmoothingMode = 'AntiAlias'; $g.TextRenderingHint = 'AntiAlias'
  $g.FillEllipse((New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(0,106,78))), 4,4,248,248)
  $sf = New-Object Drawing.StringFormat; $sf.Alignment = 'Center'; $sf.LineAlignment = 'Center'
  $g.DrawString([string][char]0x0985, (New-Object Drawing.Font 'Nirmala UI',120,([Drawing.FontStyle]::Bold)), [Drawing.Brushes]::White, (New-Object Drawing.RectangleF 0,10,256,256), $sf)
  $m = New-Object IO.MemoryStream; $b.Save($m, [Drawing.Imaging.ImageFormat]::Png); $png = $m.ToArray()
  $w = New-Object IO.BinaryWriter ([IO.File]::Create("$PSScriptRoot\app.ico"))
  $w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]1); $w.Write([byte[]](0,0,0,0)); $w.Write([uint16]1); $w.Write([uint16]32); $w.Write([uint32]$png.Length); $w.Write([uint32]22); $w.Write($png); $w.Close()
}
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /optimize+ /platform:anycpu /out:dist\ShuddhoLipi.exe /win32icon:app.ico /win32manifest:app.manifest /resource:app.ico,app.ico /resource:data\words.txt,words.txt /resource:data\autocorrect.txt,autocorrect.txt /resource:data\guide.txt,guide.txt src\Ansi.cs src\Phonetic.cs src\Words.cs src\AvroWords.cs src\Native.cs src\WordGuard.cs src\Typer.cs src\Ui.cs
if ($LASTEXITCODE) { throw 'Build failed' }
Get-Item dist\ShuddhoLipi.exe | Select-Object Name, Length
