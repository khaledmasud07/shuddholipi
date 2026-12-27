# Finds a way to end a word in Word without its AutoCorrect touching SutonnyMJ codes. No app needed.
$ErrorActionPreference='Stop'
[Console]::OutputEncoding=[Text.Encoding]::UTF8
Add-Type @'
using System; using System.Runtime.InteropServices; using System.Text; using System.Threading;
public class K {
 [StructLayout(LayoutKind.Sequential)] struct KI{public ushort vk,scan;public uint fl,t;public IntPtr e;}
 [StructLayout(LayoutKind.Explicit,Size=40)] struct IN{[FieldOffset(0)]public uint type;[FieldOffset(8)]public KI k;}
 [DllImport("user32.dll")] static extern uint SendInput(uint n,IN[] i,int s);
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow(); [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h,StringBuilder s,int n);
 [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
 static void One(ushort vk,ushort sc,uint f){ var a=new IN[2]; for(int j=0;j<2;j++){a[j].type=1;a[j].k.vk=vk;a[j].k.scan=sc;a[j].k.fl=f|(uint)(j*2);} SendInput(2,a,40); Thread.Sleep(15);}
 public static void Nudge(){One(0xE8,0,0);}
 public static void Text(string t){ var s=new StringBuilder(99); GetClassName(GetForegroundWindow(),s,99); if(s.ToString()!="OpusApp") throw new Exception("Word not in front");
  foreach(char c in t){ if(c=='<')One(0x25,0,1); else if(c=='>')One(0x27,0,1); else if(c=='#')One(8,0x0E,0); else if(c=='\n')One(13,0x1C,0); else One(0,c,4);} } }
'@
$w=New-Object -ComObject Word.Application
try { $w.Visible=$true; $d=$w.Documents.Add(); $w.Selection.Font.Name='SutonnyMJ'
 [K]::Nudge(); $w.Activate(); [void][K]::SetForegroundWindow([IntPtr]$d.ActiveWindow.Hwnd); Start-Sleep 1
 $x=[string][char]0xB6
 foreach($word in 'GKv',"v${x}i",'wbj','Abv','GLb','GUvi'){
  $last=$word.Substring($word.Length-1)
  foreach($m in @('plain',"$word "),@('leftright',"$word<> "),@('inside',"$word# <$last>")){
   $s=$d.Content.End-1; [K]::Text($m[1]+"bb`n"); Start-Sleep -Milliseconds 150; $g=([string]$d.Range($s,$d.Content.End-1).Text).Trim()
   "{0,-6} {1,-10} {2} {3}" -f $word,$m[0],$g,$(if($g -ceq "$word bb"){'ok'}else{'CHANGED'}) } }
} catch {"ABORT $_"} finally { try{$d.Close([ref]0)}catch{}; $w.Quit([ref]0) }
