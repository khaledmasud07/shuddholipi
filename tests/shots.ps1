# Draws the app's windows to images, off screen.
Add-Type -AssemblyName System.Windows.Forms,System.Drawing
$out=$args[0]; $root=Split-Path $PSScriptRoot; $exe="$root\dist\ShuddhoLipi.exe"
$asm=[Reflection.Assembly]::LoadFrom($exe); $fl=[Reflection.BindingFlags]'Instance,NonPublic,Public'
$asm.GetType('ShuddhoLipi.Words').GetMethod('Load').Invoke($null,@("$out\"))
$ic=[Drawing.Icon]::ExtractAssociatedIcon($exe)
$i=0
foreach($n in 'Converter','MyWords','Guide'){
  $t=$asm.GetType("ShuddhoLipi.$n"); $f=$t.GetConstructors($fl)[0].Invoke(@($ic))
  $f.StartPosition='Manual'; $f.Location=New-Object Drawing.Point -3000,-3000; $f.ShowInTaskbar=$false; $f.Show()
  if($n -eq 'Converter'){
    $t.GetField('uni',$fl).GetValue($f).Text=([IO.File]::ReadAllLines("$root\data\words.txt",[Text.Encoding]::UTF8)[0..45] -join ' ')
    [void]$t.GetMethod('ToAnsi',$fl).Invoke($f,@()) }
  [Windows.Forms.Application]::DoEvents()
  $b=New-Object Drawing.Bitmap $f.Width,$f.Height; $f.DrawToBitmap($b,(New-Object Drawing.Rectangle 0,0,$f.Width,$f.Height)); $b.Save("$out\ui$i.png"); $i++; $f.Close() }
