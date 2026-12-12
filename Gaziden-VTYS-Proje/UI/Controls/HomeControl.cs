using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje.UI.Controls
{
    public partial class HomeControl : UserControl
    {
        private const string AllOption = "Tümü";
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private readonly List<ListingPreviewModel> _allListings = new List<ListingPreviewModel>();
        private InMemoryListingStore _listingStore;
        private InMemoryFavoriteStore _favoriteStore;
        private InMemoryUserStore _userStore;
        private string _searchQuery = string.Empty;
        private bool _isInitializing;
        private bool _dataLoaded;

        public event EventHandler<ListingPreviewModel> ListingSelected;
        public event EventHandler SearchResetRequested;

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
            if (!IsInDesignMode() && !_dataLoaded)
            {
                InitializeListingsData();
            }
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
            IEnumerable<ListingPreviewModel> source = _listingStore != null
                ? _listingStore.GetActiveListings()
                : (IEnumerable<ListingPreviewModel>)MockListingDataProvider.GetSampleListings();

            if (_userStore == null)
            {
                return source;
            }

            return source.Where(x => _userStore.IsUserActive(x.OwnerId));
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
            EnsureDataLoaded();
            _searchQuery = (query ?? string.Empty).Trim();
            ApplyFiltersAndSort();
        }

        public void ClearAllFilters(bool notifySearchReset)
        {
            EnsureDataLoaded();

            _isInitializing = true;
            try
            {
                _searchQuery = string.Empty;
                cmbBrand.SelectedIndex = 0;
                UpdateModelFilterOptions(null);
                nudMinPrice.Value = 0;
                nudMaxPrice.Value = 0;
                cmbMinYear.SelectedIndex = 0;
                cmbMaxYear.SelectedIndex = 0;
                cmbFuelType.SelectedIndex = 0;
                cmbTransmission.SelectedIndex = 0;
                cmbCity.SelectedIndex = 0;
                cmbSort.SelectedIndex = 0;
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

            ApplyFiltersAndSort();
        }

        private void CmbBrand_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            string selectedBrand = cmbBrand.SelectedItem as string;
            UpdateModelFilterOptions(selectedBrand);
        }

        private void CmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing || !_dataLoaded)
            {
                return;
            }

            ApplyFiltersAndSort();
        }

        private void BtnFilter_Click(object sender, EventArgs e)
        {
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
            lblResultCount.Text = string.Format(
                TrCulture,
                "{0} ilan gösteriliyor (Toplam: {1})",
                listings.Count,
                _allListings.Count);

            flpListings.SuspendLayout();
            try
            {
                ClearListingCards();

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
                    card.AutoToggleModelOnFavoriteClick = _favoriteStore == null;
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

        private void Card_FavoriteToggled(object sender, int listingId)
        {
            if (_favoriteStore != null && _listingStore != null)
            {
                bool isNowFavorite;
                _favoriteStore.ToggleFavorite(_listingStore.CurrentUserId, listingId, out isNowFavorite);
            }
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
