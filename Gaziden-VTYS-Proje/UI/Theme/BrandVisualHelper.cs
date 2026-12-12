using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Gaziden_VTYS_Proje.UI.Theme
{
    internal static class BrandVisualHelper
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public static void EnableDoubleBuffering(Control control)
        {
            if (control == null)
            {
                return;
            }

            PropertyInfo property = typeof(Control).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);

            if (property != null)
            {
                property.SetValue(control, true, null);
            }
        }

        public static void ApplyPlaceholder(TextBox textBox, string placeholder)
        {
            if (textBox != null && textBox.IsHandleCreated)
            {
                SendMessage(textBox.Handle, EM_SETCUEBANNER, IntPtr.Zero, placeholder);
            }
        }

        public static void DrawCardBorder(Graphics g, Size size)
        {
            Rectangle rect = new Rectangle(0, 0, Math.Max(1, size.Width - 1), Math.Max(1, size.Height - 1));

            using (Pen borderPen = new Pen(AppTheme.CardBorder, 1f))
            {
                g.DrawRectangle(borderPen, rect);
            }

            using (SolidBrush topAccentBrush = new SolidBrush(AppTheme.Primary))
            {
                g.FillRectangle(topAccentBrush, 0, 0, size.Width, AppTheme.CardAccentHeight);
            }
        }

        public static void DrawInputBorder(Graphics g, Rectangle bounds, bool isFocused, bool hasError)
        {
            Color borderColor = hasError
                ? AppTheme.Error
                : (isFocused ? AppTheme.Dark : AppTheme.Border);

            int thickness = (hasError || isFocused) ? 2 : 1;
            int offset = thickness / 2;

            Rectangle borderRect = new Rectangle(
                offset,
                offset,
                Math.Max(1, bounds.Width - thickness),
                Math.Max(1, bounds.Height - thickness));

            using (Pen pen = new Pen(borderColor, thickness))
            {
                g.DrawRectangle(pen, borderRect);
            }
        }

        public static void DrawBrandBackground(Graphics g, Size size)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = size.Width;
            int h = size.Height;

            using (SolidBrush circleBrush = new SolidBrush(Color.FromArgb(24, AppTheme.Primary)))
            {
                g.FillEllipse(circleBrush, w - 190, -80, 280, 280);
            }

            using (SolidBrush softDarkBrush = new SolidBrush(Color.FromArgb(40, AppTheme.Surface)))
            {
                g.FillEllipse(softDarkBrush, -110, h - 180, 260, 260);
            }

            using (Pen ringPen = new Pen(Color.FromArgb(35, AppTheme.Primary), 1.5f))
            {
                g.DrawEllipse(ringPen, w - 155, -45, 210, 210);
            }

            using (Pen diagonalPen = new Pen(Color.FromArgb(22, AppTheme.Surface), 1f))
            {
                g.DrawLine(diagonalPen, 0, h - 120, w, h - 240);
                g.DrawLine(diagonalPen, 0, h - 90, w, h - 210);
            }
        }

        public static void DrawVehicleIllustration(Graphics g, Size clientSize)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int width = clientSize.Width;
            int height = clientSize.Height;

            if (width < 120 || height < 80)
            {
                return;
            }

            const float canvasW = 360f;
            const float canvasH = 190f;

            float scale = Math.Min(width / canvasW, height / canvasH);
            float offsetX = (width - (canvasW * scale)) / 2f;
            float offsetY = (height - (canvasH * scale)) / 2f;

            GraphicsState state = g.Save();
            g.TranslateTransform(offsetX, offsetY);
            g.ScaleTransform(scale, scale);

            // Arka plan yumuşak vurgu dairesi
            using (SolidBrush glowBrush = new SolidBrush(Color.FromArgb(18, AppTheme.Primary)))
            {
                g.FillEllipse(glowBrush, 68f, 14f, 224f, 142f);
            }

            // Yol çizgisi ve hareket çizgileri
            using (Pen roadPen = new Pen(Color.FromArgb(90, AppTheme.Border), 2f))
            {
                g.DrawLine(roadPen, 16f, 152f, 344f, 152f);
            }

            using (Pen dashPen = new Pen(Color.FromArgb(150, AppTheme.Primary), 2.5f))
            {
                dashPen.StartCap = LineCap.Round;
                dashPen.EndCap = LineCap.Round;
                g.DrawLine(dashPen, 28f, 164f, 78f, 164f);
                g.DrawLine(dashPen, 96f, 164f, 124f, 164f);
            }

            // Far ışık huzmesi
            using (GraphicsPath beamPath = new GraphicsPath())
            {
                beamPath.AddPolygon(new[]
                {
                    new PointF(314f, 108f),
                    new PointF(352f, 96f),
                    new PointF(352f, 128f),
                    new PointF(314f, 120f)
                });

                using (LinearGradientBrush beamBrush = new LinearGradientBrush(
                    new PointF(314f, 112f),
                    new PointF(354f, 112f),
                    Color.FromArgb(85, AppTheme.Primary),
                    Color.FromArgb(0, AppTheme.Primary)))
                {
                    g.FillPath(beamBrush, beamPath);
                }
            }

            // Minimalist araç gövde silueti
            using (GraphicsPath bodyPath = new GraphicsPath())
            {
                bodyPath.StartFigure();
                bodyPath.AddLine(44f, 132f, 44f, 114f);
                bodyPath.AddBezier(44f, 114f, 46f, 100f, 62f, 96f, 88f, 94f);
                bodyPath.AddBezier(106f, 72f, 138f, 54f, 198f, 54f, 236f, 72f);
                bodyPath.AddBezier(248f, 78f, 258f, 88f, 266f, 94f, 294f, 98f);
                bodyPath.AddBezier(312f, 101f, 320f, 108f, 320f, 120f, 316f, 132f);
                bodyPath.AddLine(316f, 132f, 288f, 132f);
                bodyPath.AddArc(236f, 108f, 52f, 48f, 0f, -180f);
                bodyPath.AddLine(236f, 132f, 126f, 132f);
                bodyPath.AddArc(74f, 108f, 52f, 48f, 0f, -180f);
                bodyPath.AddLine(74f, 132f, 44f, 132f);
                bodyPath.CloseFigure();

                using (SolidBrush bodyFill = new SolidBrush(AppTheme.VehicleBodyFill))
                {
                    g.FillPath(bodyFill, bodyPath);
                }

                using (Pen bodyPen = new Pen(AppTheme.Background, 2.8f))
                {
                    bodyPen.LineJoin = LineJoin.Round;
                    g.DrawPath(bodyPen, bodyPath);
                }
            }

            // Kabin camları
            using (GraphicsPath windowPath = new GraphicsPath())
            {
                windowPath.StartFigure();
                windowPath.AddLine(104f, 93f, 168f, 93f);
                windowPath.AddLine(168f, 66f, 168f, 66f);
                windowPath.AddBezier(168f, 66f, 140f, 66f, 118f, 76f, 104f, 93f);
                windowPath.CloseFigure();

                windowPath.StartFigure();
                windowPath.AddLine(178f, 93f, 244f, 93f);
                windowPath.AddBezier(234f, 78f, 214f, 67f, 194f, 66f, 178f, 66f);
                windowPath.AddLine(178f, 66f, 178f, 93f);
                windowPath.CloseFigure();

                using (SolidBrush windowFill = new SolidBrush(Color.FromArgb(42, AppTheme.Primary)))
                {
                    g.FillPath(windowFill, windowPath);
                }

                using (Pen windowPen = new Pen(AppTheme.Primary, 2f))
                {
                    windowPen.LineJoin = LineJoin.Round;
                    g.DrawPath(windowPen, windowPath);
                }
            }

            // Gövde omuz vurgu çizgisi
            using (Pen accentLinePen = new Pen(AppTheme.Primary, 2.2f))
            {
                accentLinePen.StartCap = LineCap.Round;
                accentLinePen.EndCap = LineCap.Round;
                g.DrawLine(accentLinePen, 128f, 112f, 226f, 112f);
            }

            // Ön far ve arka stop vurguları
            using (SolidBrush headlightBrush = new SolidBrush(AppTheme.Primary))
            {
                g.FillEllipse(headlightBrush, 302f, 107f, 12f, 8f);
            }

            using (SolidBrush taillightBrush = new SolidBrush(AppTheme.Error))
            {
                g.FillRectangle(taillightBrush, 46f, 108f, 8f, 8f);
            }

            // Tekerlekler
            DrawWheel(g, 100f, 132f);
            DrawWheel(g, 262f, 132f);

            g.Restore(state);
        }

        private static void DrawWheel(Graphics g, float centerX, float centerY)
        {
            const float outerRadius = 21f;
            const float rimRadius = 11f;
            const float hubRadius = 4f;

            using (SolidBrush tireBrush = new SolidBrush(AppTheme.Dark))
            {
                g.FillEllipse(
                    tireBrush,
                    centerX - outerRadius,
                    centerY - outerRadius,
                    outerRadius * 2f,
                    outerRadius * 2f);
            }

            using (Pen tirePen = new Pen(AppTheme.Background, 2.8f))
            {
                g.DrawEllipse(
                    tirePen,
                    centerX - outerRadius,
                    centerY - outerRadius,
                    outerRadius * 2f,
                    outerRadius * 2f);
            }

            using (Pen rimPen = new Pen(AppTheme.Primary, 2f))
            {
                g.DrawEllipse(
                    rimPen,
                    centerX - rimRadius,
                    centerY - rimRadius,
                    rimRadius * 2f,
                    rimRadius * 2f);
            }

            using (SolidBrush hubBrush = new SolidBrush(AppTheme.Primary))
            {
                g.FillEllipse(
                    hubBrush,
                    centerX - hubRadius,
                    centerY - hubRadius,
                    hubRadius * 2f,
                    hubRadius * 2f);
            }
        }
    }
}
