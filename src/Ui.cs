using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("ShuddhoLipi - Bangla phonetic keyboard")]
[assembly: AssemblyProduct("ShuddhoLipi")]
[assembly: AssemblyDescription("Bangla phonetic keyboard for SutonnyMJ and Unicode")]
[assembly: AssemblyCompany("ShuddhoLipi")]
[assembly: AssemblyCopyright("Bangla typing tool. No network access. Typed text is not stored.")]
[assembly: AssemblyVersion("1.2.0.0")]
[assembly: AssemblyFileVersion("1.2.0.0")]

namespace ShuddhoLipi
{
    static class Program
    {
        public static readonly string Dir = AppDomain.CurrentDomain.BaseDirectory;
        [STAThread]
        static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate(object o, ThreadExceptionEventArgs e) { Report(e.Exception); };
            try { Start(); } catch (Exception e) { Report(e); }
        }

        /// <summary>Never close silently: show the problem and leave a copy in the temp folder.</summary>
        static void Report(Exception e)
        {
            string file = Path.Combine(Path.GetTempPath(), "ShuddhoLipi-error.txt");
            try { File.WriteAllText(file, "ShuddhoLipi 1.2, " + Environment.OSVersion + ", .NET " + Environment.Version + "\r\n" + e, Encoding.UTF8); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            MessageBox.Show("অ্যাপে সমস্যা হয়েছে:\n\n" + e.GetType().Name + ": " + e.Message + "\n\nবিস্তারিত: " + file, "শুদ্ধলিপি", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>ExtractAssociatedIcon rejects network paths, so fall back to the standard icon.</summary>
        public static Icon AppIcon()
        {
            using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("app.ico"))
                try { return new Icon(s); } catch (ArgumentException) { return SystemIcons.Application; } catch (System.ComponentModel.Win32Exception) { return SystemIcons.Application; }
        }

        static void Start()
        {
            Ini.Load();
            bool first;
            using (Mutex m = new Mutex(true, "ShuddhoLipi.SingleInstance" + Ini.Get("Instance", ""), out first))
            {
                if (!first) { MessageBox.Show("শুদ্ধলিপি আগে থেকেই চলছে।", "শুদ্ধলিপি"); return; }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Words.Load(Dir);
                Application.Run(new Bar());
            }
        }
    }

    static class Ini
    {
        static readonly Dictionary<string, string> v = new Dictionary<string, string>();   // also used from WordGuard's worker thread
        static string FileName { get { return Path.Combine(Program.Dir, "settings.ini"); } }
        public static void Load()
        {
            try { foreach (string l in File.ReadAllLines(FileName)) { int i = l.IndexOf('='); if (i > 0) v[l.Substring(0, i)] = l.Substring(i + 1); } }
            catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
        public static string Get(string k, string d) { string x; lock (v) return v.TryGetValue(k, out x) ? x : d; }
        public static bool Is(string k, bool d) { return Get(k, d ? "1" : "0") == "1"; }
        public static void Set(string k, string x)
        {
            lock (v)
            {
                v[k] = x;
            List<string> l = new List<string>();
            foreach (KeyValuePair<string, string> p in v) l.Add(p.Key + "=" + p.Value);
            try { File.WriteAllLines(FileName, l.ToArray()); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            }
        }
        public static void Set(string k, bool x) { Set(k, x ? "1" : "0"); }
    }

    /// <summary>A window that never takes the keyboard focus away from the document.</summary>
    class Floating : Form
    {
        public Floating() { FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; StartPosition = FormStartPosition.Manual; TopMost = true; DoubleBuffered = true; }
        protected override bool ShowWithoutActivation { get { return true; } }
        protected override CreateParams CreateParams { get { CreateParams p = base.CreateParams; p.ExStyle |= 0x08000000 | 0x80 | 0x8; return p; } }
    }

    class Bar : Floating
    {
        static readonly Color Green = Color.FromArgb(0, 106, 78), Red = Color.FromArgb(200, 40, 50);
        readonly Typer typer = new Typer();
        readonly Hints hints;
        readonly NotifyIcon tray = new NotifyIcon();
        readonly ContextMenuStrip menu = new ContextMenuStrip();
        readonly ToolTip tip = new ToolTip();
        Label lang, mode;
        string hotName = "";
        Converter conv; MyWords mine;

        public Bar()
        {
            Text = "শুদ্ধলিপি"; BackColor = Color.White; Icon = Program.AppIcon();
            AutoScaleMode = AutoScaleMode.None;
            using (Graphics g = CreateGraphics())
            {
                float s = g.DpiX / 96f; int x = 0, h = (int)(30 * s);
                Label grip = Cell("⠿", ref x, (int)(20 * s), h, Color.Gray); grip.Cursor = Cursors.SizeAll;
                grip.MouseDown += delegate { Native.ReleaseCapture(); Native.SendMessage(Handle, 0xA1, new IntPtr(2), IntPtr.Zero); Ini.Set("X", Left.ToString()); Ini.Set("Y", Top.ToString()); };
                lang = Cell("", ref x, (int)(74 * s), h, Color.White); lang.Font = new Font("Nirmala UI", 10, FontStyle.Bold); lang.Click += delegate { Toggle(); };
                mode = Cell("", ref x, (int)(92 * s), h, Color.Black); mode.Click += delegate { SetAnsi(!typer.AnsiOut); };
                Label c = Cell("⇄", ref x, (int)(32 * s), h, Color.Black); c.Click += delegate { OpenConverter(); }; tip.SetToolTip(c, "কনভার্টার ও লেখার উইন্ডো");
                Label m = Cell("☰", ref x, (int)(32 * s), h, Color.Black); m.Click += delegate { Native.SetForegroundWindow(Handle); menu.Show(m, new Point(0, h)); }; tip.SetToolTip(m, "মেনু");
                ClientSize = new Size(x, h);
            }
            Rectangle wa = Screen.PrimaryScreen.WorkingArea; int px, py;
            if (!int.TryParse(Ini.Get("X", ""), out px) || !int.TryParse(Ini.Get("Y", ""), out py) || !OnScreen(px, py)) { px = wa.Right - Width - 160; py = wa.Top + 4; }
            Location = new Point(px, py);

            typer.AnsiOut = Ini.Is("Ansi", true); typer.Suggest = Ini.Is("Suggest", true); typer.Preview = Ini.Is("Preview", false); typer.AutoFix = Ini.Is("AutoFix", true);
            hints = new Hints(typer);
            typer.Changed += delegate { BeginInvoke(new Action(hints.Sync)); };
            typer.WindowChanged += delegate { if (WordGuard.Wanted) WordGuard.Refresh(); };
            System.Windows.Forms.Timer late = new System.Windows.Forms.Timer(); late.Interval = 4000;
            late.Tick += delegate { if (!WordGuard.Wanted && WordGuard.Pending) WordGuard.Refresh(); };      // Word was closed when we switched back
            late.Start();
            BuildMenu();
            tray.Icon = Icon; tray.ContextMenuStrip = menu; tray.Visible = true;
            tray.MouseClick += delegate(object o, MouseEventArgs e) { if (e.Button == MouseButtons.Left) Toggle(); };
            FormClosed += delegate { typer.Dispose(); WordGuard.Set(false); if (WordGuard.Pending) WordGuard.Apply(); Native.UnregisterHotKey(Handle, 1); tray.Visible = false; tray.Dispose(); };
            Sync();
        }

        static bool OnScreen(int x, int y) { foreach (Screen s in Screen.AllScreens) if (s.WorkingArea.Contains(x + 20, y + 10)) return true; return false; }

        Label Cell(string t, ref int x, int w, int h, Color fore)
        {
            Label l = new Label(); l.Text = t; l.SetBounds(x, 0, w, h); l.TextAlign = ContentAlignment.MiddleCenter; l.ForeColor = fore;
            l.Font = new Font("Segoe UI", 9.5f); l.Cursor = Cursors.Hand; Controls.Add(l); x += w; return l;
        }

        static readonly string[] HotKeys = { "F12", "Ctrl+F12", "F11", "F10", "F9", "F8" };
        bool TryHot(string name)
        {
            bool ctrl = name.StartsWith("Ctrl+"); int f;
            if (!int.TryParse(name.Substring(ctrl ? 6 : 1), out f) || f < 1 || f > 12) return false;
            Native.UnregisterHotKey(Handle, 1);
            if (!Native.RegisterHotKey(Handle, 1, 0x4000u | (ctrl ? 2u : 0u), (uint)(0x6F + f))) return false;
            hotName = name; return true;
        }
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            hotName = "";
            if (!TryHot(Ini.Get("Key", "F12")) && !TryHot("F12")) TryHot("Ctrl+F12");
        }
        void ChooseHot(string name)
        {
            string old = hotName;
            if (TryHot(name)) Ini.Set("Key", name);
            else { hotName = ""; if (old != "") TryHot(old); MessageBox.Show(name + " অন্য একটি প্রোগ্রাম ব্যবহার করছে। আরেকটি বাছুন।", "শুদ্ধলিপি"); }
            Sync();
        }
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e); Sync();
            if (!Ini.Is("Welcomed", false)) { Ini.Set("Welcomed", true); OpenConverter(); }     // something clearly visible on the first start
            string want = Ini.Get("Key", "F12");
            if (hotName != want) tray.ShowBalloonTip(6000, "শুদ্ধলিপি", want + " অন্য একটি প্রোগ্রাম ব্যবহার করছে। " + (hotName == "" ? "টপ বারে ক্লিক করে ভাষা বদলান।" : "ভাষা বদলাতে " + hotName + " চাপুন, অথবা মেনু থেকে অন্য কী বাছুন।"), ToolTipIcon.Info);
        }
        protected override void WndProc(ref Message m) { if (m.Msg == 0x312) Toggle(); base.WndProc(ref m); }
        protected override void OnPaint(PaintEventArgs e) { base.OnPaint(e); e.Graphics.DrawRectangle(Pens.Silver, 0, 0, Width - 1, Height - 1); }

        void Toggle()
        {
            if (Ini.Is("NoHook", false)) { typer.Stop(); OpenConverter(); }
            else if (typer.On) typer.Stop();
            else if (!typer.Start()) MessageBox.Show("এই পিসিতে সরাসরি টাইপ করা আটকানো আছে।\nকনভার্টার উইন্ডোতে লিখে কপি-পেস্ট করুন।", "শুদ্ধলিপি");
            Sync();
        }
        void SetAnsi(bool a) { typer.Reset(); typer.AnsiOut = a; Ini.Set("Ansi", a); Sync(); }

        void Sync()
        {
            WordGuard.Set(typer.On && typer.AnsiOut && Ini.Is("WordGuard", true));
            lang.Text = typer.On ? "বাংলা" : "English"; lang.BackColor = typer.On ? Green : Color.DimGray;
            mode.Text = typer.AnsiOut ? "SutonnyMJ" : "Unicode";
            tip.SetToolTip(lang, "ভাষা বদলান" + (hotName == "" ? "" : " (" + hotName + ")"));
            tip.SetToolTip(mode, typer.AnsiOut ? "ANSI: ডকুমেন্টে SutonnyMJ ফন্ট দিন। ক্লিক করলে ইউনিকোড" : "ক্লিক করলে SutonnyMJ (ANSI)");
            tray.Text = "শুদ্ধলিপি: " + (typer.On ? "বাংলা" : "English");
        }

        void Item(string t, EventHandler h) { menu.Items.Add(t, null, h); }
        void Check(string t, Func<bool> get, Action<bool> set)
        {
            ToolStripMenuItem i = new ToolStripMenuItem(t);
            i.Click += delegate { set(!get()); };
            menu.Opening += delegate { i.Checked = get(); };
            menu.Items.Add(i);
        }
        void BuildMenu()
        {
            menu.Font = new Font("Nirmala UI", 9.5f);
            Check("বাংলা লেখা চালু", delegate { return typer.On; }, delegate { Toggle(); });
            Check("SutonnyMJ (ANSI) এ লেখা", delegate { return typer.AnsiOut; }, delegate(bool b) { SetAnsi(b); });
            Check("শব্দের সাজেশন", delegate { return typer.Suggest; }, delegate(bool b) { typer.Suggest = b; Ini.Set("Suggest", b); });
            Check("ভুল বানান নিজে ঠিক হবে (Backspace চাপলে আগেরটা ফেরে)", delegate { return typer.AutoFix; }, delegate(bool b) { typer.AutoFix = b; Ini.Set("AutoFix", b); });
            Check("স্পেস চাপলে শব্দ বসবে (কোনো অ্যাপে সমস্যা হলে)", delegate { return typer.Preview; }, delegate(bool b) { typer.Reset(); typer.Preview = b; Ini.Set("Preview", b); });
            Check("বাংলা লেখার সময় Word-এর AutoCorrect থামবে", delegate { return Ini.Is("WordGuard", true); }, delegate(bool b) { Ini.Set("WordGuard", b); Sync(); });
            Check("শুধু লেখার উইন্ডো (কীবোর্ড হুক ছাড়া)", delegate { return Ini.Is("NoHook", false); }, delegate(bool b) { typer.Stop(); Ini.Set("NoHook", b); Sync(); if (b) OpenConverter(); });
            ToolStripMenuItem keys = new ToolStripMenuItem("ভাষা বদলানোর কী");
            foreach (string k in HotKeys)
            {
                string name = k; ToolStripMenuItem i = new ToolStripMenuItem(name);
                i.Click += delegate { ChooseHot(name); };
                menu.Opening += delegate { i.Checked = name == hotName; };
                keys.DropDownItems.Add(i);
            }
            menu.Items.Add(keys);
            menu.Items.Add(new ToolStripSeparator());
            Item("কনভার্টার ও লেখার উইন্ডো", delegate { OpenConverter(); });
            Item("আমার শব্দতালিকা", delegate { if (mine == null || mine.IsDisposed) mine = new MyWords(Icon); mine.Show(); mine.Activate(); });
            ToolStripMenuItem big = new ToolStripMenuItem("এই পিসির Avro থেকে শব্দভাণ্ডার নিন");
            big.Click += delegate
            {
                try { int n = AvroWords.Import(Path.Combine(Program.Dir, Words.BigFile)); MessageBox.Show(n.ToString("N0") + "টি শব্দ যোগ হয়েছে।", "শুদ্ধলিপি"); }
                catch (Exception e) { MessageBox.Show("শব্দ নেওয়া যায়নি: " + e.Message, "শুদ্ধলিপি"); }
            };
            big.Visible = AvroWords.Available; menu.Items.Add(big);
            Item("লেখার নিয়ম", delegate { new Guide(Icon).Show(); });
            menu.Items.Add(new ToolStripSeparator());
            Item("বন্ধ করুন", delegate { Close(); });
        }
        void OpenConverter() { if (conv == null || conv.IsDisposed) conv = new Converter(Icon); conv.Show(); conv.Activate(); }
    }

