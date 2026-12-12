using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Gaziden_VTYS_Proje.Models;

namespace Gaziden_VTYS_Proje.Data.Mock
{
    /// <summary>
    /// Uygulama önizleme oturumu boyunca araç markaları ve modellerini benzersiz kimlikler ve
    /// referans bütünlüğü kurallarıyla tek merkezden yönetir.
    /// </summary>
    public class InMemoryVehicleCatalogStore
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");
        private static readonly StringComparer TrComparer = StringComparer.Create(TrCulture, true);
        private static readonly Regex MultiSpaceRegex = new Regex(@"\s+", RegexOptions.Compiled);

        private readonly Dictionary<int, VehicleBrandModel> _brands = new Dictionary<int, VehicleBrandModel>();
        private readonly Dictionary<int, VehicleModelEntry> _models = new Dictionary<int, VehicleModelEntry>();
        private int _nextBrandId = 1;
        private int _nextModelId = 1;

        public event EventHandler CatalogChanged;

        public InMemoryVehicleCatalogStore()
        {
            SeedFromMockCatalog();
        }

        private void SeedFromMockCatalog()
        {
            DateTime baseDate = new DateTime(2024, 1, 10);
            int brandOffset = 0;

            foreach (string brandName in MockVehicleCatalog.GetBrands())
            {
                int brandId = _nextBrandId++;
                _brands[brandId] = new VehicleBrandModel
                {
                    Id = brandId,
                    Name = brandName,
                    IsActive = true,
                    CreatedAt = baseDate.AddDays(brandOffset++),
                    UpdatedAt = null
                };

                int modelOffset = 0;
                foreach (string modelName in MockVehicleCatalog.GetModelsByBrand(brandName))
                {
                    int modelId = _nextModelId++;
                    _models[modelId] = new VehicleModelEntry
                    {
                        Id = modelId,
                        BrandId = brandId,
                        Name = modelName,
                        IsActive = true,
                        CreatedAt = baseDate.AddDays(brandOffset + modelOffset++),
                        UpdatedAt = null
                    };
                }
            }
        }

        public static string NormalizeCatalogName(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return string.Empty;
            }

