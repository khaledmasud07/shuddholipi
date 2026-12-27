// Measures suggestions and automatic correction. args: words file, corpus file, dir holding extra-words.txt or "-"
using System; using System.Collections.Generic; using System.Diagnostics; using System.IO; using System.Text; using ShuddhoLipi;
static class Spell
{
    static readonly Dictionary<char, string> C = new Dictionary<char, string>(), S = new Dictionary<char, string>();
    public static void Init()
    {
        foreach (string p in "ক=k খ=kh গ=g ঘ=gh ঙ=Ng চ=c ছ=ch জ=j ঝ=jh ঞ=NG ট=T ঠ=Th ড=D ঢ=Dh ণ=N ত=t থ=th দ=d ধ=dh ন=n প=p ফ=f ব=b ভ=v ম=m য=z র=r ল=l শ=sh ষ=Sh স=s হ=h ৎ=t`` ং=ng ঃ=: ঁ=^ া=a ি=i ী=I ু=u ূ=U ৃ=rri ে=e ৈ=OI ো=O ৌ=OU অ=o আ=a ই=i ঈ=I উ=u ঊ=U ঋ=rri এ=e ঐ=OI ও=O ঔ=OU".Split(' ')) C[p[0]] = p.Substring(2);
        C['\u09DC'] = "R"; C['\u09DD'] = "Rh"; C['\u09DF'] = "y";
        foreach (KeyValuePair<char, string> p in C) S[p.Key] = p.Value.ToLowerInvariant();
        S['ণ'] = "n"; S['ষ'] = "sh"; S['ং'] = "ng"; S['ঃ'] = ""; S['ঁ'] = ""; S['ৎ'] = "t"; S['য'] = "j"; S['ঙ'] = "ng"; S['ঞ'] = "n"; S['ো'] = "o"; S['ৃ'] = "ri"; S['ঋ'] = "ri"; S['ৈ'] = "oi"; S['ৌ'] = "ou"; S['\u09DD'] = "rh";
    }
    static bool Con(char c) { return Ansi.IsCons(c); }
    // exact = every letter as the scheme wants it; otherwise how people type in a hurry
    public static string Roman(string w, bool exact)
    {
        StringBuilder b = new StringBuilder();
        for (int i = 0; i < w.Length; i++)
        {
            char c = w[i]; bool sub = i > 0 && w[i - 1] == '্';
            if (c == '্') { if (exact && i + 1 < w.Length && "যব".IndexOf(w[i + 1]) < 0 && w[i + 1] != 'র') b.Append(w[i - 1] == 'র' ? "r" : ",,"); else if (!exact && w[i - 1] == 'র' && i + 1 < w.Length) b.Append("r"); continue; }
            if (c == '\u200C' || c == '\u200D') continue;
            if (!exact && sub && c == 'ষ' && w[i - 2] == 'ক') { b.Length--; b.Append(i == 2 ? "kh" : "kkh"); }
            else if (!exact && sub && c == 'ঞ' && w[i - 2] == 'জ') { b.Length--; b.Append(i == 2 ? "g" : "gg"); }
            else if (sub && c == 'য') b.Append(exact ? "Z" : "y");
            else if (sub && c == 'ব') b.Append(exact || "সশতদন".IndexOf(w[i - 2]) >= 0 ? "w" : "b");
            else b.Append((exact ? C : S)[c]);
            if (Con(c) && c != 'ৎ' && i + 1 < w.Length && (Con(w[i + 1]) || w[i + 1] == 'ং')) b.Append('o');
        }
        return b.ToString();
    }
    static string[] Read(string f) { return File.ReadAllText(f).Split(" \r\n\t".ToCharArray(), StringSplitOptions.RemoveEmptyEntries); }
    static void Main(string[] a)
    {
        Console.OutputEncoding = new UTF8Encoding(false); Init();
        Stopwatch t = Stopwatch.StartNew(); Words.Load(a[2] == "-" ? Path.GetTempPath() + "none" : a[2]); Console.WriteLine("load ms " + t.ElapsedMilliseconds);
        int n = 0, plain = 0, auto = 0, wrong = 0, top3 = 0, any = 0; double worst = 0; string worstW = ""; List<string> miss = new List<string>(), bad = new List<string>();
        foreach (string x in Read(a[0]))
        {
            string w = Ansi.Normalize(x), r = Roman(w, false); n++;
            Stopwatch s = Stopwatch.StartNew(); List<string> l = Words.Compose(r, true); string f = Words.AutoFix(r);
            double ms = s.Elapsed.TotalMilliseconds; if (n > 20 && ms > worst) { worst = ms; worstW = r; }
            if (l[0] == w) plain++; else if (f == w) auto++; else if (f != null) { wrong++; if (bad.Count < 25) bad.Add(r + ">" + f + "!" + w); }
            int at = l.IndexOf(w); if (at >= 0 && at < 4) top3++; if (at >= 0) any++; else if (f != w) miss.Add(w + "(" + r + ">" + l[0] + ")");
        }
        Console.WriteLine("hurried typing: " + n + " words; right at once " + plain + ", auto-corrected " + auto + ", wrongly auto-corrected " + wrong + ", in first 3 choices " + top3 + ", in list " + any + "; slowest key " + worst.ToString("0.0") + " ms " + worstW);
        Console.WriteLine("wrong: " + string.Join(" ", bad.ToArray()));
        Console.WriteLine("missed " + miss.Count + ": " + string.Join(" ", miss.GetRange(0, Math.Min(40, miss.Count)).ToArray()));
        int m = 0, inv = 0, changed = 0; List<string> ch = new List<string>();
        foreach (string x in Read(a[1])) { string w = Ansi.Normalize(x), r = Roman2(w); m++; if (r == null || Phonetic.Parse(r) != w) { inv++; continue; } string f = Words.AutoFix(r); if (f != null && f != w) { changed++; if (true) ch.Add(w + ">" + f); } }
        Console.WriteLine("exact typing: " + m + " words, skipped " + inv + ", changed though typed exactly " + changed + ": " + string.Join(" ", ch.GetRange(0, ch.Count).ToArray()));
    }
    static string Roman2(string w) { try { return Roman(w, true); } catch (KeyNotFoundException) { return null; } }
}
