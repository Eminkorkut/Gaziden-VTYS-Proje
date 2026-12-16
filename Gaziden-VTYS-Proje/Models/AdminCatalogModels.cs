using System;
using System.Collections.Generic;

namespace Gaziden_VTYS_Proje.Models
{
    public enum AdminBrandSortOption
    {
        NameAsc = 0,
        NameDesc = 1,
        Newest = 2,
        Oldest = 3,
        ModelCountAsc = 4,
        ModelCountDesc = 5
    }

    public enum AdminModelSortOption
    {
        NameAsc = 0,
        NameDesc = 1,
        BrandNameAsc = 2,
        Newest = 3,
        Oldest = 4,
        ListingCountAsc = 5,
        ListingCountDesc = 6
    }

    public sealed class AdminBrandFilterCriteria
    {
        public string SearchText { get; set; }
        public bool? IsActiveFilter { get; set; }
        public AdminBrandSortOption SortOption { get; set; }
    }

    public sealed class AdminModelFilterCriteria
    {
        public string SearchText { get; set; }
        public int? BrandId { get; set; }
        public bool? IsActiveFilter { get; set; }
        public bool? IsAvailableFilter { get; set; }
        public AdminModelSortOption SortOption { get; set; }
    }

    public sealed class AdminCatalogSummary
    {
        public long TotalBrands { get; set; }
        public long ActiveBrands { get; set; }
        public long TotalModels { get; set; }
        public long AvailableModels { get; set; }
    }

    public sealed class AdminBrandStatisticsItem
    {
        public int BrandId { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public long ModelCount { get; set; }
        public long ActiveModelCount { get; set; }
        public long UsableModelCount { get; set; }
        public long ListingCount { get; set; }
        public long VisibleListingCount { get; set; }
        public long SoldListingCount { get; set; }
    }

    public sealed class AdminModelListItem
    {
        public int ModelId { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public bool BrandIsActive { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public bool IsAvailable { get; set; }
        public long ListingCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public sealed class AdminCatalogSnapshotReadResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public AdminCatalogSummary Summary { get; set; }
        public List<VehicleBrandModel> AllBrands { get; set; }
        public List<AdminBrandStatisticsItem> Brands { get; set; }
        public List<AdminModelListItem> Models { get; set; }

        public AdminCatalogSnapshotReadResult()
        {
            Summary = new AdminCatalogSummary();
            AllBrands = new List<VehicleBrandModel>();
            Brands = new List<AdminBrandStatisticsItem>();
            Models = new List<AdminModelListItem>();
        }
    }

    public sealed class AdminBrandReadResult
    {
        public bool IsSuccess { get; set; }
        public bool NotFound { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public VehicleBrandModel Brand { get; set; }
    }

    public sealed class AdminModelEditContextReadResult
    {
        public bool IsSuccess { get; set; }
        public bool NotFound { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public VehicleModelEntry Model { get; set; }
        public List<VehicleBrandModel> AvailableBrands { get; set; }
        public long VehicleUsageCount { get; set; }

        public AdminModelEditContextReadResult()
        {
            AvailableBrands = new List<VehicleBrandModel>();
        }
    }

    public sealed class AdminBrandMutationResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public bool IsDuplicate { get; set; }
        public bool IsForeignKeyRestricted { get; set; }
        public bool IsCommitOutcomeUncertain { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public VehicleBrandModel Brand { get; set; }
    }

    public sealed class AdminModelMutationResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public bool IsDuplicate { get; set; }
        public bool IsForeignKeyRestricted { get; set; }
        public bool IsBrandChangeBlocked { get; set; }
        public bool IsCommitOutcomeUncertain { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public VehicleModelEntry Model { get; set; }
    }
}
