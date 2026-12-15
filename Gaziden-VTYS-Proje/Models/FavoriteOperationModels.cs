using System;
using System.Collections.Generic;

namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// Favorilerim ekranında bir favori ilanın kullanıcıya gösterilecek tekil görünürlük sınıfı.
    /// İstatistik kartları, durum sekmeleri ve rozetler aynı sınıflandırmayı kullanır.
    /// </summary>
    public enum FavoriteDisplayCategory
    {
        Active = 0,
        Sold = 1,
        Unavailable = 2
    }

    /// <summary>
    /// Favori ekleme işleminin PostgreSQL düzeyindeki kesin sonucunu temsil eder.
    /// </summary>
    public enum FavoriteAddOutcome
    {
        Added = 0,
        AlreadyExists = 1,
        ListingNotVisible = 2,
        Failed = 3
    }

    /// <summary>
    /// Favori kaldırma işleminin PostgreSQL düzeyindeki kesin sonucunu temsil eder.
    /// </summary>
    public enum FavoriteRemoveOutcome
    {
        Removed = 0,
        AlreadyAbsent = 1,
        Failed = 2
    }

    /// <summary>
    /// Favori görünürlük ve durum sınıflandırması için merkezi yardımcı.
    /// </summary>
    public static class FavoriteDisplayClassifier
    {
        public static FavoriteDisplayCategory Classify(ListingStatus status, bool isPubliclyVisible)
        {
            if (isPubliclyVisible && status == ListingStatus.Active)
            {
                return FavoriteDisplayCategory.Active;
            }

            if (status == ListingStatus.Sold)
            {
                return FavoriteDisplayCategory.Sold;
            }

            return FavoriteDisplayCategory.Unavailable;
        }

        public static string ToBadgeText(FavoriteDisplayCategory category)
        {
            switch (category)
            {
                case FavoriteDisplayCategory.Active:
                    return "Aktif";
                case FavoriteDisplayCategory.Sold:
                    return "Satıldı";
                default:
                    return "Yayında Değil";
            }
        }
    }

    /// <summary>
    /// Kullanıcının favoriler ekranında gösterilecek tek bir favori ilan özet satırı.
    /// Görünür olmayan ilanlar için açıklama, telefon, moderasyon notu veya galeri içermez.
    /// </summary>
    public sealed class FavoriteListingItemModel
    {
        public ListingPreviewModel Listing { get; set; }
        public DateTime AddedAt { get; set; }
        public FavoriteDisplayCategory DisplayCategory { get; set; }

        public bool CanOpenDetail
        {
            get
            {
                return DisplayCategory == FavoriteDisplayCategory.Active &&
                       Listing != null &&
                       Listing.IsPubliclyVisible;
            }
        }
    }

    /// <summary>
    /// Kullanıcının favori listesinin PostgreSQL okuma sonucu.
    /// </summary>
    public sealed class MyFavoritesReadResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public string ErrorMessage { get; set; }
        public string PartialWarning { get; set; }
        public Guid SessionId { get; set; }
        public List<FavoriteListingItemModel> Items { get; set; }
        public int TotalCount { get; set; }
        public int ActiveCount { get; set; }
        public int SoldCount { get; set; }
        public int UnavailableCount { get; set; }

        /// <summary>
        /// Aktif olmayan tüm favorilerin (Yayında Değil + Satıldı) toplamı.
        /// </summary>
        public int NonActiveCount
        {
            get { return UnavailableCount + SoldCount; }
        }

        public MyFavoritesReadResult()
        {
            Items = new List<FavoriteListingItemModel>();
        }

        public void DisposeOwnedImages()
        {
            if (Items == null)
            {
                return;
            }

            for (int i = 0; i < Items.Count; i++)
            {
                FavoriteListingItemModel item = Items[i];
                if (item != null && item.Listing != null && item.Listing.CoverImage != null)
                {
                    item.Listing.CoverImage.Dispose();
                    item.Listing.CoverImage = null;
                }
            }
        }
    }

    /// <summary>
    /// Favori ekleme/kaldırma mutasyonunun PostgreSQL tarafından doğrulanmış sonucu.
    /// </summary>
    public sealed class FavoriteMutationResult
    {
        public bool IsSuccess { get; set; }
        public bool IsFavorite { get; set; }
        public bool WasChanged { get; set; }
        public bool ListingNotVisible { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool IsCommitOutcomeUncertain { get; set; }
        public FavoriteAddOutcome? AddOutcome { get; set; }
        public FavoriteRemoveOutcome? RemoveOutcome { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
    }

    /// <summary>
    /// Repository düzeyinde favori ekleme/kaldırma sonucu.
    /// </summary>
    public sealed class FavoriteWriteDbResult
    {
        public FavoriteAddOutcome? AddOutcome { get; set; }
        public FavoriteRemoveOutcome? RemoveOutcome { get; set; }
        public bool IsFavorite { get; set; }
        public bool WasChanged { get; set; }
        public bool IsCommitOutcomeUncertain { get; set; }
    }
}
