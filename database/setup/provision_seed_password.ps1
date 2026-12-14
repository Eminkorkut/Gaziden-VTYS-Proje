# =============================================================================
# GAZİDEN — FAZ 6.3: Güvenli Geliştirme Seed Hesap Parola Hazırlama Aracı
# =============================================================================
# Amaç:
#   Yalnızca Faz 4 seed placeholder (!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!)
#   taşıyan ve kullanıcının açıkça seçtiği test hesaplarına PBKDF2-HMAC-SHA256
#   parola hash'i atamak.
#
# Güvenlik:
#   - Parola komut satırı argümanı olarak geçirilmez ve terminal geçmişine yazılmaz.
#   - Read-Host -AsSecureString ile gizli okunur ve stdin üzerinden native .exe'ye aktarılır.
#   - Gerçek kullanıcı parolalarına veya rol/durum alanlarına dokunulmaz.
#
# Önerilen Manuel Test Hesapları (her birine farklı parola atayın):
#   1. Aktif standart kullanıcı : kullanici@example.com
#   2. Aktif yönetici           : admin@example.com
#   3. Pasif standart kullanıcı : tolga.polat@example.com
#
# Çalıştırma:
#   powershell -ExecutionPolicy Bypass -File database\setup\provision_seed_password.ps1 -Configuration Release
# =============================================================================

param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",
    [switch]$Diagnostic
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$binDir = Join-Path $repoRoot "Gaziden-VTYS-Proje\bin\$Configuration"
$exePath = Join-Path $binDir "Gaziden-VTYS-Proje.exe"

if (-not (Test-Path $exePath)) {
    Write-Error "Derlenmiş uygulama bulunamadı: $exePath. Önce projeyi ($Configuration) derleyin."
    exit 1
}

if ([string]::IsNullOrWhiteSpace($env:GAZIDEN_DB_CONN)) {
    Write-Error "GAZIDEN_DB_CONN ortam değişkeni tanımlı değil."
    exit 1
}

$email = (Read-Host "Parola atanacak seed hesap e-posta adresi").Trim()
if ([string]::IsNullOrWhiteSpace($email)) {
    Write-Error "E-posta adresi boş olamaz."
    exit 1
}

$plain1 = $null
if (-not $Diagnostic) {
    $secPass = Read-Host "Yeni parola (en az 8 karakter, büyük/küçük harf ve rakam)" -AsSecureString
    $secConfirm = Read-Host "Yeni parola (tekrar)" -AsSecureString

    $bstr1 = [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($secPass)
    $bstr2 = [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($secConfirm)
    try {
        $plain1 = [System.Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstr1)
        $plain2 = [System.Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstr2)
    }
    finally {
        [System.Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr1)
        [System.Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr2)
    }

    if ($plain1 -cne $plain2) {
        $plain1 = $null
        $plain2 = $null
        Write-Error "Girilen parolalar birbiriyle eşleşmiyor."
        exit 1
    }
    $plain2 = $null
}

$utf8NoBom = New-Object System.Text.UTF8Encoding($false, $true)

$psi = New-Object System.Diagnostics.ProcessStartInfo
$psi.FileName = $exePath
$psi.Arguments = if ($Diagnostic) { "--provision-seed-password --diagnostic" } else { "--provision-seed-password" }
$psi.WorkingDirectory = $binDir
$psi.UseShellExecute = $false
$psi.RedirectStandardInput = $true
$psi.RedirectStandardOutput = $true
$psi.RedirectStandardError = $true
$psi.CreateNoWindow = $true
$psi.StandardOutputEncoding = $utf8NoBom
$psi.StandardErrorEncoding = $utf8NoBom

$process = New-Object System.Diagnostics.Process
$process.StartInfo = $psi

$origInputEncoding = $null
$inputEncodingChanged = $false

try {
    # .NET Framework 4.7.2 Process.Start(), StandardInput StreamWriter'ini olustururken
    # Console.InputEncoding kullanir ve AutoFlush=true atamasinda Preamble (UTF-8 BOM) yazar.
    # Bu nedenle Process.Start() oncesinde Console.InputEncoding BOM-suz UTF-8 olarak ayarlanir.
    try {
        $origInputEncoding = [Console]::InputEncoding
        [Console]::InputEncoding = $utf8NoBom
        $inputEncodingChanged = $true
    }
    catch {
        # Konsol tutamaci bulunmayan yonlendirilmis ortamlarda devam edilir.
    }

    if (-not $process.Start()) {
        Write-Error "Provisioning süreci başlatılamadı."
        exit 1
    }

    if ($process.StandardInput.Encoding.GetPreamble().Length -ne 0) {
        Write-Error "Güvenlik/Kodlama Hatası: StandardInput kodlaması BOM üretiyor (PreambleLen=$($process.StandardInput.Encoding.GetPreamble().Length))."
        exit 1
    }

    # StandardInput StreamWriter yerine doğrudan BaseStream üzerinden BOM içermeyen UTF-8 baytları yazılır.
    $payload = if ($Diagnostic) { "$email`n" } else { "$email`n$plain1`n" }
    $payloadBytes = $utf8NoBom.GetBytes($payload)
    $baseStream = $process.StandardInput.BaseStream
    try {
        $baseStream.Write($payloadBytes, 0, $payloadBytes.Length)
        $baseStream.Flush()
    }
    finally {
        [System.Array]::Clear($payloadBytes, 0, $payloadBytes.Length)
        $payload = $null
        $plain1 = $null
        $baseStream.Close()
    }

    $stdoutTask = $process.StandardOutput.ReadToEndAsync()
    $stderrTask = $process.StandardError.ReadToEndAsync()

    $process.WaitForExit()
    $stdout = $stdoutTask.GetAwaiter().GetResult()
    $stderr = $stderrTask.GetAwaiter().GetResult()
    $exitCode = $process.ExitCode

    if (-not [string]::IsNullOrWhiteSpace($stdout)) { Write-Host $stdout.TrimEnd() }
    if (-not [string]::IsNullOrWhiteSpace($stderr)) { Write-Host $stderr.TrimEnd() -ForegroundColor Red }
    exit $exitCode
}
finally {
    if ($inputEncodingChanged -and $null -ne $origInputEncoding) {
        try {
            [Console]::InputEncoding = $origInputEncoding
        }
        catch {
        }
    }
    $process.Dispose()
}
