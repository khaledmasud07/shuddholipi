using System;
using System.Collections.Generic;
using System.Text;

namespace ShuddhoLipi
{
    /// <summary>Roman to Bangla, compatible with the Avro Phonetic typing scheme.</summary>
    public static class Phonetic
    {
        const string CaseMatters = "oiudgjnrstyz";
        static readonly Dictionary<string, string> Map = new Dictionary<string, string>(StringComparer.Ordinal);
        static int maxLen;

        static Phonetic()
        {
            // consonants and conjuncts that join by themselves
            string t =
                "k=ক kh=খ g=গ G=গ gh=ঘ Gh=ঘ Ng=ঙ ng=ং c=চ ch=ছ j=জ J=জ jh=ঝ NG=ঞ T=ট Th=ঠ D=ড Dh=ঢ N=ণ t=ত th=থ d=দ dh=ধ n=ন " +
                "p=প ph=ফ f=ফ b=ব bh=ভ v=ভ m=ম z=য l=ল sh=শ S=শ Sh=ষ s=স h=হ R=ড় Rh=ঢ় Y=য় q=ক t``=ৎ Z=্য " +
                "kk=ক্ক kT=ক্ট kt=ক্ত kl=ক্ল ks=ক্স kkh=ক্ষ kSh=ক্ষ kx=ক্ষ ksh=কশ kkhN=ক্ষ্ণ kShN=ক্ষ্ণ kxN=ক্ষ্ণ kkhm=ক্ষ্ম kShm=ক্ষ্ম kxm=ক্ষ্ম " +
                "gg=জ্ঞ gG=জ্ঞ Gg=জ্ঞ GG=জ্ঞ gdh=গ্ধ Gdh=গ্ধ gN=গ্ণ GN=গ্ণ gn=গ্ন Gn=গ্ন gm=গ্ম Gm=গ্ম gl=গ্ল Gl=গ্ল ghn=ঘ্ন Ghn=ঘ্ন " +
                "Ngk=ঙ্ক Ngkh=ঙ্খ Ngg=ঙ্গ Nggh=ঙ্ঘ Ngm=ঙ্ম Ngx=ঙ্ষ Ngkx=ঙ্ক্ষ NgkSh=ঙ্ক্ষ Ngkkh=ঙ্ক্ষ Ngr=ঙর nk=ঙ্ক nkh=ঙ্খ ngh=ঙ্ঘ ngr=ংর " +
                "ngo=ঙ্গ nga=ঙ্গা ngi=ঙ্গি ngI=ঙ্গী ngu=ঙ্গু ngU=ঙ্গূ nge=ঙ্গে ngO=ঙ্গো ngOI=ঙ্গৈ ngOU=ঙ্গৌ " +
                "cc=চ্চ cch=চ্ছ cNG=চ্ঞ jj=জ্জ jjh=জ্ঝ jNG=জ্ঞ NGc=ঞ্চ NGch=ঞ্ছ NGj=ঞ্জ NGjh=ঞ্ঝ NGr=ঞর nc=ঞ্চ nch=ঞ্ছ nj=ঞ্জ njh=ঞ্ঝ " +
                "TT=ট্ট Tm=ট্ম DD=ড্ড NT=ণ্ট NTh=ণ্ঠ ND=ণ্ড NDh=ণ্ঢ NN=ণ্ণ Nn=ণ্ন Nm=ণ্ম " +
                "tt=ত্ত tth=ত্থ tn=ত্ন tm=ত্ম dd=দ্দ ddh=দ্ধ dg=দ্গ dgh=দ্ঘ dbh=দ্ভ dv=দ্ভ dm=দ্ম dhn=ধ্ন dhm=ধ্ম " +
                "nt=ন্ত nth=ন্থ nd=ন্দ ndh=ন্ধ nT=ন্ট nTh=ন্ঠ nD=ন্ড nn=ন্ন nm=ন্ম ns=ন্স nsh=নশ " +
                "pT=প্ট pt=প্ত pn=প্ন pp=প্প pl=প্ল ps=প্স psh=পশ phl=ফ্ল fl=ফ্ল bj=ব্জ bd=ব্দ bdh=ব্ধ bb=ব্ব bl=ব্ল bhl=ভ্ল vl=ভ্ল " +
                "mth=ম্থ mn=ম্ন mp=ম্প mph=ম্ফ mf=ম্ফ mb=ম্ব mbh=ম্ভ mv=ম্ভ mm=ম্ম ml=ম্ল mpl=মপ্ল " +
                "lk=ল্ক lg=ল্গ lT=ল্ট lD=ল্ড lp=ল্প lb=ল্ব lv=ল্ভ lbh=ল্ভ lm=ল্ম ll=ল্ল ldh=ল্ধ lkh=লখ lgh=লঘ lph=লফ Rg=ড়্গ " +
                "shc=শ্চ Sc=শ্চ shch=শ্ছ Sch=শ্ছ sht=শ্ত St=শ্ত shn=শ্ন Sn=শ্ন shm=শ্ম Sm=শ্ম shl=শ্ল Sl=শ্ল " +
                "Shk=ষ্ক ShT=ষ্ট ShTh=ষ্ঠ ShN=ষ্ণ Shp=ষ্প Shph=ষ্ফ Shf=ষ্ফ Shm=ষ্ম " +
                "sk=স্ক skh=স্খ skl=স্ক্ল sT=স্ট st=স্ত sth=স্থ sn=স্ন sp=স্প spl=স্প্ল sph=স্ফ sf=স্ফ sm=স্ম sl=স্ল hN=হ্ণ hn=হ্ন hm=হ্ম hl=হ্ল " +
                "oZ=অ্য aZ=অ্যা rrZ=রর\u200D্য rry=রর\u200D্য ...=... .`=. ..=।। .=। :`=: :=ঃ ^`=^ ^=ঁ $=৳ `= , rri`=ৃ OI`=ৈ OU`=ৌ O`=ো o`= oo`=ু a`=া i`=ি I`=ী u`=ু U`=ূ ee`=ী e`=ে ";
            foreach (string p in t.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                int i = p.IndexOf('=', 1);
                if (i > 0) Map[p.Substring(0, i)] = Ansi.Normalize(p.Substring(i + 1));
            }
            for (int d = 0; d < 10; d++) Map[d.ToString()] = ((char)('০' + d)).ToString();
            // forms whose result depends on the neighbours; resolved in Contextual()
            foreach (string k in "OI OU O rri rZ ry rr r oo o a i I u U ee e y w x ,,".Split(' ')) Map[k] = null;
            foreach (string k in Map.Keys) maxLen = Math.Max(maxLen, k.Length);
        }

