# Draws one word for each distinct conjunct in a converted word list.
param($S)
Add-Type -AssemblyName System.Drawing
$seen=New-Object 'Collections.Generic.HashSet[string]'; $pick=New-Object Collections.Generic.List[string]; $h=[char]0x9CD
$rx=New-Object Text.RegularExpressions.Regex ("(?:[\u0995-\u09B9\u09DC\u09DD\u09DF]"+$h+")+[\u0995-\u09B9\u09DC\u09DD\u09DF]"),'Compiled'
foreach($l in [IO.File]::ReadAllLines("$S\avro.tsv",[Text.Encoding]::UTF8)){ if($l.Length -gt 26){continue}; $new=$false; foreach($x in $rx.Matches($l)){ if($seen.Add($x.Value)){ $new=$true } }; if($new){ $pick.Add($l) } }
"distinct conjuncts $($seen.Count), words $($pick.Count)"
$b=New-Object Drawing.Bitmap 1560,1400; $g=[Drawing.Graphics]::FromImage($b); $g.Clear([Drawing.Color]::White); $g.TextRenderingHint='AntiAliasGridFit'; $f=New-Object Drawing.Font 'SutonnyMJ',16; $u=New-Object Drawing.Font 'Nirmala UI',8
for($i=0;$i -lt $pick.Count -and $i -lt 416;$i++){ $c=$pick[$i].Split("`t"); $x=($i%16)*97+3; $y=[math]::Floor($i/16)*53+2; $g.DrawString($c[0],$u,[Drawing.Brushes]::Blue,$x,$y); $g.DrawString($c[1],$f,[Drawing.Brushes]::Black,$x,$y+15) }
$b.Save("$S\cl.png")
