using System;
using System.Collections.Generic;
using System.Linq;
using Gaziden_VTYS_Proje.Models;

namespace Gaziden_VTYS_Proje.Data.Mock
{
    /// <summary>
    /// Veri tabanı entegrasyonu öncesinde arayüz testleri için sentetik örnek taşıt ilanları ve detayları sağlar.
    /// </summary>
    public static class MockListingDataProvider
    {
        public const int PreviewUserId = 1;

        public static List<ListingPreviewModel> GetSampleListings()
        {
            DateTime today = DateTime.Today;

            return new List<ListingPreviewModel>
            {
                new ListingPreviewModel
                {
                    Id = 1001,
                    Title = "Hatasıza Yakın Bakımlı Volkswagen Golf 1.5 TSI",
                    Brand = "Volkswagen",
                    Model = "Golf",
                    ModelYear = 2021,
                    Mileage = 65000,
                    Price = 1150000m,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    City = "Ankara",
                    ListingDate = today.AddDays(-1),
                    IsFavorite = true,
                    OwnerId = PreviewUserId,
                    Status = ListingStatus.Active
                },
                new ListingPreviewModel
                {
                    Id = 1002,
                    Title = "İlk Sahibinden Temiz Renault Megane 1.5 Blue dCi",
                    Brand = "Renault",
                    Model = "Megane",
                    ModelYear = 2020,
                    Mileage = 82000,
                    Price = 925000m,
                    FuelType = "Dizel",
                    Transmission = "Otomatik",
                    City = "İstanbul",
                    ListingDate = today.AddDays(-3),
                    IsFavorite = false,
                    OwnerId = 2,
                    Status = ListingStatus.Active
                },
                new ListingPreviewModel
                {
                    Id = 1003,
                    Title = "Düşük Kilometreli Toyota Corolla 1.8 Hybrid Dream",
                    Brand = "Toyota",
                    Model = "Corolla",
                    ModelYear = 2023,
                    Mileage = 32000,
                    Price = 1280000m,
                    FuelType = "Hibrit",
                    Transmission = "Otomatik",
                    City = "İzmir",
                    ListingDate = today,
                    IsFavorite = false,
                    OwnerId = PreviewUserId,
                    Status = ListingStatus.Active
                },
                new ListingPreviewModel
                {
                    Id = 1004,
                    Title = "Ekonomik Aile Aracı Fiat Egea 1.4 Fire Urban",
                    Brand = "Fiat",
                    Model = "Egea",
                    ModelYear = 2022,
                    Mileage = 58000,
                    Price = 765000m,
                    FuelType = "LPG & Benzin",
                    Transmission = "Manuel",
                    City = "Bursa",
                    ListingDate = today.AddDays(-5),
                    IsFavorite = false
                },
                new ListingPreviewModel
                {
                    Id = 1005,
                    Title = "Yetkili Servis Bakımlı BMW 320i M Sport",
                    Brand = "BMW",
                    Model = "320i",
                    ModelYear = 2022,
                    Mileage = 42000,
                    Price = 2350000m,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    City = "İstanbul",
                    ListingDate = today.AddDays(-2),
                    IsFavorite = true
                },
                new ListingPreviewModel
                {
                    Id = 1006,
                    Title = "Değişensiz Ford Focus 1.5 EcoBlue Titanium",
                    Brand = "Ford",
                    Model = "Focus",
                    ModelYear = 2021,
                    Mileage = 75000,
                    Price = 980000m,
                    FuelType = "Dizel",
                    Transmission = "Otomatik",
                    City = "Ankara",
                    ListingDate = today.AddDays(-7),
                    IsFavorite = false
                },
                new ListingPreviewModel
                {
                    Id = 1007,
                    Title = "Sunrooflu Honda Civic 1.5 VTEC Turbo Executive+",
                    Brand = "Honda",
                    Model = "Civic",
                    ModelYear = 2022,
                    Mileage = 48000,
                    Price = 1420000m,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    City = "Antalya",
                    ListingDate = today.AddDays(-4),
                    IsFavorite = false
                },
                new ListingPreviewModel
                {
                    Id = 1008,
                    Title = "Garantisi Devam Eden Hyundai i20 1.4 MPI Style",
                    Brand = "Hyundai",
                    Model = "i20",
                    ModelYear = 2023,
                    Mileage = 26000,
                    Price = 890000m,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    City = "Eskişehir",
                    ListingDate = today.AddDays(-2),
                    IsFavorite = false
                },
                new ListingPreviewModel
                {
                    Id = 1009,
                    Title = "Cam Tavanlı Peugeot 3008 1.5 BlueHDi Allure",
                    Brand = "Peugeot",
                    Model = "3008",
                    ModelYear = 2021,
                    Mileage = 71000,
                    Price = 1480000m,
                    FuelType = "Dizel",
                    Transmission = "Otomatik",
                    City = "İzmir",
                    ListingDate = today.AddDays(-6),
                    IsFavorite = false
                },
                new ListingPreviewModel
                {
                    Id = 1010,
                    Title = "Özel Sipariş Mercedes-Benz C200 4MATIC AMG",
                    Brand = "Mercedes-Benz",
                    Model = "C200",
                    ModelYear = 2022,
                    Mileage = 45000,
                    Price = 2650000m,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    City = "İstanbul",
                    ListingDate = today.AddDays(-1),
                    IsFavorite = false
                },
                new ListingPreviewModel
                {
                    Id = 1011,
                    Title = "Temiz Kullanılmış Opel Astra 1.2 Turbo GS Line",
                    Brand = "Opel",
                    Model = "Astra",
                    ModelYear = 2020,
                    Mileage = 95000,
                    Price = 840000m,
                    FuelType = "Benzin",
                    Transmission = "Manuel",
                    City = "Konya",
                    ListingDate = today.AddDays(-10),
                    IsFavorite = false
                },
                new ListingPreviewModel
                {
                    Id = 1012,
                    Title = "S-Line Paket Audi A3 Sedan 35 TFSI",
                    Brand = "Audi",
                    Model = "A3",
                    ModelYear = 2023,
                    Mileage = 28000,
                    Price = 1950000m,
                    FuelType = "Benzin",
                    Transmission = "Yarı Otomatik",
                    City = "Ankara",
                    ListingDate = today.AddDays(-3),
                    IsFavorite = false
                },
                new ListingPreviewModel
                {
                    Id = 1013,
                    Title = "Uzun Yol Bakımlı Volkswagen Passat 1.5 TSI Business",
                    Brand = "Volkswagen",
                    Model = "Passat",
                    ModelYear = 2022,
                    Mileage = 54000,
                    Price = 1790000m,
                    FuelType = "Benzin",
                    Transmission = "Yarı Otomatik",
                    City = "Ankara",
                    ListingDate = today.AddDays(-8),
                    IsFavorite = false
                },
                new ListingPreviewModel
                {
                    Id = 1014,
                    Title = "Şehir İçi İdeal Renault Clio 1.0 TCe Touch",
                    Brand = "Renault",
                    Model = "Clio",
                    ModelYear = 2023,
                    Mileage = 19500,
                    Price = 875000m,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    City = "Bursa",
                    ListingDate = today.AddDays(-4),
                    IsFavorite = false
                },
                new ListingPreviewModel
                {
                    Id = 1015,
                    Title = "Hibrit SUV Toyota C-HR 1.8 Hybrid Flame",
                    Brand = "Toyota",
                    Model = "C-HR",
                    ModelYear = 2021,
                    Mileage = 61000,
                    Price = 1360000m,
                    FuelType = "Hibrit",
                    Transmission = "Otomatik",
                    City = "Antalya",
                    ListingDate = today.AddDays(-9),
                    IsFavorite = false
                },
                new ListingPreviewModel
                {
                    Id = 1016,
                    Title = "Executive Paket BMW 520i Special Edition",
                    Brand = "BMW",
                    Model = "520i",
                    ModelYear = 2021,
                    Mileage = 68000,
                    Price = 2890000m,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    City = "İzmir",
                    ListingDate = today.AddDays(-12),
                    IsFavorite = false
                }
            };
        }

