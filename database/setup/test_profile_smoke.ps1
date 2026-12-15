# =============================================================================
# GAZİDEN — FAZ 6.4.6: Native Executable Kontrollü Profil Smoke Test Launcher
# =============================================================================
# Amaç:
#   Gaziden-VTYS-Proje.exe --profile-smoke-test --allow-write modunu
#   çalıştırarak benzersiz e-postalı tek bir geçici standart kullanıcı üzerinde
#   12 profil, istatistik, oturum senkronizasyonu ve parola senaryosunu doğrulamak
#   ve test sonunda geçici hesabı temizlemek.
#
# Güvenlik:
#   - Varsayılan olarak -AllowWrite verilmeden veritabanına yazma yapılmaz.
#   - Mevcut seed hesaplarının veya gerçek kullanıcıların profil/parola bilgilerine
#     kesinlikle dokunulmaz.
#   - Test parolaları ve hash değerleri stdout/stderr çıktısına yazılmaz.
#
# Çalıştırma:
#   powershell -ExecutionPolicy Bypass -File database\setup\test_profile_smoke.ps1 -Configuration Release -AllowWrite
# =============================================================================

param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",
    [switch]$AllowWrite
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$binDir = Join-Path $repoRoot "Gaziden-VTYS-Proje\bin\$Configuration"
$exePath = Join-Path $binDir "Gaziden-VTYS-Proje.exe"
$configPath = "$exePath.config"

if (-not $AllowWrite) {
    Write-Error "Güvenlik gereği profil yazma smoke testi varsayılan olarak kapalıdır. Kontrollü geçici kullanıcı fixture'ı üzerinde çalıştırmak için -AllowWrite parametresiyle çalıştırın."
    exit 1
}

if (-not (Test-Path $exePath)) {
    Write-Error "Derlenmiş uygulama bulunamadı: $exePath. Önce projeyi ($Configuration) derleyin."
    exit 1
}

if (-not (Test-Path $configPath)) {
    Write-Error "Uygulama yapılandırma dosyası (binding redirects) bulunamadı: $configPath."
    exit 1
}

if ([string]::IsNullOrWhiteSpace($env:GAZIDEN_DB_CONN)) {
    Write-Error "GAZIDEN_DB_CONN ortam değişkeni tanımlı değil."
    exit 1
}

$utf8NoBom = New-Object System.Text.UTF8Encoding($false, $true)
$psi = New-Object System.Diagnostics.ProcessStartInfo
$psi.FileName = $exePath
$psi.Arguments = "--profile-smoke-test --allow-write"
$psi.WorkingDirectory = $binDir
$psi.UseShellExecute = $false
$psi.RedirectStandardOutput = $true
$psi.RedirectStandardError = $true
$psi.CreateNoWindow = $true
$psi.StandardOutputEncoding = $utf8NoBom
$psi.StandardErrorEncoding = $utf8NoBom

$process = New-Object System.Diagnostics.Process
$process.StartInfo = $psi

try {
    if (-not $process.Start()) {
        Write-Error "Profil smoke test süreci başlatılamadı: $exePath"
        exit 1
    }

    $stdoutTask = $process.StandardOutput.ReadToEndAsync()
    $stderrTask = $process.StandardError.ReadToEndAsync()

    $process.WaitForExit()
    $stdout = $stdoutTask.GetAwaiter().GetResult()
    $stderr = $stderrTask.GetAwaiter().GetResult()
    $exitCode = $process.ExitCode

    if (-not [string]::IsNullOrWhiteSpace($stdout)) { Write-Host $stdout.TrimEnd() }
    if (-not [string]::IsNullOrWhiteSpace($stderr)) { Write-Host $stderr.TrimEnd() -ForegroundColor Red }

    Write-Host "Process Exit Code    : $exitCode"
    exit $exitCode
}
finally {
    $process.Dispose()
}
