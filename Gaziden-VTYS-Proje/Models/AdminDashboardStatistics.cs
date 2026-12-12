using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Gaziden_VTYS_Proje.Data.Mock;

namespace Gaziden_VTYS_Proje.Models
{
    public sealed class BrandListingCount
    {
        public string Brand { get; set; }
        public int Count { get; set; }
    }

    /// <summary>
    /// Yönetici genel bakış ekranında gösterilen çalışma zamanı istatistiklerinin anlık özetini tutar.
    /// </summary>
    public sealed class AdminDashboardStatistics
    {
        private static readonly StringComparer TrComparer = StringComparer.Create(CultureInfo.GetCultureInfo("tr-TR"), true);

        public int TotalUsers { get; private set; }
        public int TotalListings { get; private set; }
        public int ActiveListings { get; private set; }
        public int InactiveListings { get; private set; }
        public int SoldListings { get; private set; }
        public int TotalFavorites { get; private set; }

        public IReadOnlyList<BrandListingCount> TopActiveBrands { get; private set; }
        public IReadOnlyList<ListingPreviewModel> RecentListings { get; private set; }
        public IReadOnlyList<UserPreviewModel> RecentUsers { get; private set; }

        public static AdminDashboardStatistics Compute(
            InMemoryUserStore userStore,
            InMemoryListingStore listingStore,
            InMemoryFavoriteStore favoriteStore)
        {
            IReadOnlyList<UserPreviewModel> users = userStore != null
                ? userStore.GetAllUsers()
                : (IReadOnlyList<UserPreviewModel>)new List<UserPreviewModel>().AsReadOnly();

            IReadOnlyList<ListingPreviewModel> listings = listingStore != null
                ? listingStore.GetAll()
                : (IReadOnlyList<ListingPreviewModel>)new List<ListingPreviewModel>().AsReadOnly();

            int totalFavorites = favoriteStore != null
                ? favoriteStore.GetTotalFavoriteCount()
                : 0;

            int activeCount = listings.Count(x => x.Status == ListingStatus.Active);
            int inactiveCount = listings.Count(x => x.Status == ListingStatus.Inactive);
            int soldCount = listings.Count(x => x.Status == ListingStatus.Sold);

            List<BrandListingCount> topBrands = listings
                .Where(x => x.Status == ListingStatus.Active && !string.IsNullOrWhiteSpace(x.Brand))
                .GroupBy(x => x.Brand.Trim(), TrComparer)
                .Select(g => new BrandListingCount
                {
                    Brand = g.First().Brand.Trim(),
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.Brand, TrComparer)
                .Take(5)
                .ToList();

            List<ListingPreviewModel> recentListings = listings
                .OrderByDescending(x => x.ListingDate)
                .ThenByDescending(x => x.Id)
                .Take(5)
                .ToList();

            List<UserPreviewModel> recentUsers = users
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Take(5)
                .ToList();

            return new AdminDashboardStatistics
            {
                TotalUsers = users.Count,
                TotalListings = listings.Count,
                ActiveListings = activeCount,
                InactiveListings = inactiveCount,
                SoldListings = soldCount,
                TotalFavorites = totalFavorites,
                TopActiveBrands = topBrands.AsReadOnly(),
                RecentListings = recentListings.AsReadOnly(),
                RecentUsers = recentUsers.AsReadOnly()
            };
        }
    }
}
