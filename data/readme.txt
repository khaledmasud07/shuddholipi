শুদ্ধলিপি ১.২
SutonnyMJ (ANSI) ও ইউনিকোডে বাংলা লেখার পোর্টেবল কীবোর্ড

চালানো
১. পুরো ফোল্ডারটি অফিস পিসির Documents বা Desktop-এ কপি করুন।
২. ShuddhoLipi.exe চালান। ইনস্টল বা অ্যাডমিন অনুমতি লাগে না।
   প্রথমবার লেখার উইন্ডো খুলবে। এরপর স্ক্রিনের ওপরে ডান দিকে ছোট একটি বার থাকবে।
৩. F12 চেপে বাংলা/ইংরেজি বদলান। F12 ব্যস্ত থাকলে অ্যাপ Ctrl+F12 নেয়; মেনু থেকে অন্য কী-ও বাছা যায়।
৪. ডকুমেন্টে ফন্ট SutonnyMJ দিন। ফন্টটি পিসিতে থাকতে হবে, এই প্যাকেজে নেই।
Avro চালু থাকলে আগে সেটি বন্ধ করুন।

যেসব অ্যাপ "Run as administrator" দিয়ে চলছে, সেখানে সরাসরি লেখা যাবে না।
সেখানে কনভার্টার উইন্ডোতে লিখে কপি-পেস্ট করুন। ওই উইন্ডো কীবোর্ড হুক ব্যবহার করে না।


For the IT department
- What it is: a Bangla phonetic input tool, .NET Framework 4.8, no installer, no admin rights.
- It installs a low-level keyboard hook (WH_KEYBOARD_LL) only while Bangla typing is switched on, and types the result with SendInput. This is how phonetic keyboards work, and some security tools flag it.
- It has no network code. It does not store what is typed. It writes only next to the exe: settings.ini, my-words.txt (words the user adds by hand) and, if the user imports it, extra-words.txt.
- While SutonnyMJ typing is on it switches off three AutoCorrect options in an open Word (through Word's own automation interface) and restores them afterwards. WordGuard=0 in settings.ini disables this.
- If it fails, it shows the error and writes ShuddhoLipi-error.txt to the temp folder (error details only, no typed text).
- If hooks are not allowed, set NoHook=1 in settings.ini: the app then never installs the hook and works only in its own window.
- See IT-GUIDE.txt for ways to allow it.
- The full source is in source.zip. build.ps1 rebuilds it with the C# compiler included in Windows.
- The exe is not signed with a trusted certificate, so Windows shows an unknown publisher. Copies that come with ShuddhoLipi.cer are self-signed. To allow the app, use the SHA-256 value in SHA256.txt in your allow-list.

Typing follows the Avro Phonetic scheme by OmicronLab. This is a separate program and is not made or endorsed by OmicronLab.
