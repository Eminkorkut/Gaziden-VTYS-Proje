using System;
using System.Collections.Generic;
using System.Linq;
using Gaziden_VTYS_Proje.Models;

namespace Gaziden_VTYS_Proje.Data.Mock
{
    /// <summary>
    /// Mevcut önizleme oturumu boyunca kullanıcı bazlı favori ilişkilerini merkezi olarak yönetir.
    /// </summary>
    public class InMemoryFavoriteStore : IDisposable
    {
        private readonly InMemoryListingStore _listingStore;
        private readonly List<FavoriteListingModel> _favorites = new List<FavoriteListingModel>();
        private bool _disposed;

        public event EventHandler<int> FavoriteChanged;

        public InMemoryFavoriteStore(InMemoryListingStore listingStore)
        {
            if (listingStore == null)
            {
                throw new ArgumentNullException("listingStore");
            }

            _listingStore = listingStore;
            _listingStore.ListingDeleted += ListingStore_ListingDeleted;

            SeedInitialPreviewFavorites();
        }

        private void SeedInitialPreviewFavorites()
        {
            int userId = _listingStore.CurrentUserId;
            DateTime now = DateTime.Now;

            // Mevcut ilan koleksiyonundaki örnek favoriler (yeni araç ilanı oluşturmadan)
            SeedSingleFavorite(userId, 1001, now.AddDays(-2));
            SeedSingleFavorite(userId, 1005, now.AddDays(-1));
            SeedSingleFavorite(userId, 1007, now.AddHours(-4));
            SeedSingleFavorite(userId, 1051, now.AddDays(-5));
            SeedSingleFavorite(userId, 1052, now.AddDays(-8));

            // İkinci kullanıcının favorileri (toplam favori ilişkisi != benzersiz ilan sayısı ayrımını doğrulamak için)
            SeedSingleFavorite(2, 1001, now.AddDays(-3));
            SeedSingleFavorite(2, 1004, now.AddDays(-4));

            SyncAllPreviewProjections();
        }

        private void SeedSingleFavorite(int userId, int listingId, DateTime addedAt)
        {
            if (_listingStore.GetById(listingId) == null)
            {
                return;
            }

            if (_favorites.Any(x => x.UserId == userId && x.ListingId == listingId))
            {
                return;
            }

            _favorites.Add(new FavoriteListingModel
            {
                UserId = userId,
                ListingId = listingId,
                AddedAt = addedAt
            });
        }

        public IReadOnlyList<FavoriteListingModel> GetFavoritesByUserId(int userId)
        {
            return _favorites
                .Where(x => x.UserId == userId && _listingStore.GetById(x.ListingId) != null)
                .ToList()
                .AsReadOnly();
        }

        public int GetTotalFavoriteCount()
        {
            return _favorites.Count(x => _listingStore.GetById(x.ListingId) != null);
        }

        public int GetFavoriteCountByListingId(int listingId)
        {
            return _favorites.Count(x => x.ListingId == listingId);
        }

        public bool IsFavorite(int userId, int listingId)
        {
            return _favorites.Any(x => x.UserId == userId && x.ListingId == listingId);
        }

        public bool AddFavorite(int userId, int listingId)
        {
            if (userId <= 0 || _listingStore.GetById(listingId) == null)
            {
                return false;
            }

            if (IsFavorite(userId, listingId))
            {
                return false;
            }

            _favorites.Add(new FavoriteListingModel
            {
                UserId = userId,
                ListingId = listingId,
                AddedAt = DateTime.Now
            });

            SyncPreviewProjection(listingId);
            RaiseFavoriteChanged(listingId);
            return true;
        }

        public bool RemoveFavorite(int userId, int listingId)
        {
            int removed = _favorites.RemoveAll(x => x.UserId == userId && x.ListingId == listingId);
            if (removed == 0)
            {
                return false;
            }

            SyncPreviewProjection(listingId);
            RaiseFavoriteChanged(listingId);
            return true;
        }

        public bool ToggleFavorite(int userId, int listingId, out bool isNowFavorite)
        {
            if (IsFavorite(userId, listingId))
            {
                bool removed = RemoveFavorite(userId, listingId);
                isNowFavorite = !removed;
                return removed;
            }

            bool added = AddFavorite(userId, listingId);
            isNowFavorite = added;
            return added;
        }

        public int RemoveFavoritesByListingId(int listingId)
        {
            int removed = _favorites.RemoveAll(x => x.ListingId == listingId);
            if (removed > 0)
            {
                SyncPreviewProjection(listingId);
                RaiseFavoriteChanged(listingId);
            }
            return removed;
        }

        public int RemoveFavoritesByUserId(int userId)
        {
            List<int> affectedListingIds = _favorites
                .Where(x => x.UserId == userId)
                .Select(x => x.ListingId)
                .Distinct()
                .ToList();

            int removed = _favorites.RemoveAll(x => x.UserId == userId);
            if (removed > 0)
            {
                foreach (int listingId in affectedListingIds)
                {
                    SyncPreviewProjection(listingId);
                    RaiseFavoriteChanged(listingId);
                }
            }
            return removed;
        }

        private void SyncAllPreviewProjections()
        {
            int currentUserId = _listingStore.CurrentUserId;
            foreach (ListingPreviewModel preview in _listingStore.GetAll())
            {
                preview.IsFavorite = IsFavorite(currentUserId, preview.Id);
            }
        }

        private void SyncPreviewProjection(int listingId)
        {
            ListingPreviewModel preview = _listingStore.GetById(listingId);
            if (preview != null)
            {
                preview.IsFavorite = IsFavorite(_listingStore.CurrentUserId, listingId);
            }
        }

        private void ListingStore_ListingDeleted(object sender, int deletedListingId)
        {
            RemoveFavoritesByListingId(deletedListingId);
        }

        private void RaiseFavoriteChanged(int listingId)
        {
            EventHandler<int> handler = FavoriteChanged;
            if (handler != null)
            {
                handler(this, listingId);
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _listingStore.ListingDeleted -= ListingStore_ListingDeleted;
            _favorites.Clear();
        }
    }
}
