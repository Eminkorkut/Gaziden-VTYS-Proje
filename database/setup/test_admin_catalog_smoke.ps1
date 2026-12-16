# =============================================================================
# GAZIDEN - FAZ 6.5.5: Native Executable Admin Vehicle Catalog Smoke Launcher
# =============================================================================
# Amac:
#   Gaziden-VTYS-Proje.exe --admin-catalog-smoke-test --allow-write modunu
#   calistirarak gecici marka/model/ilan fixture'i uzerinde vw_brand_statistics,
#   marka/model CRUD, UNIQUE 23505, FK RESTRICT, kullanilan model marka degisim
#   korumasi (P0001), pasif katalog kurallari ve 42501 yetki reddini dogrulamak.
#
# Guvenlik:
#   - Varsayilan olarak -AllowWrite olmadan yazma testi calistirilmaz.
#   - Mevcut seed markalarina, modellerine ve ilanlarina dokunulmaz.
#   - Gecici kayitlar islem sonunda ve finally blogunda otomatik temizlenir.
#   - GAZIDEN_DB_CONN baglanti dizesi ve parolalar ciktiya yazilmaz.
#
# Calistirma:
#   powershell -ExecutionPolicy Bypass -File database\setup\test_admin_catalog_smoke.ps1 -Configuration Release -AllowWrite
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
    Write-Error "Guvenlik geregi yazma smoke testi varsayilan olarak kapalidir. Kontrollu gecici katalog fixture'i ile calistirmak icin -AllowWrite parametresiyle calistirin."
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
$psi.Arguments = "--admin-catalog-smoke-test --allow-write"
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
        Write-Error "Admin Catalog smoke test sureci baslatilamadi: $exePath"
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
