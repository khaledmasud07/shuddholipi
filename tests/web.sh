# Compares the browser version with the exe engine inside headless Edge.  usage: web.sh <scratch folder>
S=$1; W=$(cygpath -w $S)
MSYS_NO_PATHCONV=1 /c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe -nologo -codepage:65001 '-main:WebCases' '-out:tests\webcases.exe' '-reference:tests\ShuddhoLipi.exe' 'tests\WebCases.cs' 'tests\Spell.cs' && ./tests/webcases.exe "$W\\avro.txt" "$W\\cases.js" data/words.txt
perl -0pe 's/script-src .unsafe-inline./script-src \x27unsafe-inline\x27 file:/; s/<\/body>/<script src="cases.js"><\/script><script src="web-test.js"><\/script><\/body>/' dist/ShuddhoLipi-web.html > $S/webtest.html; cp tests/web-test.js $S/
timeout 70 "/c/Program Files (x86)/Microsoft/Edge/Application/msedge.exe" --headless=new --disable-gpu --no-first-run --user-data-dir="$W\\edge" --virtual-time-budget=60000 --dump-dom "file:///$(cygpath -m $S)/webtest.html" 2>/dev/null > $S/dom.html
sed -n '/RESULT/,/ENDRESULT/p' $S/dom.html
