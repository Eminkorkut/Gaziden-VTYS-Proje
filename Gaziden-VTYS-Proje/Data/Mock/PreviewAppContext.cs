using System;

namespace Gaziden_VTYS_Proje.Data.Mock
{
    /// <summary>
    /// Uygulama önizleme süreci boyunca standart kullanıcı ve yönetici ekranlarının
    /// paylaştığı ortak çalışma zamanı veri bağlamıdır. Örnek verileri yalnızca bir kez başlatır.
    /// </summary>
    public sealed class PreviewAppContext : IDisposable
    {
        private bool _disposed;

        public InMemoryUserStore UserStore { get; private set; }

        public InMemoryVehicleCatalogStore CatalogStore { get; private set; }

        public InMemoryListingStore ListingStore { get; private set; }

        public InMemoryFavoriteStore FavoriteStore { get; private set; }

        public PreviewAppContext()
        {
            UserStore = new InMemoryUserStore(MockListingDataProvider.PreviewUserId);
            CatalogStore = new InMemoryVehicleCatalogStore();
            ListingStore = new InMemoryListingStore(MockListingDataProvider.PreviewUserId, CatalogStore);
            FavoriteStore = new InMemoryFavoriteStore(ListingStore);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;

            if (FavoriteStore != null)
            {
                FavoriteStore.Dispose();
            }

            if (ListingStore != null)
            {
                ListingStore.Dispose();
            }
        }
    }
}
