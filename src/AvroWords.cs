using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace ShuddhoLipi
{
    /// <summary>Copies the word list of an Avro installed on this PC, when the user asks for it.
    /// Read-only access through the SQLite that ships in Windows. Nothing from Avro is included in this app.</summary>
    static class AvroWords
    {
        [DllImport("winsqlite3.dll")] static extern int sqlite3_open_v2(byte[] file, out IntPtr db, int flags, IntPtr vfs);
        [DllImport("winsqlite3.dll")] static extern int sqlite3_close(IntPtr db);
        [DllImport("winsqlite3.dll")] static extern int sqlite3_prepare_v2(IntPtr db, byte[] sql, int n, out IntPtr st, IntPtr tail);
        [DllImport("winsqlite3.dll")] static extern int sqlite3_step(IntPtr st);
        [DllImport("winsqlite3.dll")] static extern int sqlite3_finalize(IntPtr st);
        [DllImport("winsqlite3.dll")] static extern IntPtr sqlite3_column_text(IntPtr st, int c);
        [DllImport("winsqlite3.dll")] static extern int sqlite3_column_bytes(IntPtr st, int c);

        static string Db { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), @"Avro Keyboard\Database.db3"); } }
        public static bool Available { get { return File.Exists(Db); } }

        static List<string> Query(IntPtr db, string sql)
        {
            IntPtr st; List<string> r = new List<string>();
            if (sqlite3_prepare_v2(db, Encoding.UTF8.GetBytes(sql + "\0"), -1, out st, IntPtr.Zero) != 0) throw new IOException("Avro database could not be read");
            while (sqlite3_step(st) == 100)
            {
                IntPtr p = sqlite3_column_text(st, 0); byte[] b = new byte[p == IntPtr.Zero ? 0 : sqlite3_column_bytes(st, 0)];
                if (b.Length > 0) { Marshal.Copy(p, b, 0, b.Length); r.Add(Encoding.UTF8.GetString(b)); }
            }
            sqlite3_finalize(st);
            return r;
        }

        public static int Import(string target)
        {
            IntPtr db; List<string> words = new List<string>();
            if (sqlite3_open_v2(Encoding.UTF8.GetBytes(Db + "\0"), out db, 1, IntPtr.Zero) != 0) throw new IOException("Avro database could not be opened");
            try { foreach (string t in Query(db, "select name from sqlite_master where type='table' and sql like '%Words%'")) words.AddRange(Query(db, "select Words from \"" + t.Replace("\"", "\"\"") + "\"")); }
            finally { sqlite3_close(db); }
            File.WriteAllLines(target, words.ToArray(), new UTF8Encoding(false));
            return Words.LoadBig(target);
        }
    }
}
