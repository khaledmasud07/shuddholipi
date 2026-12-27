using System;
using System.Collections.Generic;
using System.Text;

namespace ShuddhoLipi
{
    /// <summary>Unicode Bangla &lt;-&gt; SutonnyMJ (Bijoy ANSI) conversion.
    /// Glyph codes were chosen by drawing the real SutonnyMJ font.</summary>
    public static class Ansi
    {
        const char H = '\u09CD';      // hasanta
        const char ZWJ = '\u200D', ZWNJ = '\u200C';
        const string Kars = "ািীুূৃেৈোৌ";
        // letters whose lower half is a straight stem; the others are round
        const string Stem = "খঘণথধনপবময়যলষসগশ";

        static readonly Dictionary<char, string> Single = new Dictionary<char, string>();
        static readonly Dictionary<string, string> Conj = new Dictionary<string, string>();
        static readonly Dictionary<char, string> Half = new Dictionary<char, string>();
        static readonly Dictionary<string, string> Rev = new Dictionary<string, string>();
        static int revMax = 1;

        static Ansi()
        {
            string letters = "অ=A ই=B ঈ=C উ=D ঊ=E ঋ=F এ=G ঐ=H ও=I ঔ=J ক=K খ=L গ=M ঘ=N ঙ=O চ=P ছ=Q জ=R ঝ=S ঞ=T " +
                "ট=U ঠ=V ড=W ঢ=X ণ=Y ত=Z থ=_ দ=` ধ=a ন=b প=c ফ=d ব=e ভ=f ম=g য=h র=i ল=j শ=k ষ=l স=m হ=n " +
                "\u09DC=o \u09DD=p \u09DF=q ৎ=r ং=s ঃ=t ঁ=u ০=0 ১=1 ২=2 ৩=3 ৪=4 ৫=5 ৬=6 ৭=7 ৮=8 ৯=9 ।=| ॥=\\ ৳=$";
            foreach (string p in letters.Split(' ')) { Single[p[0]] = p.Substring(2); Rev[p.Substring(2)] = p.Substring(0, 1); }

            string conj = "ক্ক=° ক্ট=± ক্ষ্ম=² ক্ত=³ ক্ম=´ ক্র=µ ক্ষ=¶ ক্স=· গ্গ=¹ গ্দ=º গ্ধ=» ঙ্ক=¼ ঙ্গ=½ জ্জ=¾ জ্ঝ=À জ্ঞ=Á " +
                "ঞ্চ=Â ঞ্ছ=Ã ঞ্জ=Ä ঞ্ঝ=Å ট্ট=Æ ড্ড=Ç ণ্ট=È ণ্ঠ=É ণ্ড=Ð ত্ত=Ë ত্থ=Ì ত্র=Î দ্দ=Ï দ্ধ=× দ্ব=Ø দ্ম=Ù " +
                "ন্ঠ=Ú ন্ড=Û ন্ধ=Ü ন্স=Ý প্ট=Þ প্ত=ß প্প=à প্স=á ব্জ=â ব্দ=ã ব্ধ=ä ভ্র=å ম্ফ=ç ল্ক=é ল্গ=ê ল্ট=ë ল্ড=ì " +
                "ল্প=í ল্ফ=î শ্চ=ð শ্ছ=ñ ষ্ণ=ò ষ্ট=ó ষ্ঠ=ô ষ্ফ=õ স্খ=ö স্ট=÷ স্ফ=ù হ্ন=ý হ্ম=þ " +
                "ক্ষ্ণ=¶è ন্ত=šÍ স্ত=¯Í ন্ত্র=š¿ স্ত্র=¯¿ ন্থ=š’ স্থ=¯’ ন্ট=›U ন্দ=›` ন্দ্ব=›Ø ন্ব=š^ ন্ন=bœ ন্ম=b¥ " +
                "ম্প=¤ú ম্ভ=¤¢ ম্ভ্র=¤£ ম্ব=¤^ ম্ম=¤§ ম্ন=¤œ ম্ল=¤ø স্ক=¯‹ স্ক্র=¯Œ স্প=¯ú স্ব=¯^ স্ম=¯§ স্ন=¯œ স্ল=¯ø স্স=¯m " +
                "ষ্ক=®‹ ষ্ক্র=®Œ ষ্প=®ú ষ্ম=®§ দ্ভ=™¢ দ্ভ্র=™£ দ্গ=˜M দ্ঘ=˜N চ্চ=”P চ্ছ=”Q চ্ঞ=”T " +
                "ঙ্খ=•L ঙ্ঘ=•N ঙ্ক্ষ=•¶ ঙ্ম=•g হ্ণ=nœ হ্ব=n¡ ণ্ণ=Yœ";
            foreach (string p in conj.Split(' '))
            {
                int i = p.IndexOf('=');
                Conj[p.Substring(0, i)] = p.Substring(i + 1);
                Rev[p.Substring(i + 1)] = p.Substring(0, i);
            }

            foreach (string p in "স=¯ ষ=® ন=š ম=¤ দ=˜ চ=” ঙ=•".Split(' ')) { Half[p[0]] = p.Substring(2); Rev[p.Substring(2)] = p[0] + "্"; }

            // codes only needed when reading; several shapes share one meaning
            string rev = "›=ন্ ™=দ্ ‹=্ক Œ=্ক্র œ=্ন è=্ন ¡=্ব ¦=্ব ^=্ব Ÿ=্ব ¢=্ভ £=্ভ্র ¥=্ম §=্ম ¨=্য Ö=্র ª=্র «=্র ¬=্ল ø=্ল ú=্প Í=্ত " +
                "ÿ=ক্ষ &=্ v=া w=ি x=ী y=ু z=ু ~=ূ ‚=ূ ƒ=ূ „=ৃ …=ৃ æ=ু Ê=ু †=ে ‡=ে ˆ=ৈ ‰=ৈ Š=ৗ " +
                "¸=গু ï=শু û=হু ü=হৃ ¿=্ত্র š—=ন্ত ¯—=স্ত š‘=ন্তু ¯‘=স্তু Ò=“ Ó=” Ô=‘ Õ=’ Ñ=—";
            foreach (string p in rev.Split(' ')) { int i = p.IndexOf('='); Rev[p.Substring(0, i)] = p.Substring(i + 1); }
            Rev["nœ"] = "হ্ণ";
            foreach (string k in Rev.Keys) revMax = Math.Max(revMax, k.Length);
        }