        static bool Vowel(char c) { return "aeiou".IndexOf(char.ToLowerInvariant(c)) >= 0; }
        static bool Cons(char c) { c = char.ToLowerInvariant(c); return c >= 'a' && c <= 'z' && !Vowel(c); }
        static bool Punct(char c) { return !Vowel(c) && !Cons(c); }

        static string Clean(string s)
        {
            StringBuilder b = new StringBuilder(s.Length);
            foreach (char c in s) { char l = char.ToLowerInvariant(c); b.Append(CaseMatters.IndexOf(l) >= 0 ? c : l); }
            return b.ToString();
        }

        public static string Parse(string input)
        {
            string s = Clean(input);
            StringBuilder o = new StringBuilder();
            int i = 0;
            while (i < s.Length)
            {
                // 1.5 keeps its decimal point, 1,500 its comma
                if (s[i] == '.' && i > 0 && i + 1 < s.Length && char.IsDigit(s[i - 1]) && char.IsDigit(s[i + 1])) { o.Append('.'); i++; continue; }
                string v = null; bool hit = false;
                int n = Math.Min(maxLen, s.Length - i);
                for (; n >= 1; n--) if (Map.TryGetValue(s.Substring(i, n), out v)) { hit = true; break; }
                if (!hit) { o.Append(s[i]); i++; continue; }
                if (v == null) v = Contextual(s.Substring(i, n), i > 0 ? s[i - 1] : '\0', i + n < s.Length ? s[i + n] : '\0');
                o.Append(v);
                i += n;
            }
            return Ansi.Normalize(o.ToString());
        }

        // prev / next are '\0' at the ends, which counts as punctuation
        static string Contextual(string k, char prev, char next)
        {
            bool afterCons = Cons(prev), start = Punct(prev);
            switch (k)
            {
                case "a": return start ? "আ" : afterCons ? "া" : prev == 'a' ? "আ" : "য়া";
                case "i": return afterCons ? "ি" : "ই";
                case "I": case "ee": return afterCons ? "ী" : "ঈ";
                case "u": case "oo": return afterCons ? "ু" : "উ";
                case "U": return afterCons ? "ূ" : "ঊ";
                case "e": return afterCons ? "ে" : "এ";
                case "O": return afterCons ? "ো" : "ও";
                case "OI": return afterCons ? "ৈ" : "ঐ";
                case "OU": return afterCons ? "ৌ" : "ঔ";
                case "rri": return afterCons ? "ৃ" : "ঋ";
                case "o": return start ? "অ" : afterCons ? "" : prev == 'o' ? "অ" : "ও";
                case "y": return afterCons ? "্য" : start ? "ইয়" : "য়";
                case "w": return afterCons ? "্ব" : start && Vowel(next) ? "ওয়" : "ও";
                case "x": return start ? "এক্স" : "ক্স";
                case "rZ": case "ry": return JoinsRa(prev) ? "্র্য" : "র\u200D্য";
                case "rr":
                    if (!afterCons && Cons(next) && next != 'r') return "র্";
                    return afterCons && prev != 'r' ? "্রর" : "রর";
                case "r": return JoinsRa(prev) && prev != 'Z' ? "্র" : "র";
                case ",,": return Cons(next) ? "্" : "্\u200C";   // joins any two letters; Avro only shows a hasanta here
            }
            return "";
        }

        static bool JoinsRa(char p) { return Cons(p) && "rywx".IndexOf(p) < 0; }
    }
}