            string normalized = raw.Normalize(NormalizationForm.FormC).Trim();
            return MultiSpaceRegex.Replace(normalized, " ");
        }

        public IReadOnlyList<VehicleBrandModel> GetAllBrands()
        {
            return _brands.Values.ToList().AsReadOnly();
        }

        public IReadOnlyList<VehicleModelEntry> GetAllModels()
        {
            return _models.Values.ToList().AsReadOnly();
        }

        public VehicleBrandModel GetBrandById(int brandId)
        {
            VehicleBrandModel brand;
            return _brands.TryGetValue(brandId, out brand) ? brand : null;
        }

        public VehicleModelEntry GetModelById(int modelId)
        {
            VehicleModelEntry model;
            return _models.TryGetValue(modelId, out model) ? model : null;
        }

        public string ResolveBrandName(int brandId)
        {
            VehicleBrandModel brand = GetBrandById(brandId);
            return brand != null ? brand.Name : "Bilinmeyen Marka";
        }

        public VehicleBrandModel FindBrandByName(string name)
        {
            string clean = NormalizeCatalogName(name);
            if (string.IsNullOrEmpty(clean))
            {
                return null;
            }

            return _brands.Values.FirstOrDefault(b => TrComparer.Equals(NormalizeCatalogName(b.Name), clean));
        }

        public VehicleModelEntry FindModelByBrandAndName(string brandName, string modelName)
        {
            VehicleBrandModel brand = FindBrandByName(brandName);
            if (brand == null)
            {
                return null;
            }

            string cleanModel = NormalizeCatalogName(modelName);
            if (string.IsNullOrEmpty(cleanModel))
            {
                return null;
            }

            return _models.Values.FirstOrDefault(m =>
                m.BrandId == brand.Id &&
                TrComparer.Equals(NormalizeCatalogName(m.Name), cleanModel));
        }

        public IReadOnlyList<VehicleModelEntry> GetModelsByBrandId(int brandId)
        {
            return _models.Values
                .Where(m => m.BrandId == brandId)
                .OrderBy(m => m.Name, TrComparer)
                .ToList()
                .AsReadOnly();
        }

        public bool IsBrandAvailable(int brandId)
        {
            VehicleBrandModel brand = GetBrandById(brandId);
            return brand != null && brand.IsActive;
        }

        public bool IsModelAvailable(int modelId)
        {
            VehicleModelEntry model = GetModelById(modelId);
            if (model == null || !model.IsActive)
            {
                return false;
            }

            return IsBrandAvailable(model.BrandId);
        }

        public IReadOnlyList<VehicleBrandModel> GetAvailableBrands(bool requireAvailableModel = false)
        {
            IEnumerable<VehicleBrandModel> query = _brands.Values.Where(b => b.IsActive);
            if (requireAvailableModel)
            {
                query = query.Where(b => _models.Values.Any(m => m.BrandId == b.Id && m.IsActive));
            }

            return query.OrderBy(b => b.Name, TrComparer).ToList().AsReadOnly();
        }

        public IReadOnlyList<VehicleModelEntry> GetAvailableModelsByBrandId(int brandId)
        {
            if (!IsBrandAvailable(brandId))
            {
                return new List<VehicleModelEntry>().AsReadOnly();
            }

            return _models.Values
                .Where(m => m.BrandId == brandId && m.IsActive)
                .OrderBy(m => m.Name, TrComparer)
                .ToList()
                .AsReadOnly();
        }

        public bool CreateBrand(
            SessionContext actingSession,
            InMemoryUserStore userStore,
            string name,
            bool isActive,
            out VehicleBrandModel createdBrand,
            out string errorMessage)
        {
            createdBrand = null;
            if (!InMemoryListingStore.EnsureActiveAdminSession(actingSession, userStore, out errorMessage))
            {
                return false;
            }

            string clean = NormalizeCatalogName(name);
            if (string.IsNullOrEmpty(clean))
            {
                errorMessage = "Marka adı boş bırakılamaz.";
                return false;
            }

            if (clean.Length > 100)
            {
                errorMessage = "Marka adı en fazla 100 karakter olabilir.";
                return false;
            }

            if (_brands.Values.Any(b => TrComparer.Equals(NormalizeCatalogName(b.Name), clean)))
            {
                errorMessage = "Bu marka adı katalogda zaten mevcut.";
                return false;
            }

            int id = _nextBrandId++;
            createdBrand = new VehicleBrandModel
            {
                Id = id,
                Name = clean,
                IsActive = isActive,
                CreatedAt = DateTime.Now,
                UpdatedAt = null
            };

            _brands[id] = createdBrand;
            RaiseCatalogChanged();
            return true;
        }

        public bool UpdateBrand(
            SessionContext actingSession,
            InMemoryUserStore userStore,
            int brandId,
            string newName,
            out string errorMessage)
        {
            if (!InMemoryListingStore.EnsureActiveAdminSession(actingSession, userStore, out errorMessage))
            {
                return false;
            }

            VehicleBrandModel brand = GetBrandById(brandId);
            if (brand == null)
            {
                errorMessage = "Güncellenecek marka bulunamadı.";
                return false;
            }

            string clean = NormalizeCatalogName(newName);
            if (string.IsNullOrEmpty(clean))
            {
                errorMessage = "Marka adı boş bırakılamaz.";
                return false;
            }

            if (clean.Length > 100)
            {
                errorMessage = "Marka adı en fazla 100 karakter olabilir.";
                return false;
            }

            if (string.Equals(brand.Name, clean, StringComparison.Ordinal))
            {
                errorMessage = "Herhangi bir değişiklik yapılmadı.";
                return false;
            }

            if (_brands.Values.Any(b => b.Id != brandId && TrComparer.Equals(NormalizeCatalogName(b.Name), clean)))
            {
                errorMessage = "Bu marka adı başka bir kayıt tarafından kullanılmaktadır.";
                return false;
            }

            brand.Name = clean;
            brand.UpdatedAt = DateTime.Now;
            RaiseCatalogChanged();
            return true;
        }

        public bool SetBrandActive(
            SessionContext actingSession,
            InMemoryUserStore userStore,
            int brandId,
            bool isActive,
            out string errorMessage)
        {
            if (!InMemoryListingStore.EnsureActiveAdminSession(actingSession, userStore, out errorMessage))
            {
                return false;
            }

            VehicleBrandModel brand = GetBrandById(brandId);
            if (brand == null)
            {
                errorMessage = "Marka bulunamadı.";
                return false;
            }

            if (brand.IsActive == isActive)
            {
                errorMessage = "Marka zaten seçilen durumda.";
                return false;
            }

            brand.IsActive = isActive;
            brand.UpdatedAt = DateTime.Now;
            RaiseCatalogChanged();
            return true;
        }

        public bool DeleteBrand(
            SessionContext actingSession,
            InMemoryUserStore userStore,
            int brandId,
            InMemoryListingStore listingStore,
            out string errorMessage)
        {
            if (!InMemoryListingStore.EnsureActiveAdminSession(actingSession, userStore, out errorMessage))
            {
                return false;
            }

            VehicleBrandModel brand = GetBrandById(brandId);
            if (brand == null)
            {
                errorMessage = "Silinecek marka bulunamadı.";
                return false;
            }

            int linkedModelCount = _models.Values.Count(m => m.BrandId == brandId);
            if (linkedModelCount > 0)
            {
                errorMessage = string.Format(
                    TrCulture,
                    "Bu markaya bağlı {0} model bulunduğu için marka silinemiyor. Markayı pasifleştirebilir veya önce bağlı modelleri yönetebilirsiniz.",
                    linkedModelCount);
                return false;
            }

            if (listingStore != null && listingStore.CountListingsByBrandId(brandId, this) > 0)
            {
                errorMessage = "Bu markayla ilişkili ilan kayıtları bulunduğu için marka silinemiyor. Markayı pasifleştirebilirsiniz.";
                return false;
            }

            _brands.Remove(brandId);
            RaiseCatalogChanged();
            return true;
        }

        public bool CreateModel(
            SessionContext actingSession,
            InMemoryUserStore userStore,
            int brandId,
            string name,
            bool isActive,
            out VehicleModelEntry createdModel,
            out string errorMessage)
        {
            createdModel = null;
            if (!InMemoryListingStore.EnsureActiveAdminSession(actingSession, userStore, out errorMessage))
            {
                return false;
            }

            VehicleBrandModel brand = GetBrandById(brandId);
            if (brand == null)
            {
                errorMessage = "Lütfen geçerli bir marka seçin.";
                return false;
            }

            if (!brand.IsActive)
            {
                errorMessage = "Pasif durumdaki bir markaya yeni model eklenemez.";
                return false;
            }

            string clean = NormalizeCatalogName(name);
            if (string.IsNullOrEmpty(clean))
            {
                errorMessage = "Model adı boş bırakılamaz.";
                return false;
            }

            if (clean.Length > 100)
            {
                errorMessage = "Model adı en fazla 100 karakter olabilir.";
                return false;
            }

            if (_models.Values.Any(m => m.BrandId == brandId && TrComparer.Equals(NormalizeCatalogName(m.Name), clean)))
            {
                errorMessage = "Bu marka altında aynı isimde bir model zaten mevcut.";
                return false;
            }

            int id = _nextModelId++;
            createdModel = new VehicleModelEntry
            {
                Id = id,
                BrandId = brandId,
                Name = clean,
                IsActive = isActive,
                CreatedAt = DateTime.Now,
                UpdatedAt = null
            };

            _models[id] = createdModel;
            RaiseCatalogChanged();
            return true;
        }

        public bool UpdateModel(
            SessionContext actingSession,
            InMemoryUserStore userStore,
            int modelId,
            int newBrandId,
            string newName,
            InMemoryListingStore listingStore,
            out string errorMessage)
        {
            if (!InMemoryListingStore.EnsureActiveAdminSession(actingSession, userStore, out errorMessage))
            {
                return false;
            }

            VehicleModelEntry model = GetModelById(modelId);
            if (model == null)
            {
                errorMessage = "Güncellenecek model bulunamadı.";
                return false;
            }

            VehicleBrandModel targetBrand = GetBrandById(newBrandId);
            if (targetBrand == null)
            {
                errorMessage = "Geçersiz marka seçildi.";
                return false;
            }

            if (newBrandId != model.BrandId)
            {
                if (listingStore != null && listingStore.CountListingsByModelId(modelId) > 0)
                {
                    errorMessage = "Bu model mevcut ilanlarda kullanıldığı için bağlı olduğu marka değiştirilemez.";
                    return false;
                }

                if (!targetBrand.IsActive)
                {
                    errorMessage = "Model pasif bir markaya taşınamaz.";
                    return false;
                }
            }

            string clean = NormalizeCatalogName(newName);
            if (string.IsNullOrEmpty(clean))
            {
                errorMessage = "Model adı boş bırakılamaz.";
                return false;
            }

            if (clean.Length > 100)
            {
                errorMessage = "Model adı en fazla 100 karakter olabilir.";
                return false;
            }

            if (model.BrandId == newBrandId && string.Equals(model.Name, clean, StringComparison.Ordinal))
            {
                errorMessage = "Herhangi bir değişiklik yapılmadı.";
                return false;
            }

            if (_models.Values.Any(m => m.Id != modelId && m.BrandId == newBrandId && TrComparer.Equals(NormalizeCatalogName(m.Name), clean)))
            {
                errorMessage = "Seçilen marka altında bu model adı zaten mevcut.";
                return false;
            }

            model.BrandId = newBrandId;
            model.Name = clean;
            model.UpdatedAt = DateTime.Now;
            RaiseCatalogChanged();
            return true;
        }

        public bool SetModelActive(
            SessionContext actingSession,
            InMemoryUserStore userStore,
            int modelId,
            bool isActive,
            out string errorMessage)
        {
            if (!InMemoryListingStore.EnsureActiveAdminSession(actingSession, userStore, out errorMessage))
            {
                return false;
            }

            VehicleModelEntry model = GetModelById(modelId);
            if (model == null)
            {
                errorMessage = "Model bulunamadı.";
                return false;
            }

            if (model.IsActive == isActive)
            {
                errorMessage = "Model zaten seçilen durumda.";
                return false;
            }

            model.IsActive = isActive;
            model.UpdatedAt = DateTime.Now;
            RaiseCatalogChanged();
            return true;
        }

        public bool DeleteModel(
            SessionContext actingSession,
            InMemoryUserStore userStore,
            int modelId,
            InMemoryListingStore listingStore,
            out string errorMessage)
        {
            if (!InMemoryListingStore.EnsureActiveAdminSession(actingSession, userStore, out errorMessage))
            {
                return false;
            }

            VehicleModelEntry model = GetModelById(modelId);
            if (model == null)
            {
                errorMessage = "Silinecek model bulunamadı.";
                return false;
            }

            int listingCount = listingStore != null ? listingStore.CountListingsByModelId(modelId) : 0;
            if (listingCount > 0)
            {
                errorMessage = string.Format(
                    TrCulture,
                    "Bu model {0} farklı ilanda kullanıldığı için silinemiyor. Modeli pasifleştirebilirsiniz.",
                    listingCount);
                return false;
            }

            _models.Remove(modelId);
            RaiseCatalogChanged();
            return true;
        }

        private void RaiseCatalogChanged()
        {
            EventHandler handler = CatalogChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
