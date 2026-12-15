# =============================================================================
# GAZIDEN - FAZ 6.4.7: Standart Kullanici Butunlesik Regresyon Orchestration
# =============================================================================
# Amac:
#   Faz 6.2 - 6.4.7 arasindaki tum native PostgreSQL baglanti, katalog, ilan
#   okuma, ilan CRUD, favori, profil/parola, pasif katalog, eszamanli
#   favori/gorunurluk, aktif oturum rol/durum degisikligi, veri butunlugu ve
#   GDI+ decode testlerini tek komut altinda sirali yurutmek ve raporlamak.
#
# Guvenlik:
#   - Varsayilan olarak -AllowWrite olmadan hicbir yazma testi calistirilmaz.
#   - Yazma testleri atlandiginda tam regresyon PASS raporlanmaz (Exit Code 2).
#   - GAZIDEN_DB_CONN baglanti dizesi ve parolalar ciktiya yazilmaz.
#
# Calistirma (Tam Regresyon):
#   powershell -ExecutionPolicy Bypass -File database\setup\test_standard_user_regression.ps1 -Configuration Release -AllowWrite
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
$results = New-Object System.Collections.ArrayList

function Invoke-NativeStep {
    param(
        [string]$Name,
        [string]$FileName,
        [string]$Arguments,
        [string]$WorkingDirectory,
        [bool]$IsWriteTest,
        [string]$DefaultCleanupNote
    )

    $startTime = Get-Date
    if ($IsWriteTest -and -not $AllowWrite) {
        $endTime = Get-Date
        [void]$results.Add([PSCustomObject]@{
            TestName  = $Name
            Start     = $startTime.ToString("HH:mm:ss")
            End       = $endTime.ToString("HH:mm:ss")
            Duration  = "0.00 s"
            ExitCode  = "-"
            Status    = "SKIPPED"
            Cleanup   = "Yazma testi (-AllowWrite verilmedi)"
        })
        Write-Host ""
        Write-Host "=== [$Name] -> SKIPPED (-AllowWrite verilmedi) ===" -ForegroundColor Yellow
        return
    }

    Write-Host ""
    Write-Host "================================================================================" -ForegroundColor Cyan
    Write-Host "BASLIYOR: $Name ($($startTime.ToString('HH:mm:ss')))" -ForegroundColor Cyan
    Write-Host "================================================================================" -ForegroundColor Cyan

    $psi = New-Object System.Diagnostics.ProcessStartInfo
    $psi.FileName = $FileName
    $psi.Arguments = $Arguments
    $psi.WorkingDirectory = $WorkingDirectory
    $psi.UseShellExecute = $false
    $psi.RedirectStandardOutput = $true
    $psi.RedirectStandardError = $true
    $psi.CreateNoWindow = $true
    $psi.StandardOutputEncoding = $utf8NoBom
    $psi.StandardErrorEncoding = $utf8NoBom

    $proc = New-Object System.Diagnostics.Process
    $proc.StartInfo = $psi

    $exitCode = 1
    $stdout = ""
    $stderr = ""
    $stepException = $null
    try {
        if (-not $proc.Start()) {
            throw "Alt surec baslatilamadi: $FileName"
        }

        $outTask = $proc.StandardOutput.ReadToEndAsync()
        $errTask = $proc.StandardError.ReadToEndAsync()
        $proc.WaitForExit()
        $exitCode = $proc.ExitCode
        $stdout = $outTask.GetAwaiter().GetResult()
        $stderr = $errTask.GetAwaiter().GetResult()
    }
    catch {
        $stepException = $_.Exception.Message
        if ($exitCode -eq 0) {
            $exitCode = 1
        }
    }
    finally {
        $proc.Dispose()
    }

    $endTime = Get-Date
    $elapsedSec = [Math]::Round(($endTime - $startTime).TotalSeconds, 2)

    if (-not [string]::IsNullOrWhiteSpace($stdout)) {
        Write-Host $stdout.TrimEnd()
    }
    if (-not [string]::IsNullOrWhiteSpace($stderr)) {
        Write-Host $stderr.TrimEnd() -ForegroundColor Red
    }
    if (-not [string]::IsNullOrWhiteSpace($stepException)) {
        Write-Host "[ORCHESTRATION ERROR] $stepException" -ForegroundColor Red
    }

    $status = if ($exitCode -eq 0 -and [string]::IsNullOrWhiteSpace($stepException)) { "PASS" } else { "FAIL" }
    $cleanupNote = $DefaultCleanupNote
    if ($stdout -match "Failsafe Cleanup WARN|Failsafe WARN") {
        $cleanupNote = "UYARI: Manuel kontrol gerekli"
    }
    elseif ($IsWriteTest -and $status -eq "PASS") {
        $cleanupNote = "Temizlendi (PASS)"
    }
    elseif ($IsWriteTest -and $status -eq "FAIL") {
        $cleanupNote = "Hata sonrasi failsafe calisti"
    }

    [void]$results.Add([PSCustomObject]@{
        TestName  = $Name
        Start     = $startTime.ToString("HH:mm:ss")
        End       = $endTime.ToString("HH:mm:ss")
        Duration  = "$elapsedSec s"
        ExitCode  = "$exitCode"
        Status    = $status
        Cleanup   = $cleanupNote
    })
}

