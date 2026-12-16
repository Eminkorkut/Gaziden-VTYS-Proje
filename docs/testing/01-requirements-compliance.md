# GAZİDEN — Faz 7.1: BMT-311 Gereksinim ve Teslim Uyumluluğu Denetimi

**Denetim Tarihi:** 2026-12-16  
**Kapsam:** Salt okunur gereksinim, veri tabanı envanteri, ER/normalizasyon tutarlılığı ve teslim uyumluluğu denetimi  
**Git Durumu:** Branch `main...origin/main`, HEAD `5a6b49e` (çalışma alanı temiz)  
**Teknoloji Yığını:** C# 7.3, Windows Forms, `.NET Framework 4.7.2`, klasik `.csproj`, `Npgsql 8.0.9` (ORM yok), PostgreSQL 18.1 (`gaziden_db`, `gaziden_app`)

---

## 1. PostgreSQL Fiziksel Nesne Envanteri

Kaynak SQL dosyalarından (`database/01_schema.sql` – `08_report_queries.sql` ve `database/setup/01_application_role.sql`) doğrudan doğrulanmış envanter:

| Nesne Türü | Adet | Kaynak Dosya | Nesne Listesi / Özeti |
|---|---:|---|---|
| **Tablolar** | **11** (78 sütun) | `database/01_schema.sql` | `users` (10), `brands` (5), `vehicle_categories` (3), `cities` (3), `vehicle_models` (6), `districts` (3), `vehicles` (17), `listings` (14), `favorites` (3), `listing_images` (7), `moderation_history` (7) |
| **Primary Key** | **11** | `database/01_schema.sql` | 10 tekil identity PK + 1 bileşik PK (`favorites(user_id, listing_id)`) |
| **Foreign Key** | **12** | `database/02_constraints.sql` | 8 `ON DELETE RESTRICT` + 4 `ON DELETE CASCADE` (`fk_vehicle_models_brand`, `fk_vehicles_model`, `fk_vehicles_category`, `fk_districts_city`, `fk_listings_owner`, `fk_listings_vehicle`, `fk_listings_district`, `fk_favorites_user`, `fk_favorites_listing`, `fk_listing_images_listing`, `fk_moderation_history_listing`, `fk_moderation_history_admin`) |
| **CHECK Kısıtları** | **45** | `database/02_constraints.sql` | Alan uzunluğu, format, pozitif fiyat, kilometre, model yılı, enum değer kümeleri (`role`, `status`, `moderation_status`, `fuel_type`, `transmission`, `body_type`, `action_type` vb.), `sold_at` tutarlılığı |
| **UNIQUE Kısıtları** | **3** | `database/02_constraints.sql` | `uq_cities_plate_code`, `uq_listings_vehicle_id`, `uq_listing_images_listing_order` |
| **İndeksler** | **17** | `database/03_indexes.sql` | **6 UNIQUE ifade indeksi** (`uidx_users_email_lower`, `uidx_brands_name_tr_norm`, `uidx_vehicle_models_brand_name_tr_norm`, `uidx_vehicle_categories_name_tr_norm`, `uidx_cities_name_tr_norm`, `uidx_districts_city_name_tr_norm`) + **11 performans / kısmi indeks** (`idx_users_role_status`, `idx_vehicles_model_id`, `idx_vehicles_model_year`, `idx_listings_owner_id`, `idx_listings_district_id`, `idx_listings_active_unrestricted_created_at`, `idx_listings_price`, `idx_listings_status_moderation`, `idx_favorites_listing_id`, `idx_moderation_history_listing_created_at`, `idx_moderation_history_admin_id`) |
| **View'lar** | **6** | `database/04_views.sql` | `vw_visible_listings`, `vw_listing_details`, `vw_user_listing_statistics`, `vw_brand_statistics`, `vw_listing_favorite_counts`, `vw_restricted_listings` |
| **Stored Procedure'ler** | **9** | `database/05_procedures.sql` | `sp_create_listing`, `sp_update_listing`, `sp_delete_listing`, `sp_change_listing_status`, `sp_change_user_role`, `sp_change_user_status`, `sp_restrict_listing`, `sp_remove_listing_restriction`, `sp_delete_user` |
| **İş Kuralı Yardımcı Fonksiyonları** | **3** | `database/05_procedures.sql` | `fn_assert_active_user`, `fn_assert_active_admin`, `fn_assert_listing_owner` |
| **Trigger'lar** | **19** | `database/06_triggers.sql` | 12 `BEFORE` Trigger, 1 `AFTER ROW` Trigger, 6 `CONSTRAINT TRIGGER` (`trg_*_updated_at` ×5, `trg_listing_status_transition`, `trg_vehicle_model_year`, `trg_vehicle_model_brand_change_guard`, `trg_users_admin_lock_stmt`, `trg_users_last_active_admin_guard`, `trg_listing_images_lock_parent`, `trg_listing_images_integrity`, `trg_listings_require_images`, `trg_vehicle_require_listing`, `trg_listing_delete_require_vehicle_cleanup`, `trg_moderation_history_dml_guard`, `trg_moderation_history_sequence_guard`, `trg_moderation_sync_on_history`, `trg_moderation_sync_on_listings`) |
| **Trigger Fonksiyonları** | **12** | `database/06_triggers.sql` | `fn_set_updated_at`, `fn_guard_listing_status_transition`, `fn_validate_vehicle_model_year`, `fn_guard_vehicle_model_brand_change`, `fn_acquire_admin_guard_lock`, `fn_guard_last_active_admin`, `fn_lock_parent_listing_on_image_change`, `fn_check_listing_images_integrity`, `fn_check_vehicle_has_listing`, `fn_guard_moderation_history_dml`, `fn_guard_moderation_history_sequence`, `fn_check_moderation_status_sync` |
| **Rapor Fonksiyonları** | **15** (+1 yardımcı) | `database/08_report_queries.sql` | Yardımcı: `fn_report_matches_scope`. 15 Rapor: `fn_report_listing_status_distribution`, `fn_report_listings_by_city`, `fn_report_listings_by_fuel_type`, `fn_report_listings_by_date_range`, `fn_report_user_listing_counts`, `fn_report_top_listing_users`, `fn_report_user_role_status`, `fn_report_brand_listing_counts`, `fn_report_brand_model_average_price`, `fn_report_listings_by_price_range`, `fn_report_above_average_price`, `fn_report_price_by_model_year`, `fn_report_listing_favorites`, `fn_report_restricted_listings`, `fn_report_sold_listing_ratio` |
| **Seed Verileri** | **177 kayıt** | `database/07_seed_data.sql` | 11 tabloya yayılan başlangıç verileri + 10 identity sequence senkronizasyonu |
| **Uygulama Rolü** | **1 rol** (`gaziden_app`) | `database/setup/01_application_role.sql` | En az yetki prensibi (`LOGIN`, `NOSUPERUSER`, şema/tablo/kolon bazlı `GRANT`, DDL ve geniş `DELETE` kısıtlı) |

