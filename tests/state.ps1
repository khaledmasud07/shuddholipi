# Shows the language state of running copies; -Restore turns Bangla off in a copy that a test switched on.
param([switch]$Restore)
[Console]::OutputEncoding=[Text.Encoding]::UTF8
Add-Type @'
using System;using System.Text;using System.Runtime.InteropServices;
public class W{ delegate bool P(IntPtr h,IntPtr l);
[DllImport("user32.dll")] static extern bool EnumWindows(P p,IntPtr l); [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr h,P p,IntPtr l);
[DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr h,StringBuilder s,int n); [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint p);
[DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h,uint m,IntPtr w,IntPtr l);
public static IntPtr Bar; public static string Lang(uint pid){ string r="?"; EnumWindows((h,l)=>{uint p;GetWindowThreadProcessId(h,out p); if(p==pid)EnumChildWindows(h,(c,m)=>{var q=new StringBuilder(99);GetWindowText(c,q,99);var t=q.ToString(); if(t=="English"||t=="\u09AC\u09BE\u0982\u09B2\u09BE"){r=t;Bar=h;} return true;},IntPtr.Zero); return true;},IntPtr.Zero); return r;}}
'@
foreach($p in Get-Process ShuddhoLipi -ErrorAction SilentlyContinue){ $l=[W]::Lang($p.Id); "$($p.Id) $l started $($p.StartTime) $(Split-Path (Split-Path $p.Path) -Leaf)"
 if($Restore -and $l -ne 'English' -and $l -ne '?'){ [void][W]::PostMessage([W]::Bar,0x312,[IntPtr]1,[IntPtr]0); Start-Sleep 1; "now $([W]::Lang($p.Id))" } }
