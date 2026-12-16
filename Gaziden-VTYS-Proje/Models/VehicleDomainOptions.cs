namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// Araç teknik ve ilan seçim alanları için PostgreSQL CHECK kısıtlamalarıyla uyumlu
    /// sabit alan değerleri. Marka, model, kategori, şehir ve ilçe verileri yalnızca
    /// PostgreSQL veritabanından okunur.
    /// </summary>
    public static class VehicleDomainOptions
    {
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
    }
}
