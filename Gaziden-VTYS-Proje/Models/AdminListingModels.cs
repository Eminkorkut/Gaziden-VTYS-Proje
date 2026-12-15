using System;
using System.Collections.Generic;
using System.Drawing;

namespace Gaziden_VTYS_Proje.Models
{
    public enum AdminListingTabFilter
    {
        All = 0,
        Active = 1,
        Inactive = 2,
        Sold = 3,
        Restricted = 4
    }

    public enum AdminListingSortOption
    {
        Newest = 0,
        Oldest = 1,
        PriceAsc = 2,
        PriceDesc = 3,
        YearAsc = 4,
        YearDesc = 5,
        MileageAsc = 6,
        MileageDesc = 7
    }

    public sealed class AdminListingFilterCriteria
    {
        public AdminListingTabFilter Tab { get; set; }
        public string SearchText { get; set; }
        public int? BrandId { get; set; }
        public int? ModelId { get; set; }
        public UserStatus? SellerStatus { get; set; }
        public int? CityId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public AdminListingSortOption SortOption { get; set; }

        public string Validate()
        {
            if (MinPrice.HasValue && MinPrice.Value < 0m)
            {
                return "Minimum fiyat negatif olamaz.";
            }

            if (MaxPrice.HasValue && MaxPrice.Value < 0m)
            {
                return "Maksimum fiyat negatif olamaz.";
            }

            if (MinPrice.HasValue && MaxPrice.HasValue && MinPrice.Value > 0m && MaxPrice.Value > 0m && MinPrice.Value > MaxPrice.Value)
            {
                return "Minimum fiyat maksimum fiyattan büyük olamaz.";
            }

            if (StartDate.HasValue && EndDate.HasValue && StartDate.Value.Date > EndDate.Value.Date)
            {
                return "Başlangıç tarihi bitiş tarihinden sonra olamaz.";
            }

            return null;
        }
    }

    public sealed class AdminListingSummary
    {
        public long TotalListings { get; set; }
        public long ActiveListings { get; set; }
        public long InactiveListings { get; set; }
        public long SoldListings { get; set; }
        public long RestrictedListings { get; set; }
        public long VisibleListings { get; set; }
    }

    public sealed class AdminListingItemModel
    {
        public int ListingId { get; set; }
        public int OwnerId { get; set; }
        public int VehicleId { get; set; }
        public int BrandId { get; set; }
        public string Brand { get; set; }
        public int ModelId { get; set; }
        public string Model { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Title { get; set; }
        public short ModelYear { get; set; }
        public int Mileage { get; set; }
        public decimal Price { get; set; }
        public int CityId { get; set; }
        public string City { get; set; }
        public int DistrictId { get; set; }
        public string District { get; set; }
        public ListingStatus Status { get; set; }
        public ListingModerationStatus ModerationStatus { get; set; }
        public bool IsPubliclyVisible { get; set; }
        public DateTime ListingDate { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTimeOffset? ConcurrencyUpdatedAt { get; set; }
        public string SellerName { get; set; }
        public string SellerEmail { get; set; }
        public UserStatus SellerStatus { get; set; }
        public long FavoriteCount { get; set; }
        public int? CoverImageId { get; set; }
        public Bitmap CoverImage { get; set; }
        public string ModerationReason { get; set; }
        public string ModerationNote { get; set; }
        public DateTime? ModeratedAt { get; set; }
        public int? ModeratedByUserId { get; set; }
        public string ModeratedByAdminName { get; set; }

        public bool IsRestricted
        {
            get { return ModerationStatus == ListingModerationStatus.Restricted; }
        }

        public ListingPreviewModel ToPreviewForModeration()
        {
            return new ListingPreviewModel
            {
                Id = ListingId,
                OwnerId = OwnerId,
                VehicleId = VehicleId,
                BrandId = BrandId,
                Brand = Brand,
                VehicleModelId = ModelId,
                Model = Model,
                CategoryId = CategoryId,
                CategoryName = CategoryName,
                Title = Title,
                ModelYear = ModelYear,
                Mileage = Mileage,
                Price = Price,
                CityId = CityId,
                City = City,
                DistrictId = DistrictId,
                District = District,
                Status = Status,
                ModerationStatus = ModerationStatus,
                IsPubliclyVisible = IsPubliclyVisible,
                ListingDate = ListingDate,
                UpdatedAt = UpdatedAt,
                ConcurrencyUpdatedAt = ConcurrencyUpdatedAt,
                CoverImageId = CoverImageId,
                ModerationReason = ModerationReason,
                ModerationNote = ModerationNote,
                ModeratedAt = ModeratedAt,
                ModeratedByUserId = ModeratedByUserId
            };
        }
    }

    public sealed class ModerationHistoryEntryModel
    {
        public int ModerationId { get; set; }
        public int ListingId { get; set; }
        public int AdminId { get; set; }
        public string AdminFullName { get; set; }
        public string ActionType { get; set; }
        public string Reason { get; set; }
        public string Note { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public sealed class AdminListingListReadResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public string ErrorMessage { get; set; }
        public string PartialWarning { get; set; }
        public Guid SessionId { get; set; }
        public AdminListingSummary Summary { get; set; }
        public List<AdminListingItemModel> Listings { get; set; }

        public AdminListingListReadResult()
        {
            Summary = new AdminListingSummary();
            Listings = new List<AdminListingItemModel>();
        }

        public void DisposeOwnedImages()
        {
            if (Listings == null)
            {
                return;
            }

            for (int i = 0; i < Listings.Count; i++)
            {
                if (Listings[i] != null && Listings[i].CoverImage != null)
                {
                    Listings[i].CoverImage.Dispose();
                    Listings[i].CoverImage = null;
                }
            }
        }
    }

    public sealed class AdminListingDetailReadResult
    {
        public bool IsSuccess { get; set; }
        public bool NotFound { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public string ErrorMessage { get; set; }
        public string PartialWarning { get; set; }
        public Guid SessionId { get; set; }
        public ListingDetailModel Detail { get; set; }
        public long FavoriteCount { get; set; }
        public List<ModerationHistoryEntryModel> ModerationHistory { get; set; }

        public AdminListingDetailReadResult()
        {
            ModerationHistory = new List<ModerationHistoryEntryModel>();
        }

        public void DisposeOwnedImages()
        {
            if (Detail == null || Detail.GalleryImages == null)
            {
                return;
            }

            for (int i = 0; i < Detail.GalleryImages.Count; i++)
            {
                if (Detail.GalleryImages[i] != null && Detail.GalleryImages[i].LocalImage != null)
                {
                    Detail.GalleryImages[i].LocalImage.Dispose();
                    Detail.GalleryImages[i].LocalImage = null;
                }
            }
        }
    }

    public sealed class AdminModerationHistoryReadResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public List<ModerationHistoryEntryModel> History { get; set; }

        public AdminModerationHistoryReadResult()
        {
            History = new List<ModerationHistoryEntryModel>();
        }
    }

    public sealed class AdminListingFilterOptionsResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public List<VehicleBrandModel> Brands { get; set; }
        public List<CityModel> Cities { get; set; }

        public AdminListingFilterOptionsResult()
        {
            Brands = new List<VehicleBrandModel>();
            Cities = new List<CityModel>();
        }
    }

    public sealed class AdminListingModelsByBrandResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public List<VehicleModelEntry> Models { get; set; }

        public AdminListingModelsByBrandResult()
        {
            Models = new List<VehicleModelEntry>();
        }
    }

    public sealed class AdminModerationMutationResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public bool IsCommitOutcomeUncertain { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public int ModerationId { get; set; }
    }
}
