// Writes the exe engine's answers as a script, so the browser version can be compared with them.
using System; using System.Collections.Generic; using System.IO; using System.Text; using ShuddhoLipi;
static class WebCases
{
    static string Q(string s) { StringBuilder b = new StringBuilder("\""); foreach (char c in s) if (c == '"' || c == '\\') b.Append('\\').Append(c); else if (c < ' ' || c == '\u200c' || c == '\u200d') b.Append("\\u" + ((int)c).ToString("x4")); else b.Append(c); return b.Append('"').ToString(); }
    static string Row(params string[] a) { string[] q = new string[a.Length]; for (int i = 0; i < a.Length; i++) q[i] = a[i] == null ? "null" : Q(a[i]); return "[" + string.Join(",", q) + "],"; }
    static int Main(string[] a)
    {
        Spell.Init(); Words.Load(Path.GetTempPath() + "none");
        string[] corpus = File.ReadAllText(a[0]).Split(" \r\n\t".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
        Random r = new Random(5);
        using (StreamWriter w = new StreamWriter(a[1], false, new UTF8Encoding(false)))
        {
            w.WriteLine("const WORDS=[");
            foreach (string x in corpus) { string n = Ansi.FromUnicode(x); w.WriteLine(Row(x, n, Ansi.ToUnicode(n))); }
            w.WriteLine("];const ROMAN=[");
            List<string> rom = new List<string>();
            foreach (string x in File.ReadAllText(a[2]).Split(" \r\n\t".ToCharArray(), StringSplitOptions.RemoveEmptyEntries)) try { string y = Spell.Roman(Ansi.Normalize(x), false); rom.Add(y); rom.Add("(" + y + "\","); rom.Add(y + "er"); } catch (KeyNotFoundException) { }
            for (int i = 0; i < 2500; i++) try { rom.Add(Spell.Roman(Ansi.Normalize(corpus[r.Next(corpus.Length)]), i % 2 == 0)); } catch (KeyNotFoundException) { }
            string[] tk = "k kh g gh Ng ng c ch j jh NG T Th D Dh N t th d dh n p ph f b bh v m z r l sh S Sh s h R Rh y Y Z w x q rr rri a a i I u U e O OI OU o o oo ee t`` : ^ ,, . 1 5 , $ ( ! .` ` K B P".Split(' ');
            for (int i = 0; i < 3000; i++) { string s = ""; for (int k = 0; k < 2 + i % 6; k++) s += tk[r.Next(tk.Length)]; rom.Add(s); }
            foreach (string s in rom) w.WriteLine(Row(s, Phonetic.Parse(s), string.Join("|", Words.Compose(s, true).ToArray()), Words.AutoFix(s)));
            w.WriteLine("];const BROKEN=[");
            string ch = "KLMNPQRSTUVWXYZ_`abcdefghijklmnopqrstuvwxyz~&^¡¢£¤¥¦§¨©ª«¬®¯°±²³´µ¶·¸¹º»¼½¾¿ÀÁÂÃÄÅÆÇÈÉÊËÌÍÎÏÐÑÒÓÔÕÖ×ØÙÚÛÜÝÞßàáâãäåæçèéêëìíîïðñòóôõö÷øùúûüýþÿŒœŠšŸƒˆ˜–—‘’‚“”„†‡•…‰‹›™ | কিত্র";
            for (int i = 0; i < 6000; i++) { string s = ""; for (int k = 0; k < 2 + i % 9; k++) s += ch[r.Next(ch.Length)]; w.WriteLine(Row(s, Ansi.ToUnicode(s), Ansi.FixAnsi(s), Ansi.FixUnicode(s), Ansi.FromUnicode(s))); }
            w.WriteLine("];");
        }
        Console.WriteLine("cases: " + corpus.Length + " words, 6000 broken"); return 0;
    }
}
