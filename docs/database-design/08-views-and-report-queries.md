# Gaziden — View Yapıları ve 15 Analitik Rapor Sözleşmesi (Faz 5)

## 1. 6 Temel View ([04_views.sql](file:///c:/Users/memin/source/repos/Gaziden-VTYS-Proje/database/04_views.sql))

| View Adı | İş Amacı | Önemli Tasarım Notları |
|---|---|---|
| `vw_visible_listings` | `HomeControl` ve `ListingCardControl` merkezi görünürlük listesi | `status='Active' AND moderation_status='Unrestricted' AND users.status='Active'`. `BYTEA` ve `password_hash` içermez; yalnızca kapak metadata (`cover_image_id`, `cover_file_name`, `cover_mime_type`). |
| `vw_listing_details` | `ListingDetailForm` tam ilişkisel detay görünümü | Tüm ilanları içerir + `is_publicly_visible` bayrağı ve `image_count`; galeri `BYTEA` ayrı sorgulanır. |
| `vw_user_listing_statistics` | `ProfileControl` ve `UserManagementControl` kullanıcı KPI'ları | `LEFT JOIN` ile 0 ilan sahipleri korunur; ham durumlar ile `visible_listings` ve `favorite_count` ayrı sütunlardır. |
| `vw_brand_statistics` | `VehicleManagementControl` marka/model/ilan istatistikleri | Fan-out önlemek için `model_agg` ve `listing_agg` ayrı CTE'lerde hesaplanır. |
| `vw_listing_favorite_counts` | İlan başına toplam favori sayısı | `LEFT JOIN` ile 0 favorili ilanlar dahil; tüm yayın/moderasyon durumları korunur. |
| `vw_restricted_listings` | `ListingManagementControl` ve R14 kısıtlı ilanlar | `LATERAL` + `ORDER BY created_at DESC, moderation_id DESC LIMIT 1` ile ilan başına tekil satır. |

---

## 2. 15 Analitik Rapor Fonksiyonu ([08_report_queries.sql](file:///c:/Users/memin/source/repos/Gaziden-VTYS-Proje/database/08_report_queries.sql))

Tüm fonksiyonlar `RETURNS TABLE(...)` ile tanımlanmıştır, salt okunurdur ve Npgsql üzerinden `SELECT * FROM fn_report_...(...)` şeklinde doğrudan çağrılabilir.

