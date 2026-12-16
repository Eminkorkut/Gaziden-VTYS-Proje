# =============================================================================
# GAZIDEN - FAZ 7.2: Izole Temiz Veritabani Kurulum ve Dogrulama Scripti
# =============================================================================
# Amac:
#   Mevcut canli 'gaziden_db' veritabanina ve 'gaziden_app' parolasina/yetkilerine
#   DOKUNMADAN, izole bir 'gaziden_test' veritabanini sifirdan kurmak, nesne
#   envanterini dogrulamak ve istege bagli olarak Faz 4 + Faz 5 SQL testlerini
#   yurutmek.
#
# Guvenlik Korumalari:
#   1. 'gaziden_db', 'postgres', 'template0', 'template1' kesinlikle engellenir.
#   2. Hedef ad yalnizca kucuk harf/rakam/alt-cizgi icerebilir ve 'test', 'clean'
#      veya 'sandbox' icermelidir (varsayilan: gaziden_test).
#   3. Mevcut bir test veritabani varsa -Recreate verilmeden silinmez.
#   4. Ortak 'gaziden_app' rolunun parolasi ve 'gaziden_db' uzerindeki yetkileri
#      asla degistirilmez.
#   5. Parola script icinde saklanmaz; psql etkilesimli parola istemi veya
#      kullanicinin oturumundaki PGPASSWORD / .pgpass kullanilir.
#
# Ornek Kullanim:
#   powershell -ExecutionPolicy Bypass -File database\setup\install_clean_database.ps1 -TargetDatabase gaziden_test -Recreate -RunSqlTests
# =============================================================================

param(
    [string]$TargetDatabase = "gaziden_test",
    [string]$PgHost = "localhost",
    [int]$PgPort = 5432,
    [string]$AdminUser = "postgres",
    [string]$AppRole = "gaziden_app",
    [string]$PsqlPath = "",
    [switch]$Recreate,
    [switch]$SkipRoleGrants,
    [switch]$RunSqlTests
)

$ErrorActionPreference = "Stop"

# --- 1. YANLIS VERITABANI KORUMALARI ---
if ([string]::IsNullOrWhiteSpace($TargetDatabase)) {
    Write-Error "GUVENLIK ENGELI: TargetDatabase bos olamaz."
    exit 1
}

$dbLower = $TargetDatabase.Trim().ToLowerInvariant()
$protectedDbs = @("gaziden_db", "postgres", "template0", "template1")
if ($protectedDbs -contains $dbLower) {
    Write-Error "GUVENLIK ENGELI: '$TargetDatabase' korumali veritabanidir. Bu script yalnizca izole test veritabanlarinda calistirilabilir."
    exit 1
}

if ($TargetDatabase -cnotmatch '^[a-z][a-z0-9_]{2,62}$') {
    Write-Error "GUVENLIK ENGELI: Gecersiz veritabani adi '$TargetDatabase'. Yalnizca kucuk ASCII harf, rakam ve alt-cizgi kullanin (3-63 karakter)."
    exit 1
}

if ($dbLower -notmatch '(test|clean|sandbox)') {
    Write-Error "GUVENLIK ENGELI: Hedef veritabani adi ('$TargetDatabase') izole kurulum guvenligi geregi 'test', 'clean' veya 'sandbox' icermelidir (ornek: gaziden_test)."
    exit 1
}

if ($AppRole -cnotmatch '^[a-z][a-z0-9_]{2,62}$') {
    Write-Error "GUVENLIK ENGELI: Gecersiz uygulama rol adi '$AppRole'."
    exit 1
}

# --- 2. PSQL VE DOSYA YOLLARI ---
function Resolve-PsqlExecutable {
    param([string]$ExplicitPath)

    if (-not [string]::IsNullOrWhiteSpace($ExplicitPath)) {
        if (-not (Test-Path $ExplicitPath)) {
            throw "Belirtilen psql yolu bulunamadi: $ExplicitPath"
        }
        return $ExplicitPath
    }

    $cmd = Get-Command psql -ErrorAction SilentlyContinue
    if ($null -ne $cmd -and -not [string]::IsNullOrWhiteSpace($cmd.Source)) {
        return $cmd.Source
    }

    $candidates = @(
        "C:\Program Files\PostgreSQL\18\bin\psql.exe",
        "C:\Program Files\PostgreSQL\17\bin\psql.exe",
        "C:\Program Files\PostgreSQL\16\bin\psql.exe"
    )
    foreach ($c in $candidates) {
        if (Test-Path $c) {
            return $c
        }
    }

    throw "psql.exe bulunamadi. PATH icine ekleyin veya -PsqlPath parametresiyle belirtin."
}