        public static bool IsCons(char c) { return (c >= 'ক' && c <= 'হ') || c == '\u09DC' || c == '\u09DD' || c == '\u09DF' || c == 'ৎ'; }
        public static bool IsBangla(char c) { return c >= '\u0980' && c <= '\u09FF'; }

        /// <summary>One spelling for each letter, whichever way it was encoded.</summary>
        public static string Normalize(string s)
        {
            return s.Replace("\u09A1\u09BC", "\u09DC").Replace("\u09A2\u09BC", "\u09DD").Replace("\u09AF\u09BC", "\u09DF")
                    .Replace("\u09AC\u09BC", "র").Replace("\u09C7\u09BE", "ো").Replace("\u09C7\u09D7", "ৌ").Replace("অা", "আ")
                    .Replace("র" + ZWNJ + H, "র" + ZWJ + H);
        }

        // ---------------------------------------------------------------- Unicode -> ANSI
        public static string FromUnicode(string text)
        {
            string s = Normalize(text);
            StringBuilder o = new StringBuilder();
            int i = 0;
            while (i < s.Length)
            {
                char c = s[i];
                if (c == 'র' && i + 2 < s.Length && s[i + 1] == H && s[i + 2] == 'ঋ') { o.Append("F©"); i += 3; continue; }   // নৈর্ঋত
                if (!IsCons(c) || c == 'ৎ') { Other(s, ref i, o); continue; }

                bool reph = false;
                if (c == 'র' && i + 2 < s.Length && s[i + 1] == H && IsCons(s[i + 2]) && s[i + 2] != 'ৎ') { reph = true; i += 2; }

                List<char> cl = new List<char>();
                cl.Add(s[i++]);
                bool dangling = false;
                while (i < s.Length)
                {
                    int j = i;
                    if (s[j] == ZWJ && j + 1 < s.Length && s[j + 1] == H) j++;       // র‍্য
                    if (s[j] != H) break;
                    int k = j + 1;
                    if (k < s.Length && s[k] == ZWJ) k++;
                    if (k < s.Length && IsCons(s[k]) && s[k] != 'ৎ') { cl.Add(s[k]); i = k + 1; }
                    else { dangling = true; i = k; if (i < s.Length && s[i] == ZWNJ) i++; break; }
                }
                char kar = '\0';
                if (!dangling && i < s.Length && Kars.IndexOf(s[i]) >= 0) kar = s[i++];
                Syllable(cl, kar, reph, dangling, o);
            }
            return o.ToString();
        }