    /// <summary>Small list under the text cursor: what was typed and the choices.</summary>
    class Hints : Floating
    {
        readonly Typer t;
        readonly Font big = new Font("Nirmala UI", 12), small = new Font("Segoe UI", 8.5f);
        public Hints(Typer typer) { t = typer; BackColor = Color.White; }
        protected override CreateParams CreateParams { get { CreateParams p = base.CreateParams; p.ExStyle |= 0x20; return p; } }

        public void Sync()
        {
            if (t.Buffer == "" || t.Options.Count == 0 || (t.Options.Count < 2 && !t.Preview)) { if (Visible) Hide(); return; }
            int w = 120, h = small.Height + 6;
            foreach (string s in t.Options) { w = Math.Max(w, TextRenderer.MeasureText(s, big).Width + 24); h += big.Height + 2; }
            w = Math.Max(w, TextRenderer.MeasureText(t.Buffer + "   ↑↓", small).Width + 16);
            Point p = Caret(); Rectangle a = Screen.FromPoint(p).WorkingArea;
            if (p.X + w > a.Right) p.X = a.Right - w;
            if (p.Y + h > a.Bottom) p.Y -= h + 34;
            if (!Visible) Show();
            Native.SetWindowPos(Handle, new IntPtr(-1), p.X, p.Y, w, h + 4, 0x10);
            Invalidate();
        }
        static Point Caret()
        {
            uint pid; IntPtr f = Native.GetForegroundWindow();
            Native.GUITHREADINFO g = new Native.GUITHREADINFO(); g.size = Marshal.SizeOf(g);
            if (Native.GetGUIThreadInfo(Native.GetWindowThreadProcessId(f, out pid), ref g) && g.caret != IntPtr.Zero && g.rc.b > g.rc.t)
            {
                Native.POINT q = new Native.POINT(); q.x = g.rc.l; q.y = g.rc.b; Native.ClientToScreen(g.caret, ref q);
                return new Point(q.x, q.y + 6);
            }
            Rectangle a = Screen.FromHandle(f).WorkingArea;           // the app does not report its cursor
            return new Point(a.Left + a.Width / 2 - 80, a.Bottom - 10);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(Pens.Gray, 0, 0, Width - 1, Height - 1);
            TextRenderer.DrawText(e.Graphics, t.Buffer + (t.Options.Count > 1 ? "   ↑↓" : ""), small, new Point(5, 3), Color.Gray);
            int y = small.Height + 6;
            for (int i = 0; i < t.Options.Count; i++)
            {
                if (i == t.Choice) using (Brush b = new SolidBrush(Color.FromArgb(214, 236, 228))) e.Graphics.FillRectangle(b, 1, y, Width - 2, big.Height + 2);
                TextRenderer.DrawText(e.Graphics, t.Options[i], big, new Point(6, y), Color.Black);
                y += big.Height + 2;
            }
        }
    }

