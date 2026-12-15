using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Security;
using Gaziden_VTYS_Proje.Services;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje.UI.Controls
{
    public partial class HomeControl : UserControl
    {
        private sealed class FilterOptionItem
        {
            public int? Id { get; private set; }
            public string Label { get; private set; }

            public FilterOptionItem(int? id, string label)
            {
                Id = id;
                Label = label ?? string.Empty;
            }

            public override string ToString()
            {
                return Label;
            }
        }

        private const string AllOption = "Tümü";
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private readonly List<ListingPreviewModel> _allListings = new List<ListingPreviewModel>();
        private readonly List<Image> _ownedCardImages = new List<Image>();
        private readonly HashSet<int> _inFlightFavoriteIds = new HashSet<int>();
        private InMemoryListingStore _listingStore;
        private InMemoryFavoriteStore _favoriteStore;
        private InMemoryUserStore _userStore;
        private ListingService _listingService;
        private CatalogService _catalogService;
        private FavoriteService _favoriteService;
        private SessionManager _sessionManager;
        private bool _isPostgresMode;
        private bool _postgresFiltersInitialized;
        private long _totalVisibleCount;
        private long _requestSequence;
        private long _modelRequestSequence;
        private CancellationTokenSource _loadCts;
        private CancellationTokenSource _modelCts;
        private CancellationTokenSource _favoriteCts;
        private string _searchQuery = string.Empty;
        private bool _isInitializing;
        private bool _dataLoaded;

        public event EventHandler<ListingPreviewModel> ListingSelected;
        public event EventHandler SearchResetRequested;
        public event EventHandler SessionInvalidated;
        public event EventHandler<int> FavoriteChanged;

        public HomeControl()
        {
            InitializeComponent();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(pnlFilters);
            BrandVisualHelper.EnableDoubleBuffering(flpListings);
            BrandVisualHelper.EnableDoubleBuffering(pnlEmptyCard);

            // Dock=Fill kontrolü z-order 0 olmalıdır; sağa yaslı butonlar ondan sonra yerleşir.
            Panel spacer = new Panel();
            spacer.Dock = DockStyle.Right;
            spacer.Width = 10;
            pnlFilterActions.Controls.Add(spacer);
            pnlFilterActions.Controls.SetChildIndex(lblFilterError, 0);
            pnlFilterActions.Controls.SetChildIndex(btnClearFilters, 1);
            pnlFilterActions.Controls.SetChildIndex(spacer, 2);
            pnlFilterActions.Controls.SetChildIndex(btnFilter, 3);
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Background;
            lblTitle.ForeColor = AppTheme.TextPrimary;
            lblDescription.ForeColor = AppTheme.TextSecondary;
            lblResultCount.ForeColor = AppTheme.Dark;
            lblSortLabel.ForeColor = AppTheme.TextSecondary;

            pnlFilters.BackColor = AppTheme.Surface;
            lblFilterError.ForeColor = AppTheme.Error;
            flpListings.BackColor = AppTheme.Background;
            pnlEmptyState.BackColor = AppTheme.Background;
            pnlEmptyCard.BackColor = AppTheme.Surface;
            lblEmptyTitle.ForeColor = AppTheme.TextPrimary;
            lblEmptySubtitle.ForeColor = AppTheme.TextSecondary;

            btnClearFilters.BackColor = AppTheme.Surface;
            btnClearFilters.ForeColor = AppTheme.Dark;
            btnClearFilters.FlatAppearance.BorderColor = AppTheme.Border;
            btnClearFilters.FlatAppearance.MouseOverBackColor = AppTheme.Background;

            AppTheme.ApplyPrimaryButton(btnFilter);
            AppTheme.ApplyPrimaryButton(btnEmptyClearFilters);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (IsInDesignMode() || _dataLoaded)
            {
                return;
            }

            if (_isPostgresMode)
            {
                BeginPostgresInitialize();
            }
            else
            {
                InitializeListingsData();
            }
        }

        public void SetPostgresServices(
            ListingService listingService,
            CatalogService catalogService,
            SessionManager sessionManager)
        {
            SetPostgresServices(listingService, catalogService, null, sessionManager);
        }

        public void SetPostgresServices(
            ListingService listingService,
            CatalogService catalogService,
            FavoriteService favoriteService,
            SessionManager sessionManager)
        {
            if (listingService == null)
            {
                throw new ArgumentNullException("listingService");
            }

            if (catalogService == null)
            {
                throw new ArgumentNullException("catalogService");
            }

            if (sessionManager == null)
            {
                throw new ArgumentNullException("sessionManager");
            }

            _listingService = listingService;
            _catalogService = catalogService;
            _favoriteService = favoriteService;
            _sessionManager = sessionManager;
            _isPostgresMode = true;
            _listingStore = null;
            _favoriteStore = null;
            _userStore = null;
        }

        public void CancelPendingOperations()
        {
            CancelTokenSourceSafely(_loadCts);
            CancelTokenSourceSafely(_modelCts);
            CancelTokenSourceSafely(_favoriteCts);
        }

        public async Task RefreshPostgresAsync()
        {
            if (!_isPostgresMode || IsDisposed)
            {
                return;
            }

            if (!_postgresFiltersInitialized)
            {
                await InitializePostgresDataAsync();
                return;
            }

            await ApplyPostgresFiltersAsync();
        }

        private async void BeginPostgresInitialize()
        {
            await InitializePostgresDataAsync();
        }

        private async Task InitializePostgresDataAsync()
        {
            if (!_isPostgresMode || IsDisposed)
            {
                return;
            }

            _isInitializing = true;
            try
            {
                PopulateSortOptions();
                PopulateStaticPostgresFilters();
                cmbBrand.Items.Clear();
                cmbBrand.Items.Add(new FilterOptionItem(null, AllOption));
                cmbBrand.SelectedIndex = 0;

                cmbModel.Items.Clear();
                cmbModel.Items.Add(new FilterOptionItem(null, AllOption));
                cmbModel.SelectedIndex = 0;

                cmbCity.Items.Clear();
                cmbCity.Items.Add(new FilterOptionItem(null, AllOption));
                cmbCity.SelectedIndex = 0;

                nudMinPrice.Value = 0;
                nudMaxPrice.Value = 0;
                _dataLoaded = true;
            }
            finally
            {
                _isInitializing = false;
            }

            CancellationTokenSource cts = ReplaceCancellationSource(ref _loadCts);
            try
            {
                List<VehicleBrandModel> filterBrands = await _catalogService.GetFilterBrandsAsync(cts.Token);
                List<CityModel> cities = await _catalogService.GetCitiesAsync(cts.Token);

                if (IsDisposed || !IsHandleCreated || cts.IsCancellationRequested)
                {
                    return;
                }

                _isInitializing = true;
                try
                {
                    cmbBrand.Items.Clear();
                    cmbBrand.Items.Add(new FilterOptionItem(null, AllOption));
                    for (int i = 0; i < filterBrands.Count; i++)
                    {
                        cmbBrand.Items.Add(new FilterOptionItem(filterBrands[i].Id, filterBrands[i].Name));
                    }
                    cmbBrand.SelectedIndex = 0;

                    cmbCity.Items.Clear();
                    cmbCity.Items.Add(new FilterOptionItem(null, AllOption));
                    for (int i = 0; i < cities.Count; i++)
                    {
                        cmbCity.Items.Add(new FilterOptionItem(cities[i].CityId, cities[i].Name));
                    }
                    cmbCity.SelectedIndex = 0;
                    _postgresFiltersInitialized = true;
                }
                finally
                {
                    _isInitializing = false;
                }
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (UnauthorizedAccessException)
            {
                RaiseSessionInvalidated();
                return;
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    lblFilterError.ForeColor = AppTheme.Error;
                    lblFilterError.Text = ex.Message;
                }
            }

            await ApplyPostgresFiltersAsync();
        }

        private void PopulateStaticPostgresFilters()
        {
            cmbMinYear.Items.Clear();
            cmbMaxYear.Items.Clear();
            cmbMinYear.Items.Add(AllOption);
            cmbMaxYear.Items.Add(AllOption);

            int maxYear = DateTime.Today.Year;
            for (int year = maxYear; year >= 1950; year--)
            {
                string y = year.ToString(TrCulture);
                cmbMinYear.Items.Add(y);
                cmbMaxYear.Items.Add(y);
            }
            cmbMinYear.SelectedIndex = 0;
            cmbMaxYear.SelectedIndex = 0;

            StringComparer trComparer = StringComparer.Create(TrCulture, true);
            PopulateDistinctCombo(cmbFuelType, MockVehicleCatalog.FuelTypes, trComparer);
            PopulateDistinctCombo(cmbTransmission, MockVehicleCatalog.Transmissions, trComparer);
        }

        private async Task LoadPostgresModelsForSelectedBrandAsync(int? brandId)
        {
            long myModelSeq = ++_modelRequestSequence;
            CancellationTokenSource cts = ReplaceCancellationSource(ref _modelCts);

            _isInitializing = true;
            try
            {
                cmbModel.Items.Clear();
                cmbModel.Items.Add(new FilterOptionItem(null, AllOption));
                cmbModel.SelectedIndex = 0;
            }
            finally
            {
                _isInitializing = false;
            }

            if (!brandId.HasValue || brandId.Value <= 0)
            {
                return;
            }

            try
            {
                List<VehicleModelEntry> models = await _catalogService.GetFilterModelsAsync(brandId.Value, cts.Token);
                if (IsDisposed || !IsHandleCreated || myModelSeq != _modelRequestSequence || cts.IsCancellationRequested)
                {
                    return;
                }

                _isInitializing = true;
                try
                {
                    cmbModel.Items.Clear();
                    cmbModel.Items.Add(new FilterOptionItem(null, AllOption));
                    for (int i = 0; i < models.Count; i++)
                    {
                        cmbModel.Items.Add(new FilterOptionItem(models[i].Id, models[i].Name));
                    }
                    cmbModel.SelectedIndex = 0;
                }
                finally
                {
                    _isInitializing = false;
                }
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (UnauthorizedAccessException)
            {
                RaiseSessionInvalidated();
            }
            catch (Exception ex)
            {
                if (!IsDisposed && myModelSeq == _modelRequestSequence)
                {
                    lblFilterError.ForeColor = AppTheme.Error;
                    lblFilterError.Text = ex.Message;
                }
            }
        }

        private ListingFilterCriteria BuildPostgresFilterCriteria()
        {
            FilterOptionItem brandOpt = cmbBrand.SelectedItem as FilterOptionItem;
            FilterOptionItem modelOpt = cmbModel.SelectedItem as FilterOptionItem;
            FilterOptionItem cityOpt = cmbCity.SelectedItem as FilterOptionItem;

            decimal minPrice = nudMinPrice.Value;
            decimal maxPrice = nudMaxPrice.Value;

            return new ListingFilterCriteria
            {
                SearchQuery = _searchQuery,
                BrandId = brandOpt != null ? brandOpt.Id : null,
                ModelId = modelOpt != null ? modelOpt.Id : null,
                MinPrice = minPrice > 0 ? minPrice : (decimal?)null,
                MaxPrice = maxPrice > 0 ? maxPrice : (decimal?)null,
                MinModelYear = ParseSelectedYear(cmbMinYear),
                MaxModelYear = ParseSelectedYear(cmbMaxYear),
                FuelType = GetSelectedFilterValue(cmbFuelType),
                Transmission = GetSelectedFilterValue(cmbTransmission),
                CityId = cityOpt != null ? cityOpt.Id : null,
                SortBy = ResolveSelectedSortOption()
            };
        }

        private ListingSortOption ResolveSelectedSortOption()
        {
            string sortOption = cmbSort.SelectedItem as string;
            switch (sortOption)
            {
                case "Fiyat Artan":
                    return ListingSortOption.PriceAsc;
                case "Fiyat Azalan":
                    return ListingSortOption.PriceDesc;
                case "Model Yılı Artan":
                    return ListingSortOption.ModelYearAsc;
                case "Model Yılı Azalan":
                    return ListingSortOption.ModelYearDesc;
                case "Kilometre Artan":
                    return ListingSortOption.MileageAsc;
                case "Kilometre Azalan":
                    return ListingSortOption.MileageDesc;
                default:
                    return ListingSortOption.Newest;
            }
        }

        private async Task ApplyPostgresFiltersAsync()
        {
            if (!_isPostgresMode || IsDisposed)
            {
                return;
            }

            lblFilterError.ForeColor = AppTheme.Error;
            lblFilterError.Text = string.Empty;

            ListingFilterCriteria criteria = BuildPostgresFilterCriteria();
            string validationError = criteria.Validate();
            if (validationError != null)
            {
                lblFilterError.Text = validationError;
                return;
            }

            long mySeq = ++_requestSequence;
            CancellationTokenSource cts = ReplaceCancellationSource(ref _loadCts);
            SessionContext activeSession = _sessionManager != null ? _sessionManager.CurrentSession : null;

            lblResultCount.Text = "İlanlar yükleniyor...";
            HomeListingsResult result = null;

            try
            {
                result = await _listingService.GetHomeListingsAsync(criteria, cts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (IsDisposed || !IsHandleCreated || mySeq != _requestSequence ||
                _sessionManager == null || !_sessionManager.IsSessionActive(activeSession))
            {
                if (result != null)
                {
                    result.DisposeOwnedImages();
                }
                return;
            }

            if (result == null || result.SessionInvalidated)
            {
                if (result != null)
                {
                    result.DisposeOwnedImages();
                }

                RaiseSessionInvalidated();
                return;
            }

            if (!result.IsSuccess)
            {
                result.DisposeOwnedImages();
                lblResultCount.Text = "İlanlar yüklenemedi";
                lblFilterError.ForeColor = AppTheme.Error;
                lblFilterError.Text = string.IsNullOrWhiteSpace(result.ErrorMessage)
                    ? "İlanlar yüklenirken bir hata oluştu."
                    : result.ErrorMessage;
                return;
            }

            _totalVisibleCount = result.TotalVisibleCount;
            _allListings.Clear();
            _allListings.AddRange(result.Listings);

            RenderListings(result.Listings);

            if (!string.IsNullOrWhiteSpace(result.PartialWarning))
            {
                lblFilterError.ForeColor = AppTheme.Dark;
                lblFilterError.Text = result.PartialWarning;
            }
        }

        private void RaiseSessionInvalidated()
        {
            EventHandler handler = SessionInvalidated;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private static CancellationTokenSource ReplaceCancellationSource(ref CancellationTokenSource field)
        {
            CancellationTokenSource previous = field;
            CancellationTokenSource next = new CancellationTokenSource();
            field = next;
            CancelTokenSourceSafely(previous);
            return next;
        }

        private static void CancelTokenSourceSafely(CancellationTokenSource cts)
        {
            if (cts == null)
            {
                return;
            }

            try
            {
                if (!cts.IsCancellationRequested)
                {
                    cts.Cancel();
                }
            }
            catch (ObjectDisposedException)
            {
            }
        }

        private void DisposeOwnedCardImages()
        {
            for (int i = 0; i < _ownedCardImages.Count; i++)
            {
                if (_ownedCardImages[i] != null)
                {
                    _ownedCardImages[i].Dispose();
                }
            }

            _ownedCardImages.Clear();
        }

        public void SetListingStore(InMemoryListingStore store)
        {
            _listingStore = store;
            if (_dataLoaded)
            {
                RefreshFromStore(null);
            }
        }

        public void SetFavoriteStore(InMemoryFavoriteStore favoriteStore)
        {
            _favoriteStore = favoriteStore;
        }

        public void SetUserStore(InMemoryUserStore userStore)
        {
            _userStore = userStore;
            if (_dataLoaded)
            {
                RefreshFromStore(null);
            }
        }

        private IEnumerable<ListingPreviewModel> GetVisibleActiveListings()
        {
            if (_listingStore != null)
            {
                return _listingStore.GetVisibleListings(_userStore);
            }

            return MockListingDataProvider.GetSampleListings();
        }

        public void EnsureDataLoaded()
        {
            if (!_dataLoaded)
            {
                InitializeListingsData();
            }
        }

        public void RefreshFromStore(int? newlyAddedListingId = null)
        {
            if (_listingStore == null)
            {
                return;
            }

            if (!_dataLoaded)
            {
                InitializeListingsData();
                return;
            }

            string prevBrand = cmbBrand.SelectedItem as string;
            string prevModel = cmbModel.SelectedItem as string;
            string prevMinYear = cmbMinYear.SelectedItem as string;
            string prevMaxYear = cmbMaxYear.SelectedItem as string;
            string prevFuel = cmbFuelType.SelectedItem as string;
            string prevTrans = cmbTransmission.SelectedItem as string;
            string prevCity = cmbCity.SelectedItem as string;

            _isInitializing = true;
            try
            {
                _allListings.Clear();
                _allListings.AddRange(GetVisibleActiveListings());

                PopulateFilterOptions(preservePrices: true);
                RestoreComboSelection(cmbBrand, prevBrand);
                UpdateModelFilterOptions(cmbBrand.SelectedItem as string);
                RestoreComboSelection(cmbModel, prevModel);
                RestoreComboSelection(cmbMinYear, prevMinYear);
                RestoreComboSelection(cmbMaxYear, prevMaxYear);
                RestoreComboSelection(cmbFuelType, prevFuel);
                RestoreComboSelection(cmbTransmission, prevTrans);
                RestoreComboSelection(cmbCity, prevCity);
            }
            finally
            {
                _isInitializing = false;
            }

            ApplyFiltersAndSort();

            if (newlyAddedListingId.HasValue)
            {
                bool isVisible = flpListings.Controls
                    .OfType<ListingCardControl>()
                    .Any(c => c.ListingId == newlyAddedListingId.Value);

                if (!isVisible)
                {
                    lblFilterError.ForeColor = AppTheme.Dark;
                    lblFilterError.Text = "Yeni ilanınız eklendi; ancak aktif filtreler veya arama nedeniyle şu an listede gizleniyor.";
                }
            }
        }

        private static void RestoreComboSelection(ComboBox combo, string previousValue)
        {
            if (string.IsNullOrEmpty(previousValue))
            {
                return;
            }

            int idx = combo.Items.IndexOf(previousValue);
            if (idx >= 0)
            {
                combo.SelectedIndex = idx;
            }
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        private void InitializeListingsData()
        {
            _isInitializing = true;
            try
            {
                _allListings.Clear();
                _allListings.AddRange(GetVisibleActiveListings());

                PopulateFilterOptions(preservePrices: false);
                PopulateSortOptions();
                _dataLoaded = true;
            }
            finally
            {
                _isInitializing = false;
            }

            ApplyFiltersAndSort();
        }

        private void PopulateFilterOptions(bool preservePrices)
        {
            StringComparer trComparer = StringComparer.Create(TrCulture, true);

            cmbBrand.Items.Clear();
            cmbBrand.Items.Add(AllOption);
            foreach (string brand in _allListings.Select(x => x.Brand).Distinct(trComparer).OrderBy(x => x, trComparer))
            {
                cmbBrand.Items.Add(brand);
            }
            cmbBrand.SelectedIndex = 0;

            UpdateModelFilterOptions(null);

            cmbMinYear.Items.Clear();
            cmbMaxYear.Items.Clear();
            cmbMinYear.Items.Add(AllOption);
            cmbMaxYear.Items.Add(AllOption);

            int minYear = _allListings.Count > 0 ? Math.Min(2015, _allListings.Min(x => x.ModelYear)) : 2015;
            int maxYear = _allListings.Count > 0 ? Math.Max(DateTime.Today.Year, _allListings.Max(x => x.ModelYear)) : DateTime.Today.Year;
            for (int year = maxYear; year >= minYear; year--)
            {
                cmbMinYear.Items.Add(year.ToString(TrCulture));
                cmbMaxYear.Items.Add(year.ToString(TrCulture));
            }
            cmbMinYear.SelectedIndex = 0;
            cmbMaxYear.SelectedIndex = 0;

            PopulateDistinctCombo(cmbFuelType, _allListings.Select(x => x.FuelType), trComparer);
            PopulateDistinctCombo(cmbTransmission, _allListings.Select(x => x.Transmission), trComparer);
            PopulateDistinctCombo(cmbCity, _allListings.Select(x => x.City), trComparer);

            if (!preservePrices)
            {
                nudMinPrice.Value = 0;
                nudMaxPrice.Value = 0;
            }
        }

        private static void PopulateDistinctCombo(ComboBox combo, IEnumerable<string> values, StringComparer comparer)
        {
            combo.Items.Clear();
            combo.Items.Add(AllOption);
            foreach (string val in values.Distinct(comparer).OrderBy(x => x, comparer))
            {
                combo.Items.Add(val);
            }
            combo.SelectedIndex = 0;
        }

        private void UpdateModelFilterOptions(string selectedBrand)
        {
            StringComparer trComparer = StringComparer.Create(TrCulture, true);

            IEnumerable<ListingPreviewModel> source = _allListings;
            if (!string.IsNullOrEmpty(selectedBrand) && !string.Equals(selectedBrand, AllOption, StringComparison.Ordinal))
            {
                source = source.Where(x => string.Equals(x.Brand, selectedBrand, StringComparison.OrdinalIgnoreCase));
            }

            cmbModel.Items.Clear();
            cmbModel.Items.Add(AllOption);
            foreach (string model in source.Select(x => x.Model).Distinct(trComparer).OrderBy(x => x, trComparer))
            {
                cmbModel.Items.Add(model);
            }
            cmbModel.SelectedIndex = 0;
        }

        private void PopulateSortOptions()
        {
            cmbSort.Items.Clear();
            cmbSort.Items.Add("En Yeni İlanlar");
            cmbSort.Items.Add("Fiyat Artan");
            cmbSort.Items.Add("Fiyat Azalan");
            cmbSort.Items.Add("Model Yılı Artan");
            cmbSort.Items.Add("Model Yılı Azalan");
            cmbSort.Items.Add("Kilometre Artan");
            cmbSort.Items.Add("Kilometre Azalan");
            cmbSort.SelectedIndex = 0;
        }

        public void SetSearchQuery(string query)
        {
            _searchQuery = (query ?? string.Empty).Trim();
            if (_isPostgresMode)
            {
                TriggerPostgresSearchOrFilter();
                return;
            }

            EnsureDataLoaded();
            ApplyFiltersAndSort();
        }

        private async void TriggerPostgresSearchOrFilter()
        {
            await ApplyPostgresFiltersAsync();
        }

        public void ClearAllFilters(bool notifySearchReset)
        {
            if (!_isPostgresMode)
            {
                EnsureDataLoaded();
            }

            _isInitializing = true;
            try
            {
                _searchQuery = string.Empty;
                if (cmbBrand.Items.Count > 0) cmbBrand.SelectedIndex = 0;
                if (_isPostgresMode)
                {
                    cmbModel.Items.Clear();
                    cmbModel.Items.Add(new FilterOptionItem(null, AllOption));
                    cmbModel.SelectedIndex = 0;
                }
                else
                {
                    UpdateModelFilterOptions(null);
                }

                nudMinPrice.Value = 0;
                nudMaxPrice.Value = 0;
                if (cmbMinYear.Items.Count > 0) cmbMinYear.SelectedIndex = 0;
                if (cmbMaxYear.Items.Count > 0) cmbMaxYear.SelectedIndex = 0;
                if (cmbFuelType.Items.Count > 0) cmbFuelType.SelectedIndex = 0;
                if (cmbTransmission.Items.Count > 0) cmbTransmission.SelectedIndex = 0;
                if (cmbCity.Items.Count > 0) cmbCity.SelectedIndex = 0;
                if (cmbSort.Items.Count > 0) cmbSort.SelectedIndex = 0;
                lblFilterError.Text = string.Empty;
            }
            finally
            {
                _isInitializing = false;
            }

            if (notifySearchReset)
            {
                EventHandler handler = SearchResetRequested;
                if (handler != null)
                {
                    handler(this, EventArgs.Empty);
                }
            }

            if (_isPostgresMode)
            {
                TriggerPostgresSearchOrFilter();
            }
            else
            {
                ApplyFiltersAndSort();
            }
        }

        private async void CmbBrand_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            if (_isPostgresMode)
            {
                FilterOptionItem selectedBrandOpt = cmbBrand.SelectedItem as FilterOptionItem;
                await LoadPostgresModelsForSelectedBrandAsync(selectedBrandOpt != null ? selectedBrandOpt.Id : null);
                return;
            }

            string selectedBrand = cmbBrand.SelectedItem as string;
            UpdateModelFilterOptions(selectedBrand);
        }

        private async void CmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing || !_dataLoaded)
            {
                return;
            }

            if (_isPostgresMode)
            {
                await ApplyPostgresFiltersAsync();
                return;
            }

            ApplyFiltersAndSort();
        }

        private async void BtnFilter_Click(object sender, EventArgs e)
        {
            if (_isPostgresMode)
            {
                await ApplyPostgresFiltersAsync();
                return;
            }

            ApplyFiltersAndSort();
        }

        private void BtnClearFilters_Click(object sender, EventArgs e)
        {
            ClearAllFilters(notifySearchReset: true);
        }

        private void BtnEmptyClearFilters_Click(object sender, EventArgs e)
        {
            ClearAllFilters(notifySearchReset: true);
        }

        public bool ApplyFiltersAndSort()
        {
            EnsureDataLoaded();
            lblFilterError.ForeColor = AppTheme.Error;
            lblFilterError.Text = string.Empty;

            decimal minPrice = nudMinPrice.Value;
            decimal maxPrice = nudMaxPrice.Value;
            if (minPrice > 0 && maxPrice > 0 && minPrice > maxPrice)
            {
                lblFilterError.Text = "Minimum fiyat, maksimum fiyattan büyük olamaz.";
                return false;
            }

            int? minYear = ParseSelectedYear(cmbMinYear);
            int? maxYear = ParseSelectedYear(cmbMaxYear);
            if (minYear.HasValue && maxYear.HasValue && minYear.Value > maxYear.Value)
            {
                lblFilterError.Text = "Minimum model yılı, maksimum model yılından büyük olamaz.";
                return false;
            }

            IEnumerable<ListingPreviewModel> query = _allListings;

            if (!string.IsNullOrWhiteSpace(_searchQuery))
            {
                CompareInfo compareInfo = TrCulture.CompareInfo;
                string term = _searchQuery;
                query = query.Where(item =>
                    compareInfo.IndexOf(item.Title ?? string.Empty, term, CompareOptions.IgnoreCase) >= 0 ||
                    compareInfo.IndexOf(item.Brand ?? string.Empty, term, CompareOptions.IgnoreCase) >= 0 ||
                    compareInfo.IndexOf(item.Model ?? string.Empty, term, CompareOptions.IgnoreCase) >= 0);
            }

            string selectedBrand = GetSelectedFilterValue(cmbBrand);
            if (selectedBrand != null)
            {
                query = query.Where(x => string.Equals(x.Brand, selectedBrand, StringComparison.OrdinalIgnoreCase));
            }

            string selectedModel = GetSelectedFilterValue(cmbModel);
            if (selectedModel != null)
            {
                query = query.Where(x => string.Equals(x.Model, selectedModel, StringComparison.OrdinalIgnoreCase));
            }

            if (minPrice > 0)
            {
                query = query.Where(x => x.Price >= minPrice);
            }

            if (maxPrice > 0)
            {
                query = query.Where(x => x.Price <= maxPrice);
            }

            if (minYear.HasValue)
            {
                query = query.Where(x => x.ModelYear >= minYear.Value);
            }

            if (maxYear.HasValue)
            {
                query = query.Where(x => x.ModelYear <= maxYear.Value);
            }

            string selectedFuel = GetSelectedFilterValue(cmbFuelType);
            if (selectedFuel != null)
            {
                query = query.Where(x => string.Equals(x.FuelType, selectedFuel, StringComparison.OrdinalIgnoreCase));
            }

            string selectedTransmission = GetSelectedFilterValue(cmbTransmission);
            if (selectedTransmission != null)
            {
                query = query.Where(x => string.Equals(x.Transmission, selectedTransmission, StringComparison.OrdinalIgnoreCase));
            }

            string selectedCity = GetSelectedFilterValue(cmbCity);
            if (selectedCity != null)
            {
                query = query.Where(x => string.Equals(x.City, selectedCity, StringComparison.OrdinalIgnoreCase));
            }

            query = ApplySorting(query);

            List<ListingPreviewModel> results = query.ToList();
            RenderListings(results);
            return true;
        }

        private IEnumerable<ListingPreviewModel> ApplySorting(IEnumerable<ListingPreviewModel> source)
        {
            string sortOption = cmbSort.SelectedItem as string;
            switch (sortOption)
            {
                case "Fiyat Artan":
                    return source.OrderBy(x => x.Price).ThenByDescending(x => x.ListingDate);
                case "Fiyat Azalan":
                    return source.OrderByDescending(x => x.Price).ThenByDescending(x => x.ListingDate);
                case "Model Yılı Artan":
                    return source.OrderBy(x => x.ModelYear).ThenByDescending(x => x.ListingDate);
                case "Model Yılı Azalan":
                    return source.OrderByDescending(x => x.ModelYear).ThenByDescending(x => x.ListingDate);
                case "Kilometre Artan":
                    return source.OrderBy(x => x.Mileage).ThenByDescending(x => x.ListingDate);
                case "Kilometre Azalan":
                    return source.OrderByDescending(x => x.Mileage).ThenByDescending(x => x.ListingDate);
                default:
                    return source.OrderByDescending(x => x.ListingDate).ThenByDescending(x => x.Id);
            }
        }

        private static string GetSelectedFilterValue(ComboBox combo)
        {
            string val = combo.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(val) || string.Equals(val, AllOption, StringComparison.Ordinal))
            {
                return null;
            }
            return val;
        }

        private static int? ParseSelectedYear(ComboBox combo)
        {
            string val = GetSelectedFilterValue(combo);
            int parsed;
            if (val != null && int.TryParse(val, NumberStyles.Integer, TrCulture, out parsed))
            {
                return parsed;
            }
            return null;
        }

        private void RenderListings(List<ListingPreviewModel> listings)
        {
            long totalForLabel = _isPostgresMode ? _totalVisibleCount : _allListings.Count;
            lblResultCount.Text = string.Format(
                TrCulture,
                "{0} ilan gösteriliyor (Toplam: {1})",
                listings.Count,
                totalForLabel);

            flpListings.SuspendLayout();
            try
            {
                ClearListingCards();

                if (_isPostgresMode)
                {
                    for (int i = 0; i < listings.Count; i++)
                    {
                        if (listings[i] != null && listings[i].CoverImage != null)
                        {
                            _ownedCardImages.Add(listings[i].CoverImage);
                        }
                    }
                }

                if (listings.Count == 0)
                {
                    flpListings.Visible = false;
                    pnlEmptyState.Visible = true;
                    return;
                }

                pnlEmptyState.Visible = false;
                flpListings.Visible = true;

                foreach (ListingPreviewModel item in listings)
                {
                    ListingCardControl card = new ListingCardControl();
                    card.AutoToggleModelOnFavoriteClick = !_isPostgresMode && _favoriteStore == null;
                    card.BindListing(item);
                    card.ListingClicked += Card_ListingClicked;
                    card.FavoriteToggled += Card_FavoriteToggled;
                    flpListings.Controls.Add(card);
                }
            }
            finally
            {
                flpListings.ResumeLayout(true);
            }
        }

        private void ClearListingCards()
        {
            if (flpListings == null)
            {
                return;
            }

            while (flpListings.Controls.Count > 0)
            {
                Control ctrl = flpListings.Controls[0];
                flpListings.Controls.RemoveAt(0);

                ListingCardControl card = ctrl as ListingCardControl;
                if (card != null)
                {
                    card.ListingClicked -= Card_ListingClicked;
                    card.FavoriteToggled -= Card_FavoriteToggled;
                }

                ctrl.Dispose();
            }

            if (_isPostgresMode)
            {
                DisposeOwnedCardImages();
            }
        }

        private void Card_ListingClicked(object sender, int listingId)
        {
            ListingPreviewModel listing = _allListings.FirstOrDefault(x => x.Id == listingId);
            if (listing == null)
            {
                return;
            }

            EventHandler<ListingPreviewModel> handler = ListingSelected;
            if (handler != null)
            {
                handler(this, listing);
            }
        }

        private async void Card_FavoriteToggled(object sender, int listingId)
        {
            if (_isPostgresMode)
            {
                await TogglePostgresFavoriteAsync(sender as ListingCardControl, listingId);
                return;
            }

            if (_favoriteStore != null && _listingStore != null)
            {
                bool isNowFavorite;
                _favoriteStore.ToggleFavorite(_listingStore.CurrentUserId, listingId, out isNowFavorite);
            }
        }

        private async Task TogglePostgresFavoriteAsync(ListingCardControl card, int listingId)
        {
            if (!_isPostgresMode || _favoriteService == null || listingId <= 0 || _inFlightFavoriteIds.Contains(listingId))
            {
                return;
            }

            ListingPreviewModel listing = _allListings.FirstOrDefault(x => x.Id == listingId);
            if (listing == null)
            {
                return;
            }

            bool desiredFavoriteState = !listing.IsFavorite;
            SessionContext activeSession = _sessionManager != null ? _sessionManager.CurrentSession : null;

            _inFlightFavoriteIds.Add(listingId);
            if (card != null && !card.IsDisposed)
            {
                card.SetFavoriteBusy(true);
            }

            if (_favoriteCts == null || _favoriteCts.IsCancellationRequested)
            {
                _favoriteCts = new CancellationTokenSource();
            }

            FavoriteMutationResult result = null;
            try
            {
                result = await _favoriteService.SetFavoriteAsync(listingId, desiredFavoriteState, _favoriteCts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            finally
            {
                _inFlightFavoriteIds.Remove(listingId);
                if (card != null && !card.IsDisposed)
                {
                    card.SetFavoriteBusy(false);
                }
            }

            if (IsDisposed || !IsHandleCreated ||
                _sessionManager == null || !_sessionManager.IsSessionActive(activeSession))
            {
                return;
            }

            if (result == null || result.SessionInvalidated)
            {
                RaiseSessionInvalidated();
                return;
            }

            listing.IsFavorite = result.IsFavorite;
            RefreshListingFavoriteVisual(listingId);

            if (!result.IsSuccess)
            {
                lblFilterError.ForeColor = AppTheme.Error;
                lblFilterError.Text = string.IsNullOrWhiteSpace(result.ErrorMessage)
                    ? "Favori durumu güncellenemedi."
                    : result.ErrorMessage;
                return;
            }

            lblFilterError.Text = string.Empty;
            EventHandler<int> handler = FavoriteChanged;
            if (handler != null)
            {
                handler(this, listingId);
            }
        }

        public void UpdateListingFavoriteState(int listingId, bool isFavorite)
        {
            ListingPreviewModel listing = _allListings.FirstOrDefault(x => x.Id == listingId);
            if (listing != null)
            {
                listing.IsFavorite = isFavorite;
            }

            RefreshListingFavoriteVisual(listingId);
        }

        public void RefreshListingFavoriteVisual(int listingId)
        {
            if (flpListings == null)
            {
                return;
            }

            foreach (Control ctrl in flpListings.Controls)
            {
                ListingCardControl card = ctrl as ListingCardControl;
                if (card != null && card.ListingId == listingId)
                {
                    card.RefreshFavoriteVisual();
                    break;
                }
            }
        }

        private void PnlFilters_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawRoundedCardBorder(e.Graphics, pnlFilters.Size, AppTheme.CardBorder, 6, 1);
        }

        private void PnlEmptyCard_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawRoundedCardBorder(e.Graphics, pnlEmptyCard.Size, AppTheme.CardBorder, 6, 1);
        }
    }
}
