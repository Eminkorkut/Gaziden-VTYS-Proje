using System;
using System.Collections.Generic;

namespace Gaziden_VTYS_Proje.Models.Reports
{
    public enum ReportCategory
    {
        Listings = 0,
        Users = 1,
        VehiclesAndPricing = 2,
        FavoritesAndModeration = 3
    }

    public enum ReportType
    {
        ListingStatusDistribution = 1,
        ListingsByCity = 2,
        ListingsByFuelType = 3,
        ListingsByDateRange = 4,
        ListingsPerUser = 5,
        TopListingPublishers = 6,
        UserRoleAndStatusDistribution = 7,
        ListingsByBrand = 8,
        AveragePriceByBrandAndModel = 9,
        VehiclesByPriceRange = 10,
        AboveAveragePriceListings = 11,
        PriceAnalysisByModelYear = 12,
        MostFavoritedListings = 13,
        AdminRestrictedListings = 14,
        SoldListingRatesByBrand = 15
    }

    public enum ReportListingScope
    {
        All = 0,
        VisibleOnly = 1,
        ActiveStatus = 2,
        InactiveStatus = 3,
        SoldStatus = 4,
        RestrictedOnly = 5
    }

    public enum ReportChartKind
    {
        None = 0,
        HorizontalBar = 1,
        VerticalBar = 2,
        Donut = 3,
        Line = 4
    }

    public enum ReportColumnFormat
    {
        Text = 0,
        Integer = 1,
        Currency = 2,
        Percentage = 3,
        Date = 4,
        DateTime = 5
    }

    public static class ReportEnumExtensions
    {
        public static string ToTurkishText(this ReportCategory category)
        {
            switch (category)
            {
                case ReportCategory.Users:
                    return "Kullanıcı Raporları";
                case ReportCategory.VehiclesAndPricing:
                    return "Taşıt ve Fiyat Raporları";
                case ReportCategory.FavoritesAndModeration:
                    return "Favori ve Moderasyon Raporları";
                default:
                    return "İlan Raporları";
            }
        }

        public static string ToTurkishText(this ReportListingScope scope)
        {
            switch (scope)
            {
                case ReportListingScope.VisibleOnly:
                    return "Yalnızca Yayındaki İlanlar";
                case ReportListingScope.ActiveStatus:
                    return "Aktif Durumdaki İlanlar";
                case ReportListingScope.InactiveStatus:
                    return "Pasif Durumdaki İlanlar";
                case ReportListingScope.SoldStatus:
                    return "Satılmış İlanlar";
                case ReportListingScope.RestrictedOnly:
                    return "Yönetici Kısıtlamalı İlanlar";
                default:
                    return "Tüm İlanlar";
            }
        }
    }

    public sealed class ReportDefinition
    {
        public ReportType Type { get; set; }
        public ReportCategory Category { get; set; }
        public string CodeSlug { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string SqlConcepts { get; set; }
        public ReportListingScope DefaultScope { get; set; }

        public bool SupportsDateRange { get; set; }
        public bool SupportsBrandModel { get; set; }
        public bool SupportsCity { get; set; }
        public bool SupportsPriceRange { get; set; }
        public bool SupportsModelYearRange { get; set; }
        public bool SupportsMinListingCount { get; set; }
        public bool SupportsResultLimit { get; set; }
        public bool SupportsListingScope { get; set; }
    }

    public sealed class ReportParameters
    {
        public ReportType ReportType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? BrandId { get; set; }
        public int? VehicleModelId { get; set; }
        public string City { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinModelYear { get; set; }
        public int? MaxModelYear { get; set; }
        public int? MinListingCount { get; set; }
        public int? ResultLimit { get; set; }
        public ReportListingScope ListingScope { get; set; }
        public UserRole? UserRole { get; set; }
        public UserStatus? UserStatus { get; set; }
        public string ModerationReason { get; set; }
        public bool IncludeEmptyBrands { get; set; }

        public ReportParameters()
        {
            ListingScope = ReportListingScope.All;
        }
    }

    public sealed class ReportColumn
    {
        public string Key { get; set; }
        public string Header { get; set; }
        public ReportColumnFormat Format { get; set; }
        public float FillWeight { get; set; }

        public ReportColumn(string key, string header, ReportColumnFormat format, float fillWeight = 15F)
        {
            Key = key;
            Header = header;
            Format = format;
            FillWeight = fillWeight;
        }

        public bool IsNumeric
        {
            get
            {
                return Format == ReportColumnFormat.Integer ||
                       Format == ReportColumnFormat.Currency ||
                       Format == ReportColumnFormat.Percentage;
            }
        }
    }

    public sealed class ReportChartPoint
    {
        public string Label { get; set; }
        public double Value { get; set; }
        public string ValueLabel { get; set; }
    }

    public sealed class ReportChartData
    {
        public ReportChartKind Kind { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public List<ReportChartPoint> Points { get; private set; }

        public ReportChartData()
        {
            Kind = ReportChartKind.None;
            Points = new List<ReportChartPoint>();
        }
    }

    public sealed class ReportResult
    {
        public ReportType ReportType { get; set; }
        public string CodeSlug { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ScopeDescription { get; set; }
        public string AppliedFiltersSummary { get; set; }
        public string DataSource { get; set; }
        public string DisclaimerNote { get; set; }
        public DateTime GeneratedAt { get; set; }
        public List<ReportColumn> Columns { get; private set; }
        public List<object[]> Rows { get; private set; }
        public ReportChartData Chart { get; set; }
        public string AdditionalSummary { get; set; }

        public int TotalRowCount
        {
            get { return Rows.Count; }
        }

        public ReportResult()
        {
            Columns = new List<ReportColumn>();
            Rows = new List<object[]>();
            Chart = new ReportChartData();
            GeneratedAt = DateTime.Now;
        }
    }

    public sealed class ReportOverviewStats
    {
        public int TotalListings { get; set; }
        public int VisibleListings { get; set; }
        public decimal? AverageVisiblePrice { get; set; }
        public int TotalFavorites { get; set; }
    }
}