    /// <summary>Text box that types Bangla phonetically by itself, without any keyboard hook.</summary>
    class PhoneticBox : TextBox
    {
        public bool Phonetic = true;
        string buf = ""; int from, len;
        public PhoneticBox() { Font = new Font("Nirmala UI", 13); }
        protected override void OnMouseDown(MouseEventArgs e) { buf = ""; base.OnMouseDown(e); }
        protected override void OnLostFocus(EventArgs e) { buf = ""; base.OnLostFocus(e); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.A) { SelectAll(); e.SuppressKeyPress = true; }
            Keys k = e.KeyCode;
            if (e.Control || (k >= Keys.PageUp && k <= Keys.Down) || k == Keys.Delete || k == Keys.Enter) buf = "";
            base.OnKeyDown(e);
        }
        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            if (Phonetic && !ReadOnly)
            {
                char c = e.KeyChar;
                if (c > ' ' && c < 127) { if (buf == "") { from = SelectionStart; len = SelectionLength; } buf += c; Put(); e.Handled = true; }
                else if (c == '\b' && buf != "") { buf = buf.Substring(0, buf.Length - 1); Put(); e.Handled = true; }
                else buf = "";
            }
            base.OnKeyPress(e);
        }
        void Put()
        {
            string s = buf == "" ? "" : Words.Compose(buf, false)[0];
            Select(from, len); SelectedText = s; len = s.Length; Select(from + len, 0);
        }
    }

    class Converter : Form
    {
        readonly PhoneticBox uni = new PhoneticBox();
        readonly TextBox ansi = new TextBox();
        string madeFrom, made;
        public Converter(Icon icon)
        {
            Text = "শুদ্ধলিপি: কনভার্টার ও লেখার উইন্ডো"; Icon = icon; Font = new Font("Nirmala UI", 9.5f); ClientSize = new Size(820, 560); StartPosition = FormStartPosition.CenterScreen; MinimumSize = new Size(640, 420);
            TableLayoutPanel t = new TableLayoutPanel(); t.Dock = DockStyle.Fill; t.Padding = new Padding(8); t.ColumnCount = 1; t.RowCount = 5;
            t.RowStyles.Add(new RowStyle(SizeType.AutoSize)); t.RowStyles.Add(new RowStyle(SizeType.Percent, 50)); t.RowStyles.Add(new RowStyle(SizeType.AutoSize)); t.RowStyles.Add(new RowStyle(SizeType.Percent, 50)); t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(t);
            foreach (TextBox b in new TextBox[] { uni, ansi }) { b.Multiline = true; b.Dock = DockStyle.Fill; b.ScrollBars = ScrollBars.Vertical; b.MaxLength = 0; b.AcceptsReturn = true; }
            ansi.Font = new Font("SutonnyMJ", 17);
            ansi.KeyDown += delegate(object o, KeyEventArgs e) { if (e.Control && e.KeyCode == Keys.A) { ansi.SelectAll(); e.SuppressKeyPress = true; } };

            CheckBox live = new CheckBox(); live.Text = "ইংরেজি অক্ষরে বাংলা লিখব (ami → আমি)"; live.Checked = true; live.AutoSize = true;
            live.CheckedChanged += delegate { uni.Phonetic = live.Checked; };
            FlowLayoutPanel top = Row(); Label l1 = new Label(); l1.Text = "ইউনিকোড"; l1.AutoSize = true; l1.Margin = new Padding(3, 5, 20, 3); top.Controls.Add(l1); top.Controls.Add(live);
            FlowLayoutPanel mid = Row();
            Btn(mid, "↓ বিজয়ে নিন", delegate { ToAnsi(); });
            Btn(mid, "↑ ইউনিকোডে নিন", delegate { uni.Text = Ansi.ToUnicode(ansi.Text); });
            Btn(mid, "ভাঙা ইউনিকোড ঠিক করুন", delegate { uni.Text = Ansi.FixUnicode(uni.Text); });
            Btn(mid, "ভাঙা বিজয় ঠিক করুন", delegate { ansi.Text = Ansi.FixAnsi(ansi.Text); });
            Btn(mid, "সব মুছুন", delegate { uni.Clear(); ansi.Clear(); });
            FlowLayoutPanel end = Row();
            Btn(end, "SutonnyMJ কপি (Word-এ ফন্টসহ বসবে)", delegate { CopyAnsi(); });
            Btn(end, "ইউনিকোড কপি", delegate { if (uni.Text != "") Clipboard.SetText(uni.Text); });
            if (ansi.Font.Name != "SutonnyMJ") { Label w = new Label(); w.Text = "এই পিসিতে SutonnyMJ ফন্ট নেই"; w.ForeColor = Color.Firebrick; w.AutoSize = true; w.Margin = new Padding(12, 9, 3, 3); end.Controls.Add(w); }
            t.Controls.Add(top); t.Controls.Add(uni); t.Controls.Add(mid); t.Controls.Add(ansi); t.Controls.Add(end);
            uni.TextChanged += delegate { if (uni.Focused) ToAnsi(); };
        }
        static FlowLayoutPanel Row() { FlowLayoutPanel f = new FlowLayoutPanel(); f.AutoSize = true; f.Dock = DockStyle.Fill; return f; }
        static void Btn(Control p, string t, EventHandler h) { Button b = new Button(); b.Text = t; b.AutoSize = true; b.Click += h; p.Controls.Add(b); }
        void ToAnsi() { madeFrom = uni.Text; ansi.Text = Ansi.FromUnicode(uni.Text); made = ansi.Text; }

        void CopyAnsi()
        {
            if (ansi.Text == "") return;
            DataObject d = new DataObject();
            d.SetData(DataFormats.UnicodeText, ansi.Text);
            d.SetData(DataFormats.Rtf, Rtf(ansi.Text == made ? madeFrom : null, ansi.Text));
            Clipboard.SetDataObject(d, true);
        }
        /// <summary>English words keep a Latin font; everything else is SutonnyMJ.</summary>
        public static string Rtf(string unicode, string ansiText)
        {
            StringBuilder b = new StringBuilder(@"{\rtf1\ansi\ansicpg1252{\fonttbl{\f0\fnil SutonnyMJ;}{\f1\froman Times New Roman;}}\fs28 ");
            if (unicode == null) Run(b, 0, ansiText);
            else foreach (Match m in Regex.Matches(unicode, @"[A-Za-z]+|[^A-Za-z]+")) { bool en = m.Value[0] < 128 && char.IsLetter(m.Value[0]); Run(b, en ? 1 : 0, en ? m.Value : Ansi.FromUnicode(m.Value)); }
            return b.Append("}").ToString();
        }
        static void Run(StringBuilder b, int font, string s)
        {
            b.Append(@"{\f" + font + " ");
            foreach (byte x in Encoding.GetEncoding(1252).GetBytes(s.Replace("\r\n", "\n")))
                if (x == 10) b.Append("\\par\n"); else if (x == 9) b.Append(@"\tab ");
                else if (x >= 128 || x == '\\' || x == '{' || x == '}') b.Append("\\'" + x.ToString("x2")); else b.Append((char)x);
            b.Append("}");
        }
    }

    class MyWords : Form
    {
        readonly ListView list = new ListView(); readonly TextBox roman = new TextBox(); readonly PhoneticBox bangla = new PhoneticBox();
        public MyWords(Icon icon)
        {
            Text = "আমার শব্দতালিকা"; Icon = icon; Font = new Font("Nirmala UI", 10); ClientSize = new Size(480, 420); StartPosition = FormStartPosition.CenterScreen;
            Label h = new Label(); h.Text = "বামে যা টাইপ করবেন, ডানে যা লেখা হবে। কঠিন যুক্তবর্ণ জোড়া দিতে মাঝে ,, দিন (k,,m → ক্ম)।"; h.Dock = DockStyle.Top; h.Height = 48; h.Padding = new Padding(6);
            FlowLayoutPanel f = new FlowLayoutPanel(); f.Dock = DockStyle.Top; f.AutoSize = true;
            roman.Width = 130; bangla.Width = 160; bangla.Font = Font;
            Button add = new Button(); add.Text = "যোগ করুন"; add.AutoSize = true; Button del = new Button(); del.Text = "মুছুন"; del.AutoSize = true;
            f.Controls.Add(roman); f.Controls.Add(bangla); f.Controls.Add(add); f.Controls.Add(del);
            list.View = View.Details; list.FullRowSelect = true; list.Dock = DockStyle.Fill; list.Columns.Add("টাইপ", 180); list.Columns.Add("লেখা হবে", 240);
            Controls.Add(list); Controls.Add(f); Controls.Add(h); AcceptButton = add;
            add.Click += delegate
            {
                string r = roman.Text.Trim(), b = bangla.Text.Trim();
                if (r == "" || b == "" || r.IndexOf('=') >= 0 || r.IndexOf(' ') >= 0) return;
                Save(delegate { Words.SetUser(r, b); }); roman.Clear(); bangla.Clear(); roman.Focus(); Fill();
            };
            del.Click += delegate { foreach (ListViewItem i in list.SelectedItems) { string r = i.Text; Save(delegate { Words.RemoveUser(r); }); } Fill(); };
            Fill();
        }
        static void Save(Action a)
        {
            try { a(); }
            catch (UnauthorizedAccessException) { MessageBox.Show("এই ফোল্ডারে সেভ করার অনুমতি নেই। অ্যাপটি Documents বা Desktop-এ রাখুন।", "শুদ্ধলিপি"); }
            catch (IOException e) { MessageBox.Show(e.Message, "শুদ্ধলিপি"); }
        }
        void Fill() { list.Items.Clear(); foreach (KeyValuePair<string, string> p in Words.User) list.Items.Add(new ListViewItem(new string[] { p.Key, p.Value })); }
    }

    class Guide : Form
    {
        public Guide(Icon icon)
        {
            Text = "লেখার নিয়ম"; Icon = icon; ClientSize = new Size(600, 560); StartPosition = FormStartPosition.CenterScreen;
            TextBox t = new TextBox(); t.Multiline = true; t.ReadOnly = true; t.Dock = DockStyle.Fill; t.ScrollBars = ScrollBars.Vertical; t.Font = new Font("Nirmala UI", 11); t.BackColor = Color.White;
            using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("guide.txt")) using (StreamReader r = new StreamReader(s, Encoding.UTF8)) t.Text = r.ReadToEnd().Replace("\r", "").Replace("\n", "\r\n");
            t.Select(0, 0); Controls.Add(t);
        }
    }
}
