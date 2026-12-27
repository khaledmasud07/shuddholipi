# usage: e2e.sh <name> [setting]   needs the screen, so run one at a time
printf 'Key=F8\r\nInstance=test\r\nWelcomed=1\r\n%s\r\n' "$2" > tests/settings.ini
timeout 50 ./tests/e2e.exe 'tests\ShuddhoLipi.exe'
