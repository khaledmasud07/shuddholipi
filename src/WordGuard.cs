using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace ShuddhoLipi
{
    /// <summary>Word's AutoCorrect rewrites SutonnyMJ codes (i to I, GUvi to Guvi, first letters to capitals).
    /// While SutonnyMJ typing is on, three AutoCorrect options are switched off in the running Word;
    /// the user's own values are remembered in settings.ini and put back afterwards.</summary>
    static class WordGuard
    {
        static readonly object gate = new object();
        static volatile bool want;
        public static bool Pending { get { return Ini.Get("WordSaved", "") != ""; } }
        public static bool Wanted { get { return want; } }

        public static void Set(bool on) { want = on; if (on || Pending) Refresh(); }
        public static void Refresh() { ThreadPool.QueueUserWorkItem(delegate { Apply(); }); }

        public static void Apply()
        {
            lock (gate)
            {
                object app = null;
                try
                {
                    app = Marshal.GetActiveObject("Word.Application");      // only a Word that is already open
                    dynamic a = ((dynamic)app).AutoCorrect;
                    string saved = Ini.Get("WordSaved", "");
                    if (want)
                    {
                        string now = (a.CorrectInitialCaps ? "1" : "0") + (a.CorrectSentenceCaps ? "1" : "0") + (a.ReplaceText ? "1" : "0");
                        if (now == "000") return;
                        if (saved == "") { Ini.Set("WordSaved", now); if (Ini.Get("WordSaved", "") != now) return; }
                        a.CorrectInitialCaps = false; a.CorrectSentenceCaps = false; a.ReplaceText = false;
                    }
                    else if (saved.Length == 3)
                    {
                        a.CorrectInitialCaps = saved[0] == '1'; a.CorrectSentenceCaps = saved[1] == '1'; a.ReplaceText = saved[2] == '1';
                        Ini.Set("WordSaved", "");
                    }
                }
                catch (COMException) { }                                    // Word is closed or busy; tried again later
                catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException) { }
                finally { if (app != null) Marshal.ReleaseComObject(app); }
            }
        }
    }
}
