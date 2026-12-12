using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class EditListingForm : CreateListingForm
    {
        private sealed class EditSnapshot
        {
            public string Brand;
            public string Model;
            public string TrimLevel;
            public int ModelYear;
            public int Mileage;
            public string BodyType;
            public string Color;
            public string VehicleCondition;
            public string FuelType;
            public string Transmission;
            public int? EngineDisplacementCc;
            public int? EnginePowerHp;
            public string DriveType;
            public bool? HasHeavyDamageRecord;
            public bool? IsExchangeAvailable;
            public bool? HasWarranty;
            public string Title;
            public string Description;
            public decimal Price;
            public string City;
            public string District;
            public List<string> PhotoSignature;
            public int PhotoCount;
        }

        private readonly int _editingListingId;
        private readonly SessionContext _actingSession;
        private readonly InMemoryUserStore _adminUserStore;
        private ListingStatus _editingStatus = ListingStatus.Active;
        private EditSnapshot _originalSnapshot;
        private bool _isSaved;
        private bool _loadedSuccessfully;

        public bool LoadedSuccessfully
        {
            get { return _loadedSuccessfully; }
        }

        public bool WasSaved
        {
            get { return _isSaved; }
        }

        public EditListingForm()
            : base(null)
        {
            EditorMode = ListingEditorMode.Edit;
            InitializeEditComponents();
            ApplyEditModeChrome();
        }

        public EditListingForm(InMemoryListingStore listingStore, int listingId)
            : this(listingStore, null, null, listingId)
        {
        }

        public EditListingForm(InMemoryListingStore listingStore, InMemoryUserStore userStore, SessionContext actingSession, int listingId)
            : base(listingStore, userStore)
        {
            EditorMode = ListingEditorMode.Edit;
            _editingListingId = listingId;
            _adminUserStore = userStore;
            _actingSession = actingSession;

            InitializeEditComponents();
            ApplyEditModeChrome();

            if (listingStore != null && listingId > 0)
            {
                _loadedSuccessfully = LoadExistingListing(listingId);
            }
        }

        private void ApplyEditModeChrome()
        {
            // Üst panelde İlanlarıma Dön, İlanı Düzenle, İlan No ve Durum bilgilerini konumlandır
            tlpHeader.Controls.Remove(btnBackHome);
            tlpHeader.Controls.Remove(lblHeaderTitle);
            tlpHeader.Controls.Add(btnBackToListings, 0, 0);
            tlpHeader.Controls.Add(flpEditHeaderInfo, 1, 0);

            btnBackToListings.BackColor = AppTheme.Dark;
            btnBackToListings.ForeColor = AppTheme.Surface;
            btnBackToListings.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;
            btnBackToListings.FlatAppearance.MouseDownBackColor = AppTheme.DarkPressed;

            // Alt navigasyonda İlanı Yayımla yerine Değişiklikleri Kaydet butonunu ekle
            btnPublish.Visible = false;
            AppTheme.ApplyPrimaryButton(btnSaveChanges);
            flpNavButtons.Controls.Add(btnSaveChanges);
            flpNavButtons.Controls.SetChildIndex(btnSaveChanges, 0);

            // Adım 5 içine değişiklik özeti panelini ekle
            pnlPreviewDetails.Controls.Add(pnlChangeSummary);
            pnlPreviewDetails.Controls.SetChildIndex(pnlChangeSummary, 0);

            OnStepEntered(_currentStep);
        }

        protected override string GetStepTitle(int stepIndex)
        {
            if (stepIndex == 4)
            {
                return "5. Önizleme ve Değişiklikleri Kaydetme";
            }
            return base.GetStepTitle(stepIndex);
        }

        protected override void OnStepEntered(int stepIndex)
        {
            if (btnSaveChanges != null)
            {
                btnSaveChanges.Visible = stepIndex == 4;
            }

            if (btnPublish != null)
            {
                btnPublish.Visible = false;
            }

            if (stepIndex == 4)
            {
                RefreshChangeSummaryUI();
            }
        }

        private bool LoadExistingListing(int listingId)
        {
            string errorMessage;
            bool canEdit = (_actingSession != null && _actingSession.IsAdmin)
                ? _listingStore.CanEditByAdmin(listingId, _actingSession, _adminUserStore, out errorMessage)
                : _listingStore.CanEdit(listingId, _listingStore.CurrentUserId, out errorMessage);

            if (!canEdit)
            {
                ShowValidation(errorMessage ?? "İlan düzenlenemez.");
                return false;
            }

            ListingDetailModel detail = _listingStore.GetDetailById(listingId);
            if (detail == null || detail.Preview == null)
            {
                ShowValidation("Düzenlenecek ilan bulunamadı.");
                return false;
            }

            ListingPreviewModel preview = detail.Preview;
            _editingStatus = preview.Status;

            Text = string.Format(TrCulture, "Gaziden - İlanı Düzenle (#{0})", preview.Id);
            lblListingId.Text = string.Format(TrCulture, "İlan No: #{0}", preview.Id);
            lblListingStatus.Text = preview.Status.ToTurkishText();
            lblListingStatus.ForeColor = preview.Status == ListingStatus.Active ? AppTheme.Success : AppTheme.TextSecondary;

            _isInitializing = true;
            try
            {
                // Adım 1 - Araç bilgileri (bağımlı Marka -> Model sırasıyla; pasif mevcut kayıt korunur)
                SelectOrAddComboValue(cmbBrand, preview.Brand);
                PopulateComboWithPrompt(cmbModel, GetAvailableModelNames(preview.Brand));
                SelectOrAddComboValue(cmbModel, preview.Model);
                txtTrimLevel.Text = detail.TrimLevel ?? string.Empty;

                if (preview.ModelYear < nudModelYear.Minimum)
                {
                    nudModelYear.Minimum = preview.ModelYear;
                }
                if (preview.ModelYear > nudModelYear.Maximum)
                {
                    nudModelYear.Maximum = preview.ModelYear;
                }
                nudModelYear.Value = preview.ModelYear;

                nudMileage.Value = Math.Max(nudMileage.Minimum, Math.Min(nudMileage.Maximum, preview.Mileage));
                SelectOrAddComboValue(cmbBodyType, detail.BodyType);
                SelectOrAddComboValue(cmbColor, detail.Color);
                SelectOrAddComboValue(cmbVehicleCondition, detail.VehicleCondition);

                // Adım 2 - Teknik özellikler
                SelectOrAddComboValue(cmbFuelType, preview.FuelType);
                SelectOrAddComboValue(cmbTransmission, preview.Transmission);

                bool isElectric = string.Equals(preview.FuelType, "Elektrik", StringComparison.OrdinalIgnoreCase);
                nudEngineDisplacement.Enabled = !isElectric;
                nudEngineDisplacement.Value = (!isElectric && detail.EngineDisplacementCc.HasValue)
                    ? Math.Max(nudEngineDisplacement.Minimum, Math.Min(nudEngineDisplacement.Maximum, detail.EngineDisplacementCc.Value))
                    : 0;

                nudEnginePower.Value = detail.EnginePowerHp.HasValue
                    ? Math.Max(nudEnginePower.Minimum, Math.Min(nudEnginePower.Maximum, detail.EnginePowerHp.Value))
                    : 0;

                SelectOrAddComboValue(cmbDriveType, string.IsNullOrWhiteSpace(detail.DriveType) ? "Belirtilmemiş" : detail.DriveType);
                SelectOrAddComboValue(cmbHeavyDamage, FormatNullableBoolOption(detail.HasHeavyDamageRecord));
                SelectOrAddComboValue(cmbExchange, FormatNullableBoolOption(detail.IsExchangeAvailable));
                SelectOrAddComboValue(cmbWarranty, FormatNullableBoolOption(detail.HasWarranty));

                // Adım 3 - İlan bilgileri (bağımlı Şehir -> İlçe sırasıyla)
                txtListingTitle.Text = preview.Title ?? string.Empty;
                txtDescription.Text = detail.Description ?? string.Empty;
                nudPrice.Value = Math.Max(nudPrice.Minimum, Math.Min(nudPrice.Maximum, preview.Price));

                SelectOrAddComboValue(cmbCity, preview.City);
                PopulateComboWithPrompt(cmbDistrict, MockVehicleCatalog.GetDistrictsByCity(preview.City));
                SelectOrAddComboValue(cmbDistrict, detail.District);

                // Adım 4 - Mevcut fotoğrafları taslağa bağımsız kopya olarak yükle
                _draft.DisposeAllPhotos();
                if (detail.GalleryImages != null)
                {
                    for (int i = 0; i < detail.GalleryImages.Count; i++)
                    {
                        ListingGalleryImageModel img = detail.GalleryImages[i];
                        Bitmap thumb = CreateExistingPhotoThumbnail(img, preview.Brand, preview.Model, preview.Id);

                        _draft.Photos.Add(new ListingDraftPhotoItem
                        {
                            IsExisting = true,
                            PerspectiveKey = img.PerspectiveKey,
                            FileName = string.IsNullOrWhiteSpace(img.Caption) ? "Görsel " + (i + 1).ToString(TrCulture) : img.Caption,
                            SourcePath = "existing://" + i.ToString(TrCulture) + "/" + (img.PerspectiveKey ?? "local") + "/" + (img.Caption ?? string.Empty),
                            ExistingImageRef = img.LocalImage,
                            ThumbnailImage = thumb,
                            IsCover = i == 0
                        });
                    }
                }

                UpdateCharacterCounters();
                RefreshPhotoGalleryUI();
                SyncDraftFromInputs();

                for (int s = 0; s < 4; s++)
                {
                    _completedSteps[s] = true;
                }

                _originalSnapshot = CaptureSnapshot();
                _isDirty = false;
            }
            finally
            {
                _isInitializing = false;
            }

            GoToStep(0);
            return true;
        }

        private static Bitmap CreateExistingPhotoThumbnail(ListingGalleryImageModel img, string brand, string model, int seed)
        {
            if (img.LocalImage != null)
            {
                return CreateResizedBitmap(img.LocalImage, MaxThumbWidth, MaxThumbHeight);
            }

            Bitmap bmp = new Bitmap(MaxThumbWidth, MaxThumbHeight);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                BrandVisualHelper.DrawGalleryVehiclePerspective(
                    g,
                    bmp.Size,
                    brand,
                    model,
                    img.PerspectiveKey,
                    img.Caption,
                    seed,
                    isThumbnail: true);
            }
            return bmp;
        }

        private static void SelectOrAddComboValue(ComboBox combo, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                if (combo.Items.Count > 0)
                {
                    combo.SelectedIndex = 0;
                }
                return;
            }

            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (string.Equals(combo.Items[i] as string, value, StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }

            combo.Items.Add(value);
            combo.SelectedIndex = combo.Items.Count - 1;
        }

        private static string FormatNullableBoolOption(bool? value)
        {
            if (!value.HasValue)
            {
                return "Belirtilmemiş";
            }
            return value.Value ? "Evet" : "Hayır";
        }

        private EditSnapshot CaptureSnapshot()
        {
            SyncDraftFromInputs();

            ListingDraftPhotoItem cover = _draft.GetCoverPhoto();
            List<string> signature = new List<string>();
            if (cover != null)
            {
                signature.Add("COVER:" + cover.IdentityKey);
            }
            foreach (ListingDraftPhotoItem item in _draft.Photos)
            {
                if (item != cover)
                {
                    signature.Add("IMG:" + item.IdentityKey);
                }
            }

            return new EditSnapshot
            {
                Brand = _draft.Brand ?? string.Empty,
                Model = _draft.Model ?? string.Empty,
                TrimLevel = _draft.TrimLevel ?? string.Empty,
                ModelYear = _draft.ModelYear,
                Mileage = _draft.Mileage,
                BodyType = _draft.BodyType ?? string.Empty,
                Color = _draft.Color ?? string.Empty,
                VehicleCondition = _draft.VehicleCondition ?? string.Empty,
                FuelType = _draft.FuelType ?? string.Empty,
                Transmission = _draft.Transmission ?? string.Empty,
                EngineDisplacementCc = _draft.EngineDisplacementCc,
                EnginePowerHp = _draft.EnginePowerHp,
                DriveType = _draft.DriveType ?? string.Empty,
                HasHeavyDamageRecord = _draft.HasHeavyDamageRecord,
                IsExchangeAvailable = _draft.IsExchangeAvailable,
                HasWarranty = _draft.HasWarranty,
                Title = _draft.Title ?? string.Empty,
                Description = _draft.Description ?? string.Empty,
                Price = _draft.Price,
                City = _draft.City ?? string.Empty,
                District = _draft.District ?? string.Empty,
                PhotoSignature = signature,
                PhotoCount = _draft.Photos.Count
            };
        }

        public List<string> ComputeChanges()
        {
            List<string> changes = new List<string>();
            if (_originalSnapshot == null)
            {
                return changes;
            }

            EditSnapshot current = CaptureSnapshot();

            if (!string.Equals(_originalSnapshot.Brand, current.Brand, StringComparison.Ordinal) ||
                !string.Equals(_originalSnapshot.Model, current.Model, StringComparison.Ordinal))
            {
                changes.Add(string.Format(TrCulture, "• Marka / Model: {0} {1} → {2} {3}", _originalSnapshot.Brand, _originalSnapshot.Model, current.Brand, current.Model));
            }

            if (!string.Equals(_originalSnapshot.TrimLevel, current.TrimLevel, StringComparison.Ordinal))
            {
                changes.Add(string.Format(TrCulture, "• Seri / Paket: {0} → {1}", DisplayOrNone(_originalSnapshot.TrimLevel), DisplayOrNone(current.TrimLevel)));
            }

            if (_originalSnapshot.ModelYear != current.ModelYear)
            {
                changes.Add(string.Format(TrCulture, "• Model Yılı: {0} → {1}", _originalSnapshot.ModelYear, current.ModelYear));
            }

            if (_originalSnapshot.Mileage != current.Mileage)
            {
                changes.Add(string.Format(TrCulture, "• Kilometre: {0:N0} km → {1:N0} km", _originalSnapshot.Mileage, current.Mileage));
            }

            if (!string.Equals(_originalSnapshot.BodyType, current.BodyType, StringComparison.Ordinal))
            {
                changes.Add(string.Format(TrCulture, "• Kasa Tipi: {0} → {1}", _originalSnapshot.BodyType, current.BodyType));
            }

            if (!string.Equals(_originalSnapshot.Color, current.Color, StringComparison.Ordinal))
            {
                changes.Add(string.Format(TrCulture, "• Renk: {0} → {1}", _originalSnapshot.Color, current.Color));
            }

            if (!string.Equals(_originalSnapshot.VehicleCondition, current.VehicleCondition, StringComparison.Ordinal))
            {
                changes.Add(string.Format(TrCulture, "• Araç Durumu: {0} → {1}", _originalSnapshot.VehicleCondition, current.VehicleCondition));
            }

            if (!string.Equals(_originalSnapshot.FuelType, current.FuelType, StringComparison.Ordinal))
            {
                changes.Add(string.Format(TrCulture, "• Yakıt Tipi: {0} → {1}", _originalSnapshot.FuelType, current.FuelType));
            }

            if (!string.Equals(_originalSnapshot.Transmission, current.Transmission, StringComparison.Ordinal))
            {
                changes.Add(string.Format(TrCulture, "• Vites Tipi: {0} → {1}", _originalSnapshot.Transmission, current.Transmission));
            }

            if (_originalSnapshot.EngineDisplacementCc != current.EngineDisplacementCc)
            {
                changes.Add(string.Format(TrCulture, "• Motor Hacmi: {0} → {1}", FormatOptInt(_originalSnapshot.EngineDisplacementCc, "cc"), FormatOptInt(current.EngineDisplacementCc, "cc")));
            }

            if (_originalSnapshot.EnginePowerHp != current.EnginePowerHp)
            {
                changes.Add(string.Format(TrCulture, "• Motor Gücü: {0} → {1}", FormatOptInt(_originalSnapshot.EnginePowerHp, "HP"), FormatOptInt(current.EnginePowerHp, "HP")));
            }

            if (!string.Equals(_originalSnapshot.DriveType, current.DriveType, StringComparison.Ordinal))
            {
                changes.Add(string.Format(TrCulture, "• Çekiş Tipi: {0} → {1}", _originalSnapshot.DriveType, current.DriveType));
            }

            if (_originalSnapshot.HasHeavyDamageRecord != current.HasHeavyDamageRecord ||
                _originalSnapshot.IsExchangeAvailable != current.IsExchangeAvailable ||
                _originalSnapshot.HasWarranty != current.HasWarranty)
            {
                changes.Add("• Hasar / Takas / Garanti bilgileri güncellendi");
            }

            if (!string.Equals(_originalSnapshot.Title, current.Title, StringComparison.Ordinal))
            {
                changes.Add("• İlan başlığı güncellendi");
            }

            if (!string.Equals(_originalSnapshot.Description, current.Description, StringComparison.Ordinal))
            {
                changes.Add("• İlan açıklaması güncellendi");
            }

            if (_originalSnapshot.Price != current.Price)
            {
                changes.Add(string.Format(TrCulture, "• Fiyat: {0:N0} TL → {1:N0} TL", _originalSnapshot.Price, current.Price));
            }

            if (!string.Equals(_originalSnapshot.City, current.City, StringComparison.Ordinal) ||
                !string.Equals(_originalSnapshot.District, current.District, StringComparison.Ordinal))
            {
                changes.Add(string.Format(TrCulture, "• Konum: {0} / {1} → {2} / {3}", _originalSnapshot.City, _originalSnapshot.District, current.City, current.District));
            }

            if (!_originalSnapshot.PhotoSignature.SequenceEqual(current.PhotoSignature))
            {
                if (_originalSnapshot.PhotoCount != current.PhotoCount)
                {
                    changes.Add(string.Format(TrCulture, "• Fotoğraf sayısı: {0} → {1}", _originalSnapshot.PhotoCount, current.PhotoCount));
                }
                else
                {
                    changes.Add("• Fotoğraf sıralaması veya kapak fotoğrafı güncellendi");
                }
            }

            return changes;
        }

        private static string DisplayOrNone(string val)
        {
            return string.IsNullOrWhiteSpace(val) ? "Belirtilmemiş" : val;
        }

        private static string FormatOptInt(int? val, string unit)
        {
            return val.HasValue ? string.Format(TrCulture, "{0:N0} {1}", val.Value, unit) : "Belirtilmemiş";
        }

        private void RefreshChangeSummaryUI()
        {
            List<string> changes = ComputeChanges();
            if (changes.Count == 0)
            {
                lblChangeSummaryBody.ForeColor = AppTheme.TextSecondary;
                lblChangeSummaryBody.Text = "Henüz bir değişiklik yapılmadı.";
            }
            else
            {
                lblChangeSummaryBody.ForeColor = AppTheme.Dark;
                lblChangeSummaryBody.Text = string.Join("\r\n", changes);
            }
        }

        protected override void PopulatePreviewStep()
        {
            base.PopulatePreviewStep();

            // Mevcut ilan durumunu özet tablosuna ekle
            int row = tlpPreviewSummary.RowCount;
            tlpPreviewSummary.RowCount = row + 1;
            tlpPreviewSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label lblK = new Label();
            lblK.Text = "Mevcut İlan Durumu";
            lblK.AutoSize = true;
            lblK.Dock = DockStyle.Fill;
            lblK.Font = new Font(AppTheme.FontFamily, 8.75F);
            lblK.ForeColor = AppTheme.TextSecondary;
            lblK.Padding = new Padding(0, 4, 8, 4);

            Label lblV = new Label();
            lblV.Text = _editingStatus.ToTurkishText();
            lblV.AutoSize = true;
            lblV.Dock = DockStyle.Fill;
            lblV.Font = new Font(AppTheme.FontFamilySemibold, 8.75F, FontStyle.Bold);
            lblV.ForeColor = _editingStatus == ListingStatus.Active ? AppTheme.Success : AppTheme.TextSecondary;
            lblV.Padding = new Padding(4, 4, 0, 4);

            tlpPreviewSummary.Controls.Add(lblK, 0, row);
            tlpPreviewSummary.Controls.Add(lblV, 1, row);

            RefreshChangeSummaryUI();
        }

        protected override bool HasUnsavedChanges()
        {
            if (_isSaved || _originalSnapshot == null)
            {
                return false;
            }
            return ComputeChanges().Count > 0;
        }

        protected override string GetCancelConfirmationMessage()
        {
            return "Kaydedilmemiş değişiklikleriniz bulunuyor. Düzenleme ekranından ayrılmak istediğinizden emin misiniz?";
        }

        public bool SaveChanges(bool showConfirmationDialog = true)
        {
            if (_isSaved)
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

            List<string> changes = ComputeChanges();
            if (changes.Count == 0)
            {
                lblValidation.ForeColor = AppTheme.Dark;
                lblValidation.Text = "Herhangi bir değişiklik yapılmadı.";
                if (showConfirmationDialog)
                {
                    MessageBox.Show(
                        "İlan üzerinde herhangi bir değişiklik yapılmadı.",
                        "Gaziden",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                return false;
            }

            btnSaveChanges.Enabled = false;
            string errorMessage;
            bool updated;
            if (_actingSession != null && _actingSession.IsAdmin)
            {
                updated = _listingStore.UpdateListingByAdmin(
                    _editingListingId,
                    _actingSession,
                    _adminUserStore,
                    _draft,
                    out errorMessage);
            }
            else
            {
                updated = _listingStore.UpdateListing(
                    _editingListingId,
                    _listingStore.CurrentUserId,
                    _draft,
                    out errorMessage);
            }

            if (!updated)
            {
                btnSaveChanges.Enabled = true;
                ShowValidation(errorMessage ?? "İlan güncellenemedi.");
                return false;
            }

            _isSaved = true;
            _isPublished = true;

            if (showConfirmationDialog)
            {
                MessageBox.Show(
                    "İlan değişiklikleri mevcut önizleme oturumunda kaydedildi. Kalıcı veri tabanı kaydı henüz etkin değildir.",
                    "Gaziden - İlan Düzenleme",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            DialogResult = DialogResult.OK;
            Close();
            return true;
        }

        private void BtnSaveChanges_Click(object sender, EventArgs e)
        {
            SaveChanges(showConfirmationDialog: true);
        }

        private void BtnBackToListings_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void InitializeComponent()
        {
            this.pnlHeader.SuspendLayout();
            this.pnlSteps.SuspendLayout();
            this.pnlRightHost.SuspendLayout();
            this.pnlStepHeader.SuspendLayout();
            this.pnlNavigation.SuspendLayout();
            this.pnlStepContent.SuspendLayout();
            this.pnlStep1Vehicle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudModelYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMileage)).BeginInit();
            this.pnlStep2Specs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEngineDisplacement)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEnginePower)).BeginInit();
            this.pnlStep3Listing.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).BeginInit();
            this.pnlStep4Photos.SuspendLayout();
            this.pnlPhotoToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCoverPreview)).BeginInit();
            this.pnlStep5Preview.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnStep1
            // 
            this.btnStep1.FlatAppearance.BorderSize = 0;
            // 
            // btnStep2
            // 
            this.btnStep2.FlatAppearance.BorderSize = 0;
            // 
            // btnStep3
            // 
            this.btnStep3.FlatAppearance.BorderSize = 0;
            // 
            // btnStep4
            // 
            this.btnStep4.FlatAppearance.BorderSize = 0;
            // 
            // btnStep5
            // 
            this.btnStep5.FlatAppearance.BorderSize = 0;
            // 
            // lblValidation
            // 
            this.lblValidation.Size = new System.Drawing.Size(486, 44);
            // 
            // pnlStep1Vehicle
            // 
            this.pnlStep1Vehicle.Size = new System.Drawing.Size(975, 344);
            // 
            // cmbCategory
            // 
            this.cmbCategory.Size = new System.Drawing.Size(447, 25);
            // 
            // cmbBrand
            // 
            this.cmbBrand.Size = new System.Drawing.Size(448, 25);
            // 
            // cmbModel
            // 
            this.cmbModel.Size = new System.Drawing.Size(447, 25);
            // 
            // txtTrimLevel
            // 
            this.txtTrimLevel.Size = new System.Drawing.Size(448, 25);
            // 
            // nudModelYear
            // 
            this.nudModelYear.Size = new System.Drawing.Size(447, 25);
            // 
            // nudMileage
            // 
            this.nudMileage.Size = new System.Drawing.Size(448, 25);
            // 
            // cmbBodyType
            // 
            this.cmbBodyType.Size = new System.Drawing.Size(447, 25);
            // 
            // cmbColor
            // 
            this.cmbColor.Size = new System.Drawing.Size(448, 25);
            // 
            // cmbVehicleCondition
            // 
            this.cmbVehicleCondition.Size = new System.Drawing.Size(447, 25);
            // 
            // pnlStep2Specs
            // 
            this.pnlStep2Specs.Location = new System.Drawing.Point(24, 364);
            this.pnlStep2Specs.Size = new System.Drawing.Size(975, 307);
            // 
            // cmbFuelType
            // 
            this.cmbFuelType.Size = new System.Drawing.Size(447, 25);
            // 
            // cmbTransmission
            // 
            this.cmbTransmission.Size = new System.Drawing.Size(448, 25);
            // 
            // nudEngineDisplacement
            // 
            this.nudEngineDisplacement.Size = new System.Drawing.Size(447, 25);
            // 
            // nudEnginePower
            // 
            this.nudEnginePower.Size = new System.Drawing.Size(448, 25);
            // 
            // cmbDriveType
            // 
            this.cmbDriveType.Size = new System.Drawing.Size(447, 25);
            // 
            // cmbHeavyDamage
            // 
            this.cmbHeavyDamage.Size = new System.Drawing.Size(448, 25);
            // 
            // cmbExchange
            // 
            this.cmbExchange.Size = new System.Drawing.Size(447, 25);
            // 
            // cmbWarranty
            // 
            this.cmbWarranty.Size = new System.Drawing.Size(448, 25);
            // 
            // lblEngineNote
            // 
            this.lblEngineNote.Location = new System.Drawing.Point(24, 260);
            // 
            // pnlStep3Listing
            // 
            this.pnlStep3Listing.Location = new System.Drawing.Point(24, 671);
            this.pnlStep3Listing.Size = new System.Drawing.Size(975, 411);
            // 
            // txtListingTitle
            // 
            this.txtListingTitle.Size = new System.Drawing.Size(911, 25);
            // 
            // lblTitleCount
            // 
            this.lblTitleCount.Location = new System.Drawing.Point(870, 0);
            // 
            // txtDescription
            // 
            this.txtDescription.Size = new System.Drawing.Size(911, 150);
            // 
            // lblDescriptionCount
            // 
            this.lblDescriptionCount.Location = new System.Drawing.Point(864, 0);
            // 
            // nudPrice
            // 
            this.nudPrice.Size = new System.Drawing.Size(447, 25);
            // 
            // cmbCity
            // 
            this.cmbCity.Size = new System.Drawing.Size(447, 25);
            // 
            // cmbDistrict
            // 
            this.cmbDistrict.Size = new System.Drawing.Size(448, 25);
            // 
            // pnlStep4Photos
            // 
            this.pnlStep4Photos.Location = new System.Drawing.Point(24, 1082);
            this.pnlStep4Photos.Size = new System.Drawing.Size(975, 505);
            // 
            // pnlPhotoToolbar
            // 
            this.pnlPhotoToolbar.Size = new System.Drawing.Size(927, 44);
            this.pnlPhotoToolbar.Controls.SetChildIndex(this.btnAddPhotos, 0);
            this.pnlPhotoToolbar.Controls.SetChildIndex(this.lblPhotoCount, 0);
            // 
            // btnAddPhotos
            // 
            this.btnAddPhotos.FlatAppearance.BorderSize = 0;
            this.btnAddPhotos.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(184)))), ((int)(((byte)(0)))));
            this.btnAddPhotos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(202)))), ((int)(((byte)(0)))));
            // 
            // lblPhotoCount
            // 
            this.lblPhotoCount.Location = new System.Drawing.Point(747, 0);
            // 
            // pnlStep5Preview
            // 
            this.pnlStep5Preview.Location = new System.Drawing.Point(24, 1587);
            this.pnlStep5Preview.Size = new System.Drawing.Size(975, 394);
            // 
            // txtPreviewDescription
            // 
            this.txtPreviewDescription.Size = new System.Drawing.Size(627, 120);
            // 
            // EditListingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.ClientSize = new System.Drawing.Size(1280, 850);
            this.Name = "EditListingForm";
            this.pnlHeader.ResumeLayout(false);
            this.pnlSteps.ResumeLayout(false);
            this.pnlRightHost.ResumeLayout(false);
            this.pnlStepHeader.ResumeLayout(false);
            this.pnlNavigation.ResumeLayout(false);
            this.pnlNavigation.PerformLayout();
            this.pnlStepContent.ResumeLayout(false);
            this.pnlStepContent.PerformLayout();
            this.pnlStep1Vehicle.ResumeLayout(false);
            this.pnlStep1Vehicle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudModelYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMileage)).EndInit();
            this.pnlStep2Specs.ResumeLayout(false);
            this.pnlStep2Specs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEngineDisplacement)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEnginePower)).EndInit();
            this.pnlStep3Listing.ResumeLayout(false);
            this.pnlStep3Listing.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).EndInit();
            this.pnlStep4Photos.ResumeLayout(false);
            this.pnlStep4Photos.PerformLayout();
            this.pnlPhotoToolbar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCoverPreview)).EndInit();
            this.pnlStep5Preview.ResumeLayout(false);
            this.pnlStep5Preview.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
