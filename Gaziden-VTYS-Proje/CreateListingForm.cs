using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Security;
using Gaziden_VTYS_Proje.Services;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class CreateListingForm : Form
    {
        protected sealed class CatalogOptionItem
        {
            public int? Id { get; private set; }
            public string Label { get; private set; }
            public bool IsActive { get; private set; }

            public CatalogOptionItem(int? id, string label, bool isActive = true)
            {
                Id = id;
                Label = label ?? string.Empty;
                IsActive = isActive;
            }

            public override string ToString()
            {
                return Label;
            }
        }
        protected const string SelectPrompt = "Seçiniz...";
        protected const int MaxPhotos = 10;
        protected const long MaxPhotoBytes = 10L * 1024L * 1024L;
        protected const int MaxDisplayWidth = 960;
        protected const int MaxDisplayHeight = 640;
        protected const int MaxThumbWidth = 156;
        protected const int MaxThumbHeight = 104;

        protected static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };
        protected static readonly string[] StepTitles =
        {
            "1. Araç Bilgileri",
            "2. Teknik Özellikler",
            "3. İlan Bilgileri",
            "4. Fotoğraflar",
            "5. Önizleme ve Yayımlama"
        };

        protected static readonly string[] StepLabels =
        {
            "01 — Araç Bilgileri",
            "02 — Teknik Özellikler",
            "03 — İlan Bilgileri",
            "04 — Fotoğraflar",
            "05 — Önizleme"
        };

        protected readonly InMemoryListingStore _listingStore;
        protected readonly InMemoryUserStore _userStore;
        protected readonly CatalogService _catalogService;
        protected readonly ListingService _listingService;
        protected readonly SessionManager _sessionManager;
        protected readonly bool _isPostgresMode;
        protected readonly ListingDraftModel _draft = new ListingDraftModel();
        protected readonly bool[] _completedSteps = new bool[5];
        protected readonly Font _stepFontActive = new Font(AppTheme.FontFamilySemibold, 9.5F, FontStyle.Bold);
        protected readonly Font _stepFontRegular = new Font(AppTheme.FontFamily, 9.5F, FontStyle.Regular);

        protected int _currentStep;
        protected bool _isInitializing;
        protected bool _isDirty;
        protected bool _isPublished;
        protected bool _isSubmitting;
        protected bool _isCancellingConfirmed;
        protected CancellationTokenSource _wizardCts;

        public ListingEditorMode EditorMode { get; protected set; }
        public int PublishedListingId { get; protected set; }
        public bool SessionInvalidated { get; protected set; }

#if DEBUG
        private Button _btnAddDebugPhoto;
        private int _debugPhotoCounter;
