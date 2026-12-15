# =============================================================================
# GAZIDEN - FAZ 6.5.4: Native Executable Admin Listing & Moderation Smoke Launcher
# =============================================================================
# Amac:
#   Gaziden-VTYS-Proje.exe --admin-listing-smoke-test --allow-write modunu
#   calistirarak gecici ilan fixture'i uzerinde Admin ilan listeleme, detay,
#   guncelleme (sp_update_listing + 40001), kisitlama (sp_restrict_listing),
#   mukerrer kisitlama reddi (P0001), kisitlama kaldirma
#   (sp_remove_listing_restriction), moderasyon gecmisi, 42501 yetki reddi
#   ve silme (sp_delete_listing) senaryolarini dogrulamak.
#
# Guvenlik:
#   - Varsayilan olarak -AllowWrite olmadan yazma testi calistirilmaz.
#   - Mevcut seed ilanlarina dokunulmaz; gecici ilan finally'de temizlenir.
#   - GAZIDEN_DB_CONN baglanti dizesi ve parolalar ciktiya yazilmaz.
#
# Calistirma:
#   powershell -ExecutionPolicy Bypass -File database\setup\test_admin_listing_smoke.ps1 -Configuration Release -AllowWrite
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
    Write-Error "Guvenlik geregi yazma smoke testi varsayilan olarak kapalidir. Kontrollu gecici ilan fixture'i ile calistirmak icin -AllowWrite parametresiyle calistirin."
    exit 1
}

if (-not (Test-Path $exePath)) {
    Write-Error "Derlenmis uygulama bulunamadi: $exePath. Once projeyi ($Configuration) derleyin."
    exit 1
}

if (-not (Test-Path $configPath)) {
    Write-Error "Uygulama yapilandirma dosyasi (binding redirects) bulunamadi: $configPath."
    exit 1
}

if ([string]::IsNullOrWhiteSpace($env:GAZIDEN_DB_CONN)) {
    Write-Error "GAZIDEN_DB_CONN ortam degiskeni tanimli degil."
    exit 1
}

$utf8NoBom = New-Object System.Text.UTF8Encoding($false, $true)
$psi = New-Object System.Diagnostics.ProcessStartInfo
$psi.FileName = $exePath
$psi.Arguments = "--admin-listing-smoke-test --allow-write"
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
        Write-Error "Admin Listing smoke test sureci baslatilamadi: $exePath"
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
