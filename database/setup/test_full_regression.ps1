# =============================================================================
# GAZIDEN - FAZ 6.6: Tam Platform (Standart Kullanici + Admin) Regresyon Testi
# =============================================================================
# Amac:
#   Standart kullanici (Faz 6.4.7) ve Admin paneli (Faz 6.5.7) butunlesik
#   PostgreSQL regresyon paketlerini tek komut altinda sirali yurutmek ve
#   birlesik sonuc raporu uretmek.
#
# Guvenlik:
#   - Varsayilan olarak -AllowWrite olmadan yazma testleri calistirilmaz.
#   - Yazma testleri atlandiginda tam regresyon PASS raporlanmaz (Exit Code 2).
#   - GAZIDEN_DB_CONN baglanti dizesi ve parolalar ciktiya yazilmaz.
#
# Calistirma (Tam Platform Regresyonu):
#   powershell -ExecutionPolicy Bypass -File database\setup\test_full_regression.ps1 -Configuration Release -AllowWrite
# =============================================================================

param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",
    [switch]$AllowWrite
)

$ErrorActionPreference = "Stop"
$setupDir = $PSScriptRoot
$repoRoot = Split-Path -Parent (Split-Path -Parent $setupDir)
$binDir = Join-Path $repoRoot "Gaziden-VTYS-Proje\bin\$Configuration"
$exePath = Join-Path $binDir "Gaziden-VTYS-Proje.exe"
$configPath = "$exePath.config"

$stdScript = Join-Path $setupDir "test_standard_user_regression.ps1"
$adminScript = Join-Path $setupDir "test_admin_regression.ps1"
$psExe = Join-Path $env:SystemRoot "System32\WindowsPowerShell\v1.0\powershell.exe"

if (-not (Test-Path $exePath)) {
    Write-Error "Derlenmis uygulama bulunamadi: $exePath. Once projeyi ($Configuration) derleyin."
    exit 1
}

if (-not (Test-Path $configPath)) {
    Write-Error "Uygulama yapilandirma dosyasi (binding redirects) bulunamadi: $configPath."
    exit 1
}

if (-not (Test-Path $stdScript)) {
    Write-Error "Standart kullanici regresyon scripti bulunamadi: $stdScript"
    exit 1
}

if (-not (Test-Path $adminScript)) {
    Write-Error "Admin regresyon scripti bulunamadi: $adminScript"
    exit 1
}

if ([string]::IsNullOrWhiteSpace($env:GAZIDEN_DB_CONN)) {
    Write-Error "GAZIDEN_DB_CONN ortam degiskeni tanimli degil."
    exit 1
}

$results = New-Object System.Collections.ArrayList

function Invoke-SuiteStep {
    param(
        [string]$SuiteName,
        [string]$ScriptPath
    )

    $startTime = Get-Date
    Write-Host ""
    Write-Host "################################################################################" -ForegroundColor Magenta
    Write-Host "PAKET BASLIYOR: $SuiteName ($($startTime.ToString('HH:mm:ss')))" -ForegroundColor Magenta
    Write-Host "################################################################################" -ForegroundColor Magenta

    $psArgs = @(
        "-NoProfile",
        "-InputFormat", "None",
        "-ExecutionPolicy", "Bypass",
        "-File", $ScriptPath,
        "-Configuration", $Configuration
    )
    if ($AllowWrite) {
        $psArgs += "-AllowWrite"
    }

    $exitCode = 1
    $stepException = $null
    $prevLocation = Get-Location
    try {
        Set-Location $repoRoot
        $global:LASTEXITCODE = 0
        & $psExe @psArgs
        if ($null -ne $LASTEXITCODE) {
            $exitCode = [int]$LASTEXITCODE
        }
        else {
            $exitCode = 1
        }
    }
    catch {
        $stepException = $_.Exception.Message
        $exitCode = 1
    }
    finally {
        Set-Location $prevLocation
    }

    $endTime = Get-Date
    $duration = ($endTime - $startTime).TotalSeconds

    if (-not [string]::IsNullOrWhiteSpace($stepException)) {
        Write-Host "ORCHESTRATION HATASI: $stepException" -ForegroundColor Red
    }

    $status = "FAIL"
    $note = "Hata (ExitCode=$exitCode)"
    if ($exitCode -eq 0 -and [string]::IsNullOrWhiteSpace($stepException)) {
        $status = "PASS"
        $note = "Tum testler basarili"
    }
    elseif ($exitCode -eq 2 -and [string]::IsNullOrWhiteSpace($stepException)) {
        $status = "PARTIAL"
        $note = "Yazma testleri atlandi (-AllowWrite verilmedi)"
    }

    [void]$results.Add([PSCustomObject]@{
        SuiteName = $SuiteName
        Start     = $startTime.ToString("HH:mm:ss")
        End       = $endTime.ToString("HH:mm:ss")
        Duration  = ("{0:0.00} s" -f $duration)
        ExitCode  = $exitCode
        Status    = $status
        Note      = $note
    })
}

$overallStart = Get-Date
Write-Host "GAZIDEN - FAZ 6.6 TAM PLATFORM REGRESYON PAKETI" -ForegroundColor Yellow
Write-Host "Konfigurasyon : $Configuration"
Write-Host "Yazma Izni    : $(if ($AllowWrite) { 'ETKIN (-AllowWrite)' } else { 'KAPALI (Yalnizca Salt Okunur)' })"
Write-Host "Baslangic     : $($overallStart.ToString('yyyy-MM-dd HH:mm:ss'))"

Invoke-SuiteStep -SuiteName "1. Standart Kullanici Regresyon Paketi (Faz 6.4.7)" -ScriptPath $stdScript
Invoke-SuiteStep -SuiteName "2. Admin Paneli Regresyon Paketi (Faz 6.5.7)" -ScriptPath $adminScript

$overallEnd = Get-Date
$overallSec = ($overallEnd - $overallStart).TotalSeconds

Write-Host ""
Write-Host "================================================================================" -ForegroundColor Yellow
Write-Host "FAZ 6.6 TAM PLATFORM REGRESYON OZET TABLOSU" -ForegroundColor Yellow
Write-Host "================================================================================" -ForegroundColor Yellow

$results | Format-Table -AutoSize SuiteName, Start, End, Duration, ExitCode, Status, Note

$passCount = @($results | Where-Object { $_.Status -eq "PASS" }).Count
$partialCount = @($results | Where-Object { $_.Status -eq "PARTIAL" }).Count
$failCount = @($results | Where-Object { $_.Status -eq "FAIL" }).Count
$totalCount = $results.Count

Write-Host ("Toplam Paket : {0} | PASS: {1} | PARTIAL: {2} | FAIL: {3} | Toplam Sure: {4:0.00} s" -f $totalCount, $passCount, $partialCount, $failCount, $overallSec)

if ($failCount -gt 0) {
    Write-Host "GENEL SONUC  : FAIL (En az bir regresyon paketinde hata olustu)" -ForegroundColor Red
    exit 1
}

if ($partialCount -gt 0) {
    Write-Host "GENEL SONUC  : PARTIAL / SKIPPED (Yazma testleri icin -AllowWrite ile tekrar calistirin)" -ForegroundColor Yellow
    exit 2
}

Write-Host "GENEL SONUC  : PASS (Standart Kullanici + Admin tam platform regresyonu basarili)" -ForegroundColor Green
exit 0