function Build-Utf8PowerShellArgs {
    param(
        [string]$ScriptPath,
        [string]$ScriptArgs
    )

    # Uretici alt PowerShell surecinin stdout/stderr akisini BOMsuz UTF-8 olarak sabitler;
    # stdin (InputEncoding) dokunulmaz. Tuketici (parent) StandardOutput/ErrorEncoding de UTF-8'dir.
    $escapedPath = $ScriptPath.Replace("'", "''")
    $cmd = "[Console]::OutputEncoding = New-Object System.Text.UTF8Encoding(`$false); & '$escapedPath' $ScriptArgs; exit `$LASTEXITCODE"
    return "-NoProfile -ExecutionPolicy Bypass -Command `"$cmd`""
}

$psExe = Join-Path $env:SystemRoot "System32\WindowsPowerShell\v1.0\powershell.exe"

# 1. Cevrimdisi GDI+ / Decode Bellek Olcumu
Invoke-NativeStep `
    -Name "1. GDI+ ve Bellek Decode Olcumu" `
    -FileName $exePath `
    -Arguments "--gdi-benchmark" `
    -WorkingDirectory $binDir `
    -IsWriteTest $false `
    -DefaultCleanupNote "Salt okunur (DB yok)"

# 2. Baglanti ve Kimlik Dogrulama Smoke Testi (Salt Okunur)
Invoke-NativeStep `
    -Name "2. PostgreSQL Baglanti Smoke Testi" `
    -FileName $psExe `
    -Arguments (Build-Utf8PowerShellArgs -ScriptPath "$setupDir\test_connection_smoke.ps1" -ScriptArgs "-Configuration $Configuration") `
    -WorkingDirectory $repoRoot `
    -IsWriteTest $false `
    -DefaultCleanupNote "Salt okunur"

# 3. Katalog Okuma Smoke Testi (Salt Okunur)
Invoke-NativeStep `
    -Name "3. Katalog Okuma Smoke Testi" `
    -FileName $psExe `
    -Arguments (Build-Utf8PowerShellArgs -ScriptPath "$setupDir\test_catalog_smoke.ps1" -ScriptArgs "-Configuration $Configuration") `
    -WorkingDirectory $repoRoot `
    -IsWriteTest $false `
    -DefaultCleanupNote "Salt okunur"

# 4. Ilan Okuma ve Galeri Smoke Testi (Salt Okunur)
Invoke-NativeStep `
    -Name "4. Ilan Okuma Smoke Testi" `
    -FileName $psExe `
    -Arguments (Build-Utf8PowerShellArgs -ScriptPath "$setupDir\test_listing_read_smoke.ps1" -ScriptArgs "-Configuration $Configuration") `
    -WorkingDirectory $repoRoot `
    -IsWriteTest $false `
    -DefaultCleanupNote "Salt okunur"

# 5. Ilan CRUD Yazma Smoke Testi (Opt-In)
Invoke-NativeStep `
    -Name "5. Ilan CRUD Yazma Smoke Testi" `
    -FileName $psExe `
    -Arguments (Build-Utf8PowerShellArgs -ScriptPath "$setupDir\test_listing_write_smoke.ps1" -ScriptArgs "-Configuration $Configuration -AllowWrite") `
    -WorkingDirectory $repoRoot `
    -IsWriteTest $true `
    -DefaultCleanupNote "Gecici ilan temizligi"

# 6. Favori Yonetimi Smoke Testi (Opt-In)
Invoke-NativeStep `
    -Name "6. Favori Yonetimi Smoke Testi" `
    -FileName $psExe `
    -Arguments (Build-Utf8PowerShellArgs -ScriptPath "$setupDir\test_favorite_smoke.ps1" -ScriptArgs "-Configuration $Configuration -AllowWrite") `
    -WorkingDirectory $repoRoot `
    -IsWriteTest $true `
    -DefaultCleanupNote "Gecici ilan/favori cascade"

# 7. Profil ve Parola Smoke Testi (Opt-In)
Invoke-NativeStep `
    -Name "7. Profil ve Parola Smoke Testi" `
    -FileName $psExe `
    -Arguments (Build-Utf8PowerShellArgs -ScriptPath "$setupDir\test_profile_smoke.ps1" -ScriptArgs "-Configuration $Configuration -AllowWrite") `
    -WorkingDirectory $repoRoot `
    -IsWriteTest $true `
    -DefaultCleanupNote "Gecici kullanici temizligi"

# 8. Faz 6.4.7 Genisletilmis Regresyon (Pasif Katalog + Eszamanli Favori + Oturum Rol/Durum + Butunluk)
Invoke-NativeStep `
    -Name "8. Faz 6.4.7 Genisletilmis Regresyon" `
    -FileName $exePath `
    -Arguments "--phase6-4-7-regression --allow-write" `
    -WorkingDirectory $binDir `
    -IsWriteTest $true `
    -DefaultCleanupNote "9 tablo snapshot + fixture temizligi"

Write-Host ""
Write-Host "================================================================================" -ForegroundColor Cyan
Write-Host "GAZIDEN - FAZ 6.4.7 STANDART KULLANICI REGRESYON OZETI ($Configuration)" -ForegroundColor Cyan
Write-Host "================================================================================" -ForegroundColor Cyan
$results | Format-Table TestName, Start, End, Duration, ExitCode, Status, Cleanup -AutoSize

$failCount = ($results | Where-Object { $_.Status -eq "FAIL" }).Count
$skipCount = ($results | Where-Object { $_.Status -eq "SKIPPED" }).Count
$passCount = ($results | Where-Object { $_.Status -eq "PASS" }).Count
$totalCount = $results.Count

if ($failCount -gt 0) {
    Write-Host "GENEL SONUC: FAIL ($passCount/$totalCount PASS, $failCount FAIL, $skipCount SKIPPED)" -ForegroundColor Red
    exit 1
}

if ($skipCount -gt 0) {
    Write-Host "GENEL SONUC: KISMI DOGRULAMA ($passCount/$totalCount PASS, $skipCount SKIPPED - Tam regresyon icin -AllowWrite gereklidir)" -ForegroundColor Yellow
    exit 2
}

Write-Host "GENEL SONUC: FULL REGRESSION PASS ($passCount/$totalCount PASS)" -ForegroundColor Green
exit 0
