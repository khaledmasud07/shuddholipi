# Large local check: uses the word list of an installed Avro as test data (not shipped).
S=$1; DB='C:\ProgramData\Avro Keyboard\Database.db3'
: > $S/avro.txt
for t in $(./tests/db.exe "$DB" "select name from sqlite_master where sql like '%Words%'" | tr -d '\r'); do ./tests/db.exe "$DB" "select Words from \"$t\"" >> $S/avro.txt; done
wc -l < $S/avro.txt
./tests/tests.exe conv "$(cygpath -w $S/avro.txt)" "$(cygpath -w $S/avro.tsv)" > $S/conv.txt; tail -1 $S/conv.txt
grep ^BAD $S/conv.txt | awk 'NR%'$(( $(grep -c ^BAD $S/conv.txt)/25+1 ))'==0'
echo "--- clusters with hasanta"
grep ^hasanta $S/conv.txt | perl -CSD -Mutf8 -ne 'my(undef,$w)=split; while($w=~/((?:[ক-হড়ঢ়য়]\x{9BC}?্)+[ক-হড়ঢ়য়]\x{9BC}?)/g){$c{$1}++;$e{$1}=$w} END{print join("  ",map{"$_:$c{$_}($e{$_})"} (grep{defined}(sort{$c{$b}<=>$c{$a}}keys %c)[0..99])),"\n"}'
