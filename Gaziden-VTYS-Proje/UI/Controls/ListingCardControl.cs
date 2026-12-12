using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje.UI.Controls
{
    public partial class ListingCardControl : UserControl
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private ListingPreviewModel _listing;
        private bool _isHovered;

        public event EventHandler<int> ListingClicked;
        public event EventHandler<int> FavoriteToggled;

        public int ListingId
        {
            get { return _listing != null ? _listing.Id : 0; }
        }

        public ListingCardControl()
        {
            InitializeComponent();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(this);
            BrandVisualHelper.EnableDoubleBuffering(picVehicle);
            BrandVisualHelper.EnableDoubleBuffering(pnlBody);

            WireInteractiveControls(this);
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Surface;
            pnlImageHost.BackColor = AppTheme.Dark;
            picVehicle.BackColor = AppTheme.Dark;
            pnlBody.BackColor = AppTheme.Surface;
            lblVehicleName.ForeColor = AppTheme.TextSecondary;
            lblListingTitle.ForeColor = AppTheme.TextPrimary;
            lblPrice.ForeColor = AppTheme.Dark;
            lblModelYear.ForeColor = AppTheme.TextSecondary;
            lblMileage.ForeColor = AppTheme.TextSecondary;
            lblFuelType.ForeColor = AppTheme.TextSecondary;
            lblTransmission.ForeColor = AppTheme.TextSecondary;
            pnlFooterDivider.BackColor = AppTheme.Divider;
            lblCity.ForeColor = AppTheme.Dark;
            lblListingDate.ForeColor = AppTheme.TextSecondary;
            btnFavorite.BackColor = AppTheme.Surface;
        }

        public void BindListing(ListingPreviewModel listing)
        {
            _listing = listing;
            if (_listing == null)
            {
                return;
            }

            lblVehicleName.Text = string.Format(TrCulture, "{0} {1}", _listing.Brand, _listing.Model);
            lblListingTitle.Text = _listing.Title;
            lblPrice.Text = string.Format(TrCulture, "{0:N0} TL", _listing.Price);
            lblModelYear.Text = _listing.ModelYear.ToString(TrCulture);
            lblMileage.Text = string.Format(TrCulture, "{0:N0} km", _listing.Mileage);
            lblFuelType.Text = _listing.FuelType;
            lblTransmission.Text = _listing.Transmission;
            lblCity.Text = _listing.City;
            lblListingDate.Text = _listing.ListingDate.ToString("dd.MM.yyyy", TrCulture);

            picVehicle.Invalidate();
            btnFavorite.Invalidate();
        }

        public void RefreshFavoriteVisual()
        {
            btnFavorite.Invalidate();
        }

        private void WireInteractiveControls(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                if (child == btnFavorite)
                {
                    continue;
                }

                child.Click += CardArea_Click;
                child.MouseEnter += CardArea_MouseEnter;
                child.MouseLeave += CardArea_MouseLeave;

                if (child.HasChildren)
                {
                    WireInteractiveControls(child);
                }
            }

            Click += CardArea_Click;
            MouseEnter += CardArea_MouseEnter;
            MouseLeave += CardArea_MouseLeave;
        }

        private void CardArea_Click(object sender, EventArgs e)
        {
            if (_listing == null)
            {
                return;
            }

            EventHandler<int> handler = ListingClicked;
            if (handler != null)
            {
                handler(this, _listing.Id);
            }
        }

        private void CardArea_MouseEnter(object sender, EventArgs e)
        {
            if (!_isHovered)
            {
                _isHovered = true;
                Invalidate();
            }
        }

        private void CardArea_MouseLeave(object sender, EventArgs e)
        {
            Point cursorPos = PointToClient(Cursor.Position);
            if (!ClientRectangle.Contains(cursorPos) && _isHovered)
            {
                _isHovered = false;
                Invalidate();
            }
        }

        private void BtnFavorite_Click(object sender, EventArgs e)
        {
            if (_listing == null)
            {
                return;
            }

            _listing.IsFavorite = !_listing.IsFavorite;
            btnFavorite.Invalidate();

            EventHandler<int> handler = FavoriteToggled;
            if (handler != null)
            {
                handler(this, _listing.Id);
            }
        }

        private void BtnFavorite_Paint(object sender, PaintEventArgs e)
        {
            bool isFavorite = _listing != null && _listing.IsFavorite;
            BrandVisualHelper.DrawHeartIcon(e.Graphics, btnFavorite.ClientRectangle, isFavorite);
        }

        private void PicVehicle_Paint(object sender, PaintEventArgs e)
        {
            string brand = _listing != null ? _listing.Brand : "Gaziden";
            string model = _listing != null ? _listing.Model : string.Empty;
            int seed = _listing != null ? _listing.Id : 0;

            BrandVisualHelper.DrawVehicleThumbnail(e.Graphics, picVehicle.ClientSize, brand, model, seed);
        }

        private void ListingCardControl_Paint(object sender, PaintEventArgs e)
        {
            Color borderColor = _isHovered ? AppTheme.Dark : AppTheme.CardBorder;
            int thickness = _isHovered ? 2 : 1;
            BrandVisualHelper.DrawRoundedCardBorder(e.Graphics, Size, borderColor, 6, thickness);
        }
    }
}