        static void Other(string s, ref int i, StringBuilder o)
        {
            char c = s[i++];
            char prev = o.Length > 0 ? o[o.Length - 1] : '\0';
            string v;
            if (c == 'আ') o.Append("Av");
            else if (Single.TryGetValue(c, out v)) o.Append(v);
            else if (c == ZWJ || c == ZWNJ) { }
            else if (c == H && i < s.Length && s[i] == 'য') { o.Append('¨'); i++; }   // অ্যা
            else if (c == H) o.Append('&');
            else if (Kars.IndexOf(c) >= 0) o.Append(LooseKar(c));
            else if (c == '\u09D7') o.Append('Š');
            else if (c == '“') o.Append(prev == 'i' || prev == 'ª' || prev == '«' || prev == 'Ö' ? '“' : 'Ò');
            else if (c == '”') o.Append(i < s.Length && IsBangla(s[i]) ? '”' : 'Ó');
            else if (c == '‘') o.Append(prev == 'š' || prev == '¯' ? '‘' : 'Ô');
            else if (c == '’') o.Append(prev == 'š' || prev == '¯' ? '’' : 'Õ');
            else if (c == '—') o.Append(prev == 'š' || prev == '¯' ? '—' : 'Ñ');
            else if (c == '–') o.Append('Ñ');
            else o.Append(c);
        }

        static string LooseKar(char c)
        {
            switch (c)
            {
                case 'া': return "v"; case 'ি': return "w"; case 'ী': return "x"; case 'ু': return "z"; case 'ূ': return "‚";
                case 'ৃ': return "…"; case 'ে': return "‡"; case 'ৈ': return "‰"; case 'ো': return "‡v"; default: return "‡Š";
            }
        }

        static bool AtWordStart(StringBuilder o)
        {
            if (o.Length == 0) return true;
            char p = o[o.Length - 1];
            return char.IsWhiteSpace(p) || "([{-/\"'ÒÔÑ".IndexOf(p) >= 0;
        }

