// Types real key presses into a text box while ShuddhoLipi is running and checks what arrives.
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using ShuddhoLipi;
static class E2E
{
    [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint f, UIntPtr e);
    [DllImport("user32.dll")] static extern short VkKeyScan(char c);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    static Form f; static TextBox t; static int bad, n;
    static void Wait(int ms) { DateTime e = DateTime.Now.AddMilliseconds(ms); while (DateTime.Now < e) { Application.DoEvents(); Thread.Sleep(2); } }
    static void Vk(byte v) { if (GetForegroundWindow() != f.Handle) throw new Exception("lost focus"); keybd_event(v, 0, 0, UIntPtr.Zero); keybd_event(v, 0, 2, UIntPtr.Zero); Wait(12); }
    static void Type(string s)
    {
        foreach (char c in s)
        {
            if (c == '\b') { Vk(8); continue; } if (c == '\u2193') { Vk(0x28); continue; } if (c == '\n') { Vk(13); continue; }
            short k = VkKeyScan(c); bool sh = (k & 0x100) != 0;
            if (sh) keybd_event(0x10, 0, 0, UIntPtr.Zero);
            Vk((byte)(k & 255));
            if (sh) keybd_event(0x10, 0, 2, UIntPtr.Zero);
        }
        Wait(60);
    }
    static void Toggle() { if (GetForegroundWindow() != f.Handle) throw new Exception("lost focus"); keybd_event(0x77, 0, 0, UIntPtr.Zero); keybd_event(0x77, 0, 2, UIntPtr.Zero); Wait(300); }
    static void Check(string keys, string expect)
    {
        t.Clear(); Type(keys); n++;
        bool ok = t.Text == expect; if (!ok) bad++;
        Console.WriteLine((ok ? "ok   " : "FAIL ") + keys.Replace("\b", "<BS>").Replace("\n", "<CR>") + " -> " + Ansi.ToUnicode(t.Text).Replace("\r\n", "<CR>") + (ok ? "" : "   got [" + t.Text + "] want [" + expect + "]"));
    }
    [STAThread]
    static int Main(string[] a)
    {
        Console.OutputEncoding = new UTF8Encoding(false);
        Process p = Process.Start(a[0]);
        Thread dog = new Thread(delegate() { Thread.Sleep(40000); Console.WriteLine("TIMEOUT"); try { p.Kill(); } catch { } Environment.Exit(99); }); dog.IsBackground = true; dog.Start();
        p.WaitForInputIdle(); Thread.Sleep(1500);
        try
        {
            f = new Form(); f.Text = "ShuddhoLipi test"; f.ClientSize = new Size(700, 200); f.TopMost = true; t = new TextBox(); t.Multiline = true; t.Dock = DockStyle.Fill; t.Font = new Font("SutonnyMJ", 24); f.Controls.Add(t);
            f.Show(); keybd_event(0xE8, 0, 0, UIntPtr.Zero); keybd_event(0xE8, 0, 2, UIntPtr.Zero); SetForegroundWindow(f.Handle); f.Activate(); t.Focus(); Wait(500);
            Check("ami", "ami");
            Toggle();
            Func<string, string> A = Ansi.FromUnicode;
            Check("ami banglay likhi ", A("আমি বাংলায় লিখি "));
            Check("korrm sUrrzo ", A("কর্ম সূর্য "));
            Check("lokkhi\u2193 ", A("লক্ষ্মী "));
            Check("sukkho\u2193 ", A("সূক্ষ্ম "));
            Check("tottwo sottweo dwondwo ", A("তত্ত্ব সত্ত্বেও দ্বন্দ্ব "));
            Check("ruk,,miNI khoR,,go ", A("রুক্মিণী খড়্গ "));
            Check("ahwan oshru dhrubo ", A("আহ্বান অশ্রু ধ্রুব "));
            Check("amix\b\bi ", A("আমি "));
            Check("ko\b\b\b", "");
            Check("1.5 1,500. ", A("১.৫ ১,৫০০। "));
            Check("(ami) \"tumi\"? ", A("(আমি) “তুমি”? "));
            Check("ami\ntumi ", A("আমি") + "\r\n" + A("তুমি "));
            Check("account rab ", A("অ্যাকাউন্ট র‍্যাব "));
            Check("projukti ", A("প্রযুক্তি "));
            Check("projukti \b", A("প্রজুক্তি "));
            Check("shikkhok protishthan, songshlishto ", A("শিক্ষক প্রতিষ্ঠান, সংশ্লিষ্ট "));
            Check("uporjukto kormokorrta ekhonO ", A("উপর্যুক্ত কর্মকর্তা এখনো "));
            Check("bishesh karone ", A("বিশেষ কারণে "));
            t.Clear(); Type("bishw"); 
            Toggle();
            Check("office", "office");
        }
        catch (Exception e) { Console.WriteLine("ABORT " + e.Message); bad++; }
        finally { try { p.Kill(); } catch { } }
        Console.WriteLine(n + " checks, " + bad + " failed");
        return bad;
    }
}
