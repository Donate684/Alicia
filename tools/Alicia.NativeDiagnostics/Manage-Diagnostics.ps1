param(
    [Parameter(Mandatory = $true)]
    [ValidateSet('Build', 'Install', 'Restore')]
    [string]$Action,
    [string]$WorkspaceRoot = (Join-Path $PSScriptRoot '..\..\..'),
    [ValidatePattern('^[0-9A-Fa-f]{64}$')]
    [string]$BaselineSha256
)

$ErrorActionPreference = 'Stop'
$taskRoot = (Resolve-Path -LiteralPath $WorkspaceRoot).Path
$taskClient = Join-Path $taskRoot 'Client\ext.dll'
$taskNative = Join-Path $taskRoot 'Alicia\subprojects\Alicia.ClientPatch\patch'
if (!(Test-Path -LiteralPath (Join-Path $taskNative 'Cargo.toml'))) {
    throw 'Current subprojects/Alicia.ClientPatch/patch source is unavailable; refusing to build the retired Patch Client.'
}
$taskKey = (Get-FileHash -LiteralPath (Join-Path $taskNative 'Cargo.toml') -Algorithm SHA256).Hash.Substring(0, 12)
# Include the installation path so backups from two client copies cannot collide.
$taskSha = [Security.Cryptography.SHA256]::Create()
try {
    $taskPathHash = [BitConverter]::ToString($taskSha.ComputeHash([Text.Encoding]::UTF8.GetBytes($taskClient.ToLowerInvariant()))).Replace('-', '').Substring(0, 12)
} finally { $taskSha.Dispose() }
$taskStore = Join-Path $env:APPDATA "Alicia\native_diagnostics\$taskKey-$taskPathHash"
if ($BaselineSha256) {
    $BaselineSha256 = $BaselineSha256.ToUpperInvariant()
    # A newly verified normal loader gets a separate rollback slot. Never replace
    # an earlier installation's original backup or silently adopt an unknown DLL.
    $taskStore += '-' + $BaselineSha256.Substring(0, 12)
}
$taskPrepared = Join-Path $taskStore 'prepared.ext.dll'
$taskOriginal = Join-Path $taskStore 'original.ext.dll'
$taskManifest = Join-Path $taskStore 'installation.json'
New-Item -ItemType Directory -Force -Path $taskStore | Out-Null

