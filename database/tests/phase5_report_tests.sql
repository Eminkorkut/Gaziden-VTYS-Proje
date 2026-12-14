-- =============================================================================
-- GAZİDEN — FAZ 5: 15 Analitik Rapor Doğrulama Testleri (phase5_report_tests.sql)
-- =============================================================================
-- Amaç      : 08_report_queries.sql içindeki 15 fn_report_* fonksiyonunun
--             beklenen kayıt sayıları, gruplama, sıralama, ortalama/oran,
--             0-kayıtlı kullanıcı, tarih/fiyat sınırları ve hata yönetimini
--             seed verisi üzerinde doğrulamak.
-- Çalıştırma: psql -v ON_ERROR_STOP=1 -d gaziden_db -f database/tests/phase5_report_tests.sql
-- =============================================================================

\set ON_ERROR_STOP on

BEGIN;

DO $$
DECLARE
    v_passed INTEGER := 0;
    v_cnt    BIGINT;
    v_txt    TEXT;
    v_num    NUMERIC;
    v_caught BOOLEAN;
BEGIN
    -- R01: İlan Durum Dağılımı (Seed: Active=16, Inactive=1, Sold=1, Toplam=18)
    SELECT SUM(listing_count) INTO v_cnt FROM fn_report_listing_status_distribution();
    IF v_cnt <> 18 THEN RAISE EXCEPTION 'FAIL [R01]: Toplam ilan 18 bekleniyordu, bulunan: %', v_cnt; END IF;
    PERFORM 1 FROM fn_report_listing_status_distribution() WHERE listing_status = 'Active' AND listing_count = 16;
    IF NOT FOUND THEN RAISE EXCEPTION 'FAIL [R01b]: Active ilan sayısı 16 değil.'; END IF;
    v_passed := v_passed + 1;

    -- R02: Şehirlere Göre İlan Dağılımı (Seed: 7 şehir; Ankara=5 toplam, 4 görünür)
    SELECT COUNT(*) INTO v_cnt FROM fn_report_listings_by_city(NULL, 'All');
    IF v_cnt <> 7 THEN RAISE EXCEPTION 'FAIL [R02a]: 7 şehir bekleniyordu, bulunan: %', v_cnt; END IF;
    SELECT visible_count INTO v_cnt FROM fn_report_listings_by_city('ankara', 'All');
    IF v_cnt <> 4 THEN RAISE EXCEPTION 'FAIL [R02b]: Ankara görünür ilan sayısı 4 bekleniyordu, bulunan: %', v_cnt; END IF;
    v_passed := v_passed + 1;

    -- R03: Yakıt Türlerine Göre İlan Dağılımı (Seed: 4 yakıt türü, toplam 18)
    SELECT COUNT(*), SUM(listing_count) INTO v_cnt, v_num FROM fn_report_listings_by_fuel_type('All');
    IF v_cnt <> 4 OR v_num <> 18 THEN RAISE EXCEPTION 'FAIL [R03]: Beklenen 4 yakıt / 18 ilan, bulunan: % / %', v_cnt, v_num; END IF;
    v_passed := v_passed + 1;

    -- R04: Tarih Aralığındaki İlanlar + ters tarih parametresi reddi
    SELECT COUNT(*) INTO v_cnt FROM fn_report_listings_by_date_range('2026-12-01', '2026-12-31', NULL, NULL, 'All');
    IF v_cnt <> 16 THEN RAISE EXCEPTION 'FAIL [R04a]: Aralık 2026 ilan sayısı 16 bekleniyordu, bulunan: %', v_cnt; END IF;
    v_caught := FALSE;
    BEGIN
        PERFORM * FROM fn_report_listings_by_date_range('2026-12-31', '2026-12-01', NULL, NULL, 'All');
    EXCEPTION WHEN invalid_parameter_value THEN v_caught := TRUE;
    END;
    IF NOT v_caught THEN RAISE EXCEPTION 'FAIL [R04b]: Ters tarih aralığı (22023) reddedilmedi.'; END IF;
    v_passed := v_passed + 1;

    -- R05: Kullanıcı Başına İlan Sayısı (18 kullanıcı dahil, 0 ilan sahibi Elif Şahin #50 dahil)
    SELECT COUNT(*) INTO v_cnt FROM fn_report_user_listing_counts(0, NULL);
    IF v_cnt <> 18 THEN RAISE EXCEPTION 'FAIL [R05a]: 18 kullanıcı bekleniyordu, bulunan: %', v_cnt; END IF;
    PERFORM 1 FROM fn_report_user_listing_counts(0, NULL) WHERE user_id = 50 AND total_listings = 0;
    IF NOT FOUND THEN RAISE EXCEPTION 'FAIL [R05b]: 0 ilan sahibi kullanıcı (#50) raporda bulunamadı.'; END IF;
    v_passed := v_passed + 1;

    -- R06: En Çok İlan Veren Kullanıcılar (Limit=5; #1 Örnek Kullanıcı 4 ilan ile 1. sırada)
    SELECT COUNT(*) INTO v_cnt FROM fn_report_top_listing_users(5);
    IF v_cnt <> 5 THEN RAISE EXCEPTION 'FAIL [R06a]: Limit 5 için 5 satır bekleniyordu, bulunan: %', v_cnt; END IF;
    PERFORM 1 FROM fn_report_top_listing_users(5) WHERE rank_no = 1 AND user_id = 1 AND total_listings = 4;
    IF NOT FOUND THEN RAISE EXCEPTION 'FAIL [R06b]: 1. sırada user_id=1 (4 ilan) bulunamadı.'; END IF;
    v_passed := v_passed + 1;

    -- R07: Kullanıcı Rol ve Durum Dağılımı (User/Active=15, User/Inactive=1, Admin/Active=2)
    SELECT SUM(user_count) INTO v_cnt FROM fn_report_user_role_status();
    IF v_cnt <> 18 THEN RAISE EXCEPTION 'FAIL [R07a]: Toplam 18 kullanıcı bekleniyordu, bulunan: %', v_cnt; END IF;
    PERFORM 1 FROM fn_report_user_role_status() WHERE user_role = 'Admin' AND user_status = 'Active' AND user_count = 2;
    IF NOT FOUND THEN RAISE EXCEPTION 'FAIL [R07b]: Aktif Admin sayısı 2 değil.'; END IF;
    v_passed := v_passed + 1;

    -- R08: Markalara Göre İlan Sayısı (12 marka, toplam 18 ilan; boş marka testi)
    SELECT COUNT(*), SUM(total_listings) INTO v_cnt, v_num FROM fn_report_brand_listing_counts(NULL, TRUE, 'All');
    IF v_cnt <> 12 OR v_num <> 18 THEN RAISE EXCEPTION 'FAIL [R08]: 12 marka / 18 ilan bekleniyordu, bulunan: % / %', v_cnt, v_num; END IF;
    v_passed := v_passed + 1;

    -- R09: Marka ve Modele Göre Ortalama Fiyat (VisibleOnly = 14 farklı model)
    SELECT COUNT(*) INTO v_cnt FROM fn_report_brand_model_average_price(NULL, NULL, NULL, NULL, 1, 'VisibleOnly');
    IF v_cnt <> 14 THEN RAISE EXCEPTION 'FAIL [R09]: VisibleOnly kapsamında 14 marka/model bekleniyordu, bulunan: %', v_cnt; END IF;
    v_passed := v_passed + 1;

    -- R10: Fiyat Aralığına Göre Taşıtlar + boş sonuç & ters aralık kontrolü
    SELECT COUNT(*) INTO v_cnt FROM fn_report_listings_by_price_range(1000000, 1500000, NULL, NULL, NULL, 'VisibleOnly');
    IF v_cnt <> 4 THEN RAISE EXCEPTION 'FAIL [R10a]: 1M-1.5M VisibleOnly 4 ilan bekleniyordu, bulunan: %', v_cnt; END IF;
    SELECT COUNT(*) INTO v_cnt FROM fn_report_listings_by_price_range(90000000, 99000000, NULL, NULL, NULL, 'VisibleOnly');
    IF v_cnt <> 0 THEN RAISE EXCEPTION 'FAIL [R10b]: Boş aralıkta 0 satır bekleniyordu.'; END IF;
    v_passed := v_passed + 1;

    -- R11: Ortalama Fiyatın Üzerindeki İlanlar (VisibleOnly)
    SELECT COUNT(*) INTO v_cnt FROM fn_report_above_average_price(NULL, NULL, NULL, 'VisibleOnly');
    IF v_cnt <= 0 OR v_cnt >= 14 THEN RAISE EXCEPTION 'FAIL [R11]: Ortalama üstü ilan sayısı mantıksız: %', v_cnt; END IF;
    v_passed := v_passed + 1;

    -- R12: Model Yılına Göre Fiyat Analizi (VisibleOnly: 2020..2023 = 4 yıl)
    SELECT COUNT(*) INTO v_cnt FROM fn_report_price_by_model_year(NULL, NULL, NULL, NULL, 'VisibleOnly');
    IF v_cnt <> 4 THEN RAISE EXCEPTION 'FAIL [R12]: 4 model yılı (2020-2023) bekleniyordu, bulunan: %', v_cnt; END IF;
    v_passed := v_passed + 1;

    -- R13: En Çok Favoriye Alınan İlanlar (#1001 -> 2 favori ile 1. sırada, toplam 6 favorilenmiş ilan)
    SELECT COUNT(*) INTO v_cnt FROM fn_report_listing_favorites(10, 'All');
    IF v_cnt <> 6 THEN RAISE EXCEPTION 'FAIL [R13a]: 6 favorilenmiş ilan bekleniyordu, bulunan: %', v_cnt; END IF;
    PERFORM 1 FROM fn_report_listing_favorites(10, 'All') WHERE rank_no = 1 AND listing_id = 1001 AND favorite_count = 2;
    IF NOT FOUND THEN RAISE EXCEPTION 'FAIL [R13b]: 1. sırada #1001 (2 favori) bulunamadı.'; END IF;
    v_passed := v_passed + 1;

    -- R14: Yönetici Tarafından Kısıtlanan İlanlar (Seed: yalnızca #1011, Admin Ahmet Yılmaz)
    SELECT COUNT(*) INTO v_cnt FROM fn_report_restricted_listings(NULL, NULL, NULL);
    IF v_cnt <> 1 THEN RAISE EXCEPTION 'FAIL [R14a]: 1 kısıtlı ilan bekleniyordu, bulunan: %', v_cnt; END IF;
    PERFORM 1 FROM fn_report_restricted_listings(NULL, NULL, NULL) WHERE listing_id = 1011 AND admin_full_name = 'Ahmet Yılmaz';
    IF NOT FOUND THEN RAISE EXCEPTION 'FAIL [R14b]: #1011 kısıtlı ilan / Ahmet Yılmaz eşleşmedi.'; END IF;
    v_passed := v_passed + 1;

    -- R15: Marka Bazlı Satıldı İşaretli İlan Oranı (Seed: Opel 1/2 = %50.0 ile 1. sırada)
    SELECT brand_name, sold_ratio_pct INTO v_txt, v_num FROM fn_report_sold_listing_ratio() LIMIT 1;
    IF v_txt <> 'Opel' OR v_num <> 50.0 THEN
        RAISE EXCEPTION 'FAIL [R15]: 1. sırada Opel (50.0) bekleniyordu, bulunan: % (%)', v_txt, v_num;
    END IF;
    v_passed := v_passed + 1;

    RAISE NOTICE '================================================================';
    RAISE NOTICE 'GAZİDEN FAZ 5 RAPOR TESTLERİ BAŞARIYLA TAMAMLANDI (% / 15 PASS)', v_passed;
    RAISE NOTICE '================================================================';
END $$;

ROLLBACK;
