using System;
using System.IO;
using System.Text;
using ShuddhoLipi;
static class T
{
    // left: what the dhakapost converter produced; right: the word it should be
    static int Fix()
    {
        int bad = 0;
        string[] an = { "j¶&gx", "লক্ষ্মী", "m‚¶&g", "সূক্ষ্ম", "ZË&e", "তত্ত্ব", "Øb&Ø", "দ্বন্দ্ব", "Avn&evb", "আহ্বান", "dvj&¸b", "ফাল্গুন", "Ak&i“", "অশ্রু", "weN&b", "বিঘ্ন",
            "D”Q&evm", "উচ্ছ্বাস", "a&iæe", "ধ্রুব", "mg&åg", "সম্ভ্রম", "iæwK&gYx", "রুক্মিণী", "e¯—y", "বস্তু", "LÊ", "খণ্ড", "AvKvO&¶v", "আকাঙ্ক্ষা", "wbwl&µq", "নিষ্ক্রিয়", "evO&gq", "বাঙ্ময়" };
        for (int i = 0; i < an.Length; i += 2) { string w = Ansi.Normalize(an[i + 1]), g = Ansi.FixAnsi(an[i]); if (g != Ansi.FromUnicode(w)) { bad++; Console.WriteLine("BAD ansi " + an[i] + " -> " + g + " = " + Ansi.ToUnicode(g) + " want " + w); } }
        string[] un = { "স‚র্য", "সূর্য", "খÐ", "খণ্ড", "দ্রæত", "দ্রুত", "যতœ", "যত্ন", "সান্ত¡না", "সান্ত্বনা", "ভ্র‚ণ", "ভ্রূণ", "কিš‘", "কিন্তু", "ব্যব¯’া", "ব্যবস্থা", "ই”েছ", "ইচ্ছে", "শুর“", "শুরু", "“বাংলা”", "“বাংলা”", "ভালো লেখা, ঠিক আছে।", "ভালো লেখা, ঠিক আছে।", "English text", "English text" };
        for (int i = 0; i < un.Length; i += 2) { string g = Ansi.FixUnicode(un[i]), w = Ansi.Normalize(un[i + 1]); if (g != w) { bad++; Console.WriteLine("BAD unicode " + un[i] + " -> " + g + " want " + w); } }
        Console.WriteLine("repairs " + ((an.Length + un.Length) / 2) + " bad " + bad); return bad;
    }
    // same generator is run against Avro's own library to compare results
    static void Hash()
    {
        string[] tk = "k kh g gh Ng ng c ch j jh NG T Th D Dh N t th d dh n p ph f b bh v m z r l sh S Sh s h R Rh y Y Z w x q rr rri a a a i i I u u U e e O OI OU o o o o oo ee t`` : ^".Split(' ');
        uint s = 7; StringBuilder o = new StringBuilder();
        for (int i = 0; i < 1200; i++)
        {
            string w = ""; int n = 2 + i % 5;
            for (int k = 0; k < n; k++) { s = (s * 1103515245u + 12345u) & 0x7fffffff; w += tk[(s >> 8) % (uint)tk.Length]; }
            int h = 7; foreach (char c in Phonetic.Parse(w)) h = (h * 31 + c) & 0xffff;
            o.Append((h & 255).ToString("x2"));
        }
        Console.WriteLine(o.ToString());
    }
    static int Main(string[] a)
    {
        Console.OutputEncoding = new UTF8Encoding(false);
        if (a[0] == "phon") { foreach (string l in File.ReadAllLines(a[1])) Console.WriteLine(l + "\t" + Phonetic.Parse(l)); return 0; }
        if (a[0] == "hash") { Hash(); return 0; }
        if (a[0] == "fix") return Fix();
        int bad = 0, n = 0, has = 0; char[] ws = " \r\n\t".ToCharArray();
        StringBuilder o = new StringBuilder();
        foreach (string w in File.ReadAllText(a[1]).Split(ws, StringSplitOptions.RemoveEmptyEntries))
        {
            n++;
            string u = Ansi.Normalize(w).TrimEnd((char)0x200C), x = Ansi.FromUnicode(w), b = Ansi.ToUnicode(x);
            string why = "";
            if (b != u) why += " ROUNDTRIP:" + b;
            foreach (char c in x) if (c >= 0x980 && c <= 0x9FF || c == 0x200c || c == 0x200d) { why += " LEFTOVER"; break; }
            if (Encoding.GetEncoding(1252).GetString(Encoding.GetEncoding(1252).GetBytes(x)) != x) why += " NOT1252";
            if (Ansi.FixAnsi(x) != x) why += " NOTSTABLE:" + Ansi.FixAnsi(x);
            if (x.IndexOf('&') >= 0) { has++; Console.WriteLine("hasanta " + w + " " + x); }
            if (why != "") { bad++; Console.WriteLine("BAD " + w + " " + x + why); }
            o.Append(w + "\t" + x + "\n");
        }
        if (a.Length > 2) File.WriteAllText(a[2], o.ToString(), new UTF8Encoding(false));
        Console.WriteLine("words " + n + " bad " + bad + " hasanta " + has);
        return bad;
    }
}
