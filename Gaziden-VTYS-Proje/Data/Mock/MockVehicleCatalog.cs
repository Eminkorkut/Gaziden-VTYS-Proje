using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Gaziden_VTYS_Proje.Data.Mock
{
    /// <summary>
    /// İlan oluşturma ve filtreleme ekranları için merkezi geçici seçim kataloğu sağlar.
    /// </summary>
    public static class MockVehicleCatalog
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        public static readonly string[] Categories =
        {
            "Otomobil"
        };

        public static readonly string[] BodyTypes =
        {
            "Sedan",
            "Hatchback",
            "SUV",
            "Coupe",
            "Station Wagon",
            "Cabrio",
            "MPV"
        };

        public static readonly string[] Colors =
        {
            "Beyaz",
            "Siyah",
            "Gri",
            "Gümüş",
            "Mavi",
            "Kırmızı",
            "Yeşil",
            "Kahverengi",
            "Diğer"
        };

        public static readonly string[] VehicleConditions =
        {
            "İkinci El",
            "Sıfır"
        };

        public static readonly string[] FuelTypes =
        {
            "Benzin",
            "Dizel",
            "LPG & Benzin",
            "Hibrit",
            "Elektrik"
        };

        public static readonly string[] Transmissions =
        {
            "Manuel",
            "Otomatik",
            "Yarı Otomatik"
        };

        public static readonly string[] DriveTypes =
        {
            "Önden Çekiş",
            "Arkadan İtiş",
            "Dört Tekerlekten Çekiş",
            "Belirtilmemiş"
        };

        public static readonly string[] TriStateOptions =
        {
            "Hayır",
            "Evet",
            "Belirtilmemiş"
        };

        private static readonly Dictionary<string, string[]> BrandModelsMap = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["Audi"] = new[] { "A3", "A4", "A6", "Q3" },
            ["BMW"] = new[] { "320i", "520i", "118i", "X1" },
            ["Fiat"] = new[] { "Egea", "500", "Linea", "Tipo" },
            ["Ford"] = new[] { "Focus", "Fiesta", "Puma", "Kuga" },
            ["Honda"] = new[] { "Civic", "Jazz", "HR-V", "CR-V" },
            ["Hyundai"] = new[] { "i20", "i30", "Elantra", "Tucson" },
            ["Mercedes-Benz"] = new[] { "C200", "A180", "E200", "GLA 200" },
            ["Opel"] = new[] { "Astra", "Corsa", "Insignia", "Mokka" },
            ["Peugeot"] = new[] { "3008", "208", "308", "2008" },
            ["Renault"] = new[] { "Megane", "Clio", "Taliant", "Austral" },
            ["Toyota"] = new[] { "Corolla", "C-HR", "Yaris", "RAV4" },
            ["Volkswagen"] = new[] { "Golf", "Passat", "Polo", "T-Roc" }
        };

        private static readonly Dictionary<string, string[]> CityDistrictsMap = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["Ankara"] = new[] { "Çankaya", "Etimesgut", "Keçiören", "Mamak", "Yenimahalle" },
            ["Antalya"] = new[] { "Alanya", "Kepez", "Konyaaltı", "Muratpaşa" },
            ["Bursa"] = new[] { "Nilüfer", "Osmangazi", "Yıldırım" },
            ["Eskişehir"] = new[] { "Odunpazarı", "Tepebaşı" },
            ["İstanbul"] = new[] { "Ataşehir", "Beşiktaş", "Kadıköy", "Sarıyer", "Üsküdar" },
            ["İzmir"] = new[] { "Bornova", "Buca", "Karşıyaka", "Konak" },
            ["Konya"] = new[] { "Karatay", "Meram", "Selçuklu" }
        };

        public static List<string> GetBrands()
        {
            StringComparer comparer = StringComparer.Create(TrCulture, true);
            return BrandModelsMap.Keys.OrderBy(x => x, comparer).ToList();
        }

        public static List<string> GetModelsByBrand(string brand)
        {
            if (string.IsNullOrWhiteSpace(brand))
            {
                return new List<string>();
            }

            string[] models;
            if (!BrandModelsMap.TryGetValue(brand, out models))
            {
                return new List<string>();
            }

            StringComparer comparer = StringComparer.Create(TrCulture, true);
            return models.OrderBy(x => x, comparer).ToList();
        }

        public static List<string> GetCities()
        {
            StringComparer comparer = StringComparer.Create(TrCulture, true);
            return CityDistrictsMap.Keys.OrderBy(x => x, comparer).ToList();
        }

        public static List<string> GetDistrictsByCity(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                return new List<string>();
            }

            string[] districts;
            if (!CityDistrictsMap.TryGetValue(city, out districts))
            {
                return new List<string>();
            }

            StringComparer comparer = StringComparer.Create(TrCulture, true);
            return districts.OrderBy(x => x, comparer).ToList();
        }
    }
}
