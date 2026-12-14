# Gaziden — PostgreSQL Veri Tabanı Kurulum ve Kullanım Kılavuzu (Faz 4)

## 1. Veri Tabanı Altyapısının Amacı
Bu klasör, Gaziden taşıt alım satım platformunun (BMT-311 VTYS) PostgreSQL üzerindeki fiziksel tablo şemasını, ilişkisel bütünlük kısıtlarını, indekslerini, tutarlı sentetik başlangıç verilerini ve Faz 4 bütünlük testlerini içerir.

## 2. Desteklenen ve Test Edilen PostgreSQL Sürümü
- **Hedef Sürüm:** PostgreSQL 15+ (geliştirme ortamında tespit edilen kurulu sürüm: **PostgreSQL 18.1**).
- Unicode `NORMALIZE(..., NFC)` ifadesi PostgreSQL 13 ve üzerini gerektirir.

## 3. Gerekli Ön Koşullar
- PostgreSQL Server (yerel servis veya erişilebilir geliştirme sunucusu)
- `psql` komut satırı aracı veya `pgAdmin 4`
- Yeni veri tabanı oluşturma ve DDL çalıştırma yetkisine sahip bir PostgreSQL kullanıcısı

> **Güvenlik Notu:** Bu dokümantasyonda ve repository'de hiçbir parola veya gerçek bağlantı bilgisi yer almaz. Parolayı `psql` isteminde etkileşimli olarak veya çalışma oturumunda `PGPASSWORD` ortam değişkeniyle veriniz.

## 4. PostgreSQL Kurulumunun Doğrulanması
```powershell
psql --version
pg_isready -h localhost -p 5432
```

## 5. `gaziden_db` Veri Tabanının Oluşturulması
Mevcut başka veri tabanlarını etkilemeden yalnızca Gaziden için UTF-8 kodlamalı boş bir veri tabanı oluşturun:
```powershell
psql -h localhost -p 5432 -U postgres -c "CREATE DATABASE gaziden_db WITH ENCODING 'UTF8';"
```