$setupDir = $PSScriptRoot
$dbDir = Split-Path -Parent $setupDir
$repoRoot = Split-Path -Parent $dbDir
$psqlExe = Resolve-PsqlExecutable -ExplicitPath $PsqlPath

$orderedInstallScripts = @(
    @{ Name = "01_schema.sql (11 Tablo, 78 Sutun)";           Path = Join-Path $dbDir "01_schema.sql" },
    @{ Name = "02_constraints.sql (12 FK, 45 CHECK, 3 UQ)";   Path = Join-Path $dbDir "02_constraints.sql" },
    @{ Name = "03_indexes.sql (17 Indeks)";                   Path = Join-Path $dbDir "03_indexes.sql" },
    @{ Name = "04_views.sql (6 View)";                        Path = Join-Path $dbDir "04_views.sql" },
    @{ Name = "05_procedures.sql (9 SP, 3 Yardimci)";         Path = Join-Path $dbDir "05_procedures.sql" },
    @{ Name = "06_triggers.sql (19 Trigger, 12 Fonksiyon)";   Path = Join-Path $dbDir "06_triggers.sql" },
    @{ Name = "07_seed_data.sql (177 Kayit, 10 Sequence)";    Path = Join-Path $dbDir "07_seed_data.sql" },
    @{ Name = "08_report_queries.sql (15 Rapor + 1 Yardimci)";Path = Join-Path $dbDir "08_report_queries.sql" }
)

$roleSourceScript = Join-Path $setupDir "01_application_role.sql"
$sqlTestScripts = @(
    @{ Name = "Faz 4 Butunluk Testleri (28 Grup)";    Path = Join-Path $dbDir "tests\phase4_integrity_tests.sql" },
    @{ Name = "Faz 5 Is Kurallari Testleri (11 Grup)";Path = Join-Path $dbDir "tests\phase5_business_rule_tests.sql" },
    @{ Name = "Faz 5 Rapor Testleri (15 Grup)";       Path = Join-Path $dbDir "tests\phase5_report_tests.sql" }
)

foreach ($item in $orderedInstallScripts) {
    if (-not (Test-Path $item.Path)) {
        Write-Error "Kurulum SQL dosyasi bulunamadi: $($item.Path)"
        exit 1
    }
}
if (-not $SkipRoleGrants -and -not (Test-Path $roleSourceScript)) {
    Write-Error "Rol kurulum SQL dosyasi bulunamadi: $roleSourceScript"
    exit 1
}
if ($RunSqlTests) {
    foreach ($t in $sqlTestScripts) {
        if (-not (Test-Path $t.Path)) {
            Write-Error "SQL test dosyasi bulunamadi: $($t.Path)"
            exit 1
        }
    }
}

$prevClientEnc = $env:PGCLIENTENCODING
$env:PGCLIENTENCODING = "UTF8"

function Invoke-PsqlScalar {
    param(
        [string]$Database,
        [string]$Sql
    )

    $out = & $psqlExe -v ON_ERROR_STOP=1 -X -q -t -A -h $PgHost -p $PgPort -U $AdminUser -d $Database -c $Sql
    if ($LASTEXITCODE -ne 0) {
        throw "psql sorgusu basarisiz (ExitCode=$LASTEXITCODE, DB=$Database)."
    }
    return (($out -join "`n").Trim())
}

function Invoke-PsqlFile {
    param(
        [string]$Database,
        [string]$FilePath,
        [string]$Label
    )

    Write-Host "  [CALISTIRILIYOR] $Label ..." -ForegroundColor Cyan
    & $psqlExe -v ON_ERROR_STOP=1 -X -h $PgHost -p $PgPort -U $AdminUser -d $Database -f $FilePath
    if ($LASTEXITCODE -ne 0) {
        throw "SQL scripti basarisiz: $Label (ExitCode=$LASTEXITCODE)"
    }
    Write-Host "  [PASS] $Label" -ForegroundColor Green
}

$tempRoleSql = $null
$startTime = Get-Date

