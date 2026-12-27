(async () => { const out = []; try {
  const bad = {}; const chk = (n, i, g, w) => { bad[n] = bad[n] || [0, 0, []]; bad[n][0]++; if (g !== w) { bad[n][1]++; if (bad[n][2].length < 6) bad[n][2].push(`${JSON.stringify(i)} got ${JSON.stringify(g)} want ${JSON.stringify(w)}`); } };
  for (const [x, n, u] of WORDS) { chk("fromUnicode", x, Ansi.fromUnicode(x), n); chk("toUnicode", n, Ansi.toUnicode(n), u); }
  for (const [s, p, c, f] of ROMAN) { chk("phonetic", s, Phonetic.parse(s), p); chk("suggest", s, Words.compose(s).join("|"), c); chk("autofix", s, Words.autoFix(s), f); }
  for (const [s, u, a, fu, fr] of BROKEN) { chk("broken toUnicode", s, Ansi.toUnicode(s), u); chk("fixAnsi", s, Ansi.fixAnsi(s), a); chk("fixUnicode", s, Ansi.fixUnicode(s), fu); chk("broken fromUnicode", s, Ansi.fromUnicode(s), fr); }
  for (const k in bad) out.push(`${k}: ${bad[k][0]} checked, ${bad[k][1]} differ ${bad[k][2].join(" ; ")}`);
  // typing, through the same events the browser sends
  uni.focus();
  const key = k => uni.dispatchEvent(new KeyboardEvent("keydown", { key: k, bubbles: true, cancelable: true }));
  const type = s => { for (const c of s) {
    if (c === "\u2193") { key("ArrowDown"); continue; }
    const t = c === "\b" ? "deleteContentBackward" : c === "\n" ? "insertLineBreak" : "insertText";
    if (uni.dispatchEvent(new InputEvent("beforeinput", { inputType: t, data: t === "insertText" ? c : null, bubbles: true, cancelable: true }))) { busy = true; if (c === "\b") document.execCommand("delete"); else document.execCommand("insertText", false, c); busy = false; toAnsi(); } } };
  const t = (keys, want) => { uni.value = ""; reset(); type(keys); out.push((uni.value === Ansi.normalize(want) ? "ok   " : "FAIL ") + keys.replace(/\n/g, "<CR>").replace(/\x08/g, "<BS>") + " -> " + uni.value.replace(/\n/g, "<CR>")); };
  t("ami banglay likhi. ", "আমি বাংলায় লিখি। "); t("lokkhi\u2193 ", "লক্ষ্মী "); t("projukti ", "প্রযুক্তি "); t("projukti \b", "প্রজুক্তি "); t("amix\b\bi ", "আমি "); t("ko\b\b\b", ""); t("ami\ntumi ", "আমি\nতুমি "); t("kormokorrta ruk,,miNI ", "কর্মকর্তা রুক্মিণী "); t("1.5 (ami) ", "১.৫ (আমি) ");
  uni.value = "শুরু শেষ"; uni.setSelectionRange(5, 5); reset(); type("ar "); out.push((uni.value === "শুরু আর শেষ" ? "ok   " : "FAIL ") + "middle of text -> " + uni.value);
  $("lang").click(); t("office", "office"); $("lang").click();
  uni.value = "লক্ষ্মী ও স্বাক্ষর, Office 2026\nদ্বিতীয় লাইন"; toAnsi(); let got = {};
  const real = document.execCommand.bind(document); document.execCommand = c => { const d = new DataTransfer(); document.dispatchEvent(new ClipboardEvent("copy", { clipboardData: d, cancelable: true })); got = { p: d.getData("text/plain"), h: d.getData("text/html") }; return true; };
  $("copyA").click(); document.execCommand = real; out.push("copy text: " + got.p); out.push("HTMLSTART" + got.h + "HTMLEND"); out.push("font warning hidden: " + $("nofont").hidden + ", network: " + performance.getEntriesByType("resource").filter(r => /^http/.test(r.name)).length);
} catch (e) { out.push("ERROR " + e.stack); }
const pre = document.createElement("pre"); pre.id = "result"; pre.textContent = "RESULT\n" + out.join("\n") + "\nENDRESULT"; document.body.replaceChildren(pre); })();
