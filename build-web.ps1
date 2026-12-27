# Builds dist\ShuddhoLipi-web.html from the same tables and word lists as the exe.
$ErrorActionPreference='Stop'; Set-Location $PSScriptRoot
Add-Type @'
using System; using System.Collections; using System.Collections.Generic; using System.Text;
public static class J {
 static string Q(object o){ if(o==null) return "null"; var b=new StringBuilder("\""); foreach(char c in o.ToString()) if(c=='"'||c=='\\') b.Append('\\').Append(c); else if(c<' '||c=='<'||c=='\u200c'||c=='\u200d') b.Append("\\u"+((int)c).ToString("x4")); else b.Append(c); return b.Append('"').ToString(); }
 public static string Map(IDictionary d){ var l=new List<string>(); foreach(DictionaryEntry e in d) l.Add(Q(e.Key)+":"+Q(e.Value)); return "{"+string.Join(",",l.ToArray())+"}"; }
 public static string List(string[] a){ var l=new List<string>(); foreach(string s in a) l.Add(Q(s)); return "["+string.Join(",",l.ToArray())+"]"; } }
'@
$asm=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes("$PWD\dist\ShuddhoLipi.exe")); $fl=[Reflection.BindingFlags]'Static,NonPublic,Public'
[void]$asm.GetType('ShuddhoLipi.Ansi').GetMethod('FromUnicode').Invoke($null,@('x')); [void]$asm.GetType('ShuddhoLipi.Phonetic').GetMethod('Parse').Invoke($null,@('x'))
function Table($type,$field){ [J]::Map($asm.GetType("ShuddhoLipi.$type").GetField($field,$fl).GetValue($null)) }
$auto=New-Object Collections.Hashtable ([StringComparer]::Ordinal)
foreach($l in [IO.File]::ReadAllLines("$PWD\data\autocorrect.txt")){ $i=$l.IndexOf('='); if($i -gt 0){ $auto[$l.Substring(0,$i).Trim()]=$l.Substring($i+1).Trim() } }
$words=[string[]]([IO.File]::ReadAllText("$PWD\data\words.txt") -split '\s+' | Where-Object { $_ })
$data="{single:$(Table Ansi Single),conj:$(Table Ansi Conj),half:$(Table Ansi Half),rev:$(Table Ansi Rev),map:$(Table Phonetic Map),auto:$([J]::Map($auto)),words:$([J]::List($words))}"
$html=[IO.File]::ReadAllText("$PWD\web\template.html").Replace('/*DATA*/null',$data)
[IO.File]::WriteAllText("$PWD\dist\ShuddhoLipi-web.html",$html,(New-Object Text.UTF8Encoding $false)); "web file: $($html.Length) chars, $($words.Count) words"
