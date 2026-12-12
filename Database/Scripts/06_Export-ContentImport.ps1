param(
  [string]$ConnectionString = 'Server=localhost;Database=NesraTekinPortfolioDb;Integrated Security=True;TrustServerCertificate=True',
  [Parameter(Mandatory)] [string]$OutFile
)
# Yerel veritabanındaki içerik tablolarından tek komutluk (GO içermeyen) bir aktarım betiği üretir.
# Kimlik (AspNet*), mesajlar ve migration geçmişi aktarılmaz.
# Tablo adlarında şema yazılmaz: Plesk gibi ortamlarda tablolar kullanıcının varsayılan şemasındadır (dbo olmayabilir).
$ErrorActionPreference = 'Stop'
$inv = [Globalization.CultureInfo]::InvariantCulture

# Ekleme sırası (üst tablo önce). Silme bunun tersi sırayla yapılır.
$tables = 'SiteSettings','Abouts','Features','Contacts','SocialMedias','Services','Skills',
          'Experiences','Educations','Certificates','Testimonials','Portfolios','PortfolioImages'

function Format-SqlValue($v) {
  if ($v -is [DBNull] -or $null -eq $v) { return 'NULL' }
  switch ($v.GetType().FullName) {
    'System.String'         { return "N'" + $v.Replace("'", "''") + "'" }
    'System.Boolean'        { if ($v) { return '1' } else { return '0' } }
    'System.DateTime'       { return "'" + $v.ToString('yyyy-MM-ddTHH:mm:ss.fffffff', $inv) + "'" }
    'System.DateTimeOffset' { return "'" + $v.ToString('yyyy-MM-ddTHH:mm:ss.fffffffzzz', $inv) + "'" }
    'System.Guid'           { return "'" + $v.ToString() + "'" }
    'System.Byte[]'         { return '0x' + (($v | ForEach-Object { $_.ToString('X2') }) -join '') }
    default                 { return ([IFormattable]$v).ToString($null, $inv) }
  }
}

$conn = New-Object System.Data.SqlClient.SqlConnection $ConnectionString
$conn.Open()
$sb = New-Object System.Text.StringBuilder
[void]$sb.AppendLine('-- Nesra Tekin Portfolio: içerik aktarım betiği (otomatik üretildi ' + (Get-Date -Format 'yyyy-MM-dd HH:mm') + ')')
[void]$sb.AppendLine('-- Uygulama bu dosyayı açılışta tek transaction içinde bir kez çalıştırır. GO kullanılmaz.')
[void]$sb.AppendLine('SET NOCOUNT ON;')
[void]$sb.AppendLine('SET XACT_ABORT ON;')
for ($i = $tables.Count - 1; $i -ge 0; $i--) { [void]$sb.AppendLine("DELETE FROM [$($tables[$i])];") }

$summary = @()
foreach ($t in $tables) {
  $cmd = $conn.CreateCommand()
  $cmd.CommandText = "SELECT c.name, c.is_identity FROM sys.columns c WHERE c.object_id = OBJECT_ID('$t') AND c.is_computed = 0 AND TYPE_NAME(c.system_type_id) NOT IN ('timestamp','rowversion') ORDER BY c.column_id"
  $r = $cmd.ExecuteReader(); $cols = @(); $hasIdentity = $false; $idCol = $null
  while ($r.Read()) { $cols += $r.GetString(0); if ($r.GetBoolean(1)) { $hasIdentity = $true; $idCol = $r.GetString(0) } }
  $r.Close()
  $colList = ($cols | ForEach-Object { "[$_]" }) -join ', '

  $cmd.CommandText = "SELECT $colList FROM [$t] ORDER BY 1"
  $r = $cmd.ExecuteReader(); $rows = 0
  if ($hasIdentity) { [void]$sb.AppendLine("SET IDENTITY_INSERT [$t] ON;") }
  while ($r.Read()) {
    $vals = for ($c = 0; $c -lt $r.FieldCount; $c++) { Format-SqlValue $r.GetValue($c) }
    [void]$sb.AppendLine("INSERT INTO [$t] ($colList) VALUES (" + ($vals -join ', ') + ");")
    $rows++
  }
  $r.Close()
  if ($hasIdentity) {
    [void]$sb.AppendLine("SET IDENTITY_INSERT [$t] OFF;")
    # Sonraki eklemelerin çakışmaması için kimlik sayacını mevcut en büyük değere ayarla.
    [void]$sb.AppendLine("IF EXISTS (SELECT 1 FROM [$t]) BEGIN DECLARE @max_$t INT = (SELECT MAX([$idCol]) FROM [$t]); DBCC CHECKIDENT ('[$t]', RESEED, @max_$t) WITH NO_INFOMSGS; END")
  }
  $summary += "{0,-16} {1} satır" -f $t, $rows
}
$conn.Close()
[IO.File]::WriteAllText($OutFile, $sb.ToString(), (New-Object System.Text.UTF8Encoding($true)))
$summary
