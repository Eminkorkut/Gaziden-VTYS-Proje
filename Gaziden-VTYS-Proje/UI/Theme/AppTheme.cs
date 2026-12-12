using System.Drawing;
using System.Windows.Forms;

namespace Gaziden_VTYS_Proje.UI.Theme
{
    internal static class AppTheme
    {
        // Kalıcı marka ve arayüz renk paleti
        public static readonly Color Primary = Color.FromArgb(255, 214, 0);        // #FFD600
        public static readonly Color Dark = Color.FromArgb(31, 41, 55);            // #1F2937
        public static readonly Color Background = Color.FromArgb(245, 247, 250);   // #F5F7FA
        public static readonly Color Surface = Color.FromArgb(255, 255, 255);      // #FFFFFF
        public static readonly Color TextPrimary = Color.FromArgb(17, 24, 39);     // #111827
        public static readonly Color TextSecondary = Color.FromArgb(107, 114, 128);// #6B7280
        public static readonly Color Border = Color.FromArgb(209, 213, 219);       // #D1D5DB
        public static readonly Color Error = Color.FromArgb(220, 38, 38);          // #DC2626
        public static readonly Color Success = Color.FromArgb(22, 163, 74);        // #16A34A

        // Yardımcı yüzey ve metin tonları
        public static readonly Color CardBorder = Color.FromArgb(229, 231, 235);
        public static readonly Color Divider = Color.FromArgb(229, 231, 235);
        public static readonly Color BrandSubtitle = Color.FromArgb(249, 250, 251);
        public static readonly Color BrandSlogan = Color.FromArgb(209, 213, 219);
        public static readonly Color BrandFooter = Color.FromArgb(156, 163, 175);
        public static readonly Color VehicleBodyFill = Color.FromArgb(45, 55, 72);

        // Buton etkileşim renkleri
        public static readonly Color PrimaryHover = Color.FromArgb(245, 202, 0);
        public static readonly Color PrimaryPressed = Color.FromArgb(224, 184, 0);
        public static readonly Color DarkHover = Color.FromArgb(43, 56, 74);
        public static readonly Color DarkPressed = Color.FromArgb(55, 69, 90);
        public static readonly Color SurfaceHover = Color.FromArgb(249, 250, 251);
        public static readonly Color SidebarText = Color.FromArgb(229, 231, 235);

        // Tipografi standartları
        public const string FontFamily = "Segoe UI";
        public const string FontFamilySemibold = "Segoe UI Semibold";

        // Temel boyut ve boşluk standartları
        public const int DefaultFormWidth = 1100;
        public const int DefaultFormHeight = 680;
        public const int InputHeight = 44;
        public const int ButtonHeight = 46;
        public const int CardAccentHeight = 4;

        public static readonly Padding InputPadding = new Padding(12, 11, 12, 11);
        public static readonly Padding CardPadding = new Padding(40, 38, 40, 34);

        public static void ApplyPrimaryButton(Button button)
        {
            if (button == null)
            {
                return;
            }

            button.BackColor = Primary;
            button.ForeColor = Dark;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = PrimaryHover;
            button.FlatAppearance.MouseDownBackColor = PrimaryPressed;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
        }
    }
}
