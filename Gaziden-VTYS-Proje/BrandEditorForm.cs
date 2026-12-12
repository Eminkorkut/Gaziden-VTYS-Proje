using System;
using System.Globalization;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class BrandEditorForm : Form
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private readonly InMemoryVehicleCatalogStore _catalogStore;
        private readonly InMemoryUserStore _userStore;
        private readonly SessionContext _actingSession;
        private readonly int? _editingBrandId;

        public VehicleBrandModel SavedBrand { get; private set; }
        public bool LoadedSuccessfully { get; private set; }

        public BrandEditorForm()
            : this(null, null, null, null)
        {
        }

        public BrandEditorForm(
            InMemoryVehicleCatalogStore catalogStore,
            InMemoryUserStore userStore,
            SessionContext actingSession,
            int? editingBrandId = null)
        {
            _catalogStore = catalogStore;
            _userStore = userStore;
            _actingSession = actingSession;
            _editingBrandId = editingBrandId;

            InitializeComponent();
            ApplyTheme();
            InitializeFormState();
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Surface;
            pnlHeader.BackColor = AppTheme.Primary;
            lblTitle.ForeColor = AppTheme.Dark;
            lblBrandId.ForeColor = AppTheme.Dark;
            pnlFooter.BackColor = AppTheme.Background;
            lblValidation.ForeColor = AppTheme.Error;

            AppTheme.ApplyPrimaryButton(btnSave);
            btnCancel.BackColor = AppTheme.Surface;
            btnCancel.ForeColor = AppTheme.Dark;
            btnCancel.FlatAppearance.BorderColor = AppTheme.Border;
        }

        private void InitializeFormState()
        {
            if (!_editingBrandId.HasValue)
            {
                Text = "Gaziden - Yeni Marka Ekle";
                lblTitle.Text = "Yeni Marka Ekle";
                lblBrandId.Text = "Marka No: Sistem tarafından otomatik atanır";
                chkIsActive.Checked = true;
                chkIsActive.Visible = true;
                LoadedSuccessfully = true;
                return;
            }

            if (_catalogStore == null)
            {
                LoadedSuccessfully = false;
                return;
            }

            VehicleBrandModel existing = _catalogStore.GetBrandById(_editingBrandId.Value);
            if (existing == null)
            {
                LoadedSuccessfully = false;
                return;
            }

            Text = string.Format(TrCulture, "Gaziden - Marka Düzenle (#{0})", existing.Id);
            lblTitle.Text = "Marka Düzenle";
            lblBrandId.Text = string.Format(TrCulture, "Marka No: #{0}", existing.Id);
            txtBrandName.Text = existing.Name ?? string.Empty;
            chkIsActive.Checked = existing.IsActive;
            chkIsActive.Enabled = false;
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

            string err;
            if (!_editingBrandId.HasValue)
            {
                VehicleBrandModel created;
                if (!_catalogStore.CreateBrand(_actingSession, _userStore, txtBrandName.Text, chkIsActive.Checked, out created, out err))
                {
                    lblValidation.Text = err ?? "Marka oluşturulamadı.";
                    return false;
                }

                SavedBrand = created;
                DialogResult = DialogResult.OK;
                return true;
            }

            if (!_catalogStore.UpdateBrand(_actingSession, _userStore, _editingBrandId.Value, txtBrandName.Text, out err))
            {
                lblValidation.Text = err ?? "Marka güncellenemedi.";
                return false;
            }

            SavedBrand = _catalogStore.GetBrandById(_editingBrandId.Value);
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
