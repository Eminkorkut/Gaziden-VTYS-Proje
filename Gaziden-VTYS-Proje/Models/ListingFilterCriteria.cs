using System;

namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// HomeControl sıralama seçeneklerinin güvenli SQL ORDER BY beyaz listesi karşılıklarıdır.
    /// </summary>
    public enum ListingSortOption
    {
        Newest = 0,
        PriceAsc = 1,
        PriceDesc = 2,
        ModelYearAsc = 3,
        ModelYearDesc = 4,
        MileageAsc = 5,
        MileageDesc = 6
    }

    /// <summary>
    /// Ana sayfa görünür ilan arama, filtreleme ve sıralama ölçütlerini taşır.
    /// </summary>
    public sealed class ListingFilterCriteria
    {
        public string SearchQuery { get; set; }
        public int? BrandId { get; set; }
        public int? ModelId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinModelYear { get; set; }
        public int? MaxModelYear { get; set; }
        public string FuelType { get; set; }
        public string Transmission { get; set; }
        public int? CityId { get; set; }
        public int? DistrictId { get; set; }
        public ListingSortOption SortBy { get; set; }

        public ListingFilterCriteria()
        {
            SortBy = ListingSortOption.Newest;
        }

        public string Validate()
        {
            if (MinPrice.HasValue && MinPrice.Value < 0)
            {
                return "Minimum fiyat sıfırdan küçük olamaz.";
            }

            if (MaxPrice.HasValue && MaxPrice.Value < 0)
            {
                return "Maksimum fiyat sıfırdan küçük olamaz.";
            }

            if (MinPrice.HasValue && MaxPrice.HasValue && MinPrice.Value > 0 && MaxPrice.Value > 0 && MinPrice.Value > MaxPrice.Value)
            {
                return "Minimum fiyat, maksimum fiyattan büyük olamaz.";
            }

            if (MinModelYear.HasValue && MaxModelYear.HasValue && MinModelYear.Value > MaxModelYear.Value)
            {
                return "Minimum model yılı, maksimum model yılından büyük olamaz.";
            }

            if (BrandId.HasValue && BrandId.Value <= 0)
            {
                return "Geçersiz marka filtresi.";
            }

            if (ModelId.HasValue && ModelId.Value <= 0)
            {
                return "Geçersiz model filtresi.";
            }

            if (CityId.HasValue && CityId.Value <= 0)
            {
                return "Geçersiz şehir filtresi.";
            }

            if (DistrictId.HasValue && DistrictId.Value <= 0)
            {
                return "Geçersiz ilçe filtresi.";
            }

            return null;
        }
    }
}
