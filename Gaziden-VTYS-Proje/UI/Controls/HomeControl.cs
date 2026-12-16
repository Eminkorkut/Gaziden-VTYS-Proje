using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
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
        private ListingService _listingService;
        private CatalogService _catalogService;
        private FavoriteService _favoriteService;
        private SessionManager _sessionManager;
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

            if (_listingService != null && _catalogService != null)
            {
                BeginPostgresInitialize();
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
        }

        public void CancelPendingOperations()
        {
            CancelTokenSourceSafely(_loadCts);
            CancelTokenSourceSafely(_modelCts);
            CancelTokenSourceSafely(_favoriteCts);
        }

        public async Task RefreshPostgresAsync()
        {
            if (_listingService == null || _catalogService == null || IsDisposed)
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
            if (_listingService == null || _catalogService == null || IsDisposed)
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
            PopulateDistinctCombo(cmbFuelType, VehicleDomainOptions.FuelTypes, trComparer);
            PopulateDistinctCombo(cmbTransmission, VehicleDomainOptions.Transmissions, trComparer);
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
            if (_listingService == null || IsDisposed)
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

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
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
            TriggerPostgresSearchOrFilter();
        }

        private async void TriggerPostgresSearchOrFilter()
        {
            await ApplyPostgresFiltersAsync();
        }

        public void ClearAllFilters(bool notifySearchReset)
        {
            _isInitializing = true;
            try
            {
                _searchQuery = string.Empty;
                if (cmbBrand.Items.Count > 0) cmbBrand.SelectedIndex = 0;
                cmbModel.Items.Clear();
                cmbModel.Items.Add(new FilterOptionItem(null, AllOption));
                cmbModel.SelectedIndex = 0;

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

            TriggerPostgresSearchOrFilter();
        }

        private async void CmbBrand_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            FilterOptionItem selectedBrandOpt = cmbBrand.SelectedItem as FilterOptionItem;
            await LoadPostgresModelsForSelectedBrandAsync(selectedBrandOpt != null ? selectedBrandOpt.Id : null);
        }

        private async void CmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing || !_dataLoaded)
            {
                return;
            }

            await ApplyPostgresFiltersAsync();
        }

        private async void BtnFilter_Click(object sender, EventArgs e)
        {
            await ApplyPostgresFiltersAsync();
        }

        private void BtnClearFilters_Click(object sender, EventArgs e)
        {
            ClearAllFilters(notifySearchReset: true);
        }

        private void BtnEmptyClearFilters_Click(object sender, EventArgs e)
        {
            ClearAllFilters(notifySearchReset: true);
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
            lblResultCount.Text = string.Format(
                TrCulture,
                "{0} ilan gösteriliyor (Toplam: {1})",
                listings.Count,
                _totalVisibleCount);

            flpListings.SuspendLayout();
            try
            {
                ClearListingCards();

                for (int i = 0; i < listings.Count; i++)
                {
                    if (listings[i] != null && listings[i].CoverImage != null)
                    {
                        _ownedCardImages.Add(listings[i].CoverImage);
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
                    card.AutoToggleModelOnFavoriteClick = false;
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

            DisposeOwnedCardImages();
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
            await TogglePostgresFavoriteAsync(sender as ListingCardControl, listingId);
        }

        private async Task TogglePostgresFavoriteAsync(ListingCardControl card, int listingId)
        {
            if (_favoriteService == null || listingId <= 0 || _inFlightFavoriteIds.Contains(listingId))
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
