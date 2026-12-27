using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace ShuddhoLipi
{
    /// <summary>Spelling suggestions and the user's own corrections. Nothing the user types is stored.</summary>
    public static class Words
    {
        public static readonly SortedDictionary<string, string> User = new SortedDictionary<string, string>(StringComparer.Ordinal);
        static readonly Dictionary<string, string> builtin = new Dictionary<string, string>(StringComparer.Ordinal);
        static readonly Dictionary<string, List<string>> index = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        static readonly Dictionary<string, List<string>> loose = new Dictionary<string, List<string>>(StringComparer.Ordinal);   // wider key, suggestions only
        static readonly Dictionary<string, List<string>> bySize = new Dictionary<string, List<string>>(StringComparer.Ordinal);  // keys by first letter and length
        static readonly HashSet<string> known = new HashSet<string>(StringComparer.Ordinal), trusted = new HashSet<string>(StringComparer.Ordinal);
        static string userFile;
        public const string BigFile = "extra-words.txt";

        public static void Load(string dir)
        {
            foreach (string w in Resource("words.txt").Split(" \r\n\t".ToCharArray(), StringSplitOptions.RemoveEmptyEntries)) { Add(w); trusted.Add(Ansi.Normalize(w)); }
            ReadPairs(Resource("autocorrect.txt"), builtin);
            userFile = Path.Combine(dir, "my-words.txt");
            try { if (File.Exists(userFile)) ReadPairs(File.ReadAllText(userFile, Encoding.UTF8), User); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            foreach (string w in User.Values) { Add(w); trusted.Add(w); }
            LoadBig(Path.Combine(dir, BigFile));
        }

        /// <summary>Optional larger word list next to the exe, one word per line.</summary>
        public static int LoadBig(string file)
        {
            int n = 0;
            try { if (File.Exists(file)) foreach (string w in File.ReadAllLines(file, Encoding.UTF8)) if (w.Trim().Length > 1) { Add(w.Trim()); n++; } }
            catch (IOException) { } catch (UnauthorizedAccessException) { }
            return n;
        }

        static string Resource(string name)
        {
            using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
            using (StreamReader r = new StreamReader(s, Encoding.UTF8)) return r.ReadToEnd();
        }

        static void ReadPairs(string text, IDictionary<string, string> to)
        {
            foreach (string l in text.Split('\n'))
            {
                int i = l.IndexOf('=');
                if (i > 0) to[l.Substring(0, i).Trim()] = Ansi.Normalize(l.Substring(i + 1).Trim());
            }
        }

        static void Add(string w)
        {
            w = Ansi.Normalize(w);
            if (!known.Add(w)) return;
            string k = Key(w), k2 = Key(w, false);              // কার্য: typed with j/z or with y
            Put2(k, w); if (k2 != k) Put2(k2, w);
        }
        static void Put2(string k, string w)
        {
            if (!index.ContainsKey(k) && k.Length > 0) Put(bySize, k[0] + k.Length.ToString(), k);
            Put(index, k, w); Put(loose, Loose(k), w);
        }
        static void Put(Dictionary<string, List<string>> d, string k, string v)
        {
            List<string> l;
            if (!d.TryGetValue(k, out l)) d[k] = l = new List<string>();
            l.Add(v);
        }

        public static void SetUser(string roman, string bangla) { bangla = Ansi.Normalize(bangla); User[roman] = bangla; Add(bangla); trusted.Add(bangla); Save(); }
        public static void RemoveUser(string roman) { User.Remove(roman); Save(); }
        static void Save()
        {
            StringBuilder b = new StringBuilder();
            foreach (KeyValuePair<string, string> p in User) b.Append(p.Key + "=" + p.Value + "\r\n");
            File.WriteAllText(userFile, b.ToString(), new UTF8Encoding(true));
        }

        const string Trail = ":.,;!?)]}\"'-";
        /// <summary>Results for one typed word; the first is what gets typed.</summary>
        public static List<string> Compose(string roman, bool suggest)
        {
            int a = 0, z = roman.Length;
            while (a < z && !char.IsLetter(roman[a])) a++;
            while (z > a && Trail.IndexOf(roman[z - 1]) >= 0) z--;
            List<string> r = new List<string>();
            string core = roman.Substring(a, z - a), v;
            string plain = Phonetic.Parse(roman);
            if (core.Length == 0) { r.Add(plain); return r; }
            string before = Phonetic.Parse(roman.Substring(0, a)), after = z < roman.Length ? Phonetic.Parse(roman.Substring(z)) : "";
            if (User.TryGetValue(core, out v) || builtin.TryGetValue(core, out v)) r.Add(before + v + after);
            if (!r.Contains(plain)) r.Add(plain);
            if (suggest && core.Length > 1)
                foreach (string w in Similar(Phonetic.Parse(core))) { string x = before + w + after; if (r.Count < 7 && !r.Contains(x)) r.Add(x); }
            return r;
        }

        static readonly string[] Endings = "গুলোকে গুলোর গুলোতে গুলো গুলি দেরকে দের সমূহের সমূহ ভাবে টির টিকে টিতে টি টা কে তে ের রা েও র ে ই ও \u09DF".Split(' ');

        /// <summary>Known words that could be meant by p, best first.</summary>
        static List<string> Similar(string p)
        {
            List<string> r = new List<string>(), t;
            p = Heard(p);
            string k = Key(p);
            if (index.TryGetValue(k, out t)) AddBest(r, t, p, "");
            foreach (string e in Endings)
                if (p.Length > e.Length + 2 && p.EndsWith(e, StringComparison.Ordinal))
                {
                    string stem = p.Substring(0, p.Length - e.Length);
                    if (index.TryGetValue(Key(stem), out t)) AddBest(r, t, stem, e);
                }
            if (r.Count < 3 && loose.TryGetValue(Loose(k), out t)) AddBest(r, t, p, "");
            if (r.Count == 0 && k.Length >= 4)                       // one slip of the finger
                for (int n = k.Length - 1; n <= k.Length + 1; n++)
                    if (bySize.TryGetValue(k[0] + n.ToString(), out t))
                        foreach (string c in t) if (OneOff(k, c)) { AddBest(r, index[c], p, ""); if (r.Count > 12) break; }
            return r;
        }

        static void AddBest(List<string> r, List<string> words, string p, string ending)
        {
            List<string> s = new List<string>(words);
            Dictionary<string, int> score = new Dictionary<string, int>();
            foreach (string w in s) score[w] = Distance(p, w) * 2 + (trusted.Contains(w) ? 0 : 1);
            s.Sort(delegate(string a, string b) { int d = score[a] - score[b]; return d != 0 ? d : string.CompareOrdinal(a, b); });
            foreach (string w in s) if (r.Count < 14 && !r.Contains(w + ending)) r.Add(w + ending);
        }

        /// <summary>The one safe correction for a finished word, or null.
        /// Safe: the typed spelling is unknown, a common word differs only in same-sounding letters, and nothing else fits.</summary>
        public static string AutoFix(string roman)
        {
            int a = 0, z = roman.Length;
            while (a < z && !char.IsLetter(roman[a])) a++;
            while (z > a && Trail.IndexOf(roman[z - 1]) >= 0) z--;
            string core = roman.Substring(a, z - a), v;
            if (core.Length < 3 || User.TryGetValue(core, out v) || builtin.TryGetValue(core, out v)) return null;
            string p = Phonetic.Parse(core);
            if (known.Contains(p)) return null;
            p = Heard(p);
            string hit = Only(p, "");
            if (hit == null)
                foreach (string e in Endings)
                    if (p.Length > e.Length + 2 && p.EndsWith(e, StringComparison.Ordinal))
                    {
                        string stem = p.Substring(0, p.Length - e.Length);
                        if (known.Contains(stem)) return null;
                        string h = Only(stem, e);
                        if (h != null) { hit = h; break; }
                    }
            if (hit == null) return null;
            return Phonetic.Parse(roman.Substring(0, a)) + hit + (z < roman.Length ? Phonetic.Parse(roman.Substring(z)) : "");
        }
        static string Only(string p, string ending)
        {
            List<string> l; string hit = null;
            if (p.Length < 4 || !index.TryGetValue(Key(p), out l)) return null;
            string same = Sound(p);
            foreach (string w in l)
                if (Sound(w) == same || (Bare(w) == Bare(p) && Count(w, "র্") >= Count(p, "র্") && Count(w, "ো") >= Count(p, "ো")))   // may add an unwritten রেফ or ো, never remove one
                { if (hit != null || !trusted.Contains(w)) return null; hit = w; }
            return hit == null ? null : hit + ending;
        }

        static string Bare(string w) { return Sound(w.Replace("র্", "র").Replace("ো", "")); }
        static int Count(string w, string part) { return (w.Length - w.Replace(part, "").Length) / part.Length; }

        // "shth" reads as শ্তহ in the scheme but is always meant as ষ্ঠ
        static string Heard(string p) { return p.Replace("শ্তহ", "ষ্ঠ").Replace("স্তহ", "স্থ").Replace("শ্ত", "ষ্ট"); }

        /// <summary>Folds only letters that sound the same; every other letter must match.</summary>
        static string Sound(string w)
        {
            const string from = "ষশণযীূঈঊঙৎ", to = "সসনজিুইউংত";
            StringBuilder b = new StringBuilder(w.Replace("ক্ষ", "ক#").Replace("জ্ঞ", "জ#").Replace("্য", "#"));
            for (int i = 0; i < b.Length; i++) { int j = from.IndexOf(b[i]); if (j >= 0) b[i] = to[j]; }
            return b.ToString();
        }

        /// <summary>Also merges চ/ছ, ক/খ and the like, which people often type for one another.</summary>
        static string Loose(string k)
        {
            const string from = "KTDঘঝফভছ", to = "ktdগjপবচ";
            StringBuilder b = new StringBuilder();
            foreach (char c in k) { int j = from.IndexOf(c); char m = j >= 0 ? to[j] : c; if (b.Length == 0 || b[b.Length - 1] != m) b.Append(m); }
            return b.ToString();
        }

        static bool OneOff(string a, string b)
        {
            int i = 0, x = a.Length, y = b.Length;
            while (i < x && i < y && a[i] == b[i]) i++;
            if (x == y)
            {
                if (i + 1 < x && a[i] == b[i + 1] && a[i + 1] == b[i] && string.CompareOrdinal(a, i + 2, b, i + 2, x) == 0) return true;
                return string.CompareOrdinal(a, i + 1, b, i + 1, x) == 0;
            }
            return x < y ? string.CompareOrdinal(a, i, b, i + 1, y) == 0 : string.CompareOrdinal(a, i + 1, b, i, x) == 0;
        }

        static int Distance(string a, string b)
        {
            int[] p = new int[b.Length + 1], c = new int[b.Length + 1];
            for (int j = 0; j <= b.Length; j++) p[j] = j;
            for (int i = 1; i <= a.Length; i++)
            {
                c[0] = i;
                for (int j = 1; j <= b.Length; j++) c[j] = Math.Min(Math.Min(c[j - 1], p[j]) + 1, p[j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
                int[] t = p; p = c; c = t;
            }
            return p[b.Length];
        }

        /// <summary>Same key for spellings that sound alike (শ/ষ/স, ন/ণ, ি/ী, silent ফলা ...).</summary>
        public static string Key(string w) { return Key(w, true); }
        static string Key(string w, bool rephJa)
        {
            StringBuilder b = new StringBuilder();
            for (int i = 0; i < w.Length; i++)
            {
                char c = w[i];
                char m = '\0';
                bool sub = i > 0 && w[i - 1] == '্';
                if (sub && (c == 'ব' || (c == 'য' && !(rephJa && i > 1 && w[i - 2] == 'র')))) continue;
                if (sub && c == 'ম' && i > 1 && "ষশসতদ".IndexOf(w[i - 2]) >= 0) continue;
                switch (c)
                {
                    case 'শ': case 'ষ': case 'স':
                        m = 's';
                        if (sub && i > 1 && w[i - 2] == 'ক' && c == 'ষ') { b.Length--; m = 'K'; }
                        break;
                    case 'ন': case 'ণ': case 'ঞ': m = 'n'; if (sub && c == 'ঞ' && i > 1 && w[i - 2] == 'জ') { b.Length--; m = 'g'; } break;
                    case 'ঙ': case 'ং': m = 'G'; break;
                    case 'জ': case 'য': m = 'j'; break;
                    case 'ট': case 'ত': case 'ৎ': m = 't'; break;
                    case 'ঠ': case 'থ': m = 'T'; break;
                    case 'ড': case 'দ': m = 'd'; break;
                    case 'ঢ': case 'ধ': m = 'D'; break;
                    case 'র': case '\u09DC': case '\u09DD': m = 'r'; break;
                    case 'ি': case 'ী': case 'ই': case 'ঈ': m = 'i'; break;
                    case 'ু': case 'ূ': case 'উ': case 'ঊ': m = 'u'; break;
                    case 'ঋ': case 'ৃ': b.Append('r'); m = 'i'; break;
                    case 'া': case 'আ': m = 'a'; break;
                    case 'ে': case 'এ': m = 'e'; break;
                    case 'ৈ': case 'ঐ': m = 'i'; break;
                    case 'ৌ': case 'ঔ': m = 'u'; break;
                    case 'খ': m = 'K'; break;
                    case 'অ': case 'ও': case 'ো': case '\u09DF': case 'ঁ': case 'ঃ': case '্': case '\u200C': case '\u200D': continue;
                    default: m = c; break;
                }
                if (b.Length == 0 || b[b.Length - 1] != m) b.Append(m);
            }
            return b.ToString();
        }
    }
}
