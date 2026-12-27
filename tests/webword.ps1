# Feeds the HTML that the copy button produces to Word's HTML importer and checks text and fonts.
param($File); [Console]::OutputEncoding=[Text.Encoding]::UTF8
$w=New-Object -ComObject Word.Application
try { $d=$w.Documents.Add(); $w.Selection.InsertFile($File); foreach($p in $d.Paragraphs){ foreach($r in $p.Range.Words){ "[$($r.Text)] $($r.Font.Name)" } } } finally { try{$d.Close([ref]0)}catch{}; $w.Quit([ref]0) }
