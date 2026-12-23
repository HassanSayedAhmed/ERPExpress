<#
.SYNOPSIS
  Prepares a new SQL Server for the platform: the databases, the two logins of the app, and the settings files.
  Run it once for each server. It never deletes or changes a database that is there.
.PARAMETER Server
  The address of the server. The admin login comes from SQLCMDUSER and SQLCMDPASSWORD, or from Windows.
.PARAMETER Dedicated
  Names of dedicated company stores, for example stylecorner. The shared store is always made.
.PARAMETER Out
  An empty folder for app.env and migrator.env. They hold passwords.
#>
param(
    [Parameter(Mandatory)] [string] $Server,
    [string[]] $Dedicated = @(),
    [string] $Prefix = 'Erp',
    [Parameter(Mandatory)] [string] $Out,
    [string] $DataFolder = '/var/lib/erp'
)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/../backup/sql.ps1"

foreach ($name in @($Prefix) + $Dedicated) {
    if ($name -notmatch '^[A-Za-z][A-Za-z0-9]{0,30}$') { throw "Use letters and digits only: $name" }
}
if ((Test-Path $Out) -and (Get-ChildItem $Out)) { throw "$Out is not empty." }

function New-Password {
    $bytes = New-Object byte[] 24
    $random = [Security.Cryptography.RandomNumberGenerator]::Create()
    $random.GetBytes($bytes)
    $random.Dispose()
    # The end meets the password rules of the server, whatever the bytes are.
    [BitConverter]::ToString($bytes).Replace('-', '').ToLowerInvariant() + 'Aa1!'
}

$stores = [ordered]@{ shared = "${Prefix}_Shared" }
foreach ($name in $Dedicated) { $stores[$name.ToLowerInvariant()] = "${Prefix}_$name" }
$databases = @("${Prefix}_Platform") + @($stores.Values)
$found = Invoke-Sql "select name from sys.databases where name in ($(($databases | ForEach-Object { "'$_'" }) -join ',')) union all select name from sys.server_principals where name in ('${Prefix}_app', '${Prefix}_reader')"
if ($found) { throw "These are on the server already: $($found -join ', ')." }

$app = New-Password
$reader = New-Password
Invoke-Sql "create login [${Prefix}_app] with password = '$app'; create login [${Prefix}_reader] with password = '$reader';" | Out-Null
foreach ($database in $databases) {
    Invoke-Sql "create database [$database];" | Out-Null
    # Full recovery: the log backups every 15 minutes need it.
    Invoke-Sql "alter database [$database] set recovery full; alter database [$database] set read_committed_snapshot on;" | Out-Null
    Invoke-Sql "create user erp_app for login [${Prefix}_app]; create user erp_reader for login [${Prefix}_reader];" $database | Out-Null
}

function Get-Connection([string] $Database, [string] $User, [string] $Password) {
    "Server=$Server;Database=$Database;User ID=$User;Password=$Password;Encrypt=true;TrustServerCertificate=true"
}
function Get-AdminConnection([string] $Database) {
    if ($env:SQLCMDUSER) { return Get-Connection $Database $env:SQLCMDUSER $env:SQLCMDPASSWORD }
    "Server=$Server;Database=$Database;Integrated Security=true;Encrypt=true;TrustServerCertificate=true"
}

$appLines = @("Stores__Platform=$(Get-Connection "${Prefix}_Platform" "${Prefix}_app" $app)")
$adminLines = @("Migrator__Platform=$(Get-AdminConnection "${Prefix}_Platform")")
foreach ($store in $stores.Keys) {
    $appLines += "Stores__Company__$store=$(Get-Connection $stores[$store] "${Prefix}_app" $app)"
    $appLines += "Stores__Reader__$store=$(Get-Connection $stores[$store] "${Prefix}_reader" $reader)"
    $adminLines += "Migrator__Company__$store=$(Get-AdminConnection $stores[$store])"
}
$appLines += "Secrets__KeyFolder=$DataFolder/keys"
$appLines += "AuditSeal__CopyFolder=$DataFolder/seals"

New-Item -ItemType Directory -Force $Out | Out-Null
# Without the mark at the start of the file: systemd would read it as a part of the first name.
$utf8 = New-Object Text.UTF8Encoding $false
$folder = (Resolve-Path $Out).ProviderPath
[IO.File]::WriteAllLines((Join-Path $folder 'app.env'), [string[]] $appLines, $utf8)
[IO.File]::WriteAllLines((Join-Path $folder 'migrator.env'), [string[]] ($appLines + $adminLines), $utf8)
Write-Output "Made $($databases -join ', '). The settings with the passwords are in $folder."
