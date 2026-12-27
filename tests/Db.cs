// Reads an SQLite file with the copy of SQLite that ships in Windows (read-only).
using System; using System.IO; using System.Runtime.InteropServices; using System.Text;
static class Db {
 [DllImport("winsqlite3.dll")] static extern int sqlite3_open_v2(byte[] f, out IntPtr db, int flags, IntPtr v);
 [DllImport("winsqlite3.dll")] static extern int sqlite3_prepare_v2(IntPtr db, byte[] q, int n, out IntPtr st, IntPtr t);
 [DllImport("winsqlite3.dll")] static extern int sqlite3_step(IntPtr st);
 [DllImport("winsqlite3.dll")] static extern int sqlite3_column_count(IntPtr st);
 [DllImport("winsqlite3.dll")] static extern IntPtr sqlite3_column_text(IntPtr st, int c);
 static byte[] Z(string s){ return Encoding.UTF8.GetBytes(s+"\0"); }
 static string S(IntPtr p){ if(p==IntPtr.Zero) return ""; int n=0; while(Marshal.ReadByte(p,n)!=0) n++; byte[] b=new byte[n]; Marshal.Copy(p,b,0,n); return Encoding.UTF8.GetString(b); }
 static int Main(string[] a){ IntPtr db,st; if(sqlite3_open_v2(Z(a[0]),out db,1,IntPtr.Zero)!=0) return 1; if(sqlite3_prepare_v2(db,Z(a[1]),-1,out st,IntPtr.Zero)!=0) return 2;
  using(StreamWriter w=new StreamWriter(Console.OpenStandardOutput(),new UTF8Encoding(false))) while(sqlite3_step(st)==100){ int n=sqlite3_column_count(st); for(int i=0;i<n;i++) w.Write((i>0?"\t":"")+S(sqlite3_column_text(st,i))); w.Write("\n"); } return 0; } }
