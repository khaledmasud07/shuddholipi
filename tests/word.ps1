# Types into a new, unsaved Word document with the app running. Word settings are only read, never changed.
$ErrorActionPreference='Stop'
[Console]::OutputEncoding=[Text.Encoding]::UTF8
Set-Location $PSScriptRoot
Add-Type @'
using System; using System.Runtime.InteropServices; using System.Text; using System.Threading;
public class K {
 [DllImport("user32.dll")] static extern void keybd_event(byte v,byte s,uint f,UIntPtr e);
 [DllImport("user32.dll")] static extern short VkKeyScan(char c);
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h,StringBuilder s,int n);
 [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
 public static bool Word(){ var s=new StringBuilder(99); GetClassName(GetForegroundWindow(),s,99); return s.ToString()=="OpusApp"; }
 static void D(byte v){keybd_event(v,0,0,UIntPtr.Zero);}
 static void U(byte v){keybd_event(v,0,2,UIntPtr.Zero);}
 public static void Nudge(){D(0xE8);U(0xE8);}
 public static void Toggle(){ if(!Word()) throw new Exception("Word is not in front"); D(0x77);U(0x77);Thread.Sleep(1500);}
 public static void Type(string t){ foreach(char c in t){ if(!Word()) throw new Exception("Word lost focus");
  if(c=='\u2193'){D(0x28);U(0x28);Thread.Sleep(25);continue;}
  short k=VkKeyScan(c); bool sh=(k&0x100)!=0; if(sh)D(0x10); D((byte)k);U((byte)k); if(sh)U(0x10); Thread.Sleep(25);} Thread.Sleep(300);} }
'@
$ansi=[Reflection.Assembly]::LoadFrom("$PWD\ShuddhoLipi.exe").GetType('ShuddhoLipi.Ansi')
Set-Content settings.ini "Key=F8`r`nInstance=test`r`nWelcomed=1"
$p=Start-Process "$PWD\ShuddhoLipi.exe" -PassThru
$w=New-Object -ComObject Word.Application
try {
  $w.Visible=$true; $d=$w.Documents.Add(); $w.Selection.Font.Name='SutonnyMJ'; $w.Selection.Font.Size=20
  $a=$w.AutoCorrect
  "Word autocorrect: two-caps=$($a.CorrectInitialCaps) sentence-caps=$($a.CorrectSentenceCaps) replace=$($a.ReplaceText) smart-quotes=$($w.Options.AutoFormatAsYouTypeReplaceQuotes)"
  Start-Sleep 2; [K]::Nudge(); $w.Activate(); [void][K]::SetForegroundWindow([IntPtr]$d.ActiveWindow.Hwnd); Start-Sleep 1
  [K]::Toggle()
  foreach($c in 'sokal eTar','ekaTTor swakkhor','ami banglay likhi.',('lokkhi'+[char]0x2193),'tottwo dwondwo ahwan','gronthagar mrritzu mongol prothom','biggan ebong projukti','(ami) "tumi"','ki? kintu ki? likhi. ami','uporjukto bishoyer prekkhite janano jacche je,','mohaporicalok, prathomik shikkha odhidoptor','kormokorrta o kormocari. (sutro: 1.5 onucched)','projukti projojZ tottwabodhan sakkhatkar','prottYyon potro, swakkhor o tarikh: 26.12.2026'){
    $s=$d.Content.End-1; [K]::Type($c+' '); $g=[string]$d.Range($s,$d.Content.End-1).Text
    "{0} => {1} => {2}" -f $c,$g,$ansi.GetMethod('ToUnicode').Invoke($null,@($g)) }
  [K]::Toggle(); "after switching back: two-caps=$($a.CorrectInitialCaps) sentence-caps=$($a.CorrectSentenceCaps) replace=$($a.ReplaceText)"
  "font in document: $($d.Content.Font.Name)"
} catch { "ABORT $_" } finally { try{$d.Close([ref]0)}catch{}; $w.Quit([ref]0); Stop-Process -Id $p.Id }
