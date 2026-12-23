# Shared by the scripts of this folder. Uses $Server of the caller.
# The login comes from SQLCMDUSER and SQLCMDPASSWORD, so no password is in a command line.

function Invoke-Sql([string] $Query, [string] $Database = 'master') {
    $command = @('-S', $Server, '-d', $Database, '-C', '-b', '-I', '-h', '-1', '-W', '-s', '|', '-Q', "set nocount on; $Query")
    if (-not $env:SQLCMDUSER) { $command += '-E' }
    $answer = & sqlcmd @command
    if ($LASTEXITCODE -ne 0) { throw "SQL Server refused: $($answer -join ' ')" }
    $answer | Where-Object { $_ -and $_.Trim() }
}

function Get-FreeText([string] $Text) { $Text.Replace("'", "''") }

function Compress-ToGzip([string] $From, [string] $To) {
    $source = [IO.File]::OpenRead($From)
    try {
        $target = [IO.File]::Create($To)
        $zip = New-Object IO.Compression.GZipStream $target, ([IO.Compression.CompressionLevel]::Fastest)
        try { $source.CopyTo($zip) } finally { $zip.Dispose(); $target.Dispose() }
    } finally { $source.Dispose() }
}

function Expand-FromGzip([string] $From, [string] $To) {
    $source = [IO.File]::OpenRead($From)
    try {
        $zip = New-Object IO.Compression.GZipStream $source, ([IO.Compression.CompressionMode]::Decompress)
        $target = [IO.File]::Create($To)
        try { $zip.CopyTo($target) } finally { $target.Dispose(); $zip.Dispose() }
    } finally { $source.Dispose() }
}

# Files are named <database>.<time in UTC>.<full or log>.gz.age
function Get-BackupFile([string] $Folder, [string] $Database) {
    Get-ChildItem -Path $Folder -Filter "$Database.*.gz.age" | ForEach-Object {
        if ($_.Name -match "^$([regex]::Escape($Database))\.(\d{8}T\d{6}Z)\.(full|log)\.gz\.age$") {
            $time = [datetime]::ParseExact($Matches[1], "yyyyMMdd'T'HHmmss'Z'", [cultureinfo]::InvariantCulture, 'AssumeUniversal, AdjustToUniversal')
            [pscustomobject]@{ Path = $_.FullName; Name = $_.Name; Time = $time; Kind = $Matches[2] }
        }
    } | Sort-Object Time
}
