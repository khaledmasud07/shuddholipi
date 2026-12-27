# Starts a copy from several kinds of folder and lists the windows it shows.
param($Exe)
[Console]::OutputEncoding=[Text.Encoding]::UTF8
Add-Type @'
using System;using System.Text;using System.Runtime.InteropServices;
public class V{ delegate bool P(IntPtr h,IntPtr l); [DllImport("user32.dll")] static extern bool EnumWindows(P p,IntPtr l); [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
[DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr h,StringBuilder s,int n); [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint p);
public static string List(int pid){ string r=""; EnumWindows((h,l)=>{uint p;GetWindowThreadProcessId(h,out p); if(p==pid&&IsWindowVisible(h)){var q=new StringBuilder(200);GetWindowText(h,q,200);r+="["+q+"] ";} return true;},IntPtr.Zero); return r;}}
'@
function Try-Start($name,$path){ $i=New-Object Diagnostics.ProcessStartInfo $path; $i.UseShellExecute=$false; $p=[Diagnostics.Process]::Start($i); Start-Sleep 4; $p.Refresh()
 if($p.HasExited){"$name : EXITED code $($p.ExitCode)"}else{"$name : running, windows $([V]::List($p.Id))"; $p.Kill()} }
$d=Join-Path $env:TEMP ('sl start '+[guid]::NewGuid().ToString('N').Substring(0,6)); New-Item -ItemType Directory $d | Out-Null; $c="$d\ShuddhoLipi.exe"; Copy-Item $Exe $c
Try-Start 'normal folder' $c
Remove-Item "$d\settings.ini" -ErrorAction SilentlyContinue
Try-Start 'network path' ('\\localhost\'+$c.Substring(0,1)+'$'+$c.Substring(2))
Remove-Item "$d\settings.ini" -ErrorAction SilentlyContinue
$me=[Security.Principal.WindowsIdentity]::GetCurrent().Name
icacls $d /deny "${me}:(WD,AD)" | Out-Null
Try-Start 'read-only folder' $c
icacls $d /remove:d $me | Out-Null
Remove-Item $d -Recurse -Force