        static void Syllable(List<char> cl, char kar, bool reph, bool dangling, StringBuilder o)
        {
            bool start = AtWordStart(o);
            if (kar == 'ি') o.Append('w');
            else if (kar == 'ে' || kar == 'ো' || kar == 'ৌ') o.Append(start ? '†' : '‡');
            else if (kar == 'ৈ') o.Append(start ? 'ˆ' : '‰');

            char last = cl[cl.Count - 1];
            string key = Join(cl);
            bool single = cl.Count == 1;
            bool ra = !single && last == 'র';
            string body = null;
            bool karDone = false;
            if (kar == 'ু')
            {
                karDone = true;
                if (key == "গ") body = "¸"; else if (key == "শ") body = "ï"; else if (key == "হ") body = "û";
                else if (key == "ন্ত") body = "š‘"; else if (key == "স্ত") body = "¯‘";
                else if (key == "র") body = "iæ"; else if (ra) body = Body(cl) + "æ";
                else karDone = false;
            }
            else if (kar == 'ৃ' && key == "হ") { body = "ü"; karDone = true; }
            else if (kar == 'ূ' && (key == "র" || ra)) { body = Body(cl) + "ƒ"; karDone = true; }
            if (body == null) body = Body(cl);
            o.Append(body);

            if (!karDone)
            {
                bool stem = single && Stem.IndexOf(last) >= 0;
                if (kar == 'ু') o.Append(stem ? 'y' : 'z');
                else if (kar == 'ূ') o.Append(stem ? '~' : '‚');
                else if (kar == 'ৃ') o.Append(stem ? '„' : '…');
            }
            if (reph) o.Append('©');
            if (kar == 'া' || kar == 'ো') o.Append('v');
            else if (kar == 'ী') o.Append('x');
            else if (kar == 'ৌ') o.Append('Š');
            if (dangling) o.Append('&');
        }

        static string Join(List<char> cl)
        {
            StringBuilder b = new StringBuilder();
            for (int i = 0; i < cl.Count; i++) { if (i > 0) b.Append(H); b.Append(cl[i]); }
            return b.ToString();
        }

        static string Body(List<char> cl)
        {
            string v;
            if (cl.Count == 1) return Single[cl[0]];
            if (Conj.TryGetValue(Join(cl), out v)) return v;
            char last = cl[cl.Count - 1];
            char before = cl[cl.Count - 2];
            List<char> rest = cl.GetRange(0, cl.Count - 1);
            bool stem = Stem.IndexOf(before) >= 0;
            switch (last)
            {
                case 'য': return Body(rest) + "¨";
                case 'র': return Body(rest) + (stem ? "Ö" : "ª");
                case 'ব': return Body(rest) + (rest.Count == 1 && (before == 'ধ' || before == 'ব') ? "Ÿ" : rest.Count == 1 && stem ? "¦" : "¡");
                case 'ম': return Body(rest) + "¥";
                case 'ন': return Body(rest) + "œ";
                case 'ণ': return Body(rest) + "è";
                case 'ল': return Body(rest) + ("পলশমষ".IndexOf(before) >= 0 ? "ø" : "¬");
            }
            List<char> tail = cl.GetRange(1, cl.Count - 1);
            if (Half.TryGetValue(cl[0], out v)) return v + Body(tail);
            // no joined shape in the font: join the longest known part, show hasanta for the rest
            for (int n = cl.Count - 1; n >= 2; n--)
                if (Conj.TryGetValue(Join(cl.GetRange(0, n)), out v)) return v + "&" + Body(cl.GetRange(n, cl.Count - n));
            return Single[cl[0]] + "&" + Body(tail);
        }

