powershell -NoProfile -ExecutionPolicy Bypass -File build.ps1 | grep -i error; cp dist/ShuddhoLipi.exe tests/
MSYS_NO_PATHCONV=1 /c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe -nologo -codepage:65001 '-out:tests\spell.exe' '-reference:tests\ShuddhoLipi.exe' 'tests\Spell.cs'
S=${1:?usage: c.sh <scratch folder>}; W=$(cygpath -w $S)
timeout 60 ./tests/spell.exe data/words.txt "$W\\avro.txt" - > $S/s1.txt 2>&1 & timeout 60 ./tests/spell.exe data/words.txt "$W\\avro.txt" "$W\\big" > $S/s2.txt 2>&1 & wait; cat $S/s1.txt; echo =====BIG; head -2 $S/s2.txt; tail -1 $S/s2.txt