---

## 2. CRUD, Rol, Kimlik Doğrulama ve 15 Rapor Doğrulaması

- **Kimlik Doğrulama ve Güvenlik:** `PasswordHasher` (PBKDF2-HMAC-SHA256, 600.000 iterasyon, sabit zamanlı karşılaştırma), `AuthRepository`/`AuthService` (e-posta bazlı giriş, kayıt, mükerrer e-posta reddi `23505`, pasif hesap engeli, placeholder hash reddi, atomik CAS parola değiştirme), `SessionManager` (rol ve çalışma zamanı oturum geçerliliği doğrulaması).
- **Rol Ayrımı (`User` vs `Admin`):** `LoginForm` doğrulanmış kullanıcı rolüne göre `MainForm` (`User`) veya `AdminForm` (`Admin`) ekranına yönlendirir. Tüm Admin servisleri hem C# katmanında (`RequireAdminSession`) hem PostgreSQL katmanında (`fn_assert_active_admin`, SQLSTATE `42501`) yetki kontrolü uygular. Aktif oturumun rolü düşürüldüğünde veya pasifleştirildiğinde oturum otomatik geçersizleştirilir.
- **CRUD Kapsamı:**
  - **Kullanıcılar:** Kayıt (`RegisterForm`), profil ve parola güncelleme (`ProfileControl`), Admin kullanıcı listeleme/oluşturma/düzenleme/rol değiştirme/durum değiştirme/silme (`UserManagementControl`, `CreateUserForm`, `EditUserForm`, `UserDetailForm`).
  - **İlanlar & Görseller:** Görünür ilan listeleme/arama/filtreleme/sıralama (`HomeControl`), detay & galeri (`ListingDetailForm`), 5 adımlı ilan oluşturma (`CreateListingForm`), düzenleme + optimistic concurrency `40001` (`EditListingForm`), durum geçişleri & silme (`MyListingsControl`), Admin ilan moderasyonu ve kısıtlama geçmişi (`ListingManagementControl`, `ListingModerationForm`).
  - **Favoriler:** Ekleme, kaldırma, listeleme, sayaç ve ana sayfa/detay senkronizasyonu (`FavoritesControl`, `HomeControl`, `ListingDetailForm`).
  - **Taşıt Kataloğu:** Marka ve model CRUD, `vw_brand_statistics` istatistikleri, aktif/pasif yönetimi, kullanılan modelde marka değiştirme koruması ve FK `RESTRICT` (`VehicleManagementControl`, `BrandEditorForm`, `VehicleModelEditorForm`).
