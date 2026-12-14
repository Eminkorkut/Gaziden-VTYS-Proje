# Gaziden — Kavramsal Veri Tabanı Tasarımı

## 1. Projenin Amacı
Gaziden, Gazi Üniversitesi BMT-311 Veri Tabanı Yönetim Sistemleri dersi kapsamında geliştirilen, masaüstü (C# / Windows Forms / `.NET Framework 4.7.2`) ikinci el taşıt alım satım platformudur. Platform; standart kullanıcıların (`User`) taşıt ilanı oluşturmasını, düzenlemesini, aramasını, filtrelemesini ve favorilemesini; yöneticilerin (`Admin`) ise kullanıcı, ilan moderasyonu, taşıt kataloğu ve analitik raporlama süreçlerini yürütmesini sağlar.

## 2. Veri Tabanı Tasarımının Amacı
Mevcut önizleme aşamasında bellek içi koleksiyonlarda (`PreviewAppContext`) tutulan tüm iş verilerinin PostgreSQL üzerinde **kalıcı, ilişkisel bütünlüğü güvence altına alınmış, 3NF uyumlu, tekrarlı veriden arındırılmış ve çok kullanıcılı erişime hazır** bir yapıda modellenmesidir.

## 3. 11 Temel Varlık ve Sınıflandırması

### 3.1. Temel İş Varlıkları
| Varlık | Tablo | Sorumluluk |
|---|---|---|
| **Kullanıcı** | `users` | Platform hesapları, kimlik doğrulama özetleri, rol (`User`/`Admin`) ve hesap durumu (`Active`/`Inactive`). |
| **Taşıt** | `vehicles` | İlan metinlerinden ayrıştırılmış fiziksel taşıt tanımlayıcı ve teknik özellikleri (model, kategori, yıl, km, yakıt, vites, kasa, renk, motor, hasar). |
| **İlan** | `listings` | Kullanıcının bir taşıt için yayımladığı ticari satış ilanı (başlık, açıklama, fiyat, konum, durum, moderasyon durumu, satış zamanı). |

### 3.2. Katalog ve Referans Varlıkları
| Varlık | Tablo | Sorumluluk |
|---|---|---|
| **Marka** | `brands` | Merkezi taşıt kataloğundaki araç markaları ve aktiflik durumu. |
| **Taşıt Modeli** | `vehicle_models` | Bir markaya bağlı taşıt modelleri ve aktiflik durumu. |
| **Taşıt Kategorisi** | `vehicle_categories` | Desteklenen taşıt kategorileri (başlangıçta `Otomobil`). |
| **Şehir** | `cities` | Türkiye illeri ve benzersiz 2 haneli plaka kodları. |
| **İlçe** | `districts` | Şehirlere bağlı ilçeler. |

### 3.3. Bağımlı ve İlişkisel Varlıklar
| Varlık | Tablo | Sorumluluk |
|---|---|---|
| **Favori** | `favorites` | Kullanıcı–İlan arasındaki çoktan çoğa (`N:M`) favori ilişkisi ve eklenme zamanı. |
| **İlan Fotoğrafı** | `listing_images` | Bir ilana ait 1–10 arası fotoğrafın `BYTEA` verisi, MIME türü ve görüntüleme sırası. |
| **Moderasyon Geçmişi** | `moderation_history` | Yöneticilerin ilanlara uyguladığı kısıtlama ve kısıtlama kaldırma işlemlerinin kronolojik denetim kaydı. |

## 4. Temel Tasarım Kararları ve Gerekçeleri

### 4.1. Araç (`vehicles`) ve İlan (`listings`) Ayrımı
C# önizleme modellerinde birleşik duran araç teknik verileri ile ticari satış bilgileri iki ayrı varlığa ayrılmıştır. Bu sayede teknik taşıt nitelikleri ile ilan yaşam döngüsü (`status`, `price`, `moderation_status`, `sold_at`) sorumluluk olarak ayrışır, sorgu okunabilirliği artar ve ileride aynı taşıt kaydının geçmiş/yeniden ilan senaryoları için temiz bir temel oluşturulur. Mevcut fazda `listings.vehicle_id` üzerinde `UNIQUE` kısıtı ile bire bir (`1:1`) ilişki kurgulanmıştır.

### 4.2. Kullanıcı Rol Yaklaşımı
Platformda sabit iki rol (`User`, `Admin`) bulunduğu ve karmaşık dinamik izin matrisi gerekmediği için ayrı bir `roles` tablosu yerine `users.role` sütunu üzerinde `CHECK (role IN ('User', 'Admin'))` yaklaşımı benimsenmiştir.

### 4.3. `BYTEA` Fotoğraf Depolama Yaklaşımı
Masaüstü uygulama mimarisinde harici bir dosya sunucusu veya nesne depolama (S3/MinIO) bağımlılığı oluşturmadan atomik yedekleme, tek kanal veri erişimi ve silme bütünlüğü (`ON DELETE CASCADE`) sağlamak amacıyla fotoğraflar `listing_images.image_data` (`BYTEA`) alanında, en fazla 10 MiB sınırıyla tutulmaktadır. `display_order = 1` kapak fotoğrafını temsil eder; ayrıca `is_cover` sütunu tutulmaz.

### 4.4. Moderasyon Geçmişi Yaklaşımı
Bellek içi önizleme modelinde kısıtlama kaldırıldığında moderasyon bilgisi silinmekteydi. PostgreSQL tasarımında hem hızlı görünürlük sorguları için `listings.moderation_status` korunmuş, hem de tam denetim izi için `moderation_history` tablosu eklenmiştir. `previous_status` ve `new_status` sütunları `action_type` (`Restrict`/`RemoveRestriction`) üzerinden deterministik olarak belirlenebildiği için 3NF gereği kaldırılmıştır.

### 4.5. C# DTO ve Çalışma Zamanı Sınıflarının Modellenmemesi
Mevcut C# kod tabanındaki `ListingDraftModel`, `ListingDraftPhotoItem`, `SessionContext`, `AdminDashboardStatistics`, `BrandListingCount` ve `ReportModels` sınıfları geçici arayüz taşıyıcıları veya sorgu/toplulaştırma çıktılarıdır. Kalıcı iş verisi olmadıklarından bağımsız PostgreSQL tablosu olarak modellenmemiştir.

## 5. Tasarım Kapsamı ve Sınırlılıklar
- **Bu Fazda (Faz 4):** 11 tablo, 78 sütun, 11 PK, 12 FK, 9 mantıksal benzersizlik kuralı, CHECK kısıtları, indeksler, tutarlı sentetik veri ve bütünlük testleri uygulanmıştır.
- **Sonraki Fazlara Bırakılanlar (Faz 5 & Faz 6):** Çok satırlı/durumsal iş kuralları (son aktif admin koruması, durum geçişleri, her taşıtın mutlaka ilana bağlı olması, minimum 1 fotoğraf ve kapak fotoğrafı garantisi, moderasyon geçmişinin otomatik senkronizasyonu, otomatik `updated_at`, dinamik güncel yıl denetimi), View'lar, Stored Procedure'ler, Trigger'lar, 15 rapor SQL sorgusu ve C#/Npgsql + parola hash entegrasyonu.
