using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ShuddhoLipi
{
    /// <summary>Turns key presses into Bangla in the active window.
    /// The keyboard hook exists only while Bangla typing is switched on.
    /// Keys are held for the current word only and are never written anywhere.</summary>
    class Typer : IDisposable
    {
        static readonly IntPtr Mine = new IntPtr(0x534C4950);
        public bool AnsiOut = true, Suggest = true, Preview = false, AutoFix = true;
        public string Buffer = "";
        public List<string> Options = new List<string>();
        public int Choice;
        public event Action Changed;
        public event Action WindowChanged;

        IntPtr hook; Native.HookProc proc;
        string undo, undoTo;          // last automatic correction and the spelling it replaced
        string shown = "";
        uint eatenPass;               // modifier we re-sent: its real key-up must go through
        IntPtr window, focus;
        readonly HashSet<uint> eaten = new HashSet<uint>();
        readonly uint pid = (uint)Process.GetCurrentProcess().Id;

        public bool On { get { return hook != IntPtr.Zero; } }

        public bool Start()
        {
            if (On) return true;
            Reset(); eaten.Clear();
            proc = Hook;
            hook = Native.SetWindowsHookEx(13, proc, Native.GetModuleHandle(null), 0);
            return On;
        }
        public void Stop() { if (On) { Native.UnhookWindowsHookEx(hook); hook = IntPtr.Zero; } Reset(); }
        public void Dispose() { Stop(); }

        public void Reset()
        {
            undo = undoTo = null;
            bool had = Buffer != "";
            Buffer = ""; shown = ""; Options.Clear(); Choice = 0;
            if (had && Changed != null) Changed();
        }

        IntPtr Hook(int code, IntPtr w, IntPtr l)
        {
            if (code == 0)
            {
                Native.KBDLL k = (Native.KBDLL)Marshal.PtrToStructure(l, typeof(Native.KBDLL));
                int m = w.ToInt32();
                bool down = m == 0x100 || m == 0x104;
                if (k.extra != Mine)
                {
                    if (down) { if (Down(k.vk)) { if (eatenPass == k.vk) eatenPass = 0; else eaten.Add(k.vk); return new IntPtr(1); } eaten.Remove(k.vk); }
                    else if (eaten.Remove(k.vk)) return new IntPtr(1);
                }
            }
            return Native.CallNextHookEx(hook, code, w, l);
        }

        static bool Held(int vk) { return (Native.GetAsyncKeyState(vk) & 0x8000) != 0; }

        bool Down(uint vk)
        {
            if (vk == 0x10 || vk == 0xA0 || vk == 0xA1 || vk == 0x14) return false;            // shift, caps

            // a click or another window/field means a new word
            bool clicked = (Native.GetAsyncKeyState(1) & 1) != 0 | (Native.GetAsyncKeyState(2) & 1) != 0;
            IntPtr fw = Native.GetForegroundWindow(); uint owner;
            uint tid = Native.GetWindowThreadProcessId(fw, out owner);
            if (owner == pid) return false;
            Native.GUITHREADINFO g = new Native.GUITHREADINFO(); g.size = Marshal.SizeOf(g);
            Native.GetGUIThreadInfo(tid, ref g);
            if (clicked || fw != window || g.focus != focus) { Reset(); if (fw != window && WindowChanged != null) WindowChanged(); window = fw; focus = g.focus; }

            if (vk == 0x11 || vk == 0x12 || (vk >= 0xA2 && vk <= 0xA5) || vk == 0x5B || vk == 0x5C)
            {
                if (!Preview || Buffer == "") { Reset(); return false; }
                Finish();                                        // place the word first, then press the modifier
                uint ext = vk == 0xA3 || vk == 0xA5 || vk >= 0x5B && vk <= 0x5C ? 1u : 0u;
                Native.SendInput(1, new Native.INPUT[] { Key((ushort)vk, 0, ext) }, Marshal.SizeOf(typeof(Native.INPUT)));
                eatenPass = vk; return true;
            }
            if (Held(0x11) || Held(0x12) || Held(0x5B) || Held(0x5C)) { Reset(); return false; }

            string was = undo, back = undoTo; undo = undoTo = null;
            if (vk == 0x08 && Buffer == "" && was != null) { Send(was.Length + 1, back + " "); return true; }   // Backspace takes the correction back

            char c = ToChar(vk, Held(0x10), (Native.GetKeyState(0x14) & 1) != 0);
            if (c == ' ')
            {
                if (Buffer == "") return false;
                Correct(); string f = undo, t = undoTo;
                Finish(); Send(0, " "); undo = f; undoTo = t; return true;
            }
            if (c != '\0') { Buffer += c; Refresh(0); return true; }
            if (Buffer == "") return false;
            if (vk == 0x08) { Buffer = Buffer.Substring(0, Buffer.Length - 1); Refresh(0); return true; }
            if ((vk == 0x28 || vk == 0x26) && Options.Count > 1)
            {
                Refresh((Choice + (vk == 0x28 ? 1 : Options.Count - 1)) % Options.Count); return true;
            }
            if (Preview) { Finish(); SendKey((ushort)vk); return true; }
            Reset();
            return false;
        }

        void Correct()
        {
            if (!AutoFix || Choice != 0 || Options.Count == 0) return;
            string x = Words.AutoFix(Buffer);
            if (x == null || x == Options[0]) return;
            string old = Encode(Options[0]), now = Encode(x);
            if (Preview) Options[0] = x;
            else
            {
                int same = 0;
                while (same < now.Length && same < shown.Length && now[same] == shown[same]) same++;
                Send(shown.Length - same, now.Substring(same)); shown = now;
            }
            undo = now; undoTo = old;
        }

        void Finish()
        {
            if (Preview && Options.Count > 0) Send(0, Encode(Options[Choice]));
            Reset();
        }

        string Encode(string u)
        {
            if (!AnsiOut) return u;
            // curly quotes at their SutonnyMJ codes; Word would turn straight ones into a different letter
            char[] c = u.ToCharArray();
            for (int i = 0; i < c.Length; i++)
            {
                bool open = i == 0 || "([{“‘".IndexOf(c[i - 1]) >= 0;
                if (c[i] == '"') c[i] = open ? '“' : '”';
                else if (c[i] == '\'') c[i] = open ? '‘' : '’';
            }
            return Ansi.FromUnicode(new string(c));
        }

        void Refresh(int choice)
        {
            if (Buffer == "") Options = new List<string>(); else if (choice == 0) Options = Words.Compose(Buffer, Suggest);
            Choice = Math.Min(choice, Math.Max(0, Options.Count - 1));
            string now = Options.Count == 0 ? "" : Encode(Options[Choice]);
            if (!Preview)
            {
                int same = 0;
                while (same < now.Length && same < shown.Length && now[same] == shown[same]) same++;
                Send(shown.Length - same, now.Substring(same));
                shown = now;
            }
            if (Changed != null) Changed();
        }

        static char ToChar(uint vk, bool shift, bool caps)
        {
            if (vk >= 0x41 && vk <= 0x5A) return (char)(shift != caps ? vk : vk + 32);
            if (vk >= 0x30 && vk <= 0x39) return shift ? ")!@#$%^&*("[(int)vk - 0x30] : (char)vk;
            if (vk >= 0x60 && vk <= 0x69) return (char)('0' + vk - 0x60);
            switch (vk)
            {
                case 0x20: return ' ';
                case 0x6A: return '*'; case 0x6B: return '+'; case 0x6D: return '-'; case 0x6E: return '.'; case 0x6F: return '/';
                case 0xBA: return shift ? ':' : ';'; case 0xBB: return shift ? '+' : '='; case 0xBC: return shift ? '<' : ',';
                case 0xBD: return shift ? '_' : '-'; case 0xBE: return shift ? '>' : '.'; case 0xBF: return shift ? '?' : '/';
                case 0xC0: return shift ? '~' : '`'; case 0xDB: return shift ? '{' : '['; case 0xDC: return shift ? '|' : '\\';
                case 0xDD: return shift ? '}' : ']'; case 0xDE: return shift ? '"' : '\'';
            }
            return '\0';
        }

        static Native.INPUT Key(ushort vk, ushort scan, uint flags)
        {
            Native.INPUT i = new Native.INPUT(); i.type = 1;
            i.u.ki.vk = vk; i.u.ki.scan = scan; i.u.ki.flags = flags; i.u.ki.extra = Mine;
            return i;
        }
        static void Send(int backs, string text)
        {
            List<Native.INPUT> q = new List<Native.INPUT>();
            for (int i = 0; i < backs; i++) { q.Add(Key(8, 0x0E, 0)); q.Add(Key(8, 0x0E, 2)); }
            foreach (char c in text) { q.Add(Key(0, c, 4)); q.Add(Key(0, c, 6)); }
            if (q.Count > 0) Native.SendInput((uint)q.Count, q.ToArray(), Marshal.SizeOf(typeof(Native.INPUT)));
        }
        static void SendKey(ushort vk)
        {
            uint ext = vk >= 0x21 && vk <= 0x2E ? 1u : 0u;
            Native.INPUT[] q = new Native.INPUT[] { Key(vk, 0, ext), Key(vk, 0, ext | 2) };
            Native.SendInput(2, q, Marshal.SizeOf(typeof(Native.INPUT)));
        }
    }
}