- **15 Analitik Rapor:** `database/08_report_queries.sql` içindeki 15 `fn_report_*` fonksiyonunun tamamı `AdminReportRepository` → `AdminReportService` → `ReportsControl` zincirine parametreli, asenkron Npgsql sorguları, tablo, grafik ve CSV dışa aktarma (`CsvExportHelper`) desteğiyle bağlıdır.

---

## 3. ER Diyagramı ve Normalizasyon Tutarlılık İncelemesi

| Kontrol Noktası | `docs/database-design/03-er-diagram.md` & `04-normalization.md` | `database/01_schema.sql` & `02_constraints.sql` & `06_triggers.sql` | Sonuç |
|---|---|---|---|
| Tablo sayısı ve adları | 11 tablo (`users` … `moderation_history`) | 11 tablo, birebir aynı adlar | **Tutarlı** |
| Sütun sayısı | 78 sütun (`10+5+6+3+17+3+3+14+3+7+7`) | 78 sütun, tablo bazında birebir eşleşiyor | **Tutarlı** |
| İlişki (FK) sayısı ve yönleri | 12 ilişki | 12 Foreign Key (8 `RESTRICT`, 4 `CASCADE`) | **Tutarlı** |
| Normalizasyon (3NF) | UNF → 1NF → 2NF → 3NF; `moderation_history` 7 sütun (`previous_status`/`new_status` kaldırılmış) | Fiziksel şema birebir 3NF; `listings.moderation_status` kontrollü özeti Faz 5 trigger'larıyla senkron | **Tutarlı** |
| İfade dili güncelleme notu | §2 ve §4'te "Faz 5'te tamamlanacaktır" gelecek zaman ifadesi mevcut | Faz 5 `05_procedures.sql` ve `06_triggers.sql` ile fiilen uygulanıp doğrulandı | **Düşük dokümantasyon notu** |

---

## 4. BMT-311 Gereksinim ve Teslim Uyumluluk Matrisi