        public static List<ListingPreviewModel> GetSampleOwnerManagementListings()
        {
            DateTime today = DateTime.Today;

            return new List<ListingPreviewModel>
            {
                new ListingPreviewModel
                {
                    Id = 1051,
                    Title = "Geçici Yayından Kaldırılmış Ford Fiesta 1.0 EcoBoost",
                    Brand = "Ford",
                    Model = "Fiesta",
                    ModelYear = 2020,
                    Mileage = 64000,
                    Price = 795000m,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    City = "Ankara",
                    ListingDate = today.AddDays(-14),
                    IsFavorite = false,
                    OwnerId = PreviewUserId,
                    Status = ListingStatus.Inactive
                },
                new ListingPreviewModel
                {
                    Id = 1052,
                    Title = "Bakımlı Şehir İçi Opel Corsa 1.2 Edition",
                    Brand = "Opel",
                    Model = "Corsa",
                    ModelYear = 2021,
                    Mileage = 49000,
                    Price = 860000m,
                    FuelType = "Benzin",
                    Transmission = "Otomatik",
                    City = "İzmir",
                    ListingDate = today.AddDays(-21),
                    IsFavorite = false,
                    OwnerId = PreviewUserId,
                    Status = ListingStatus.Sold
                }
            };
        }

        public static ListingDetailModel GetDetailById(int listingId, ListingPreviewModel previewOverride = null)
        {
            ListingPreviewModel preview = previewOverride
                ?? GetSampleListings().FirstOrDefault(x => x.Id == listingId)
                ?? GetSampleOwnerManagementListings().FirstOrDefault(x => x.Id == listingId);
            if (preview == null)
            {
                return null;
            }

            Dictionary<int, ListingDetailModel> detailsMap = CreateDetailMetadataMap();
            ListingDetailModel detail;
            if (!detailsMap.TryGetValue(listingId, out detail))
            {
                return null;
            }

            detail.Preview = preview;
            return detail;
        }

