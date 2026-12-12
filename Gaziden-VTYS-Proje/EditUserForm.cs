using System;
using System.Globalization;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class EditUserForm : Form
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private readonly InMemoryUserStore _userStore;
        private readonly SessionContext _actingSession;
        private readonly int _targetUserId;

        public bool LoadedSuccessfully { get; private set; }

        public EditUserForm()
            : this(null, null, 0)
        {
        }

        public EditUserForm(InMemoryUserStore userStore, SessionContext actingSession, int targetUserId)
        {
            _userStore = userStore;
            _actingSession = actingSession;
            _targetUserId = targetUserId;

            InitializeComponent();
            ApplyTheme();
            LoadUserDraft();
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Surface;
            pnlHeader.BackColor = AppTheme.Primary;
            lblTitle.ForeColor = AppTheme.Dark;
            lblDescription.ForeColor = AppTheme.Dark;
            pnlCard.BackColor = AppTheme.Surface;
            pnlFooter.BackColor = AppTheme.Background;

            txtUserId.BackColor = AppTheme.Background;
            txtCreatedAt.BackColor = AppTheme.Background;
            lblRoleNote.ForeColor = AppTheme.TextSecondary;
            lblValidation.ForeColor = AppTheme.Error;

            AppTheme.ApplyPrimaryButton(btnSave);
            btnCancel.BackColor = AppTheme.Surface;
            btnCancel.ForeColor = AppTheme.Dark;
            btnCancel.FlatAppearance.BorderColor = AppTheme.Border;
        }

        private void LoadUserDraft()
        {
            if (_userStore == null || _targetUserId <= 0)
            {
                LoadedSuccessfully = false;
                return;
            }

            UserPreviewModel user = _userStore.GetById(_targetUserId);
            if (user == null)
            {
                LoadedSuccessfully = false;
                return;
            }

            txtUserId.Text = "#" + user.Id.ToString(TrCulture);
            txtCreatedAt.Text = user.CreatedAt.ToString("dd.MM.yyyy", TrCulture);
            txtFirstName.Text = user.FirstName ?? string.Empty;
            txtLastName.Text = user.LastName ?? string.Empty;
            txtEmail.Text = user.Email ?? string.Empty;
            txtPhone.Text = user.Phone ?? string.Empty;
            LoadedSuccessfully = true;
        }

        public bool SubmitSave()
        {
            lblValidation.Text = string.Empty;

            if (_userStore == null || _actingSession == null || !LoadedSuccessfully)
            {
                lblValidation.Text = "Kullanıcı bilgisi yüklenemedi.";
                return false;
            }

            string errorMessage;
            bool ok = _userStore.UpdateUserByAdmin(
                _actingSession,
                _targetUserId,
                txtFirstName.Text,
                txtLastName.Text,
                txtEmail.Text,
                txtPhone.Text,
                out errorMessage);

            if (!ok)
            {
                lblValidation.Text = errorMessage ?? "Kullanıcı bilgileri güncellenemedi.";
                return false;
            }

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