| # | Gereksinim / Kriter | Durum | Kaynak Dosya / Nesne | Doğrulama Kanıtı |
|---|---|---|---|---|
| **G-01** | Kavramsal tasarım ve ER diyagramı (11 varlık, 12 ilişki) | **Karşılandı** | `docs/database-design/01-conceptual-design.md`, `03-er-diagram.md` | Fiziksel şema ile 11/11 tablo, 78/78 sütun, 12/12 FK birebir eşleşiyor |
| **G-02** | Normalizasyon analizi (UNF → 1NF → 2NF → 3NF) | **Karşılandı** | `docs/database-design/04-normalization.md`, `02-logical-design.md` | Kısmi ve geçişli bağımlılık analizi + anomali analizi tamamlandı |
| **G-03** | PostgreSQL fiziksel şema, kısıtlar ve indeksler | **Karşılandı** | `database/01_schema.sql`, `02_constraints.sql`, `03_indexes.sql` | `phase4_integrity_tests.sql`: **28/28 PASS** (PostgreSQL 18.1) |
| **G-04** | Başlangıç (seed) verileri ve sequence senkronizasyonu | **Karşılandı** | `database/07_seed_data.sql` | 177 başlangıç kaydı, 10 identity sequence senkronize |
| **G-05** | View, Stored Procedure, Function ve Trigger programlaması | **Karşılandı** | `database/04_views.sql`, `05_procedures.sql`, `06_triggers.sql` | `phase5_business_rule_tests.sql`: **11/11 PASS**; 5/5 eşzamanlılık (`psql`) **PASS** |
| **G-06** | Gelişmiş analitik SQL raporları (15 rapor) | **Karşılandı** | `database/08_report_queries.sql`, `AdminReportRepository.cs`, `ReportsControl.cs` | `phase5_report_tests.sql`: **15/15 PASS**; `test_admin_report_smoke.ps1`: **15/15 PASS** |
| **G-07** | En az yetki uygulama rolü (`gaziden_app`) ve gizli bilgi güvenliği | **Karşılandı** | `database/setup/01_application_role.sql`, `DatabaseConfig.cs` | `phase6_2_role_privilege_tests.sql`: **7/7 PASS**; `0` sabit parola/connection string |
| **G-08** | ORM'siz parametreli Npgsql 8.0.9 veri erişim katmanı | **Karşılandı** | `Data/Postgres/*.cs`, `Gaziden-VTYS-Proje.csproj` | Native `--db-smoke-test`: **8/8 PASS**; altyapı testleri **34/34 PASS** |
| **G-09** | Gerçek kimlik doğrulama, PBKDF2 hash ve oturum yönetimi | **Karşılandı** | `PasswordHasher.cs`, `SessionManager.cs`, `AuthService.cs`, `LoginForm.cs`, `RegisterForm.cs` | Canlı auth **13/13 PASS**, çevrimdışı **27/27 PASS** |
| **G-10** | Standart kullanıcı ekranları ve CRUD akışları | **Karşılandı** | `MainForm.cs`, `HomeControl.cs`, `ListingDetailForm.cs`, `CreateListingForm.cs`, `EditListingForm.cs`, `MyListingsControl.cs`, `FavoritesControl.cs`, `ProfileControl.cs` | `test_standard_user_regression.ps1`: **8/8 PASS** + kullanıcı manuel WinForms onayı |
| **G-11** | Yönetici ekranları, moderasyon ve katalog yönetimi | **Karşılandı** | `AdminForm.cs`, `AdminDashboardControl.cs`, `UserManagementControl.cs`, `ListingManagementControl.cs`, `VehicleManagementControl.cs`, `ReportsControl.cs` | `test_admin_regression.ps1`: **7/7 PASS** + kullanıcı manuel WinForms onayı |
| **G-12** | Mock/Önizleme bağımlılıklarının tamamen kaldırılması | **Karşılandı** | Faz 6.6 (`Data/Mock` ve `Services/Reports` silindi, `VehicleDomainOptions.cs` eklendi) | Mock referans taraması `0` eşleşme; Designer `21/21 PASS`; `test_full_regression.ps1`: **8/8 + 7/7 PASS** (`46,94 s`) |
| **G-13** | Temiz derleme (Debug & Release) ve Windows Forms kararlılığı | **Karşılandı** | `Gaziden-VTYS-Proje.csproj` | Debug & Release MSBuild: **0 hata, 0 uyarı** |
| **G-14** | Repository kök `README.md` (kurulum, çalıştırma ve teslim rehberi) | **Kısmi / Eksik** | Yalnızca `database/README.md` ve `docs/` mevcut | Kök dizinde `README.md` dosyası bulunmuyor (Faz 7.2/7.3'te eklenmeli) |

---

## 5. Eksikler ve Bulguların Önem Derecesine Göre Sınıflandırılması

### Kritik (0)
- Kritik seviyede eksik veya bloklayıcı hata tespit edilmemiştir.

### Orta (2)
1. **Kök dizinde `README.md` bulunmaması:** Proje kurulum adımları, `GAZIDEN_DB_CONN` yapılandırması, uygulama çalıştırma ve regresyon test komutlarını özetleyen kök `README.md` henüz oluşturulmamıştır (yalnızca `database/README.md` mevcuttur). BMT-311 teslim ve değerlendirme paketi için eklenmesi önerilir.
2. **Canlı regresyonda bilinçli `SKIPPED` bırakılan 2 senaryo:**
   - *Pasif kategori testi* (canlı seed verisinde yalnızca 1 aktif kategori `Otomobil` bulunduğu için).
   - *Son aktif Admin koruma testi* (canlı seed admin hesaplarını değiştirmemek için; ancak Faz 5 SQL + eşzamanlı `psql` Senaryo A ile ayrıca doğrulanmıştır).

### Düşük (2)
1. **Kullanılmayan `Form1.cs` şablon dosyası:** Visual Studio başlangıç şablonundan kalan `Gaziden-VTYS-Proje/Form1.cs` ve `Form1.Designer.cs` hâlâ `.csproj` içinde derlenmektedir (`Program.cs` `LoginForm` başlattığı için çalışma zamanında erişilmez).
2. **Tasarım dokümanlarındaki gelecek zaman ifadeleri:** `docs/database-design/03-er-diagram.md` (§2) ve `04-normalization.md` (§4) içindeki "Faz 5'te tamamlanacaktır" ifadeleri artık geçmiş/uygulanmış durumdadır; teslim öncesi güncel zamanla hizalanabilir.

### Bilgi / Teknik Kısıtlılık (1)
1. **Görsel `BYTEA` ölçeklenebilirliği:** Mevcut demo/ders ölçeğinde (`14–20` ilan) sorunsuz çalışan `listing_images.image_data` toplu yüklemesi, üretim ölçeğinde sayfalama (`LIMIT/OFFSET`) ve nesne depolama (object storage) gerektirir (`docs/backend/03-standard-user-integration.md` içinde kayıtlıdır).
