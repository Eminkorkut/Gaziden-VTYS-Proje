using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class VehicleModelEditorForm : Form
    {
        private sealed class BrandComboItem
        {
            public int Id;
            public string Name;
            public override string ToString() { return Name; }
        }

        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private readonly InMemoryVehicleCatalogStore _catalogStore;
        private readonly InMemoryUserStore _userStore;
        private readonly InMemoryListingStore _listingStore;
        private readonly SessionContext _actingSession;
        private readonly int? _editingModelId;
        private readonly int? _preselectedBrandId;

        public VehicleModelEntry SavedModel { get; private set; }
        public bool LoadedSuccessfully { get; private set; }

        public VehicleModelEditorForm()
            : this(null, null, null, null, null, null)
        {
        }

        public VehicleModelEditorForm(
            InMemoryVehicleCatalogStore catalogStore,
            InMemoryUserStore userStore,
            InMemoryListingStore listingStore,
            SessionContext actingSession,
            int? editingModelId = null,
            int? preselectedBrandId = null)
        {
            _catalogStore = catalogStore;
            _userStore = userStore;
            _listingStore = listingStore;
            _actingSession = actingSession;
            _editingModelId = editingModelId;
            _preselectedBrandId = preselectedBrandId;

            InitializeComponent();
            ApplyTheme();
            InitializeFormState();
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Surface;
            pnlHeader.BackColor = AppTheme.Primary;
            lblTitle.ForeColor = AppTheme.Dark;
            lblModelId.ForeColor = AppTheme.Dark;
            pnlFooter.BackColor = AppTheme.Background;
            lblValidation.ForeColor = AppTheme.Error;

            AppTheme.ApplyPrimaryButton(btnSave);
            btnCancel.BackColor = AppTheme.Surface;
            btnCancel.ForeColor = AppTheme.Dark;
            btnCancel.FlatAppearance.BorderColor = AppTheme.Border;
        }

        private void InitializeFormState()
        {
            if (_catalogStore == null)
            {
                LoadedSuccessfully = !_editingModelId.HasValue;
                return;
            }

            VehicleModelEntry existing = _editingModelId.HasValue
                ? _catalogStore.GetModelById(_editingModelId.Value)
                : null;

            if (_editingModelId.HasValue && existing == null)
            {
                LoadedSuccessfully = false;
                return;
            }

            cmbBrand.Items.Clear();
            List<VehicleBrandModel> brands = _catalogStore.GetAvailableBrands().ToList();
            if (existing != null && !brands.Any(b => b.Id == existing.BrandId))
            {
                VehicleBrandModel existingBrand = _catalogStore.GetBrandById(existing.BrandId);
                if (existingBrand != null)
                {
                    brands.Insert(0, existingBrand);
                }
            }

            foreach (VehicleBrandModel b in brands)
            {
                cmbBrand.Items.Add(new BrandComboItem { Id = b.Id, Name = b.Name });
            }

            int targetBrandId = existing != null
                ? existing.BrandId
                : (_preselectedBrandId.HasValue ? _preselectedBrandId.Value : 0);

            if (targetBrandId > 0)
            {
                for (int i = 0; i < cmbBrand.Items.Count; i++)
                {
                    if (((BrandComboItem)cmbBrand.Items[i]).Id == targetBrandId)
                    {
                        cmbBrand.SelectedIndex = i;
                        break;
                    }
                }
            }
            else if (cmbBrand.Items.Count > 0)
            {
                cmbBrand.SelectedIndex = 0;
            }

            if (existing == null)
            {
                Text = "Gaziden - Yeni Model Ekle";
                lblTitle.Text = "Yeni Model Ekle";
                lblModelId.Text = "Model No: Sistem tarafından otomatik atanır";
                chkIsActive.Checked = true;
                LoadedSuccessfully = true;
                return;
            }

            Text = string.Format(TrCulture, "Gaziden - Model Düzenle (#{0})", existing.Id);
            lblTitle.Text = "Model Düzenle";
            lblModelId.Text = string.Format(TrCulture, "Model No: #{0}", existing.Id);
            txtModelName.Text = existing.Name ?? string.Empty;
            chkIsActive.Checked = existing.IsActive;
            chkIsActive.Enabled = false;

            // Model mevcut ilanlarda kullanılıyorsa bağlı olduğu marka değiştirilemez
            bool hasListings = _listingStore != null && _listingStore.CountListingsByModelId(existing.Id) > 0;
            cmbBrand.Enabled = !hasListings;

            LoadedSuccessfully = true;
        }

        public bool SubmitSave()
        {
            lblValidation.Text = string.Empty;

            if (_catalogStore == null || _actingSession == null)
            {
                lblValidation.Text = "Katalog veri sağlayıcısı başlatılmadı.";
                return false;
            }

            BrandComboItem selectedBrand = cmbBrand.SelectedItem as BrandComboItem;
            if (selectedBrand == null)
            {
                lblValidation.Text = "Lütfen geçerli bir marka seçin.";
                return false;
            }

            string err;
            if (!_editingModelId.HasValue)
            {
                VehicleModelEntry created;
                if (!_catalogStore.CreateModel(_actingSession, _userStore, selectedBrand.Id, txtModelName.Text, chkIsActive.Checked, out created, out err))
                {
                    lblValidation.Text = err ?? "Model oluşturulamadı.";
                    return false;
                }

                SavedModel = created;
                DialogResult = DialogResult.OK;
                return true;
            }

            if (!_catalogStore.UpdateModel(_actingSession, _userStore, _editingModelId.Value, selectedBrand.Id, txtModelName.Text, _listingStore, out err))
            {
                lblValidation.Text = err ?? "Model güncellenemedi.";
                return false;
            }

            SavedModel = _catalogStore.GetModelById(_editingModelId.Value);
            DialogResult = DialogResult.OK;
            return true;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (SubmitSave())
            {
                Close();
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