## 6. Script Çalıştırma Sırası
Dosyalar aşağıdaki sırayla çalıştırılmalıdır (Faz 5'te eklenecek `04_views.sql`, `05_procedures.sql`, `06_triggers.sql` ve `08_report_queries.sql` numaralandırma boşlukları bilinçlidir):

1. `database/01_schema.sql` — 11 tablo, 78 sütun, 11 Primary Key, `COMMENT` tanımları
2. `database/02_constraints.sql` — 12 Foreign Key, 3 tablo-düzeyi `UNIQUE`, tüm `CHECK` kısıtları
3. `database/03_indexes.sql` — 6 metin normalizasyonlu `UNIQUE INDEX` ve erişim indeksleri
4. `database/07_seed_data.sql` — Tutarlı sentetik başlangıç verisi ve identity sequence senkronizasyonu
5. `database/tests/phase4_integrity_tests.sql` — Transaction içinde geri alınan Faz 4 bütünlük testleri

> **Tekrar Çalıştırma Davranışı:** Scriptler `IF NOT EXISTS` veya yıkıcı `DROP TABLE` kullanmaz; boş bir `gaziden_db` üzerinde tek seferlik temiz kurulum için tasarlanmıştır. Herhangi bir hata durumunda `\set ON_ERROR_STOP on` ve `BEGIN ... COMMIT` sayesinde yarım kalmış yapı oluşmaz.

## 7. `psql` Üzerinden Kurulum
Repository kök dizininden (`Gaziden-VTYS-Proje`):
```powershell
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/01_schema.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/02_constraints.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/03_indexes.sql
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/07_seed_data.sql
```

## 8. `pgAdmin 4` Üzerinden Kurulum
1. `pgAdmin 4` ile sunucuya bağlanın ve `Databases → Create → Database...` üzerinden UTF-8 kodlamalı `gaziden_db` veri tabanını oluşturun.
2. `gaziden_db` üzerinde **Query Tool** açın.
3. Sırasıyla `01_schema.sql`, `02_constraints.sql`, `03_indexes.sql` ve `07_seed_data.sql` dosyalarını açıp çalıştırın.
   *(Not: `pgAdmin Query Tool` içinde `psql` meta-komutu olan `\set ON_ERROR_STOP on` satırını çalıştırmadan önce kaldırabilir veya dosya içeriğini `BEGIN;` satırından itibaren seçip yürütebilirsiniz.)*

## 9. Seed Veri Setinin Açıklaması
- **18 Kullanıcı:** Mevcut 7 sentetik kullanıcı + karşılıksız `OwnerId 13–22` için eklenen 10 sentetik satıcı (`#21` pasif hesap testi için `Inactive`) + 2. aktif yönetici (`#101`).
- **Katalog ve Konum:** 12 marka, 48 model, 1 kategori (`Otomobil`), 7 şehir, 26 ilçe.
- **18 Taşıt ve 18 İlan:** `Active/Unrestricted`, `Active/Restricted` (`#1011`), `Inactive` (`#1051`), `Sold` (`#1052`, sentetik `sold_at`), ve pasif kullanıcıya ait `Active` ilan (`#1015`) durumlarının tümünü kapsar.
- **7 Favori, 19 Temsili PNG Fotoğrafı (68 byte `BYTEA`), 3 Moderasyon Geçmişi Kaydı.**
- **Parola Alanı:** Seed kullanıcıları gerçek hash değil, kimlik doğrulamada kullanılamayacak `!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!` işaretçisini taşır (Faz 6'da yenilenecektir).

## 10. Testlerin Çalıştırılması
```powershell
psql -v ON_ERROR_STOP=1 -h localhost -p 5432 -U postgres -d gaziden_db -f database/tests/phase4_integrity_tests.sql
```
Test scripti tüm geçici test verilerini bir transaction (`BEGIN ... ROLLBACK`) içinde çalıştırıp geri alır; seed verilerini kirletmez.

## 11. Türkçe Karakter ve Encoding Ayarları
Veri tabanı `UTF-8` kodlamalı olmalıdır. Marka, model, kategori, şehir ve ilçe benzersizlik indeksleri sunucu locale'inden bağımsız olarak `LOWER(TRANSLATE(REGEXP_REPLACE(BTRIM(NORMALIZE(name, NFC)), '\s+', ' ', 'g'), 'Iİ', 'ıi'))` ifadesini kullanır; bu sayede `I/ı` ve `İ/i` eşleştirmesi `tr_TR`, `en_US` veya `C.UTF-8` ortamlarında aynı sonucu verir.

## 12. Identity Sequence Yönetimi
`07_seed_data.sql` sabit başlangıç kimlikleri ekledikten sonra 10 identity tablosunun tamamı için `setval(pg_get_serial_sequence(...), MAX(id), true)` çağırır. Sonrasında eklenen yeni kayıtlar mevcut kimliklerle çakışmaz.

## 13. Bilinen Sınırlılıklar
- `listing_images.mime_type` sütunu yalnızca metin değerini denetler; ikili verinin gerçekten geçerli JPEG/PNG sihirli baytlarına (magic bytes) sahip olup olmadığı uygulama katmanında doğrulanmalıdır.
- `vehicles.model_year` üst sınırı zamana bağlı olduğundan CHECK kısıtında statik `2100` bırakılmıştır; dinamik güncel yıl kontrolü Faz 5'tedir.

## 14. Faz 5 Kapsamında Tamamlanacak İşler
- `04_views.sql`: Merkezi görünürlük (`vw_visible_listings`) ve özet görünümler
- `05_procedures.sql`: Atomik ilan/taşıt/fotoğraf oluşturma ve silme, moderasyon, güvenli kullanıcı silme
- `06_triggers.sql`: Son aktif admin koruması, `Sold` kilidi, kısıtlı ilan aktifleştirme engeli, otomatik `updated_at`, güncel yıl kontrolü
- `08_report_queries.sql`: 15 analitik raporun PostgreSQL SQL implementasyonu

## 15. C# Uygulama Entegrasyonu Durumu
Mevcut Windows Forms uygulaması (`Gaziden-VTYS-Proje`) bu fazda değiştirilmemiştir; Npgsql bağlantısı ve gerçek kimlik doğrulama **Faz 6** kapsamında entegre edilecektir.