| # | Fonksiyon Adı | C# Karşılığı (`InMemoryReportService`) | Parametreler (Varsayılan) | Özet Çıktı Sütunları |
|---|---|---|---|---|
| R01 | `fn_report_listing_status_distribution()` | `BuildReport01_StatusDistribution` | — | `listing_status`, `status_label`, `listing_count`, `ratio_pct` |
| R02 | `fn_report_listings_by_city` | `BuildReport02_ByCity` | `p_city_name=NULL`, `p_scope='All'` | `city_name`, `total_count`, `visible_count`, `avg_price`, `min_price`, `max_price` |
| R03 | `fn_report_listings_by_fuel_type` | `BuildReport03_ByFuelType` | `p_scope='All'` | `fuel_type`, `listing_count`, `avg_price`, `avg_mileage`, `ratio_pct` |
| R04 | `fn_report_listings_by_date_range` | `BuildReport04_ByDateRange` | `p_start_date`, `p_end_date`, `p_brand_id`, `p_model_id`, `p_scope='All'` | `listing_id`, `title`, `brand_name`, `model_name`, `seller_full_name`, `price`, `listing_status`, `created_at` |
| R05 | `fn_report_user_listing_counts` | `BuildReport05_PerUser` | `p_min_listing_count=0`, `p_user_role=NULL` | `user_id`, `full_name`, `user_role`, `user_status`, `total_listings`, `active_listings`, `inactive_listings`, `sold_listings`, `visible_listings` |
| R06 | `fn_report_top_listing_users` | `BuildReport06_TopPublishers` | `p_result_limit=10` | `rank_no`, `user_id`, `full_name`, `total_listings`, `visible_listings`, `sold_listings` |
| R07 | `fn_report_user_role_status()` | `BuildReport07_UserRoleStatus` | — | `user_role`, `user_status`, `user_count`, `ratio_pct` |
| R08 | `fn_report_brand_listing_counts` | `BuildReport08_ByBrand` | `p_min_listing_count=NULL`, `p_include_empty=FALSE`, `p_scope='All'` | `brand_id`, `brand_name`, `total_listings`, `visible_listings`, `sold_listings`, `avg_price` |
| R09 | `fn_report_brand_model_average_price` | `BuildReport09_AvgPriceByBrandModel` | `p_brand_id`, `p_model_id`, `p_min_model_year`, `p_max_model_year`, `p_min_listing_count=1`, `p_scope='VisibleOnly'` | `brand_name`, `model_name`, `listing_count`, `avg_price`, `min_price`, `max_price`, `avg_mileage` |
| R10 | `fn_report_listings_by_price_range` | `BuildReport10_ByPriceRange` | `p_min_price`, `p_max_price`, `p_brand_id`, `p_model_id`, `p_city_name`, `p_scope='VisibleOnly'` | `listing_id`, `title`, `brand_name`, `model_name`, `model_year`, `mileage`, `city_name`, `price`, `listing_status` |
| R11 | `fn_report_above_average_price` | `BuildReport11_AboveAveragePrice` | `p_brand_id`, `p_model_id`, `p_city_name`, `p_scope='VisibleOnly'` | `listing_id`, `brand_name`, `model_name`, `title`, `price`, `ref_avg_price`, `price_diff`, `above_avg_pct` |
| R12 | `fn_report_price_by_model_year` | `BuildReport12_PriceByModelYear` | `p_min_model_year`, `p_max_model_year`, `p_brand_id`, `p_model_id`, `p_scope='VisibleOnly'` | `model_year`, `listing_count`, `avg_price`, `min_price`, `max_price`, `avg_mileage` |
| R13 | `fn_report_listing_favorites` | `BuildReport13_MostFavorited` | `p_result_limit=10`, `p_scope='All'` | `rank_no`, `listing_id`, `title`, `brand_name`, `model_name`, `price`, `favorite_count`, `listing_status` |
| R14 | `fn_report_restricted_listings` | `BuildReport14_RestrictedListings` | `p_start_date`, `p_end_date`, `p_moderation_reason` | `listing_id`, `title`, `owner_full_name`, `listing_status`, `moderation_reason`, `moderation_note`, `moderated_at`, `admin_full_name` |
| R15 | `fn_report_sold_listing_ratio()` | `BuildReport15_SoldRatesByBrand` | — | `brand_name`, `total_listings`, `sold_listings`, `sold_ratio_pct`, `active_listings`, `inactive_listings` |

> **R15 Notu:** `fn_report_sold_listing_ratio` gerçek bir finansal satış dönüşüm veya ödeme oranı değildir; yalnızca mevcut ilanların kullanıcı tarafından `Sold` olarak işaretlenme oranıdır.

## 3. Tarih Aralığı ve Zaman Dilimi Dönüşümü
`R04` ve `R14` fonksiyonları `DATE` türündeki `p_start_date` ve `p_end_date` parametrelerini `Europe/Istanbul` zaman diliminde `[p_start_date 00:00:00, (p_end_date + 1 gün) 00:00:00)` yarı açık aralığına dönüştürerek UTC `TIMESTAMPTZ` sütunlarıyla (`created_at`, `moderated_at`) karşılaştırır; son günün `23:59:59.999999` dahil tüm kayıtları eksiksiz kapsanır.

## 4. Örnek Rapor Çağrıları
```sql
SELECT * FROM fn_report_listing_status_distribution();
SELECT * FROM fn_report_listings_by_city('Ankara', 'All');
SELECT * FROM fn_report_brand_model_average_price(NULL, NULL, 2020::SMALLINT, 2024::SMALLINT, 1, 'VisibleOnly');
SELECT * FROM fn_report_above_average_price(NULL, NULL, 'İstanbul', 'VisibleOnly');
SELECT * FROM fn_report_restricted_listings('2026-12-01', '2026-12-31', NULL);
```
