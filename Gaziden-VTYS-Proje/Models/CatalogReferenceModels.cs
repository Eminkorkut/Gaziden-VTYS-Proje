namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// PostgreSQL vehicle_categories tablosundaki taşıt kategorisi referans kaydını temsil eder.
    /// </summary>
    public class VehicleCategoryModel
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }

        public VehicleCategoryModel()
        {
            IsActive = true;
        }

        public override string ToString()
        {
            return Name ?? string.Empty;
        }
    }

    /// <summary>
    /// PostgreSQL cities tablosundaki şehir referans kaydını temsil eder.
    /// PlateCode baştaki sıfırları korumak için string olarak tutulur (ör. "06").
    /// </summary>
    public class CityModel
    {
        public int CityId { get; set; }
        public string Name { get; set; }
        public string PlateCode { get; set; }

        public override string ToString()
        {
            return Name ?? string.Empty;
        }
    }

    /// <summary>
    /// PostgreSQL districts tablosundaki bir şehre bağlı ilçe referans kaydını temsil eder.
    /// </summary>
    public class DistrictModel
    {
        public int DistrictId { get; set; }
        public int CityId { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return Name ?? string.Empty;
        }
    }
}
