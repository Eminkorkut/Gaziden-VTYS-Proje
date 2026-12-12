using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class UserDetailForm : Form
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        public bool LoadedSuccessfully { get; private set; }

        public UserDetailForm()
            : this(null, 0)
        {
        }

        public UserDetailForm(PreviewAppContext appContext, int userId)
        {
            InitializeComponent();
            ApplyTheme();

            if (appContext != null && userId > 0)
            {
                LoadDetails(appContext, userId);
            }
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Background;
            pnlHeader.BackColor = AppTheme.Primary;
            lblTitle.ForeColor = AppTheme.Dark;
            lblSubtitle.ForeColor = AppTheme.Dark;
            btnClose.BackColor = AppTheme.Dark;
            btnClose.ForeColor = AppTheme.Surface;
            btnClose.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;
            pnlBody.BackColor = AppTheme.Background;
            pnlPersonalCard.BackColor = AppTheme.Surface;
            pnlListingsCard.BackColor = AppTheme.Surface;
        }

        private void LoadDetails(PreviewAppContext appContext, int userId)
        {
            UserPreviewModel user = appContext.UserStore.GetById(userId);
            if (user == null)
            {
                LoadedSuccessfully = false;
                return;
            }

            Text = string.Format(TrCulture, "Gaziden - Kullanıcı Detayı (#{0})", user.Id);
            lblTitle.Text = user.FullName;
            lblSubtitle.Text = string.Format(TrCulture, "#{0} • {1} • {2}", user.Id, user.Role.ToTurkishText(), user.Status.ToTurkishText());

            tlpPersonal.Controls.Clear();
            AddPersonalPair(0, 0, "Kullanıcı No:", "#" + user.Id.ToString(TrCulture));
            AddPersonalPair(2, 0, "Ad Soyad:", user.FullName);
            AddPersonalPair(0, 1, "E-posta:", user.Email ?? "Belirtilmemiş");
            AddPersonalPair(2, 1, "Telefon:", user.Phone ?? "Belirtilmemiş");
            AddPersonalPair(0, 2, "Rol:", user.Role.ToTurkishText());
            AddPersonalPair(2, 2, "Hesap Durumu:", user.Status.ToTurkishText());
            AddPersonalPair(0, 3, "Üyelik Tarihi:", user.CreatedAt.ToString("dd.MM.yyyy", TrCulture));
            AddPersonalPair(2, 3, "Son Güncelleme:", user.UpdatedAt.HasValue ? user.UpdatedAt.Value.ToString("dd.MM.yyyy HH:mm", TrCulture) : "Güncellenmedi");

            IReadOnlyList<ListingPreviewModel> listings = appContext.ListingStore.GetByOwnerId(userId);
            int total = listings.Count;
            int active = listings.Count(x => x.Status == ListingStatus.Active);
            int inactive = listings.Count(x => x.Status == ListingStatus.Inactive);
            int sold = listings.Count(x => x.Status == ListingStatus.Sold);
            int favorites = appContext.FavoriteStore.GetFavoritesByUserId(userId).Count;

            tlpStats.Controls.Clear();
            AddMiniStatCard(0, "Toplam İlan", total, AppTheme.TextPrimary);
            AddMiniStatCard(1, "Aktif İlan", active, AppTheme.Success);
            AddMiniStatCard(2, "Pasif İlan", inactive, AppTheme.TextSecondary);
            AddMiniStatCard(3, "Satılan İlan", sold, AppTheme.Dark);
            AddMiniStatCard(4, "Favori Sayısı", favorites, AppTheme.Error);

            dgvUserListings.Rows.Clear();
            if (listings.Count == 0)
            {
                dgvUserListings.Visible = false;
                lblEmptyListings.Visible = true;
            }
            else
            {
                lblEmptyListings.Visible = false;
                dgvUserListings.Visible = true;

                foreach (ListingPreviewModel item in listings.OrderByDescending(x => x.ListingDate).ThenByDescending(x => x.Id))
                {
                    dgvUserListings.Rows.Add(
                        "#" + item.Id.ToString(TrCulture),
                        item.Title ?? string.Empty,
                        string.Format(TrCulture, "{0} {1}", item.Brand, item.Model).Trim(),
                        string.Format(TrCulture, "{0:N0} TL", item.Price),
                        item.ListingDate.ToString("dd.MM.yyyy", TrCulture),
                        item.Status.ToTurkishText());
                }

                dgvUserListings.ClearSelection();
            }

            LoadedSuccessfully = true;
        }

        private void AddPersonalPair(int col, int row, string caption, string value)
        {
            Label lblCap = new Label();
            lblCap.Dock = DockStyle.Fill;
            lblCap.Font = new Font(AppTheme.FontFamilySemibold, 9F, FontStyle.Bold);
            lblCap.ForeColor = AppTheme.TextSecondary;
            lblCap.Text = caption;
            lblCap.TextAlign = ContentAlignment.MiddleLeft;

            Label lblVal = new Label();
            lblVal.AutoEllipsis = true;
            lblVal.Dock = DockStyle.Fill;
            lblVal.Font = new Font(AppTheme.FontFamily, 9.25F, FontStyle.Regular);
            lblVal.ForeColor = AppTheme.TextPrimary;
            lblVal.Text = value;
            lblVal.TextAlign = ContentAlignment.MiddleLeft;

            tlpPersonal.Controls.Add(lblCap, col, row);
            tlpPersonal.Controls.Add(lblVal, col + 1, row);
        }

        private void AddMiniStatCard(int col, string caption, int value, Color valueColor)
        {
            Panel card = new Panel();
            card.BackColor = AppTheme.Surface;
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(col == 0 ? 0 : 6, 0, col == 4 ? 0 : 6, 0);
            card.Paint += (s, e) => BrandVisualHelper.DrawRoundedCardBorder(e.Graphics, card.Size, AppTheme.CardBorder, 6, 1);

            Label lblCap = new Label();
            lblCap.AutoSize = true;
            lblCap.Font = new Font(AppTheme.FontFamily, 8.25F);
            lblCap.ForeColor = AppTheme.TextSecondary;
            lblCap.Location = new Point(12, 8);
            lblCap.Text = caption;

            Label lblVal = new Label();
            lblVal.AutoSize = true;
            lblVal.Font = new Font(AppTheme.FontFamily, 15F, FontStyle.Bold);
            lblVal.ForeColor = valueColor;
            lblVal.Location = new Point(10, 28);
            lblVal.Text = value.ToString("N0", TrCulture);

            card.Controls.Add(lblCap);
            card.Controls.Add(lblVal);
            tlpStats.Controls.Add(card, col, 0);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
