<#
.SYNOPSIS
  Restores one database from the encrypted backups, to the newest moment or to a moment you choose.
  It always makes a new database with the name of -To. It never writes over one that is there.
.EXAMPLE
  ./restore.ps1 -Server localhost -Folder /mnt/copy -Database Erp_Shared -To Erp_Shared_Back -KeyFile ~/erp-backup.key -At 2027-01-15T10:30:00Z
.PARAMETER KeyFile
  The private key of the backups. Bring it for the restore, and take it away after it.
.PARAMETER WorkFolder
  A folder that SQL Server can read. The open files are deleted at the end.
#>
param(
    [Parameter(Mandatory)] [string] $Server,
    [Parameter(Mandatory)] [string] $Folder,
    [Parameter(Mandatory)] [string] $Database,
    [Parameter(Mandatory)] [string] $To,
    [Parameter(Mandatory)] [string] $KeyFile,
    [Nullable[datetimeoffset]] $At,
    [string] $WorkFolder = $Folder
)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/sql.ps1"

if ($To -notmatch '^[A-Za-z][A-Za-z0-9_]*$') { throw "Use letters, digits and _ only: $To" }
if (Invoke-Sql "select name from sys.databases where name = '$To'") { throw "$To is on the server already. Choose another name." }

$moment = if ($At) { $At.UtcDateTime } else { [datetime]::MaxValue }
$files = @(Get-BackupFile $Folder $Database)
$full = $files | Where-Object { $_.Kind -eq 'full' -and $_.Time -le $moment } | Select-Object -Last 1
if (-not $full) { throw "There is no full backup of $Database before that moment in $Folder." }
$after = @($files | Where-Object { $_.Kind -eq 'log' -and $_.Time -gt $full.Time })
# The log that holds the moment is the first one that was made after it.
$logs = @($after | Where-Object { $_.Time -le $moment }) + @($after | Where-Object { $_.Time -gt $moment } | Select-Object -First 1)
if ($At -and -not ($after | Where-Object { $_.Time -gt $moment })) { throw "The backups of $Database end before that moment. Leave out -At for the newest one." }

$work = Join-Path $WorkFolder "restore-$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory $work | Out-Null
function Open-File($File) {
    $zip = Join-Path $work "$($File.Name).gz"
    $plain = Join-Path $work $File.Name.Replace('.gz.age', '.bak')
    & age --decrypt --identity $KeyFile --output $zip $File.Path
    if ($LASTEXITCODE -ne 0) { throw "age could not open $($File.Name). Is it the right key?" }
    Expand-FromGzip $zip $plain
    Remove-Item $zip
    $plain
}
try {
    $plain = Open-File $full
    $folders = (Invoke-Sql "select cast(serverproperty('InstanceDefaultDataPath') as nvarchar(400)), cast(serverproperty('InstanceDefaultLogPath') as nvarchar(400))").Split('|')
    $moves = Invoke-Sql "restore filelistonly from disk = N'$(Get-FreeText $plain)'" | ForEach-Object {
        $part = $_.Split('|')
        $isLog = $part[2] -eq 'L'
        $path = "$($folders[[int] $isLog])$To.$($part[0]).$(if ($isLog) { 'ldf' } else { 'mdf' })"
        "move N'$(Get-FreeText $part[0])' to N'$(Get-FreeText $path)'"
    }
    Invoke-Sql "restore database [$To] from disk = N'$(Get-FreeText $plain)' with $($moves -join ', '), checksum, norecovery" | Out-Null
    Remove-Item $plain

    $stop = ''
    if ($At) {
        # SQL Server reads the moment in its own time zone.
        $minutes = [int] (Invoke-Sql 'select datediff(minute, sysutcdatetime(), sysdatetime())')
        $stop = ", stopat = '$($moment.AddMinutes($minutes).ToString('yyyy-MM-ddTHH:mm:ss.fff'))'"
    }
    foreach ($log in $logs) {
        $plain = Open-File $log
        Invoke-Sql "restore log [$To] from disk = N'$(Get-FreeText $plain)' with checksum, norecovery$stop" | Out-Null
        Remove-Item $plain
    }
    Invoke-Sql "restore database [$To] with recovery" | Out-Null
} catch {
    # Only the database that this script began.
    Invoke-Sql "if exists (select 1 from sys.databases where name = '$To' and state_desc = 'RESTORING') drop database [$To]" | Out-Null
    throw
} finally {
    Remove-Item $work -Recurse -Force
}
Write-Output "$Database is in $To, from $($full.Name) and $($logs.Count) logs. Next: deploy/README.md, part 4."