        private static List<ListingGalleryImageModel> CreateDefaultGallery()
        {
            return new List<ListingGalleryImageModel>
            {
                new ListingGalleryImageModel { PerspectiveKey = "side", Caption = "Yan Görünüm (Temsili)" },
                new ListingGalleryImageModel { PerspectiveKey = "front", Caption = "Ön Görünüm (Temsili)" },
                new ListingGalleryImageModel { PerspectiveKey = "rear", Caption = "Arka Görünüm (Temsili)" },
                new ListingGalleryImageModel { PerspectiveKey = "interior", Caption = "İç Mekân (Temsili)" }
            };
        }

        private static Dictionary<int, ListingDetailModel> CreateDetailMetadataMap()
        {
            return new Dictionary<int, ListingDetailModel>
            {
                [1001] = new ListingDetailModel
                {
                    TrimLevel = "1.5 TSI Life",
                    District = "Çankaya",
                    BodyType = "Hatchback",
                    Color = "Beyaz",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1498,
                    EnginePowerHp = 130,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = false,
                    HasWarranty = false,
                    Description = "Araç düzenli olarak yetkili serviste bakıma girmiştir. İç mekânında sigara içilmemiş, döşemeleri temiz korunmuştur. Yedek anahtarı ve bakım kitapçıkları mevcuttur. Şehir içi ve uzun yol kullanımı son derece konforludur.\r\n\r\nNot: Bu ilan yalnızca arayüz geliştirme ve test amaçlı sentetik bir örnektir.",
                    SellerName = "Ahmet Kaya",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 10 01",
                    SellerMembershipDate = new DateTime(2022, 4, 15),
                    GalleryImages = CreateDefaultGallery()
                },
                [1002] = new ListingDetailModel
                {
                    TrimLevel = "1.5 Blue dCi Touch",
                    District = "Kadıköy",
                    BodyType = "Sedan",
                    Color = "Gri",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1461,
                    EnginePowerHp = 115,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = true,
                    HasWarranty = false,
                    Description = "İlk sahibinden düzenli kullanılmış, yakıt tüketimi oldukça ekonomik bir sedan araçtır. Tüm periyodik bakımları zamanında yapılmıştır. Lastikler yeni durumdadır ve muayenesi günceldir.\r\n\r\nNot: Sentetik örnek ilan metnidir.",
                    SellerName = "Selin Demir",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 10 02",
                    SellerMembershipDate = new DateTime(2021, 9, 8),
                    GalleryImages = CreateDefaultGallery()
                },
                [1003] = new ListingDetailModel
                {
                    TrimLevel = "1.8 Hybrid Dream",
                    District = "Bornova",
                    BodyType = "Sedan",
                    Color = "Gümüş Gri",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1798,
                    EnginePowerHp = 140,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = false,
                    HasWarranty = true,
                    Description = "Düşük kilometreli hibrit motorlu Toyota Corolla. Şehir içi sürüşlerde sessiz ve düşük tüketimli performans sunar. Hibrit batarya kontrolleri ve periyodik bakımları yetkili serviste tamamlanmıştır.",
                    SellerName = "Murat Aydın",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 10 03",
                    SellerMembershipDate = new DateTime(2023, 2, 20),
                    GalleryImages = CreateDefaultGallery()
                },
                [1004] = new ListingDetailModel
                {
                    TrimLevel = "1.4 Fire Urban",
                    District = "Nilüfer",
                    BodyType = "Sedan",
                    Color = "Beyaz",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1368,
                    EnginePowerHp = 95,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = true,
                    HasWarranty = null,
                    Description = "Geniş bagaj hacmi ve uygun bakım maliyetleriyle öne çıkan ekonomik aile aracıdır. LPG sistemi ruhsata işlidir ve bakımları düzenli olarak yapılmıştır.",
                    SellerName = "Hakan Çelik",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 10 04",
                    SellerMembershipDate = new DateTime(2020, 11, 3),
                    GalleryImages = CreateDefaultGallery()
                },
                [1005] = new ListingDetailModel
                {
                    TrimLevel = "M Sport",
                    District = "Beşiktaş",
                    BodyType = "Sedan",
                    Color = "Lacivert",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1597,
                    EnginePowerHp = 170,
                    DriveType = "Arkadan İtiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = false,
                    HasWarranty = true,
                    Description = "Yetkili servis bakımlı, M Sport donanım paketli BMW 320i. Spor koltuklar, dijital gösterge paneli, geri görüş kamerası ve sürüş destek paketleriyle eksiksiz durumdadır. Kapalı garajda muhafaza edilmiştir.",
                    SellerName = "Zeynep Arslan",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 10 05",
                    SellerMembershipDate = new DateTime(2021, 5, 12),
                    GalleryImages = CreateDefaultGallery()
                },
                [1006] = new ListingDetailModel
                {
                    TrimLevel = "1.5 EcoBlue Titanium",
                    District = "Yenimahalle",
                    BodyType = "Hatchback",
                    Color = "Siyah",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1499,
                    EnginePowerHp = 120,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = false,
                    HasWarranty = false,
                    Description = "Değişensiz, uzun yol ağırlıklı kullanılmış Ford Focus Titanium. Yol tutuşu ve konfor donanımlarıyla dengeli bir sürüş deneyimi sunar. Triger ve sıvı bakımları yeni yapılmıştır.",
                    SellerName = "Emre Şahin",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 10 06",
                    SellerMembershipDate = new DateTime(2019, 8, 25),
                    GalleryImages = CreateDefaultGallery()
                },
                [1007] = new ListingDetailModel
                {
                    TrimLevel = "1.5 VTEC Turbo Executive+",
                    District = "Muratpaşa",
                    BodyType = "Sedan",
                    Color = "Kırmızı",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1498,
                    EnginePowerHp = 182,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = true,
                    HasWarranty = true,
                    Description = "Sunroof, deri döşeme, şerit takip ve adaptif hız sabitleyici donanımlarına sahip Executive+ paket Honda Civic. Ekspertize açıktır ve iç-dış kozmetiği çok iyi durumdadır.",
                    SellerName = "Burak Yıldız",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 10 07",
                    SellerMembershipDate = new DateTime(2022, 1, 19),
                    GalleryImages = CreateDefaultGallery()
                },
                [1008] = new ListingDetailModel
                {
                    TrimLevel = "1.4 MPI Style",
                    District = "Tepebaşı",
                    BodyType = "Hatchback",
                    Color = "Mavi",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1368,
                    EnginePowerHp = 100,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = false,
                    HasWarranty = true,
                    Description = "Üretici garantisi devam eden, şehir içi park ve kullanım kolaylığı sunan düşük kilometreli Hyundai i20. Apple CarPlay / Android Auto destekli multimedya ekranı bulunmaktadır.",
                    SellerName = "Elif Öztürk",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 10 08",
                    SellerMembershipDate = new DateTime(2023, 6, 4),
                    GalleryImages = CreateDefaultGallery()
                },
                [1009] = new ListingDetailModel
                {
                    TrimLevel = "1.5 BlueHDi Allure",
                    District = "Karşıyaka",
                    BodyType = "SUV",
                    Color = "Füme",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1499,
                    EnginePowerHp = 130,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = true,
                    HasWarranty = false,
                    Description = "Panoramik cam tavanlı, geniş iç hacimli Peugeot 3008 Allure. Uzun yolculuklar için yüksek konfor ve düşük yakıt tüketimi sunar. Yedek anahtarı ve servis faturaları mevcuttur.",
                    SellerName = "Caner Koç",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 10 09",
                    SellerMembershipDate = new DateTime(2021, 3, 14),
                    GalleryImages = CreateDefaultGallery()
                },
                [1010] = new ListingDetailModel
                {
                    TrimLevel = "4MATIC AMG",
                    District = "Sarıyer",
                    BodyType = "Sedan",
                    Color = "Siyah",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1496,
                    EnginePowerHp = 204,
                    DriveType = "4WD (Sürekli)",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = false,
                    HasWarranty = true,
                    Description = "Özel sipariş AMG iç ve dış paketli, 4MATIC dört tekerlekten çekiş sistemine sahip Mercedes-Benz C200. Ambiyans aydınlatma, hafızalı ön koltuklar ve 360 derece kamera sistemi mevcuttur.",
                    SellerName = "Deniz Aksoy",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 10 10",
                    SellerMembershipDate = new DateTime(2020, 7, 29),
                    GalleryImages = CreateDefaultGallery()
                },
                [1011] = new ListingDetailModel
                {
                    TrimLevel = "1.2 Turbo GS Line",
                    District = "Selçuklu",
                    BodyType = "Hatchback",
                    Color = "Beyaz",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1199,
                    EnginePowerHp = 130,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = true,
                    HasWarranty = false,
                    Description = "Temiz kullanılmış, sportif GS Line tasarım detaylarına sahip Opel Astra. Motor ve yürüyen aksamı sorunsuzdur. Düzenli olarak özel serviste bakımları yapılmıştır.",
                    SellerName = "Oğuzhan Kurt",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 10 11",
                    SellerMembershipDate = new DateTime(2021, 12, 1),
                    GalleryImages = CreateDefaultGallery()
                },
                [1012] = new ListingDetailModel
                {
                    TrimLevel = "35 TFSI S-Line",
                    District = "Etimesgut",
                    BodyType = "Sedan",
                    Color = "Nardo Gri",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1498,
                    EnginePowerHp = 150,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = false,
                    HasWarranty = true,
                    Description = "Düşük kilometreli, S-Line spor paketli Audi A3 Sedan. Matrix LED farlar, sanal kokpit ve kablosuz şarj gibi güncel donanımlara sahiptir. Boyasız ve hatasızdır.",
                    SellerName = "Merve Yalçın",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 10 12",
                    SellerMembershipDate = new DateTime(2023, 1, 10),
                    GalleryImages = CreateDefaultGallery()
                },
                [1013] = new ListingDetailModel
                {
                    TrimLevel = "1.5 TSI Business",
                    District = "Keçiören",
                    BodyType = "Sedan",
                    Color = "Lacivert",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1498,
                    EnginePowerHp = 150,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = false,
                    HasWarranty = false,
                    Description = "Uzun yol ağırlıklı kullanılmış, geniş arka diz mesafesi ve konforlu süspansiyon yapısıyla öne çıkan Volkswagen Passat Business. Tüm bakımları zamanında yapılmıştır.",
                    SellerName = "Serkan Doğan",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 10 13",
                    SellerMembershipDate = new DateTime(2020, 4, 5),
                    GalleryImages = CreateDefaultGallery()
                },
                [1014] = new ListingDetailModel
                {
                    TrimLevel = "1.0 TCe Touch",
                    District = "Osmangazi",
                    BodyType = "Hatchback",
                    Color = "Turuncu",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 999,
                    EnginePowerHp = 90,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = false,
                    HasWarranty = true,
                    Description = "Çok düşük kilometreli, şehir içi kullanım için son derece pratik Renault Clio. Garantisi devam etmektedir ve içi ilk günkü temizliğindedir.",
                    SellerName = "Buse Karaca",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 10 14",
                    SellerMembershipDate = new DateTime(2024, 3, 18),
                    GalleryImages = CreateDefaultGallery()
                },
                [1015] = new ListingDetailModel
                {
                    TrimLevel = "1.8 Hybrid Flame",
                    District = "Konyaaltı",
                    BodyType = "SUV",
                    Color = "İnci Beyazı",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1798,
                    EnginePowerHp = 122,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = true,
                    HasWarranty = true,
                    Description = "Özgün tasarımı ve düşük yakıt tüketimiyle dikkat çeken hibrit SUV Toyota C-HR. Geri görüş kamerası, çift bölgeli dijital klima ve Toyota Safety Sense güvenlik paketi mevcuttur.",
                    SellerName = "Tolga Polat",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 10 15",
                    SellerMembershipDate = new DateTime(2022, 8, 22),
                    GalleryImages = CreateDefaultGallery()
                },
                [1016] = new ListingDetailModel
                {
                    TrimLevel = "Special Edition",
                    District = "Konak",
                    BodyType = "Sedan",
                    Color = "Metalik Gri",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1597,
                    EnginePowerHp = 170,
                    DriveType = "Arkadan İtiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = false,
                    HasWarranty = null,
                    Description = "Üst segment sürüş konforu sunan BMW 520i Special Edition. Vakumlu kapılar, elektrikli bagaj, ısıtmalı ön koltuklar ve yüksek çözünürlüklü bilgi-eğlence ekranı ile donatılmıştır.",
                    SellerName = "Kaan Yılmaz",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 10 16",
                    SellerMembershipDate = new DateTime(2019, 11, 30),
                    GalleryImages = CreateDefaultGallery()
                },
                [1051] = new ListingDetailModel
                {
                    TrimLevel = "1.0 EcoBoost Style",
                    District = "Çankaya",
                    BodyType = "Hatchback",
                    Color = "Mavi",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 998,
                    EnginePowerHp = 100,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = false,
                    HasWarranty = false,
                    Description = "Kullanıcı yönetim ekranında Pasif ilan durumunu göstermek için oluşturulmuş sentetik önizleme ilanıdır.",
                    SellerName = "Misafir Kullanıcı (Önizleme)",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 99 00",
                    SellerMembershipDate = new DateTime(2023, 1, 15),
                    GalleryImages = CreateDefaultGallery()
                },
                [1052] = new ListingDetailModel
                {
                    TrimLevel = "1.2 Edition",
                    District = "Bornova",
                    BodyType = "Hatchback",
                    Color = "Beyaz",
                    VehicleCondition = "İkinci El",
                    EngineDisplacementCc = 1199,
                    EnginePowerHp = 100,
                    DriveType = "Önden Çekiş",
                    HasHeavyDamageRecord = false,
                    IsExchangeAvailable = false,
                    HasWarranty = false,
                    Description = "Kullanıcı yönetim ekranında Satıldı durumunu göstermek için oluşturulmuş sentetik önizleme ilanıdır.",
                    SellerName = "Misafir Kullanıcı (Önizleme)",
                    SellerType = "Bireysel Satıcı",
                    SellerPhone = "0500 000 99 00",
                    SellerMembershipDate = new DateTime(2023, 1, 15),
                    GalleryImages = CreateDefaultGallery()
                }
            };
        }
    }
}