#endif

        public ListingDetailModel PublishedListing { get; private set; }

        public int CurrentStepIndex
        {
            get { return _currentStep; }
        }

        public CreateListingForm()
            : this((InMemoryListingStore)null, (InMemoryUserStore)null)
        {
        }

        public CreateListingForm(InMemoryListingStore listingStore)
            : this(listingStore, null)
        {
        }

        public CreateListingForm(CatalogService catalogService, ListingService listingService, SessionManager sessionManager)
            : this(catalogService, sessionManager, requireListingService: true, listingService: listingService)
        {
        }

        protected CreateListingForm(CatalogService catalogService, SessionManager sessionManager)
            : this(catalogService, sessionManager, requireListingService: false, listingService: null)
        {
        }

        private CreateListingForm(CatalogService catalogService, SessionManager sessionManager, bool requireListingService, ListingService listingService)
        {
            if (catalogService == null)
            {
                throw new ArgumentNullException("catalogService");
            }

            if (requireListingService && listingService == null)
            {
                throw new ArgumentNullException("listingService");
            }

            if (sessionManager == null)
            {
                throw new ArgumentNullException("sessionManager");
            }

            EditorMode = ListingEditorMode.Create;
            _catalogService = catalogService;
            _listingService = listingService;
            _sessionManager = sessionManager;
            _isPostgresMode = true;

            InitializeComponent();
            BuildStepFormFields();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(pnlHeader);
            BrandVisualHelper.EnableDoubleBuffering(pnlSteps);
            BrandVisualHelper.EnableDoubleBuffering(pnlStepContent);
            BrandVisualHelper.EnableDoubleBuffering(picCoverPreview);

            previewCard.IsPreviewOnly = true;

            if (!IsInDesignMode())
            {
                InitializeStaticOptionsForPostgres();
                GoToStep(0);
                Shown += CreateListingForm_Shown;
            }
        }

        private async void CreateListingForm_Shown(object sender, EventArgs e)
        {
            if (!_isPostgresMode || IsInDesignMode())
            {
                return;
            }

            await OnPostgresFormShownAsync();
        }

        protected virtual async Task OnPostgresFormShownAsync()
        {
            await LoadInitialPostgresCatalogsAsync();
        }

        private void InitializeStaticOptionsForPostgres()
        {
            _isInitializing = true;
            try
            {
                int currentYear = DateTime.Today.Year;
                nudModelYear.Minimum = 1950;
                nudModelYear.Maximum = currentYear;
                nudModelYear.Value = currentYear;

                PopulateCatalogCombo(cmbCategory, new List<CatalogOptionItem>(), includePrompt: true);
                PopulateCatalogCombo(cmbBrand, new List<CatalogOptionItem>(), includePrompt: true);
                PopulateCatalogCombo(cmbModel, new List<CatalogOptionItem>(), includePrompt: true);

                PopulateComboWithPrompt(cmbBodyType, MockVehicleCatalog.BodyTypes);
                PopulateComboWithPrompt(cmbColor, MockVehicleCatalog.Colors);
                PopulateComboWithPrompt(cmbVehicleCondition, MockVehicleCatalog.VehicleConditions);
                PopulateComboWithPrompt(cmbFuelType, MockVehicleCatalog.FuelTypes);
                PopulateComboWithPrompt(cmbTransmission, MockVehicleCatalog.Transmissions);

                cmbDriveType.Items.Clear();
                cmbDriveType.Items.AddRange(MockVehicleCatalog.DriveTypes);
                cmbDriveType.SelectedIndex = cmbDriveType.Items.IndexOf("Belirtilmemiş");

                PopulateComboWithPrompt(cmbHeavyDamage, MockVehicleCatalog.TriStateOptions);
                PopulateComboWithPrompt(cmbExchange, MockVehicleCatalog.TriStateOptions);
                PopulateComboWithPrompt(cmbWarranty, MockVehicleCatalog.TriStateOptions);

                PopulateCatalogCombo(cmbCity, new List<CatalogOptionItem>(), includePrompt: true);
                PopulateCatalogCombo(cmbDistrict, new List<CatalogOptionItem>(), includePrompt: true);

                UpdateCharacterCounters();
                RefreshPhotoGalleryUI();
            }
            finally
            {
                _isInitializing = false;
            }
        }

        protected async Task LoadInitialPostgresCatalogsAsync()
        {
            CancellationTokenSource cts = ResetWizardCts();
            UseWaitCursor = true;
            try
            {
                List<VehicleCategoryModel> categories = await _catalogService.GetActiveCategoriesAsync(cts.Token);
                List<VehicleBrandModel> brands = await _catalogService.GetActiveBrandsAsync(requireActiveModel: true, cancellationToken: cts.Token);
                List<CityModel> cities = await _catalogService.GetCitiesAsync(cts.Token);

                if (IsDisposed || !IsHandleCreated || cts.IsCancellationRequested)
                {
                    return;
                }

                _isInitializing = true;
                try
                {
                    List<CatalogOptionItem> catItems = new List<CatalogOptionItem>();
                    for (int i = 0; i < categories.Count; i++)
                    {
                        catItems.Add(new CatalogOptionItem(categories[i].CategoryId, categories[i].Name, categories[i].IsActive));
                    }
                    PopulateCatalogCombo(cmbCategory, catItems, includePrompt: catItems.Count != 1);
                    if (catItems.Count == 1 && cmbCategory.Items.Count > 0)
                    {
                        cmbCategory.SelectedIndex = 0;
                    }

                    List<CatalogOptionItem> brandItems = new List<CatalogOptionItem>();
                    for (int i = 0; i < brands.Count; i++)
                    {
                        brandItems.Add(new CatalogOptionItem(brands[i].Id, brands[i].Name, brands[i].IsActive));
                    }
                    PopulateCatalogCombo(cmbBrand, brandItems, includePrompt: true);
                    PopulateCatalogCombo(cmbModel, new List<CatalogOptionItem>(), includePrompt: true);

                    List<CatalogOptionItem> cityItems = new List<CatalogOptionItem>();
                    for (int i = 0; i < cities.Count; i++)
                    {
                        cityItems.Add(new CatalogOptionItem(cities[i].CityId, cities[i].Name, true));
                    }
                    PopulateCatalogCombo(cmbCity, cityItems, includePrompt: true);
                    PopulateCatalogCombo(cmbDistrict, new List<CatalogOptionItem>(), includePrompt: true);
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
                SessionInvalidated = true;
                Close();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    ShowValidation("Katalog bilgileri yüklenemedi: " + ex.Message);
                }
            }
            finally
            {
                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                }
            }
        }

        protected static void PopulateCatalogCombo(ComboBox combo, IEnumerable<CatalogOptionItem> items, bool includePrompt)
        {
            combo.Items.Clear();
            if (includePrompt)
            {
                combo.Items.Add(new CatalogOptionItem(null, SelectPrompt, true));
            }

            foreach (CatalogOptionItem item in items)
            {
                combo.Items.Add(item);
            }

            if (combo.Items.Count > 0)
            {
                combo.SelectedIndex = 0;
            }
        }

        protected static int GetSelectedCatalogId(ComboBox combo)
        {
            CatalogOptionItem opt = combo.SelectedItem as CatalogOptionItem;
            return (opt != null && opt.Id.HasValue) ? opt.Id.Value : 0;
        }

        protected static void SelectCatalogOptionById(ComboBox combo, int id)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                CatalogOptionItem opt = combo.Items[i] as CatalogOptionItem;
                if (opt != null && opt.Id.HasValue && opt.Id.Value == id)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
        }

        protected CancellationTokenSource ResetWizardCts()
        {
            CancellationTokenSource prev = _wizardCts;
            CancellationTokenSource next = new CancellationTokenSource();
            _wizardCts = next;
            if (prev != null)
            {
                try
                {
                    if (!prev.IsCancellationRequested)
                    {
                        prev.Cancel();
                    }
                }
                catch (ObjectDisposedException)
                {
                }
            }
            return next;
        }

        public CreateListingForm(InMemoryListingStore listingStore, InMemoryUserStore userStore)
        {
            EditorMode = ListingEditorMode.Create;
            _listingStore = listingStore;
            _userStore = userStore;

            InitializeComponent();
            BuildStepFormFields();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(pnlHeader);
            BrandVisualHelper.EnableDoubleBuffering(pnlSteps);
            BrandVisualHelper.EnableDoubleBuffering(pnlStepContent);
            BrandVisualHelper.EnableDoubleBuffering(picCoverPreview);

            previewCard.IsPreviewOnly = true;

#if DEBUG
            InitializeDebugSamplePhotoButton();
#endif

            if (!IsInDesignMode())
            {
                InitializeCatalogOptions();
                GoToStep(0);
            }
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Background;
            pnlHeader.BackColor = AppTheme.Primary;
            lblHeaderTitle.ForeColor = AppTheme.Dark;
            lblBrand.ForeColor = AppTheme.Dark;

            btnBackHome.BackColor = AppTheme.Dark;
            btnBackHome.ForeColor = AppTheme.Surface;
            btnBackHome.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;
            btnBackHome.FlatAppearance.MouseDownBackColor = AppTheme.DarkPressed;

            pnlSteps.BackColor = AppTheme.Dark;
            lblStepsCaption.ForeColor = AppTheme.BrandFooter;

            pnlRightHost.BackColor = AppTheme.Background;
            pnlStepHeader.BackColor = AppTheme.Surface;
            lblStepTitle.ForeColor = AppTheme.TextPrimary;
            lblProgress.ForeColor = AppTheme.TextSecondary;

            pnlNavigation.BackColor = AppTheme.Surface;
            lblValidation.ForeColor = AppTheme.Error;

            AppTheme.ApplyPrimaryButton(btnNext);
            AppTheme.ApplyPrimaryButton(btnPublish);
            AppTheme.ApplyPrimaryButton(btnAddPhotos);

            btnPrevious.BackColor = AppTheme.Surface;
            btnPrevious.ForeColor = AppTheme.Dark;
            btnPrevious.FlatAppearance.BorderColor = AppTheme.Border;
            btnPrevious.FlatAppearance.MouseOverBackColor = AppTheme.Background;

            btnCancel.BackColor = AppTheme.Surface;
            btnCancel.ForeColor = AppTheme.TextSecondary;
            btnCancel.FlatAppearance.BorderColor = AppTheme.Border;
            btnCancel.FlatAppearance.MouseOverBackColor = AppTheme.Background;
        }

        private void BuildStepFormFields()
        {
            // Adım 1 alanları
            tlpStep1.Controls.Clear();
            tlpStep1.RowStyles.Clear();
            tlpStep1.RowCount = 5;
            for (int r = 0; r < 5; r++)
            {
                tlpStep1.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            tlpStep1.Controls.Add(CreateFieldBlock("Taşıt Kategorisi *", cmbCategory), 0, 0);
            tlpStep1.Controls.Add(CreateFieldBlock("Marka *", cmbBrand), 1, 0);
            tlpStep1.Controls.Add(CreateFieldBlock("Model *", cmbModel), 0, 1);
            tlpStep1.Controls.Add(CreateFieldBlock("Seri / Paket (İsteğe Bağlı)", txtTrimLevel), 1, 1);
            tlpStep1.Controls.Add(CreateFieldBlock("Model Yılı *", nudModelYear), 0, 2);
            tlpStep1.Controls.Add(CreateFieldBlock("Kilometre (km) *", nudMileage), 1, 2);
            tlpStep1.Controls.Add(CreateFieldBlock("Kasa Tipi *", cmbBodyType), 0, 3);
            tlpStep1.Controls.Add(CreateFieldBlock("Renk *", cmbColor), 1, 3);
            tlpStep1.Controls.Add(CreateFieldBlock("Araç Durumu *", cmbVehicleCondition), 0, 4);

            // Adım 2 alanları
            tlpStep2.Controls.Clear();
            tlpStep2.RowStyles.Clear();
            tlpStep2.RowCount = 4;
            for (int r = 0; r < 4; r++)
            {
                tlpStep2.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            tlpStep2.Controls.Add(CreateFieldBlock("Yakıt Tipi *", cmbFuelType), 0, 0);
            tlpStep2.Controls.Add(CreateFieldBlock("Vites Tipi *", cmbTransmission), 1, 0);
            tlpStep2.Controls.Add(CreateFieldBlock("Motor Hacmi (cc) — İsteğe Bağlı", nudEngineDisplacement), 0, 1);
            tlpStep2.Controls.Add(CreateFieldBlock("Motor Gücü (HP) — İsteğe Bağlı", nudEnginePower), 1, 1);
            tlpStep2.Controls.Add(CreateFieldBlock("Çekiş Tipi", cmbDriveType), 0, 2);
            tlpStep2.Controls.Add(CreateFieldBlock("Ağır Hasar Kaydı *", cmbHeavyDamage), 1, 2);
            tlpStep2.Controls.Add(CreateFieldBlock("Takas Durumu *", cmbExchange), 0, 3);
            tlpStep2.Controls.Add(CreateFieldBlock("Garanti Durumu *", cmbWarranty), 1, 3);

            // Adım 3 alanları
            tlpStep3.Controls.Clear();
            tlpStep3.RowStyles.Clear();
            tlpStep3.RowCount = 4;
            for (int r = 0; r < 4; r++)
            {
                tlpStep3.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            Panel titleBlock = CreateFieldBlockWithCounter("İlan Başlığı * (10–150 karakter)", txtListingTitle, lblTitleCount);
            tlpStep3.Controls.Add(titleBlock, 0, 0);
            tlpStep3.SetColumnSpan(titleBlock, 2);

            Panel descBlock = CreateFieldBlockWithCounter("İlan Açıklaması * (20–5000 karakter)", txtDescription, lblDescriptionCount);
            tlpStep3.Controls.Add(descBlock, 0, 1);
            tlpStep3.SetColumnSpan(descBlock, 2);

            tlpStep3.Controls.Add(CreateFieldBlock("Satış Fiyatı (TL) *", nudPrice), 0, 2);
            tlpStep3.Controls.Add(CreateFieldBlock("Şehir *", cmbCity), 0, 3);
            tlpStep3.Controls.Add(CreateFieldBlock("İlçe *", cmbDistrict), 1, 3);
        }

        private static Panel CreateFieldBlock(string labelText, Control inputControl)
        {
            Panel wrapper = new Panel();
            wrapper.AutoSize = true;
            wrapper.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            wrapper.Dock = DockStyle.Fill;
            wrapper.Margin = new Padding(0, 0, 16, 14);

            Label lbl = new Label();
            lbl.AutoSize = true;
            lbl.Dock = DockStyle.Top;
            lbl.Font = new Font(AppTheme.FontFamilySemibold, 9F, FontStyle.Bold);
            lbl.ForeColor = AppTheme.TextPrimary;
            lbl.Padding = new Padding(0, 0, 0, 6);
            lbl.Text = labelText;

            inputControl.Dock = DockStyle.Top;
            wrapper.Controls.Add(inputControl);
            wrapper.Controls.Add(lbl);
            return wrapper;
        }

        private static Panel CreateFieldBlockWithCounter(string labelText, Control inputControl, Label counterLabel)
        {
            Panel wrapper = new Panel();
            wrapper.AutoSize = true;
            wrapper.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            wrapper.Dock = DockStyle.Fill;
            wrapper.Margin = new Padding(0, 0, 16, 14);

            Panel topRow = new Panel();
            topRow.Dock = DockStyle.Top;
            topRow.Height = 22;

            Label lbl = new Label();
            lbl.AutoSize = true;
            lbl.Dock = DockStyle.Left;
            lbl.Font = new Font(AppTheme.FontFamilySemibold, 9F, FontStyle.Bold);
            lbl.ForeColor = AppTheme.TextPrimary;
            lbl.Text = labelText;

            counterLabel.Dock = DockStyle.Right;
            counterLabel.TextAlign = ContentAlignment.MiddleRight;

            topRow.Controls.Add(lbl);
            topRow.Controls.Add(counterLabel);

            inputControl.Dock = DockStyle.Top;
            wrapper.Controls.Add(inputControl);
            wrapper.Controls.Add(topRow);
            return wrapper;
        }

#if DEBUG
        private void InitializeDebugSamplePhotoButton()
        {
            _btnAddDebugPhoto = new Button();
            _btnAddDebugPhoto.Name = "btnAddDebugPhoto";
            _btnAddDebugPhoto.Text = "Örnek Fotoğraf Ekle (DEBUG)";
            _btnAddDebugPhoto.Cursor = Cursors.Hand;
            _btnAddDebugPhoto.Dock = DockStyle.Left;
            _btnAddDebugPhoto.FlatStyle = FlatStyle.Flat;
            _btnAddDebugPhoto.FlatAppearance.BorderColor = AppTheme.Border;
            _btnAddDebugPhoto.FlatAppearance.BorderSize = 1;
            _btnAddDebugPhoto.BackColor = AppTheme.Surface;
            _btnAddDebugPhoto.ForeColor = AppTheme.Dark;
            _btnAddDebugPhoto.Font = new Font(AppTheme.FontFamily, 8.75F, FontStyle.Regular);
            _btnAddDebugPhoto.Size = new Size(190, 40);
            _btnAddDebugPhoto.Click += BtnAddDebugPhoto_Click;

            Panel spacer = new Panel();
            spacer.Dock = DockStyle.Left;
            spacer.Width = 10;

            pnlPhotoToolbar.Controls.Add(spacer);
            pnlPhotoToolbar.Controls.Add(_btnAddDebugPhoto);
            pnlPhotoToolbar.Controls.SetChildIndex(lblPhotoCount, 0);
            pnlPhotoToolbar.Controls.SetChildIndex(_btnAddDebugPhoto, 1);
            pnlPhotoToolbar.Controls.SetChildIndex(spacer, 2);
            pnlPhotoToolbar.Controls.SetChildIndex(btnAddPhotos, 3);
        }

        private void BtnAddDebugPhoto_Click(object sender, EventArgs e)
        {
            AddDebugSamplePhoto();
        }

        public bool AddDebugSamplePhoto()
        {
            if (_draft.Photos.Count >= MaxPhotos)
            {
                ShowValidation("En fazla 10 fotoğraf ekleyebilirsiniz.");
                return false;
            }

            _debugPhotoCounter++;
            string[] perspectives = { "side", "front", "rear", "interior" };
            string perspective = perspectives[(_debugPhotoCounter - 1) % perspectives.Length];

            Bitmap displayBmp = new Bitmap(640, 420);
            using (Graphics g = Graphics.FromImage(displayBmp))
            {
                BrandVisualHelper.DrawGalleryVehiclePerspective(
                    g,
                    displayBmp.Size,
                    GetSelectedValue(cmbBrand) ?? "Gaziden",
                    GetSelectedValue(cmbModel) ?? "Otomobil",
                    perspective,
                    "Örnek Yerel Fotoğraf #" + _debugPhotoCounter.ToString(TrCulture),
                    _debugPhotoCounter,
                    isThumbnail: false);
            }

            Bitmap thumbBmp = CreateResizedBitmap(displayBmp, MaxThumbWidth, MaxThumbHeight);

            ListingDraftPhotoItem item = new ListingDraftPhotoItem
            {
                SourcePath = "debug://sample-" + _debugPhotoCounter.ToString(TrCulture),
                FileName = "ornek-foto-" + _debugPhotoCounter.ToString(TrCulture) + ".png",
                DisplayImage = displayBmp,
                ThumbnailImage = thumbBmp,
                IsCover = _draft.Photos.Count == 0
            };

            _draft.Photos.Add(item);
            _isDirty = true;
            ClearValidation();
            RefreshPhotoGalleryUI();
            return true;
        }
#endif

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!IsInDesignMode())
            {
                ClampWindowToWorkingArea();
            }
        }

        private void ClampWindowToWorkingArea()
        {
            Rectangle workingArea = Screen.FromControl(this).WorkingArea;

            int safeWidth = Math.Min(Width, workingArea.Width);
            int safeHeight = Math.Min(Height, workingArea.Height);

            if (safeWidth < MinimumSize.Width || safeHeight < MinimumSize.Height)
            {
                MinimumSize = new Size(
                    Math.Min(MinimumSize.Width, workingArea.Width),
                    Math.Min(MinimumSize.Height, workingArea.Height));
            }

            if (Width != safeWidth || Height != safeHeight)
            {
                Size = new Size(safeWidth, safeHeight);
                CenterToParent();
            }
        }

        private void InitializeCatalogOptions()
        {
            _isInitializing = true;
            try
            {
                int currentYear = DateTime.Today.Year;
                nudModelYear.Minimum = 1950;
                nudModelYear.Maximum = currentYear;
                nudModelYear.Value = currentYear;

                cmbCategory.Items.Clear();
                cmbCategory.Items.AddRange(MockVehicleCatalog.Categories);
                cmbCategory.SelectedIndex = 0;

                PopulateComboWithPrompt(cmbBrand, GetAvailableBrandNames());
                PopulateComboWithPrompt(cmbModel, new List<string>());
                PopulateComboWithPrompt(cmbBodyType, MockVehicleCatalog.BodyTypes);
                PopulateComboWithPrompt(cmbColor, MockVehicleCatalog.Colors);
                PopulateComboWithPrompt(cmbVehicleCondition, MockVehicleCatalog.VehicleConditions);

                PopulateComboWithPrompt(cmbFuelType, MockVehicleCatalog.FuelTypes);
                PopulateComboWithPrompt(cmbTransmission, MockVehicleCatalog.Transmissions);

                cmbDriveType.Items.Clear();
                cmbDriveType.Items.AddRange(MockVehicleCatalog.DriveTypes);
                cmbDriveType.SelectedIndex = cmbDriveType.Items.IndexOf("Belirtilmemiş");

                PopulateComboWithPrompt(cmbHeavyDamage, MockVehicleCatalog.TriStateOptions);
                PopulateComboWithPrompt(cmbExchange, MockVehicleCatalog.TriStateOptions);
                PopulateComboWithPrompt(cmbWarranty, MockVehicleCatalog.TriStateOptions);

                PopulateComboWithPrompt(cmbCity, MockVehicleCatalog.GetCities());
                PopulateComboWithPrompt(cmbDistrict, new List<string>());

                UpdateCharacterCounters();
                RefreshPhotoGalleryUI();
            }
            finally
            {
                _isInitializing = false;
            }
        }

        protected static void PopulateComboWithPrompt(ComboBox combo, IEnumerable<string> items)
        {
            combo.Items.Clear();
            combo.Items.Add(SelectPrompt);
            foreach (string item in items)
            {
                combo.Items.Add(item);
            }
            combo.SelectedIndex = 0;
        }

        protected static string GetSelectedValue(ComboBox combo)
        {
            CatalogOptionItem catalogOpt = combo.SelectedItem as CatalogOptionItem;
            if (catalogOpt != null)
            {
                return catalogOpt.Id.HasValue ? catalogOpt.Label : null;
            }

            string selected = combo.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(selected) || string.Equals(selected, SelectPrompt, StringComparison.Ordinal))
            {
                return null;
            }
            return selected;
        }

        private static bool? ParseTriState(string value)
        {
            if (string.Equals(value, "Evet", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            if (string.Equals(value, "Hayır", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            return null;
        }

        protected IEnumerable<string> GetAvailableBrandNames()
        {
            if (_listingStore != null && _listingStore.CatalogStore != null)
            {
                return _listingStore.CatalogStore
                    .GetAvailableBrands(requireAvailableModel: true)
                    .Select(b => b.Name)
                    .ToList();
            }

            return MockVehicleCatalog.GetBrands();
        }

        protected IEnumerable<string> GetAvailableModelNames(string brandName)
        {
            if (string.IsNullOrWhiteSpace(brandName))
            {
                return new List<string>();
            }

            if (_listingStore != null && _listingStore.CatalogStore != null)
            {
                VehicleBrandModel brand = _listingStore.CatalogStore.FindBrandByName(brandName);
                if (brand == null)
                {
                    return new List<string>();
                }

                return _listingStore.CatalogStore
                    .GetAvailableModelsByBrandId(brand.Id)
                    .Select(m => m.Name)
                    .ToList();
            }

            return MockVehicleCatalog.GetModelsByBrand(brandName);
        }

        private async void CmbBrand_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            _isDirty = true;
            ClearValidation();

            if (_isPostgresMode)
            {
                int brandId = GetSelectedCatalogId(cmbBrand);
                await LoadPostgresModelsForBrandAsync(brandId);
                return;
            }

            string brand = GetSelectedValue(cmbBrand);
            PopulateComboWithPrompt(cmbModel, GetAvailableModelNames(brand));
        }

        protected async Task LoadPostgresModelsForBrandAsync(int brandId)
        {
            _isInitializing = true;
            try
            {
                PopulateCatalogCombo(cmbModel, new List<CatalogOptionItem>(), includePrompt: true);
            }
            finally
            {
                _isInitializing = false;
            }

            if (brandId <= 0)
            {
                return;
            }

            CancellationTokenSource cts = ResetWizardCts();
            try
            {
                List<VehicleModelEntry> models = await _catalogService.GetActiveModelsAsync(brandId, cts.Token);
                if (IsDisposed || !IsHandleCreated || cts.IsCancellationRequested)
                {
                    return;
                }

                _isInitializing = true;
                try
                {
                    List<CatalogOptionItem> items = new List<CatalogOptionItem>();
                    for (int i = 0; i < models.Count; i++)
                    {
                        items.Add(new CatalogOptionItem(models[i].Id, models[i].Name, models[i].IsActive));
                    }
                    PopulateCatalogCombo(cmbModel, items, includePrompt: true);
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
                SessionInvalidated = true;
                Close();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    ShowValidation("Modeller yüklenemedi: " + ex.Message);
                }
            }
        }

        private void CmbFuelType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            _isDirty = true;
            ClearValidation();

            bool isElectric = string.Equals(GetSelectedValue(cmbFuelType), "Elektrik", StringComparison.OrdinalIgnoreCase);
            nudEngineDisplacement.Enabled = !isElectric;
            if (isElectric)
            {
                nudEngineDisplacement.Value = 0;
            }
        }

        private async void CmbCity_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            _isDirty = true;
            ClearValidation();

            if (_isPostgresMode)
            {
                int cityId = GetSelectedCatalogId(cmbCity);
                await LoadPostgresDistrictsForCityAsync(cityId);
                return;
            }

            string city = GetSelectedValue(cmbCity);
            PopulateComboWithPrompt(cmbDistrict, MockVehicleCatalog.GetDistrictsByCity(city));
        }

        protected async Task LoadPostgresDistrictsForCityAsync(int cityId)
        {
            _isInitializing = true;
            try
            {
                PopulateCatalogCombo(cmbDistrict, new List<CatalogOptionItem>(), includePrompt: true);
            }
            finally
            {
                _isInitializing = false;
            }

            if (cityId <= 0)
            {
                return;
            }

            CancellationTokenSource cts = ResetWizardCts();
            try
            {
                List<DistrictModel> districts = await _catalogService.GetDistrictsAsync(cityId, cts.Token);
                if (IsDisposed || !IsHandleCreated || cts.IsCancellationRequested)
                {
                    return;
                }

                _isInitializing = true;
                try
                {
                    List<CatalogOptionItem> items = new List<CatalogOptionItem>();
                    for (int i = 0; i < districts.Count; i++)
                    {
                        items.Add(new CatalogOptionItem(districts[i].DistrictId, districts[i].Name, true));
                    }
                    PopulateCatalogCombo(cmbDistrict, items, includePrompt: true);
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
                SessionInvalidated = true;
                Close();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    ShowValidation("İlçeler yüklenemedi: " + ex.Message);
                }
            }
        }

        private void TxtListingTitle_TextChanged(object sender, EventArgs e)
        {
            if (!_isInitializing)
            {
                _isDirty = true;
                ClearValidation();
            }
            UpdateCharacterCounters();
        }

        private void TxtDescription_TextChanged(object sender, EventArgs e)
        {
            if (!_isInitializing)
            {
                _isDirty = true;
                ClearValidation();
            }
            UpdateCharacterCounters();
        }

        private void FieldInput_Changed(object sender, EventArgs e)
        {
            if (!_isInitializing)
            {
                _isDirty = true;
                ClearValidation();
            }
        }

        protected void UpdateCharacterCounters()
        {
            lblTitleCount.Text = string.Format(TrCulture, "{0} / 150", txtListingTitle.Text.Length);
            lblDescriptionCount.Text = string.Format(TrCulture, "{0} / 5000", txtDescription.Text.Length);
        }

        public bool GoToNextStep()
        {
            if (!ValidateStep(_currentStep))
            {
                return false;
            }

            SyncDraftFromInputs();
            _completedSteps[_currentStep] = true;

            if (_currentStep < 4)
            {
                GoToStep(_currentStep + 1);
            }

            return true;
        }

        public void GoToPreviousStep()
        {
            if (_currentStep > 0)
            {
                SyncDraftFromInputs();
                ClearValidation();
                GoToStep(_currentStep - 1);
            }
        }

        public void GoToStep(int stepIndex)
        {
            if (stepIndex < 0 || stepIndex > 4)
            {
                return;
            }

            _currentStep = stepIndex;

            pnlStep1Vehicle.Visible = _currentStep == 0;
            pnlStep2Specs.Visible = _currentStep == 1;
            pnlStep3Listing.Visible = _currentStep == 2;
            pnlStep4Photos.Visible = _currentStep == 3;
            pnlStep5Preview.Visible = _currentStep == 4;

            lblStepTitle.Text = GetStepTitle(_currentStep);
            lblProgress.Text = string.Format(TrCulture, "Adım {0} / 5", _currentStep + 1);

            btnPrevious.Visible = _currentStep > 0;
            btnNext.Visible = _currentStep < 4;
            btnPublish.Visible = EditorMode == ListingEditorMode.Create && _currentStep == 4;

            if (_currentStep == 4)
            {
                SyncDraftFromInputs();
                PopulatePreviewStep();
            }

            OnStepEntered(_currentStep);
            UpdateStepSidebarVisuals();
            pnlStepContent.AutoScrollPosition = new Point(0, 0);
        }

        protected virtual string GetStepTitle(int stepIndex)
        {
            return StepTitles[stepIndex];
        }

        protected virtual void OnStepEntered(int stepIndex)
        {
        }

        protected void UpdateStepSidebarVisuals()
        {
            Button[] buttons = { btnStep1, btnStep2, btnStep3, btnStep4, btnStep5 };

            for (int i = 0; i < buttons.Length; i++)
            {
                Button btn = buttons[i];
                bool isActive = i == _currentStep;
                bool isCompleted = _completedSteps[i];

                btn.Text = isCompleted && !isActive
                    ? StepLabels[i] + "  ✓"
                    : StepLabels[i];

                if (isActive)
                {
                    btn.BackColor = AppTheme.Primary;
                    btn.ForeColor = AppTheme.Dark;
                    btn.Font = _stepFontActive;
                    btn.FlatAppearance.MouseOverBackColor = AppTheme.PrimaryHover;
                }
                else if (isCompleted)
                {
                    btn.BackColor = AppTheme.DarkHover;
                    btn.ForeColor = AppTheme.Success;
                    btn.Font = _stepFontRegular;
                    btn.FlatAppearance.MouseOverBackColor = AppTheme.DarkPressed;
                }
                else
                {
                    btn.BackColor = AppTheme.Dark;
                    btn.ForeColor = AppTheme.BrandFooter;
                    btn.Font = _stepFontRegular;
                    btn.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;
                }
            }
        }

        private void StepButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null || !(btn.Tag is int))
            {
                return;
            }

            int targetStep = (int)btn.Tag;
            if (targetStep == _currentStep)
            {
                return;
            }

            if (targetStep < _currentStep)
            {
                SyncDraftFromInputs();
                ClearValidation();
                GoToStep(targetStep);
                return;
            }

            // İleri bir adıma doğrudan tıklanırsa aradaki adımlar doğrulanmalıdır
            for (int step = _currentStep; step < targetStep; step++)
            {
                if (!ValidateStep(step))
                {
                    if (step != _currentStep)
                    {
                        GoToStep(step);
                    }
                    return;
                }
                _completedSteps[step] = true;
            }

            SyncDraftFromInputs();
            ClearValidation();
            GoToStep(targetStep);
        }

        public bool ValidateStep(int stepIndex)
        {
            ClearValidation();

            switch (stepIndex)
            {
                case 0:
                    return ValidateStep1();
                case 1:
                    return ValidateStep2();
                case 2:
                    return ValidateStep3();
                case 3:
                    return ValidateStep4();
                case 4:
                    return ValidateAllSteps();
                default:
                    return false;
            }
        }

        private bool ValidateStep1()
        {
            if (GetSelectedValue(cmbCategory) == null)
            {
                return FailValidation("Lütfen taşıt kategorisi seçin.", cmbCategory);
            }

            if (GetSelectedValue(cmbBrand) == null)
            {
                return FailValidation("Lütfen araç markası seçin.", cmbBrand);
            }

            if (GetSelectedValue(cmbModel) == null)
            {
                return FailValidation("Lütfen araç modeli seçin.", cmbModel);
            }

            int year = (int)nudModelYear.Value;
            if (year < 1950 || year > DateTime.Today.Year)
            {
                return FailValidation(
                    string.Format(TrCulture, "Model yılı 1950 ile {0} arasında olmalıdır.", DateTime.Today.Year),
                    nudModelYear);
            }

            if (nudMileage.Value < 0)
            {
                return FailValidation("Kilometre değeri negatif olamaz.", nudMileage);
            }

            if (GetSelectedValue(cmbBodyType) == null)
            {
                return FailValidation("Lütfen kasa tipi seçin.", cmbBodyType);
            }

            if (GetSelectedValue(cmbColor) == null)
            {
                return FailValidation("Lütfen araç rengi seçin.", cmbColor);
            }

            if (GetSelectedValue(cmbVehicleCondition) == null)
            {
                return FailValidation("Lütfen araç durumunu seçin.", cmbVehicleCondition);
            }

            return true;
        }

        private bool ValidateStep2()
        {
            string fuel = GetSelectedValue(cmbFuelType);
            if (fuel == null)
            {
                return FailValidation("Lütfen yakıt tipi seçin.", cmbFuelType);
            }

            if (GetSelectedValue(cmbTransmission) == null)
            {
                return FailValidation("Lütfen vites tipi seçin.", cmbTransmission);
            }

            bool isElectric = string.Equals(fuel, "Elektrik", StringComparison.OrdinalIgnoreCase);
            if (!isElectric && nudEngineDisplacement.Value > 0 && (nudEngineDisplacement.Value < 600 || nudEngineDisplacement.Value > 8000))
            {
                return FailValidation("Motor hacmi belirtildiyse 600 ile 8000 cc arasında olmalıdır.", nudEngineDisplacement);
            }

            if (nudEnginePower.Value > 0 && (nudEnginePower.Value < 40 || nudEnginePower.Value > 1500))
            {
                return FailValidation("Motor gücü belirtildiyse 40 ile 1500 HP arasında olmalıdır.", nudEnginePower);
            }

            if (GetSelectedValue(cmbHeavyDamage) == null)
            {
                return FailValidation("Lütfen ağır hasar kaydı durumunu seçin.", cmbHeavyDamage);
            }

            if (GetSelectedValue(cmbExchange) == null)
            {
                return FailValidation("Lütfen takas durumunu seçin.", cmbExchange);
            }

            if (GetSelectedValue(cmbWarranty) == null)
            {
                return FailValidation("Lütfen garanti durumunu seçin.", cmbWarranty);
            }

            return true;
        }

        private bool ValidateStep3()
        {
            string title = (txtListingTitle.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(title) || title.Length < 10 || title.Length > 150)
            {
                return FailValidation("İlan başlığı 10 ile 150 karakter arasında olmalıdır.", txtListingTitle);
            }

            string desc = (txtDescription.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(desc) || desc.Length < 20 || desc.Length > 5000)
            {
                return FailValidation("İlan açıklaması 20 ile 5000 karakter arasında olmalıdır.", txtDescription);
            }

            if (nudPrice.Value <= 0)
            {
                return FailValidation("Satış fiyatı sıfırdan büyük olmalıdır.", nudPrice);
            }

            if (GetSelectedValue(cmbCity) == null)
            {
                return FailValidation("Lütfen şehir seçin.", cmbCity);
            }

            if (GetSelectedValue(cmbDistrict) == null)
            {
                return FailValidation("Lütfen ilçe seçin.", cmbDistrict);
            }

            return true;
        }

        private bool ValidateStep4()
        {
            if (_draft.Photos.Count < 1)
            {
                return FailValidation("Lütfen en az 1 araç fotoğrafı ekleyin.", btnAddPhotos);
            }

            if (_draft.Photos.Count > MaxPhotos)
            {
                return FailValidation("En fazla 10 fotoğraf eklenebilir.", btnAddPhotos);
            }

            return true;
        }

        protected bool ValidateAllSteps()
        {
            for (int step = 0; step < 4; step++)
            {
                if (!ValidateStep(step))
                {
                    GoToStep(step);
                    ValidateStep(step);
                    return false;
                }
                _completedSteps[step] = true;
            }

            return true;
        }

        private bool FailValidation(string message, Control focusTarget)
        {
            ShowValidation(message);
            if (focusTarget != null && focusTarget.Visible && focusTarget.CanFocus)
            {
                focusTarget.Focus();
            }
            return false;
        }

        protected void ShowValidation(string message)
        {
            lblValidation.ForeColor = AppTheme.Error;
            lblValidation.Text = message;
        }

        protected void ClearValidation()
        {
            lblValidation.Text = string.Empty;
        }

        protected void SyncDraftFromInputs()
        {
            if (_isPostgresMode)
            {
                _draft.CategoryId = GetSelectedCatalogId(cmbCategory);
                _draft.BrandId = GetSelectedCatalogId(cmbBrand);
                _draft.VehicleModelId = GetSelectedCatalogId(cmbModel);
                _draft.CityId = GetSelectedCatalogId(cmbCity);
                _draft.DistrictId = GetSelectedCatalogId(cmbDistrict);
            }

            _draft.Category = GetSelectedValue(cmbCategory) ?? "Otomobil";
            _draft.Brand = GetSelectedValue(cmbBrand);
            _draft.Model = GetSelectedValue(cmbModel);
            _draft.TrimLevel = (txtTrimLevel.Text ?? string.Empty).Trim();
            _draft.ModelYear = (int)nudModelYear.Value;
            _draft.Mileage = (int)nudMileage.Value;
            _draft.BodyType = GetSelectedValue(cmbBodyType);
            _draft.Color = GetSelectedValue(cmbColor);
            _draft.VehicleCondition = GetSelectedValue(cmbVehicleCondition);

            _draft.FuelType = GetSelectedValue(cmbFuelType);
            _draft.Transmission = GetSelectedValue(cmbTransmission);

            bool isElectric = string.Equals(_draft.FuelType, "Elektrik", StringComparison.OrdinalIgnoreCase);
            _draft.EngineDisplacementCc = (!isElectric && nudEngineDisplacement.Value > 0)
                ? (int?)((int)nudEngineDisplacement.Value)
                : null;
            _draft.EnginePowerHp = nudEnginePower.Value > 0
                ? (int?)((int)nudEnginePower.Value)
                : null;

            _draft.DriveType = cmbDriveType.SelectedItem as string;
            _draft.HasHeavyDamageRecord = ParseTriState(GetSelectedValue(cmbHeavyDamage));
            _draft.IsExchangeAvailable = ParseTriState(GetSelectedValue(cmbExchange));
            _draft.HasWarranty = ParseTriState(GetSelectedValue(cmbWarranty));

            _draft.Title = (txtListingTitle.Text ?? string.Empty).Trim();
            _draft.Description = (txtDescription.Text ?? string.Empty).Trim();
            _draft.Price = nudPrice.Value;
            _draft.City = GetSelectedValue(cmbCity);
            _draft.District = GetSelectedValue(cmbDistrict);
        }

        private void BtnAddPhotos_Click(object sender, EventArgs e)
        {
            if (_draft.Photos.Count >= MaxPhotos)
            {
                ShowValidation("En fazla 10 fotoğraf ekleyebilirsiniz.");
                return;
            }

            if (ofdPhotos.ShowDialog(this) == DialogResult.OK)
            {
                AddPhotosFromFiles(ofdPhotos.FileNames);
            }
        }

        public int AddPhotosFromFiles(IEnumerable<string> filePaths)
        {
            ClearValidation();
            if (filePaths == null)
            {
                return 0;
            }

            int addedCount = 0;
            List<string> errors = new List<string>();

            foreach (string rawPath in filePaths)
            {
                if (_draft.Photos.Count >= MaxPhotos)
                {
                    errors.Add("En fazla 10 fotoğraf eklenebilir.");
                    break;
                }

                string errorMessage;
                ListingDraftPhotoItem photoItem = TryLoadPhotoItem(rawPath, out errorMessage);
                if (photoItem == null)
                {
                    if (!string.IsNullOrWhiteSpace(errorMessage))
                    {
                        errors.Add(errorMessage);
                    }
                    continue;
                }

                photoItem.IsCover = _draft.Photos.Count == 0;
                _draft.Photos.Add(photoItem);
                addedCount++;
                _isDirty = true;
            }

            RefreshPhotoGalleryUI();

            if (errors.Count > 0)
            {
                ShowValidation(errors[0]);
            }

            return addedCount;
        }

        private ListingDraftPhotoItem TryLoadPhotoItem(string filePath, out string errorMessage)
        {
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                errorMessage = "Seçilen dosya bulunamadı.";
                return null;
            }

            string normalizedPath = Path.GetFullPath(filePath);
            string fileName = Path.GetFileName(normalizedPath);
            string ext = (Path.GetExtension(normalizedPath) ?? string.Empty).ToLowerInvariant();

            if (!AllowedExtensions.Contains(ext))
            {
                errorMessage = string.Format(TrCulture, "Desteklenmeyen dosya biçimi: {0} (yalnızca JPG, JPEG, PNG).", fileName);
                return null;
            }

            if (_draft.Photos.Any(x => string.Equals(x.SourcePath, normalizedPath, StringComparison.OrdinalIgnoreCase)))
            {
                errorMessage = string.Format(TrCulture, "Bu fotoğraf zaten eklendi: {0}", fileName);
                return null;
            }

            FileInfo info = new FileInfo(normalizedPath);
            if (info.Length <= 0 || info.Length > MaxPhotoBytes)
            {
                errorMessage = string.Format(TrCulture, "Fotoğraf boyutu 10 MB sınırını aşıyor veya dosya boş: {0}", fileName);
                return null;
            }

            try
            {
                // Dosyayı belleğe okuyarak kaynak dosya üzerinde kilit oluşmasını engelle
                byte[] bytes = File.ReadAllBytes(normalizedPath);
                if (bytes.Length <= 0 || bytes.Length > MaxPhotoBytes)
                {
                    errorMessage = string.Format(TrCulture, "Fotoğraf boyutu 10 MiB sınırını aşıyor veya dosya boş: {0}", fileName);
                    return null;
                }

                string detectedMime = ListingImageValidator.DetectMimeTypeBySignature(bytes);
                if (detectedMime == null)
                {
                    errorMessage = string.Format(TrCulture, "Dosya içeriği geçerli JPEG veya PNG imzası taşımıyor: {0}", fileName);
                    return null;
                }

                using (MemoryStream ms = new MemoryStream(bytes, writable: false))
                using (Image rawImage = Image.FromStream(ms, useEmbeddedColorManagement: false, validateImageData: true))
                {
                    if (rawImage.Width < 10 || rawImage.Height < 10 ||
                        rawImage.Width > ListingImageValidator.MaxImagePixelDimension ||
                        rawImage.Height > ListingImageValidator.MaxImagePixelDimension)
                    {
                        errorMessage = string.Format(TrCulture, "Görsel piksel boyutları geçersiz: {0}", fileName);
                        return null;
                    }

                    Bitmap displayCopy = CreateResizedBitmap(rawImage, MaxDisplayWidth, MaxDisplayHeight);
                    Bitmap thumbCopy = CreateResizedBitmap(rawImage, MaxThumbWidth, MaxThumbHeight);

                    return new ListingDraftPhotoItem
                    {
                        SourcePath = normalizedPath,
                        FileName = ListingImageValidator.SanitizeFileName(fileName, _draft.Photos.Count + 1),
                        RawBytes = bytes,
                        MimeType = detectedMime,
                        OwnsDisplayImage = true,
                        DisplayImage = displayCopy,
                        ThumbnailImage = thumbCopy,
                        IsCover = false
                    };
                }
            }
            catch (Exception)
            {
                errorMessage = string.Format(TrCulture, "Görsel dosyası bozuk veya okunamadı: {0}", fileName);
                return null;
            }
        }

        protected static Bitmap CreateResizedBitmap(Image source, int maxW, int maxH)
        {
            float ratio = Math.Min(1f, Math.Min((float)maxW / source.Width, (float)maxH / source.Height));
            int targetW = Math.Max(1, (int)Math.Round(source.Width * ratio));
            int targetH = Math.Max(1, (int)Math.Round(source.Height * ratio));

            Bitmap bmp = new Bitmap(targetW, targetH);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.DrawImage(source, 0, 0, targetW, targetH);
            }
            return bmp;
        }

        public void SetCoverPhoto(int index)
        {
            if (index < 0 || index >= _draft.Photos.Count)
            {
                return;
            }

            for (int i = 0; i < _draft.Photos.Count; i++)
            {
                _draft.Photos[i].IsCover = i == index;
            }

            _isDirty = true;
            RefreshPhotoGalleryUI();
        }

        public void MovePhoto(int index, int delta)
        {
            int target = index + delta;
            if (index < 0 || index >= _draft.Photos.Count || target < 0 || target >= _draft.Photos.Count)
            {
                return;
            }

            ListingDraftPhotoItem item = _draft.Photos[index];
            _draft.Photos.RemoveAt(index);
            _draft.Photos.Insert(target, item);
            _isDirty = true;
            RefreshPhotoGalleryUI();
        }

        public void RemovePhotoAt(int index)
        {
            if (index < 0 || index >= _draft.Photos.Count)
            {
                return;
            }

            ListingDraftPhotoItem removed = _draft.Photos[index];
            bool wasCover = removed.IsCover;
            _draft.Photos.RemoveAt(index);
            removed.Dispose();

            if (wasCover && _draft.Photos.Count > 0)
            {
                _draft.Photos[0].IsCover = true;
            }

            _isDirty = true;
            RefreshPhotoGalleryUI();
        }

        protected void RefreshPhotoGalleryUI()
        {
            lblPhotoCount.Text = string.Format(TrCulture, "{0} / {1} fotoğraf eklendi", _draft.Photos.Count, MaxPhotos);
            picCoverPreview.Invalidate();

            flpPhotos.SuspendLayout();
            try
            {
                while (flpPhotos.Controls.Count > 0)
                {
                    Control ctrl = flpPhotos.Controls[0];
                    flpPhotos.Controls.RemoveAt(0);
                    ctrl.Dispose();
                }

                if (_draft.Photos.Count == 0)
                {
                    Label empty = new Label();
                    empty.AutoSize = false;
                    empty.Size = new Size(Math.Max(260, flpPhotos.ClientSize.Width - 30), 120);
                    empty.Text = "Henüz fotoğraf eklenmedi. \"+ Fotoğraf Ekle\" butonunu kullanarak araç fotoğraflarınızı seçin.";
                    empty.ForeColor = AppTheme.TextSecondary;
                    empty.Font = new Font(AppTheme.FontFamily, 9.5F);
                    empty.TextAlign = ContentAlignment.MiddleCenter;
                    flpPhotos.Controls.Add(empty);
                    return;
                }

                for (int i = 0; i < _draft.Photos.Count; i++)
                {
                    int photoIndex = i;
                    ListingDraftPhotoItem photo = _draft.Photos[i];

                    Panel card = new Panel();
                    card.Size = new Size(182, 184);
                    card.BackColor = AppTheme.Surface;
                    card.Margin = new Padding(0, 0, 10, 10);
                    card.Padding = new Padding(8);
                    card.Tag = photo.IsCover;
                    card.Paint += PhotoTile_Paint;

                    PictureBox pic = new PictureBox();
                    pic.Dock = DockStyle.Top;
                    pic.Height = 96;
                    pic.BackColor = AppTheme.Dark;
                    pic.SizeMode = PictureBoxSizeMode.Zoom;
                    pic.Image = photo.ThumbnailImage;

                    Label lblName = new Label();
                    lblName.Dock = DockStyle.Top;
                    lblName.Height = 22;
                    lblName.AutoEllipsis = true;
                    lblName.Font = new Font(AppTheme.FontFamily, 8.25F);
                    lblName.ForeColor = AppTheme.TextPrimary;
                    lblName.Text = photo.IsCover ? "★ Kapak — " + photo.FileName : photo.FileName;
                    lblName.TextAlign = ContentAlignment.MiddleLeft;

                    FlowLayoutPanel actions = new FlowLayoutPanel();
                    actions.Dock = DockStyle.Bottom;
                    actions.Height = 46;
                    actions.WrapContents = true;

                    Button btnCover = CreateSmallPhotoButton(photo.IsCover ? "Kapak" : "Kapak Yap", 76);
                    btnCover.Enabled = !photo.IsCover;
                    btnCover.Click += (s, ev) => SetCoverPhoto(photoIndex);

                    Button btnLeft = CreateSmallPhotoButton("◀", 26);
                    btnLeft.Enabled = photoIndex > 0;
                    btnLeft.Click += (s, ev) => MovePhoto(photoIndex, -1);

                    Button btnRight = CreateSmallPhotoButton("▶", 26);
                    btnRight.Enabled = photoIndex < _draft.Photos.Count - 1;
                    btnRight.Click += (s, ev) => MovePhoto(photoIndex, 1);

                    Button btnDel = CreateSmallPhotoButton("Sil", 36);
                    btnDel.ForeColor = AppTheme.Error;
                    btnDel.Click += (s, ev) => RemovePhotoAt(photoIndex);

                    actions.Controls.Add(btnCover);
                    actions.Controls.Add(btnLeft);
                    actions.Controls.Add(btnRight);
                    actions.Controls.Add(btnDel);

                    card.Controls.Add(actions);
                    card.Controls.Add(lblName);
                    card.Controls.Add(pic);
                    flpPhotos.Controls.Add(card);
                }
            }
            finally
            {
                flpPhotos.ResumeLayout(true);
            }
        }

        private static Button CreateSmallPhotoButton(string text, int width)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(width, 24);
            btn.Margin = new Padding(0, 2, 3, 0);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = AppTheme.Border;
            btn.FlatAppearance.BorderSize = 1;
            btn.BackColor = AppTheme.Surface;
            btn.ForeColor = AppTheme.Dark;
            btn.Font = new Font(AppTheme.FontFamily, 7.75F);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            return btn;
        }

        private void PhotoTile_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p == null)
            {
                return;
            }

            bool isCover = p.Tag is bool && (bool)p.Tag;
            Color borderColor = isCover ? AppTheme.Primary : AppTheme.CardBorder;
            int thickness = isCover ? 3 : 1;
            BrandVisualHelper.DrawRoundedCardBorder(e.Graphics, p.Size, borderColor, 4, thickness);
        }

        private void PicCoverPreview_Paint(object sender, PaintEventArgs e)
        {
            ListingDraftPhotoItem cover = _draft.GetCoverPhoto();
            if (cover != null && cover.EffectiveImage != null)
            {
                BrandVisualHelper.DrawAspectFitImage(e.Graphics, picCoverPreview.ClientRectangle, cover.EffectiveImage);
                return;
            }

            if (cover != null && !string.IsNullOrWhiteSpace(cover.PerspectiveKey) && cover.PerspectiveKey != "local")
            {
                BrandVisualHelper.DrawGalleryVehiclePerspective(
                    e.Graphics,
                    picCoverPreview.ClientSize,
                    GetSelectedValue(cmbBrand) ?? "Gaziden",
                    GetSelectedValue(cmbModel) ?? string.Empty,
                    cover.PerspectiveKey,
                    cover.FileName,
                    0,
                    isThumbnail: false);
                return;
            }

            using (SolidBrush bg = new SolidBrush(AppTheme.Dark))
            using (Font font = new Font(AppTheme.FontFamily, 9F))
            using (SolidBrush fg = new SolidBrush(AppTheme.BrandSlogan))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                e.Graphics.FillRectangle(bg, picCoverPreview.ClientRectangle);
                e.Graphics.DrawString("Kapak fotoğrafı seçilmedi", font, fg, picCoverPreview.ClientRectangle, sf);
            }
        }

        protected virtual void PopulatePreviewStep()
        {
            ListingDraftPhotoItem cover = _draft.GetCoverPhoto();
            ListingPreviewModel previewModel = new ListingPreviewModel
            {
                Id = 0,
                Title = _draft.Title,
                Brand = _draft.Brand,
                Model = _draft.Model,
                ModelYear = _draft.ModelYear,
                Mileage = _draft.Mileage,
                Price = _draft.Price,
                FuelType = _draft.FuelType,
                Transmission = _draft.Transmission,
                City = _draft.City,
                ListingDate = DateTime.Today,
                IsFavorite = false,
                CoverImage = cover != null ? cover.EffectiveImage : null
            };
            previewCard.BindListing(previewModel);

            tlpPreviewSummary.SuspendLayout();
            try
            {
                tlpPreviewSummary.Controls.Clear();
                tlpPreviewSummary.RowStyles.Clear();

                List<KeyValuePair<string, string>> rows = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("İlan Başlığı", _draft.Title),
                    new KeyValuePair<string, string>("Marka / Model", string.Format(TrCulture, "{0} {1}{2}", _draft.Brand, _draft.Model, string.IsNullOrWhiteSpace(_draft.TrimLevel) ? string.Empty : " (" + _draft.TrimLevel + ")")),
                    new KeyValuePair<string, string>("Model Yılı / Kilometre", string.Format(TrCulture, "{0} • {1:N0} km", _draft.ModelYear, _draft.Mileage)),
                    new KeyValuePair<string, string>("Kasa / Renk / Durum", string.Format(TrCulture, "{0} • {1} • {2}", _draft.BodyType, _draft.Color, _draft.VehicleCondition)),
                    new KeyValuePair<string, string>("Yakıt / Vites / Çekiş", string.Format(TrCulture, "{0} • {1} • {2}", _draft.FuelType, _draft.Transmission, _draft.DriveType ?? "Belirtilmemiş")),
                    new KeyValuePair<string, string>("Motor Hacmi / Gücü", string.Format(TrCulture, "{0} • {1}", _draft.EngineDisplacementCc.HasValue ? _draft.EngineDisplacementCc.Value.ToString("N0", TrCulture) + " cc" : "Belirtilmemiş", _draft.EnginePowerHp.HasValue ? _draft.EnginePowerHp.Value.ToString(TrCulture) + " HP" : "Belirtilmemiş")),
                    new KeyValuePair<string, string>("Hasar / Takas / Garanti", string.Format(TrCulture, "{0} / {1} / {2}", FormatTriState(_draft.HasHeavyDamageRecord), FormatTriState(_draft.IsExchangeAvailable), FormatTriState(_draft.HasWarranty))),
                    new KeyValuePair<string, string>("Fiyat", string.Format(TrCulture, "{0:N0} TL", _draft.Price)),
                    new KeyValuePair<string, string>("Konum", string.Format(TrCulture, "{0} / {1}", _draft.City, _draft.District)),
                    new KeyValuePair<string, string>("Fotoğraf Sayısı", string.Format(TrCulture, "{0} fotoğraf", _draft.Photos.Count))
                };

                tlpPreviewSummary.RowCount = rows.Count;
                for (int i = 0; i < rows.Count; i++)
                {
                    tlpPreviewSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                    Label lblK = new Label();
                    lblK.Text = rows[i].Key;
                    lblK.AutoSize = true;
                    lblK.Dock = DockStyle.Fill;
                    lblK.Font = new Font(AppTheme.FontFamily, 8.75F);
                    lblK.ForeColor = AppTheme.TextSecondary;
                    lblK.Padding = new Padding(0, 4, 8, 4);
                    lblK.UseMnemonic = false;

                    Label lblV = new Label();
                    lblV.Text = rows[i].Value;
                    lblV.AutoSize = true;
                    lblV.Dock = DockStyle.Fill;
                    lblV.Font = new Font(AppTheme.FontFamilySemibold, 8.75F, FontStyle.Bold);
                    lblV.ForeColor = AppTheme.TextPrimary;
                    lblV.Padding = new Padding(4, 4, 0, 4);
                    lblV.UseMnemonic = false;

                    tlpPreviewSummary.Controls.Add(lblK, 0, i);
                    tlpPreviewSummary.Controls.Add(lblV, 1, i);
                }
            }
            finally
            {
                tlpPreviewSummary.ResumeLayout(true);
            }

            txtPreviewDescription.Text = _draft.Description;
        }

        private static string FormatTriState(bool? val)
        {
            if (!val.HasValue)
            {
                return "Belirtilmemiş";
            }
            return val.Value ? "Evet" : "Hayır";
        }

        public bool PublishDraft(bool showConfirmationDialog = true)
        {
            if (_isPublished)
            {
                return false;
            }

            SyncDraftFromInputs();
            if (!ValidateAllSteps())
            {
                return false;
            }

            if (_listingStore == null)
            {
                ShowValidation("Ortak ilan deposu bulunamadı.");
                return false;
            }

            btnPublish.Enabled = false;
            try
            {
                UserPreviewModel currentUser = _userStore != null ? _userStore.GetCurrentUser() : null;
                string sellerName = currentUser != null ? currentUser.FullName : "Örnek Kullanıcı";
                string sellerPhone = currentUser != null ? currentUser.Phone : "0500 000 99 00";

                PublishedListing = _listingStore.AddFromDraft(
                    _draft,
                    sellerName,
                    sellerPhone);

                _isPublished = true;

                if (showConfirmationDialog)
                {
                    MessageBox.Show(
                        "İlanınız mevcut önizleme oturumuna eklendi. Kalıcı veri tabanı kaydı henüz etkin değildir.",
                        "Gaziden - İlan Önizleme",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
                return true;
            }
            catch (Exception)
            {
                btnPublish.Enabled = true;
                ShowValidation("İlan yayımlanırken beklenmeyen bir hata oluştu.");
                return false;
            }
        }

        private void BtnPrevious_Click(object sender, EventArgs e)
        {
            GoToPreviousStep();
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            GoToNextStep();
        }

        private async void BtnPublish_Click(object sender, EventArgs e)
        {
            if (_isPostgresMode)
            {
                await PublishDraftPostgresAsync(showConfirmationDialog: true);
                return;
            }

            PublishDraft(showConfirmationDialog: true);
        }

        private async Task<bool> PublishDraftPostgresAsync(bool showConfirmationDialog)
        {
            if (_isPublished || _isSubmitting)
            {
                return false;
            }

            SyncDraftFromInputs();
            if (!ValidateAllSteps())
            {
                return false;
            }

            _isSubmitting = true;
            btnPublish.Enabled = false;
            btnPrevious.Enabled = false;
            btnCancel.Enabled = false;
            UseWaitCursor = true;
            lblValidation.ForeColor = AppTheme.TextSecondary;
            lblValidation.Text = "İlan kaydediliyor...";

            CancellationTokenSource cts = ResetWizardCts();
            ListingMutationResult result;
            try
            {
                result = await _listingService.CreateListingAsync(_draft, cts.Token);
            }
            finally
            {
                _isSubmitting = false;
                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                    btnPrevious.Enabled = true;
                    btnCancel.Enabled = true;
                }
            }

            if (IsDisposed)
            {
                return false;
            }

            if (result.SessionInvalidated)
            {
                SessionInvalidated = true;
                _isCancellingConfirmed = true;
                MessageBox.Show(
                    this,
                    result.ErrorMessage ?? "Oturumunuz geçersiz hale geldi. Lütfen tekrar giriş yapın.",
                    "Gaziden — Oturum",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return false;
            }

            if (!result.IsSuccess)
            {
                btnPublish.Enabled = true;
                ShowValidation(result.ErrorMessage ?? "İlan oluşturulamadı.");
                return false;
            }

            PublishedListingId = result.CreatedListingId;
            _isPublished = true;

            if (showConfirmationDialog)
            {
                MessageBox.Show(
                    this,
                    string.Format(TrCulture, "İlanınız başarıyla yayımlandı (İlan No: #{0}).", result.CreatedListingId),
                    "Gaziden — İlan Yayımlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            DialogResult = DialogResult.OK;
            Close();
            return true;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        protected virtual bool HasUnsavedChanges()
        {
            return _isDirty || _draft.Photos.Count > 0;
        }

        protected virtual string GetCancelConfirmationMessage()
        {
            return "İlan oluşturma işlemini iptal etmek istediğinizden emin misiniz? Girdiğiniz bilgiler kaybolacaktır.";
        }

        private void CreateListingForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isPublished || _isCancellingConfirmed)
            {
                return;
            }

            if (!HasUnsavedChanges())
            {
                return;
            }

            DialogResult confirm = MessageBox.Show(
                GetCancelConfirmationMessage(),
                "Gaziden",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (confirm != DialogResult.Yes)
            {
                e.Cancel = true;
                return;
            }

            _isCancellingConfirmed = true;
        }

        private void CleanupWizardResources()
        {
            if (_wizardCts != null)
            {
                try
                {
                    if (!_wizardCts.IsCancellationRequested)
                    {
                        _wizardCts.Cancel();
                    }
                }
                catch (ObjectDisposedException)
                {
                }
                _wizardCts.Dispose();
                _wizardCts = null;
            }

            if (_isPostgresMode || !_isPublished)
            {
                _draft.DisposeAllPhotos();
            }

            _stepFontActive.Dispose();
            _stepFontRegular.Dispose();
        }

        private void PnlBrandIcon_Paint(object sender, PaintEventArgs e)
        {
            Rectangle iconRect = new Rectangle(2, (pnlBrandIcon.Height - 24) / 2, 30, 24);
            BrandVisualHelper.DrawMiniCarIcon(e.Graphics, iconRect, AppTheme.Dark);
        }

        private void CardPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p != null)
            {
                BrandVisualHelper.DrawRoundedCardBorder(e.Graphics, p.Size, AppTheme.CardBorder, 6, 1);
            }
        }

        private void BottomDivider_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p != null)
            {
                using (Pen pen = new Pen(AppTheme.Divider, 1f))
                {
                    e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
                }
            }
        }

        private void TopDivider_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p != null)
            {
                using (Pen pen = new Pen(AppTheme.Divider, 1f))
                {
                    e.Graphics.DrawLine(pen, 0, 0, p.Width, 0);
                }
            }
        }
    }
}
