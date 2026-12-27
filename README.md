# ShuddhoLipi (শুদ্ধলিপি)

A portable Bangla phonetic typing tool for Windows that writes **SutonnyMJ (Bijoy / ANSI)** text,
with correct conjuncts and on-the-fly spelling help. It also converts between Unicode and Bijoy
and repairs broken Bijoy/Unicode text. There is no installer and nothing is sent anywhere.

It comes in two forms:

- **`ShuddhoLipi.exe`** — a single portable executable. Type phonetically (Avro-style) into any
  Windows program, including directly inside Word, in SutonnyMJ. Toggle Bangla/English with a hotkey.
- **`ShuddhoLipi-web.html`** — a single offline HTML file. Opens in Edge or Chrome, needs no install
  and no `.exe`. Type phonetically, then copy the SutonnyMJ text into Word. Useful where running an
  `.exe` is restricted.

## Why this exists

Typing SutonnyMJ by other phonetic tools sometimes breaks certain conjuncts and words. ShuddhoLipi
reimplements the phonetic scheme independently and chooses each SutonnyMJ cluster by how the font
actually renders it, so those cases come out right.

## Build (local, no SDK required)

Windows ships the C# compiler, so no Visual Studio or .NET SDK is needed.

```powershell
./build.ps1        # produces dist\ShuddhoLipi.exe
./package.ps1      # builds, self-signs, and packs dist\ShuddhoLipi-1.2\ + .zip
./build-web.ps1    # produces dist\ShuddhoLipi-web.html from the same tables
```

By default `package.ps1` signs with a self-signed certificate, which Windows does **not** trust
(the app shows as an unknown publisher). Real, trusted signing is done on CI — see
[SIGNING.md](SIGNING.md).

## Tests

The `tests/` folder holds the conversion, spelling, end-to-end and Word-integration checks used
during development.

## Privacy

Nothing typed is stored or transmitted. The optional larger word list (`extra-words.txt`) and the
user's own additions (`my-words.txt`) stay next to the executable and are never committed. The Avro
word list is **not** bundled; the app can optionally import it from an Avro installation on the same
PC into `extra-words.txt`.

## Changes to Word settings

While Bangla is on, the app temporarily turns off three Word AutoCorrect options that corrupt SutonnyMJ
text, and restores them afterwards. This can be switched off in the menu.

## Uninstall

Close the app and delete its folder.

## Code signing policy

Releases are currently **not signed by a trusted certificate**. An application to SignPath Foundation is
planned. If it is accepted: free code signing provided by SignPath.io, certificate by SignPath Foundation.

- Committers, reviewers and approvers: the owner of this repository
- Privacy: this program will not transfer any information to other networked systems unless specifically
  requested by the user or the person installing or operating it.

## License

[MIT](LICENSE). The curated word list in `data/words.txt` is part of this project and is covered by
the same license.
