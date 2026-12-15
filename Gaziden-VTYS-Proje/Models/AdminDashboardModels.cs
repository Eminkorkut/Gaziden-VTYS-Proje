using System;
using System.Collections.Generic;

namespace Gaziden_VTYS_Proje.Models
{
    public sealed class AdminDashboardBrandItem
    {
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public long ActiveListingCount { get; set; }
    }

    public sealed class AdminDashboardRecentListingItem
    {
        public int ListingId { get; set; }
        public string Title { get; set; }
        public string SellerFullName { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
        public ListingStatus Status { get; set; }
        public ListingModerationStatus ModerationStatus { get; set; }
        public bool IsPubliclyVisible { get; set; }
    }

    /// <summary>
    /// Son kayıt olan kullanıcı özet kaydı (password_hash kesinlikle içermez).
    /// </summary>
    public sealed class AdminDashboardRecentUserItem
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public UserRole Role { get; set; }
        public UserStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public string FullName
        {
            get { return ((FirstName ?? string.Empty) + " " + (LastName ?? string.Empty)).Trim(); }
        }
    }

    /// <summary>
    /// PostgreSQL kaynaklı yönetici genel bakış verilerini tek tutarlı snapshot olarak taşır.
    /// ActiveListings (ham status = 'Active') ile VisibleListings (vw_visible_listings) ayrı tutulur.
    /// </summary>
    public sealed class AdminDashboardData
    {
        public long TotalUsers { get; set; }
        public long TotalListings { get; set; }
        public long ActiveListings { get; set; }
        public long InactiveListings { get; set; }
        public long SoldListings { get; set; }
        public long TotalFavorites { get; set; }
        public long VisibleListings { get; set; }

        public List<AdminDashboardBrandItem> TopActiveBrands { get; set; }
        public List<AdminDashboardRecentListingItem> RecentListings { get; set; }
        public List<AdminDashboardRecentUserItem> RecentUsers { get; set; }

        public AdminDashboardData()
        {
            TopActiveBrands = new List<AdminDashboardBrandItem>();
            RecentListings = new List<AdminDashboardRecentListingItem>();
            RecentUsers = new List<AdminDashboardRecentUserItem>();
        }
    }

    public sealed class AdminDashboardReadResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public AdminDashboardData Data { get; set; }
    }
}