        // ---------------------------------------------------------------- ANSI -> Unicode
        public static string ToUnicode(string a)
        {
            StringBuilder o = new StringBuilder();
            string pre = "", cl = "", kar = "", sign = "";
            bool reph = false;
            int i = 0;
            Action flush = delegate
            {
                string k = kar;
                if (pre == "ে" && k == "া") k = "ো"; else if (pre == "ে" && k == "ৗ") k = "ৌ"; else k = pre + k;
                if (reph) o.Append("র্");
                // র followed by য-ফলা with no reph glyph is the র‍্যা form
                o.Append(cl.StartsWith("র্য") ? "র" + ZWJ + cl.Substring(1) : cl);
                if (cl.EndsWith("্") && k.Length == 0) o.Append(i < a.Length && !char.IsWhiteSpace(a[i]) ? ZWNJ.ToString() : "");
                o.Append(k); o.Append(sign);
                pre = cl = kar = sign = ""; reph = false;
            };
            while (i < a.Length)
            {
                char c = a[i];
                char p = i > 0 ? a[i - 1] : '\0';
                string v = null; int n = 1;
                bool afterRa = p == 'i' || p == 'ª' || p == '«' || p == 'Ö' || p == 'å' || p == 'Î' || p == 'µ';
                if (c == '©') { if (cl != "") reph = true; else if (o.Length > 0 && o[o.Length - 1] == 'ঋ') o.Insert(o.Length - 1, "র্"); i++; continue; }
                if (c == 'Ê' && !afterRa) v = "ণ্ড";            // other converters use this code for ণ্ড
                else if (c == '“') v = afterRa ? "ু" : "“";
                else if (c == '”' && !(i + 1 < a.Length && (char.IsLetter(a[i + 1]) || "‡†¨".IndexOf(a[i + 1]) >= 0))) v = "”";
                else
                {
                    for (n = Math.Min(revMax, a.Length - i); n >= 1; n--)
                        if (Rev.TryGetValue(a.Substring(i, n), out v)) break;
                    if (v == null) { n = 1; v = c.ToString(); }
                }
                i += n;
                if (v == "ে" || v == "ি" || v == "ৈ")
                {
                    if (!(cl.EndsWith("্") && kar == "")) { i -= n; flush(); i += n; }
                    pre = v; continue;
                }
                if (v == "া" || v == "ী" || v == "ৗ" || v == "ু" || v == "ূ" || v == "ৃ")
                {
                    if (cl == "" && v == "া" && o.Length > 0 && o[o.Length - 1] == 'অ') { o[o.Length - 1] = 'আ'; continue; }
                    if (cl == "" && pre == "") { o.Append(v); continue; }
                    kar += v; continue;
                }
                if (v == "ঁ") { if (cl != "") sign += v; else o.Append(v); continue; }
                if (v[0] == H)
                {
                    // অ্যা is written on a vowel, everything else on the open consonant
                    if (cl == "") o.Append(v); else if (cl.EndsWith("্")) cl += v.Substring(1); else cl += v;
                    continue;
                }
                if (IsCons(v[0]) && v[0] != 'ৎ')
                {
                    if (cl.EndsWith("্") && kar == "") { }
                    else if (cl != "") { i -= n; flush(); i += n; }
                    char end = v[v.Length - 1];
                    if (end == 'ু' || end == 'ৃ') { cl += v.Substring(0, v.Length - 1); kar = end.ToString(); } else cl += v;
                    continue;
                }
                i -= n; flush(); i += n;
                o.Append(v);
            }
            flush();
            return Normalize(o.ToString());
        }

        /// <summary>Repairs ANSI text produced by other converters (split conjuncts, wrong shapes).</summary>
        public static string FixAnsi(string a) { return FromUnicode(ToUnicode(a).Replace("্" + ZWNJ, "্")); }

        /// <summary>Repairs Unicode text that still has Bijoy codes in it, e.g. স‚র্য.</summary>
        public static string FixUnicode(string s)
        {
            StringBuilder o = new StringBuilder(), w = new StringBuilder();
            for (int i = 0; i <= s.Length; i++)
            {
                if (i < s.Length && !char.IsWhiteSpace(s[i])) { w.Append(s[i]); continue; }
                string t = w.ToString(); w.Length = 0;
                bool bn = false, hi = false;
                foreach (char c in t) { if (IsBangla(c)) bn = true; else if (c > 0x7E && c != ZWJ && c != ZWNJ && "“”‘’–—…".IndexOf(c) < 0) hi = true; }
                if (bn && !hi) hi = t.Contains("র“") || t.Contains("্র“") || (t.IndexOf('”') >= 0 && t.IndexOf('”') + 1 < t.Length && IsBangla(t[t.IndexOf('”') + 1]));
                o.Append(bn && hi ? ToUnicode(FromUnicode(t)) : Normalize(t));
                if (i < s.Length) o.Append(s[i]);
            }
            return o.ToString();
        }
    }
}
