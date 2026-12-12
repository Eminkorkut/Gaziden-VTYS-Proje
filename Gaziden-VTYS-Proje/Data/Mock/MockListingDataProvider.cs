using System;
using System.Collections.Generic;
using Gaziden_VTYS_Proje.Models;

namespace Gaziden_VTYS_Proje.Data.Mock
{
    /// <summary>
    /// Veri tabanı entegrasyonu öncesinde arayüz testleri için sentetik örnek taşıt ilanları sağlar.
    /// </summary>
    public static class MockListingDataProvider
    {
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
                    IsFavorite = true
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
                    IsFavorite = false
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
                    IsFavorite = false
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
    }
}