try {
    Write-Host "================================================================================" -ForegroundColor Yellow
    Write-Host "GAZIDEN - FAZ 7.2 IZOLE TEMIZ VERITABANI KURULUMU" -ForegroundColor Yellow
    Write-Host "================================================================================" -ForegroundColor Yellow
    Write-Host "Hedef Veritabani : $TargetDatabase (gaziden_db KORUMALI, DOKUNULMAZ)"
    Write-Host "Sunucu           : ${PgHost}:${PgPort} (Yonetici: $AdminUser)"
    Write-Host "Uygulama Rolu    : $AppRole (mevcut parola ve gaziden_db yetkileri korunur)"
    Write-Host "psql             : $psqlExe"
    Write-Host "Recreate         : $(if ($Recreate) { 'EVET' } else { 'HAYIR' })"
    Write-Host "SQL Testleri     : $(if ($RunSqlTests) { 'EVET (Faz 4 + Faz 5)' } else { 'HAYIR' })"
    Write-Host ""

    # --- 3. HEDEF VERITABANI KONTROLU VE OLUSTURMA ---
    $exists = Invoke-PsqlScalar -Database "postgres" -Sql "SELECT COUNT(*) FROM pg_database WHERE datname = '$TargetDatabase';"
    if ($exists -eq "1") {
        if (-not $Recreate) {
            Write-Error "Hedef veritabani '$TargetDatabase' zaten mevcut. Yeniden olusturmak icin -Recreate anahtarini kullanin."
            exit 1
        }

        Write-Host "[ADIM 0] Mevcut izole test veritabani yeniden olusturuluyor: $TargetDatabase" -ForegroundColor Yellow
        [void](Invoke-PsqlScalar -Database "postgres" -Sql "SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname = '$TargetDatabase' AND pid <> pg_backend_pid();")
        [void](Invoke-PsqlScalar -Database "postgres" -Sql "DROP DATABASE `"$TargetDatabase`";")
    }

    Write-Host "[ADIM 1] Temiz veritabani olusturuluyor: $TargetDatabase (UTF8)" -ForegroundColor Cyan
    [void](Invoke-PsqlScalar -Database "postgres" -Sql "CREATE DATABASE `"$TargetDatabase`" WITH ENCODING 'UTF8' TEMPLATE template0;")

    # Cift guvenlik: baglanilan veritabaninin gercekten TargetDatabase oldugunu dogrula
    $actualDb = Invoke-PsqlScalar -Database $TargetDatabase -Sql "SELECT current_database();"
    if ($actualDb -ne $TargetDatabase -or $actualDb -eq "gaziden_db") {
        throw "GUVENLIK ENGELI: Baglanilan veritabani beklenenle eslesmiyor (Beklenen=$TargetDatabase, Mevcut=$actualDb)."
    }

    # --- 4. SIRALI SQL KURULUMU (01 -> 08) ---
    Write-Host ""
    Write-Host "[ADIM 2] Temel sema, kisit, indeks, view, procedure, trigger, seed ve rapor kurulumu" -ForegroundColor Yellow
    foreach ($item in $orderedInstallScripts) {
        Invoke-PsqlFile -Database $TargetDatabase -FilePath $item.Path -Label $item.Name
    }

    # --- 5. IZOLE UYGULAMA ROLU YETKILENDIRMESI (gaziden_db'ye DOKUNMADAN) ---
    if (-not $SkipRoleGrants) {
        Write-Host ""
        Write-Host "[ADIM 3] Izole uygulama rolu yetkileri ($AppRole -> $TargetDatabase)" -ForegroundColor Yellow
        $rawRoleSql = [System.IO.File]::ReadAllText($roleSourceScript, [System.Text.Encoding]::UTF8)

        # Yalnizca ON DATABASE gaziden_db ifadelerini hedef test veritabanina cevir;
        # basina current_database() guvenlik assert'i ekle.
        $scopedRoleSql = $rawRoleSql.Replace("ON DATABASE gaziden_db", "ON DATABASE `"$TargetDatabase`"")
        if ($AppRole -ne "gaziden_app") {
            $scopedRoleSql = $scopedRoleSql.Replace("gaziden_app", $AppRole)
        }

        $guardHeader = @"
DO `$`$
BEGIN
    IF current_database() <> '$TargetDatabase' OR current_database() = 'gaziden_db' THEN
        RAISE EXCEPTION 'GUVENLIK ENGELI: Rol yetkileri yalnizca $TargetDatabase uzerinde uygulanabilir (mevcut: %).', current_database();
    END IF;
END `$`$;

"@
        $tempRoleSql = Join-Path $env:TEMP ("gaziden_clean_role_" + [Guid]::NewGuid().ToString("N") + ".sql")
        $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
        [System.IO.File]::WriteAllText($tempRoleSql, $guardHeader + $scopedRoleSql, $utf8NoBom)

        Invoke-PsqlFile -Database $TargetDatabase -FilePath $tempRoleSql -Label "01_application_role.sql (scoped -> $TargetDatabase)"
    }

    # --- 6. KURULUM SONRASI NESNE ENVANTERI DOGRULAMASI ---
    Write-Host ""
    Write-Host "[ADIM 4] Kurulum sonrasi PostgreSQL nesne envanteri dogrulaniyor..." -ForegroundColor Yellow
    $verifySql = @"
DO `$`$
DECLARE
    v_tables   INTEGER;
    v_views    INTEGER;
    v_procs    INTEGER;
    v_triggers INTEGER;
    v_reports  INTEGER;
    v_seed_sum INTEGER;
BEGIN
    SELECT COUNT(*) INTO v_tables   FROM information_schema.tables WHERE table_schema = 'public' AND table_type = 'BASE TABLE';
    SELECT COUNT(*) INTO v_views    FROM information_schema.views  WHERE table_schema = 'public';
    SELECT COUNT(*) INTO v_procs    FROM pg_proc p JOIN pg_namespace n ON n.oid = p.pronamespace WHERE n.nspname = 'public' AND p.prokind = 'p';
    SELECT COUNT(*) INTO v_triggers FROM pg_trigger t JOIN pg_class c ON c.oid = t.tgrelid JOIN pg_namespace n ON n.oid = c.relnamespace WHERE n.nspname = 'public' AND NOT t.tgisinternal;
    SELECT COUNT(*) INTO v_reports  FROM pg_proc p JOIN pg_namespace n ON n.oid = p.pronamespace WHERE n.nspname = 'public' AND p.proname LIKE 'fn_report_%' AND p.proname <> 'fn_report_matches_scope';

    SELECT
        (SELECT COUNT(*) FROM users) +
        (SELECT COUNT(*) FROM brands) +
        (SELECT COUNT(*) FROM vehicle_categories) +
        (SELECT COUNT(*) FROM cities) +
        (SELECT COUNT(*) FROM vehicle_models) +
        (SELECT COUNT(*) FROM districts) +
        (SELECT COUNT(*) FROM vehicles) +
        (SELECT COUNT(*) FROM listings) +
        (SELECT COUNT(*) FROM favorites) +
        (SELECT COUNT(*) FROM listing_images) +
        (SELECT COUNT(*) FROM moderation_history)
    INTO v_seed_sum;

    IF v_tables <> 11 THEN RAISE EXCEPTION 'Beklenen tablo sayisi 11, bulunan: %', v_tables; END IF;
    IF v_views  <> 6  THEN RAISE EXCEPTION 'Beklenen view sayisi 6, bulunan: %', v_views; END IF;
    IF v_procs  <> 9  THEN RAISE EXCEPTION 'Beklenen procedure sayisi 9, bulunan: %', v_procs; END IF;
    IF v_triggers <> 19 THEN RAISE EXCEPTION 'Beklenen trigger sayisi 19, bulunan: %', v_triggers; END IF;
    IF v_reports <> 15 THEN RAISE EXCEPTION 'Beklenen rapor fonksiyonu 15, bulunan: %', v_reports; END IF;
    IF v_seed_sum <> 177 THEN RAISE EXCEPTION 'Beklenen seed kayit toplami 177, bulunan: %', v_seed_sum; END IF;

    RAISE NOTICE 'ENVANTER PASS: Tables=%, Views=%, Procedures=%, Triggers=%, Reports=%, SeedRows=%',
        v_tables, v_views, v_procs, v_triggers, v_reports, v_seed_sum;
END `$`$;
"@
    & $psqlExe -v ON_ERROR_STOP=1 -X -h $PgHost -p $PgPort -U $AdminUser -d $TargetDatabase -c $verifySql
    if ($LASTEXITCODE -ne 0) {
        throw "Nesne envanteri dogrulamasi basarisiz (ExitCode=$LASTEXITCODE)."
    }

    # --- 7. FAZ 4 & FAZ 5 SQL TESTLERI ---
    if ($RunSqlTests) {
        Write-Host ""
        Write-Host "[ADIM 5] Faz 4 ve Faz 5 otomatik SQL testleri calistiriliyor ($TargetDatabase)..." -ForegroundColor Yellow
        foreach ($t in $sqlTestScripts) {
            Invoke-PsqlFile -Database $TargetDatabase -FilePath $t.Path -Label $t.Name
        }
    }

    $elapsed = [Math]::Round(((Get-Date) - $startTime).TotalSeconds, 2)
    Write-Host ""
    Write-Host "================================================================================" -ForegroundColor Green
    Write-Host "TEMIZ VERITABANI KURULUMU: PASS ($TargetDatabase, Sure: $elapsed s)" -ForegroundColor Green
    Write-Host "================================================================================" -ForegroundColor Green
    exit 0
}
catch {
    Write-Host ""
    Write-Host "TEMIZ VERITABANI KURULUMU: FAIL -> $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
finally {
    if ($null -ne $tempRoleSql -and (Test-Path $tempRoleSql)) {
        Remove-Item $tempRoleSql -Force -ErrorAction SilentlyContinue
    }
    $env:PGCLIENTENCODING = $prevClientEnc
}
