<#
.SYNOPSIS
  Backs up every database of the platform: full each night, log every 15 minutes (T-26). Each file is compressed,
  encrypted for the owner's public key, and copied to another place. This server cannot open its own backups.
.NOTES
  From the environment (see deploy/README.md):
    ERP_SQL_SERVER, SQLCMDUSER, SQLCMDPASSWORD
    ERP_BACKUP_DATABASES   names with a comma between them
    ERP_BACKUP_FOLDER      on this server
    ERP_BACKUP_COPY        a folder that is on another machine
    ERP_BACKUP_KEY         the public key, age1...
    ERP_BACKUP_FILES       folders to save with each full backup: the keys and the seals
    ERP_BACKUP_KEEP_DAYS   30 when empty
#>
param([Parameter(Mandatory)] [ValidateSet('full', 'log')] [string] $Kind)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/sql.ps1"

function Get-Needed([string] $Name) {
    $value = [Environment]::GetEnvironmentVariable($Name)
    if (-not $value) { throw "Set $Name." }
    $value
}
$Server = Get-Needed 'ERP_SQL_SERVER'
$databases = (Get-Needed 'ERP_BACKUP_DATABASES').Split(',').Trim()
$folder = Get-Needed 'ERP_BACKUP_FOLDER'
$copy = Get-Needed 'ERP_BACKUP_COPY'
$key = Get-Needed 'ERP_BACKUP_KEY'
if ($key -notmatch '^age1[a-z0-9]+$') { throw 'ERP_BACKUP_KEY is not a public key of age. Never put the private key on this server.' }
$keepDays = if ($env:ERP_BACKUP_KEEP_DAYS) { [int] $env:ERP_BACKUP_KEEP_DAYS } else { 30 }

function Save-File([string] $Plain, [string] $Name) {
    $target = Join-Path $folder $Name
    $zip = "$Plain.gz"
    try {
        Compress-ToGzip $Plain $zip
        & age --recipient $key --output "$target.part" $zip
        if ($LASTEXITCODE -ne 0) { throw "age could not encrypt $Name." }
        Move-Item "$target.part" $target
    } finally {
        Remove-Item $Plain, $zip, "$target.part" -Force -ErrorAction SilentlyContinue
    }
    # A half copy must never look like a backup.
    Copy-Item $target (Join-Path $copy "$Name.part")
    if ((Get-FileHash $target).Hash -ne (Get-FileHash (Join-Path $copy "$Name.part")).Hash) { throw "The copy of $Name is not the same." }
    Move-Item (Join-Path $copy "$Name.part") (Join-Path $copy $Name)
    Write-Output "$Name saved"
}

function Save-Folder([string[]] $From, [string] $Zip) {
    $count = @(Get-ChildItem -Path $From -Recurse -File -Force -ErrorAction Stop).Count
    Compress-Archive -Path $From -DestinationPath $Zip -ErrorAction Stop
    # A file that could not be read must stop the backup, not disappear from it.
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $open = [IO.Compression.ZipFile]::OpenRead($Zip)
    try { $saved = @($open.Entries | Where-Object { $_.Name }).Count } finally { $open.Dispose() }
    if ($saved -lt $count) {
        Remove-Item $Zip -Force
        throw "Only $saved of $count files were saved."
    }
}

function Remove-OldFile([string] $Database) {
    foreach ($place in $folder, $copy) {
        $files = @(Get-BackupFile $place $Database)
        $limit = [datetime]::UtcNow.AddDays(-$keepDays)
        # The newest full backup before the limit stays, because the logs after it need it.
        $start = $files | Where-Object { $_.Kind -eq 'full' -and $_.Time -le $limit } | Select-Object -Last 1
        if ($start) { $files | Where-Object { $_.Time -lt $start.Time } | ForEach-Object { Remove-Item $_.Path } }
    }
}

New-Item -ItemType Directory -Force $folder | Out-Null
if (-not (Test-Path $copy)) { throw "$copy is not there. Is the other place connected?" }
$faults = @()
foreach ($database in $databases) {
    # One fault must not stop the other databases.
    try {
        $name = "$database.$([datetime]::UtcNow.ToString("yyyyMMdd'T'HHmmss'Z'")).$Kind"
        $plain = Join-Path $folder $name
        $what = if ($Kind -eq 'full') { 'database' } else { 'log' }
        Invoke-Sql "backup $what [$database] to disk = N'$(Get-FreeText $plain)' with checksum, init, format;" | Out-Null
        Save-File $plain "$name.gz.age"
        if ($Kind -eq 'full') { Remove-OldFile $database }
    } catch {
        $faults += "${database}: $($_.Exception.Message)"
    }
}
if ($Kind -eq 'full' -and $env:ERP_BACKUP_FILES) {
    # Without the keys, every second factor in a restored database is lost.
    try {
        $name = "files.$([datetime]::UtcNow.ToString("yyyyMMdd'T'HHmmss'Z'")).full"
        $plain = Join-Path $folder "$name.zip"
        Save-Folder $env:ERP_BACKUP_FILES.Split(',').Trim() $plain
        Save-File $plain "$name.gz.age"
        Remove-OldFile 'files'
    } catch {
        $faults += "files: $($_.Exception.Message)"
    }
}
if ($faults) { throw "Backup failed. $($faults -join ' | ')" }