if ($Action -eq 'Build') {
    # Compile a copy: leave the real loader sources and its build output untouched.
    $taskStage = Join-Path $taskStore ([Guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Path $taskStage | Out-Null
    Copy-Item -LiteralPath (Join-Path $taskNative 'Cargo.toml') -Destination $taskStage
    $taskLock = Join-Path $taskRoot 'Alicia\subprojects\Alicia.ClientPatch\Cargo.lock'
    if (Test-Path -LiteralPath $taskLock) {
        Copy-Item -LiteralPath $taskLock -Destination $taskStage
    }
    Copy-Item -LiteralPath (Join-Path $taskNative 'src') -Destination (Join-Path $taskStage 'src') -Recurse
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'alicia_diagnostics.rs') -Destination (Join-Path $taskStage 'src\alicia_diagnostics.rs')
    $taskLib = Join-Path $taskStage 'src\lib.rs'
    $taskText = [IO.File]::ReadAllText($taskLib)
    $taskAnchor = 'il2cpp::init().expect("Failed to init IL2CPP");'
    if (!$taskText.Contains('mod il2cpp;') -or !$taskText.Contains($taskAnchor)) {
        throw 'Loader source differs from the supported integration points; no source was modified.'
    }
    if (!$taskText.Contains('mod alicia_diagnostics;')) {
        $taskText = $taskText.Replace('mod il2cpp;', "mod il2cpp;`nmod alicia_diagnostics;")
        $taskText = $taskText.Replace($taskAnchor, "$taskAnchor`n    alicia_diagnostics::start();")
    } elseif (!$taskText.Contains('alicia_diagnostics::start();')) {
        throw 'Integrated collector has no startup call; refusing an ambiguous loader build.'
    }
    [IO.File]::WriteAllText($taskLib, $taskText, [Text.UTF8Encoding]::new($false))
    & cargo build --release --manifest-path (Join-Path $taskStage 'Cargo.toml') --target-dir (Join-Path $taskStore 'target')
    if ($LASTEXITCODE -ne 0) { throw 'Diagnostic loader compilation failed.' }
    Copy-Item -LiteralPath (Join-Path $taskStore 'target\release\ext.dll') -Destination $taskPrepared
    Write-Output "Prepared: $taskPrepared"
    Write-Output 'Not installed. Use -Action Install with the game closed when diagnostics are needed.'
    exit 0
}

if (Get-CimInstance Win32_Process -Filter "Name = 'Endfield_TAlpha.exe'") {
    throw 'Close the game before replacing its loader DLL. Alicia can remain open.'
}

if ($Action -eq 'Restore') {
    $taskState = Get-Content -LiteralPath $taskManifest -Raw | ConvertFrom-Json
    if ($taskState.Client -ne $taskClient) { throw 'Backup belongs to a different installation.' }
    if ((Get-FileHash -LiteralPath $taskOriginal -Algorithm SHA256).Hash -ne $taskState.OriginalSha256) {
        throw 'Original loader backup failed verification.'
    }
    if ($BaselineSha256 -and $taskState.OriginalSha256 -ne $BaselineSha256) {
        throw 'Original loader does not match the explicitly selected baseline.'
    }
    $taskCurrentHash = (Get-FileHash -LiteralPath $taskClient -Algorithm SHA256).Hash
    if ($taskCurrentHash -ne $taskState.OriginalSha256 -and $taskCurrentHash -ne $taskState.DiagnosticSha256) {
        throw 'Installed DLL has changed; refusing to overwrite an unknown loader.'
    }
    Copy-Item -LiteralPath $taskOriginal -Destination $taskClient
    if ((Get-FileHash -LiteralPath $taskClient -Algorithm SHA256).Hash -ne $taskState.OriginalSha256) {
        throw 'Restore readback failed verification.'
    }
    Write-Output 'Original loader restored. Diagnostics are disabled.'
    exit 0
}

if (!(Test-Path -LiteralPath $taskPrepared)) { throw 'Run -Action Build first.' }
$taskCurrentHash = (Get-FileHash -LiteralPath $taskClient -Algorithm SHA256).Hash
$taskPreparedHash = (Get-FileHash -LiteralPath $taskPrepared -Algorithm SHA256).Hash
if (Test-Path -LiteralPath $taskManifest) {
    $taskState = Get-Content -LiteralPath $taskManifest -Raw | ConvertFrom-Json
    if ($BaselineSha256 -and $taskState.OriginalSha256 -ne $BaselineSha256) {
        throw 'Installation rollback does not match the explicitly selected baseline.'
    }
    if ($taskState.Client -ne $taskClient -or
        ($taskCurrentHash -ne $taskState.OriginalSha256 -and $taskCurrentHash -ne $taskState.DiagnosticSha256)) {
        throw 'Installed loader differs from the verified installation.'
    }
    if ((Get-FileHash -LiteralPath $taskOriginal -Algorithm SHA256).Hash -ne $taskState.OriginalSha256) {
        throw 'Original loader backup failed verification.'
    }
} else {
    if ($BaselineSha256 -and $taskCurrentHash -ne $BaselineSha256) {
        throw 'Current loader does not match the explicitly selected baseline.'
    }
    Copy-Item -LiteralPath $taskClient -Destination $taskOriginal
    if ((Get-FileHash -LiteralPath $taskOriginal -Algorithm SHA256).Hash -ne $taskCurrentHash) {
        throw 'Original loader backup failed verification.'
    }
    $taskState = [pscustomobject]@{ Client = $taskClient; OriginalSha256 = $taskCurrentHash; DiagnosticSha256 = $taskPreparedHash }
}
$taskState.DiagnosticSha256 = $taskPreparedHash
$taskManifestTemp = $taskManifest + '.tmp'
[IO.File]::WriteAllText($taskManifestTemp, ($taskState | ConvertTo-Json), [Text.UTF8Encoding]::new($false))
Move-Item -LiteralPath $taskManifestTemp -Destination $taskManifest -Force
try {
    Copy-Item -LiteralPath $taskPrepared -Destination $taskClient
    if ((Get-FileHash -LiteralPath $taskClient -Algorithm SHA256).Hash -ne $taskPreparedHash) {
        throw 'Installed diagnostic loader failed verification.'
    }
    $taskTargets = Join-Path $taskRoot 'Client\AliciaDiagnostics.targets.tsv'
    if (!(Test-Path -LiteralPath $taskTargets)) {
        Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'targets.tsv') -Destination $taskTargets
    }
} catch {
    Copy-Item -LiteralPath $taskOriginal -Destination $taskClient
    throw
}
Write-Output "Installed with verified rollback: $taskStore"
Write-Output 'Targets can be edited while the game runs; each change creates a new capture.'
