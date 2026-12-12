using System;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class CreateUserForm : Form
    {
        private readonly InMemoryUserStore _userStore;
        private readonly SessionContext _actingSession;

        public UserPreviewModel CreatedUser { get; private set; }

        public CreateUserForm()
            : this(null, null)
        {
        }

        public CreateUserForm(InMemoryUserStore userStore, SessionContext actingSession)
        {
            _userStore = userStore;
            _actingSession = actingSession;

            InitializeComponent();
            ApplyTheme();
            PopulateSelectors();
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Surface;
            pnlHeader.BackColor = AppTheme.Primary;
            lblTitle.ForeColor = AppTheme.Dark;
            lblDescription.ForeColor = AppTheme.Dark;
            pnlCard.BackColor = AppTheme.Surface;
            pnlFooter.BackColor = AppTheme.Background;

            lblValidation.ForeColor = AppTheme.Error;
            lblPreviewNotice.ForeColor = AppTheme.TextSecondary;
            AppTheme.ApplyPrimaryButton(btnSave);
            btnCancel.BackColor = AppTheme.Surface;
            btnCancel.ForeColor = AppTheme.Dark;
            btnCancel.FlatAppearance.BorderColor = AppTheme.Border;
        }

        private void PopulateSelectors()
        {
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Standart Kullanıcı");
            cmbRole.Items.Add("Yönetici");
            cmbRole.SelectedIndex = 0;

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Aktif");
            cmbStatus.Items.Add("Pasif");
            cmbStatus.SelectedIndex = 0;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            BrandVisualHelper.ApplyPlaceholder(txtFirstName, "Örn. Ahmet");
            BrandVisualHelper.ApplyPlaceholder(txtLastName, "Örn. Yılmaz");
            BrandVisualHelper.ApplyPlaceholder(txtEmail, "ornek@example.com");
            BrandVisualHelper.ApplyPlaceholder(txtPhone, "05XX XXX XX XX");
        }

        public bool SubmitCreate(bool skipAdminConfirmation = false)
        {
            lblValidation.Text = string.Empty;

            if (_userStore == null || _actingSession == null)
            {
                lblValidation.Text = "Kullanıcı veri sağlayıcısı başlatılmadı.";
                return false;
            }

            UserRole selectedRole = cmbRole.SelectedIndex == 1 ? UserRole.Admin : UserRole.User;
            UserStatus selectedStatus = cmbStatus.SelectedIndex == 1 ? UserStatus.Inactive : UserStatus.Active;

            if (selectedRole == UserRole.Admin && !skipAdminConfirmation)
            {
                DialogResult confirm = MessageBox.Show(
                    "Yeni kullanıcıyı Yönetici (Admin) rolüyle oluşturmak üzeresiniz. Devam etmek istiyor musunuz?",
                    "Gaziden - Yönetici Rolü Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (confirm != DialogResult.Yes)
                {
                    return false;
                }
            }

            UserPreviewModel created;
            string errorMessage;
            bool ok = _userStore.CreateUser(
                _actingSession,
                txtFirstName.Text,
                txtLastName.Text,
                txtEmail.Text,
                txtPhone.Text,
                selectedRole,
                selectedStatus,
                out created,
                out errorMessage);

            if (!ok)
            {
                lblValidation.Text = errorMessage ?? "Kullanıcı oluşturulamadı.";
                return false;
            }

            CreatedUser = created;
            DialogResult = DialogResult.OK;
            return true;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (SubmitCreate(false))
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
