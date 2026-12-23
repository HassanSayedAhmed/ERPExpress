<#
.SYNOPSIS
  The restore test of each week (T-26). Restores every database beside the real ones, checks it, and deletes the test copy.
  Run it on a machine that is not the live server, because it needs the private key and memory.
#>
param(
    [Parameter(Mandatory)] [string] $Server,
    [Parameter(Mandatory)] [string] $Folder,
    [Parameter(Mandatory)] [string[]] $Databases,
    [Parameter(Mandatory)] [string] $KeyFile,
    [string] $WorkFolder = $Folder,
    [int] $NotOlderThanMinutes = 60
)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/sql.ps1"

$faults = @()
foreach ($database in $Databases) {
    $copy = "RestoreTest_$([guid]::NewGuid().ToString('N').Substring(0, 8))_$database"
    $made = $false
    try {
        $last = Get-BackupFile $Folder $database | Select-Object -Last 1
        if (-not $last -or $last.Time -lt [datetime]::UtcNow.AddMinutes(-$NotOlderThanMinutes)) { throw 'The newest backup is too old. Do the backups still run?' }
        & "$PSScriptRoot/restore.ps1" -Server $Server -Folder $Folder -Database $database -To $copy -KeyFile $KeyFile -WorkFolder $WorkFolder | Out-Null
        $made = $true
        Invoke-Sql "dbcc checkdb ([$copy]) with no_infomsgs, all_errormsgs" | Out-Null
        $tables = Invoke-Sql "select count(*) from sys.tables" $copy
        if ([int] $tables -eq 0) { throw 'The restored database is empty.' }
        Write-Output "${database}: good, $tables tables, up to $($last.Time.ToString('u'))"
    } catch {
        $faults += "${database}: $($_.Exception.Message)"
    } finally {
        if ($made) { Invoke-Sql "drop database [$copy]" | Out-Null }
    }
}
if ($faults) { throw "The restore test failed. $($faults -join ' | ')" }
