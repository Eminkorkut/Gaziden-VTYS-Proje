# =============================================================================
# GAZİDEN — FAZ 6.2: Native Executable PostgreSQL Bağlantı Smoke Test Launcher
# =============================================================================
# Amaç:
#   Gaziden-VTYS-Proje.exe uygulamasını kendi .NET Framework 4.7.2 runtime ve
#   Gaziden-VTYS-Proje.exe.config binding redirect yapılandırmasıyla ayrı bir
#   süreç olarak --db-smoke-test modunda çalıştırmak.
#
# Ön koşul:
#   1. database/setup/01_application_role.sql uygulanmış ve gaziden_app parolası atanmış olmalıdır.
#   2. $env:GAZIDEN_DB_CONN = "Host=localhost;Port=5432;Database=gaziden_db;Username=gaziden_app;Password=<PAROLA>"
#   3. Gaziden-VTYS-Proje Debug veya Release olarak derlenmiş olmalıdır.
#
# Çalıştırma:
#   powershell -ExecutionPolicy Bypass -File database\setup\test_connection_smoke.ps1 -Configuration Release
# =============================================================================

param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Debug"
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$binDir = Join-Path $repoRoot "Gaziden-VTYS-Proje\bin\$Configuration"
$exePath = Join-Path $binDir "Gaziden-VTYS-Proje.exe"
$configPath = "$exePath.config"

if (-not (Test-Path $exePath)) {
    Write-Error "Derlenmiş uygulama bulunamadı: $exePath. Önce projeyi ($Configuration) derleyin."
    exit 1
}

if (-not (Test-Path $configPath)) {
    Write-Error "Uygulama yapılandırma dosyası (binding redirects) bulunamadı: $configPath."
    exit 1
}

if ([string]::IsNullOrWhiteSpace($env:GAZIDEN_DB_CONN)) {
    Write-Error "GAZIDEN_DB_CONN ortam değişkeni tanımlı değil. Parolayı yalnızca oturum ortam değişkeni üzerinden verin."
    exit 1
}

$psi = New-Object System.Diagnostics.ProcessStartInfo
$psi.FileName = $exePath
$psi.Arguments = "--db-smoke-test"
$psi.WorkingDirectory = $binDir
$psi.UseShellExecute = $false
$psi.RedirectStandardOutput = $true
$psi.RedirectStandardError = $true
$psi.CreateNoWindow = $true
$psi.StandardOutputEncoding = [System.Text.Encoding]::UTF8
$psi.StandardErrorEncoding = [System.Text.Encoding]::UTF8

$process = New-Object System.Diagnostics.Process
$process.StartInfo = $psi

try {
    $started = $process.Start()
    if (-not $started) {
        Write-Error "Smoke test süreci başlatılamadı: $exePath"
        exit 1
    }

    # Deadlock önlemek için stdout ve stderr asenkron okunur
    $stdoutTask = $process.StandardOutput.ReadToEndAsync()
    $stderrTask = $process.StandardError.ReadToEndAsync()

    $process.WaitForExit()
    $stdout = $stdoutTask.GetAwaiter().GetResult()
    $stderr = $stderrTask.GetAwaiter().GetResult()
    $exitCode = $process.ExitCode

    if (-not [string]::IsNullOrWhiteSpace($stdout)) {
        Write-Host $stdout.TrimEnd()
    }

    if (-not [string]::IsNullOrWhiteSpace($stderr)) {
        Write-Host $stderr.TrimEnd() -ForegroundColor Red
    }

    Write-Host "Process Exit Code    : $exitCode"
    exit $exitCode
}
finally {
    $process.Dispose()
}
