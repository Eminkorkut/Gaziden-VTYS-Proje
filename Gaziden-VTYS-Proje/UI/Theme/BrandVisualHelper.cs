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

        public static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = Math.Max(2, radius * 2);
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();

            return path;
        }

        public static void DrawRoundedCardBorder(Graphics g, Size size, Color borderColor, int radius, int thickness)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int inset = Math.Max(1, thickness);
            Rectangle rect = new Rectangle(
                inset / 2,
                inset / 2,
                Math.Max(2, size.Width - inset - 1),
                Math.Max(2, size.Height - inset - 1));

            using (GraphicsPath path = CreateRoundedRectanglePath(rect, radius))
            using (Pen pen = new Pen(borderColor, thickness))
            {
                g.DrawPath(pen, path);
            }
        }

        public static void DrawVehicleThumbnail(Graphics g, Size clientSize, string brand, string model, int variantSeed)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = clientSize.Width;
            int h = clientSize.Height;
            if (w < 40 || h < 40)
            {
                return;
            }

            // Koyu antrasit zemin üzerinde ince geometrik vurgu
            using (SolidBrush bgBrush = new SolidBrush(AppTheme.Dark))
            {
                g.FillRectangle(bgBrush, 0, 0, w, h);
            }

            using (SolidBrush accentCircle = new SolidBrush(Color.FromArgb(20, AppTheme.Primary)))
            {
                g.FillEllipse(accentCircle, w - 95, -35, 130, 130);
            }

            // Kategoriye göre hafif oran varyasyonu (sedan / hatchback / SUV)
            int style = Math.Abs(variantSeed) % 3;
            float roofLift = style == 2 ? -8f : 0f;
            float tailShift = style == 1 ? 16f : 0f;

            const float canvasW = 360f;
            const float canvasH = 190f;
            float scale = Math.Min((w - 24f) / canvasW, (h - 24f) / canvasH);
            float offsetX = (w - (canvasW * scale)) / 2f;
            float offsetY = (h - (canvasH * scale)) / 2f + 6f;

            GraphicsState state = g.Save();
            g.TranslateTransform(offsetX, offsetY);
            g.ScaleTransform(scale, scale);

            using (Pen roadPen = new Pen(Color.FromArgb(75, AppTheme.Border), 2f))
            {
                g.DrawLine(roadPen, 22f, 152f, 338f, 152f);
            }

            using (GraphicsPath bodyPath = new GraphicsPath())
            {
                bodyPath.StartFigure();
                bodyPath.AddLine(44f + tailShift, 132f, 44f + tailShift, 114f);
                bodyPath.AddBezier(44f + tailShift, 114f, 48f + tailShift, 98f, 64f + tailShift, 94f, 88f + tailShift, 92f);
                bodyPath.AddBezier(106f + tailShift, 70f + roofLift, 138f, 52f + roofLift, 198f, 52f + roofLift, 236f, 72f + roofLift);
                bodyPath.AddBezier(248f, 78f + roofLift, 258f, 88f, 266f, 94f, 294f, 98f);
                bodyPath.AddBezier(312f, 101f, 320f, 108f, 320f, 120f, 316f, 132f);
                bodyPath.AddLine(316f, 132f, 288f, 132f);
                bodyPath.AddArc(236f, 108f, 52f, 48f, 0f, -180f);
                bodyPath.AddLine(236f, 132f, 126f, 132f);
                bodyPath.AddArc(74f, 108f, 52f, 48f, 0f, -180f);
                bodyPath.AddLine(74f, 132f, 44f + tailShift, 132f);
                bodyPath.CloseFigure();

                using (SolidBrush bodyFill = new SolidBrush(AppTheme.VehicleBodyFill))
                {
                    g.FillPath(bodyFill, bodyPath);
                }

                using (Pen bodyPen = new Pen(AppTheme.Background, 3f))
                {
                    bodyPen.LineJoin = LineJoin.Round;
                    g.DrawPath(bodyPen, bodyPath);
                }
            }

            using (Pen accentLinePen = new Pen(AppTheme.Primary, 2.5f))
            {
                accentLinePen.StartCap = LineCap.Round;
                accentLinePen.EndCap = LineCap.Round;
                g.DrawLine(accentLinePen, 124f, 112f, 228f, 112f);
            }

            using (SolidBrush headlightBrush = new SolidBrush(AppTheme.Primary))
            {
                g.FillEllipse(headlightBrush, 302f, 107f, 12f, 8f);
            }

            DrawWheel(g, 100f, 132f);
            DrawWheel(g, 262f, 132f);

            g.Restore(state);

            // Sol üst köşede sade marka etiketi
            if (!string.IsNullOrWhiteSpace(brand))
            {
                using (Font badgeFont = new Font(AppTheme.FontFamilySemibold, 8F, FontStyle.Bold))
                using (SolidBrush badgeTextBrush = new SolidBrush(AppTheme.Primary))
                {
                    g.DrawString(brand.ToUpperInvariant(), badgeFont, badgeTextBrush, new PointF(10f, 9f));
                }
            }
        }

        public static void DrawHeartIcon(Graphics g, Rectangle bounds, bool isFavorite)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float cx = bounds.X + (bounds.Width / 2f);
            float cy = bounds.Y + (bounds.Height / 2f);
            float s = Math.Min(bounds.Width, bounds.Height) * 0.34f;

            using (GraphicsPath heartPath = new GraphicsPath())
            {
                heartPath.AddBezier(
                    cx, cy + (s * 1.15f),
                    cx - (s * 1.65f), cy + (s * 0.15f),
                    cx - (s * 1.35f), cy - (s * 1.15f),
                    cx, cy - (s * 0.35f));

                heartPath.AddBezier(
                    cx, cy - (s * 0.35f),
                    cx + (s * 1.35f), cy - (s * 1.15f),
                    cx + (s * 1.65f), cy + (s * 0.15f),
                    cx, cy + (s * 1.15f));

                heartPath.CloseFigure();

                if (isFavorite)
                {
                    using (SolidBrush fillBrush = new SolidBrush(AppTheme.Error))
                    {
                        g.FillPath(fillBrush, heartPath);
                    }
                }

                using (Pen borderPen = new Pen(isFavorite ? AppTheme.Error : AppTheme.TextSecondary, 1.7f))
                {
                    borderPen.LineJoin = LineJoin.Round;
                    g.DrawPath(borderPen, heartPath);
                }
            }
        }

        public static void DrawMiniCarIcon(Graphics g, Rectangle bounds, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float x = bounds.X + 2f;
            float y = bounds.Y + 4f;
            float w = bounds.Width - 4f;
            float h = bounds.Height - 8f;

            using (Pen pen = new Pen(color, 1.8f))
            {
                pen.LineJoin = LineJoin.Round;
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                PointF[] body =
                {
                    new PointF(x + (w * 0.08f), y + (h * 0.72f)),
                    new PointF(x + (w * 0.12f), y + (h * 0.45f)),
                    new PointF(x + (w * 0.28f), y + (h * 0.18f)),
                    new PointF(x + (w * 0.70f), y + (h * 0.18f)),
                    new PointF(x + (w * 0.86f), y + (h * 0.45f)),
                    new PointF(x + (w * 0.94f), y + (h * 0.72f))
                };
                g.DrawLines(pen, body);
                g.DrawLine(pen, x + (w * 0.08f), y + (h * 0.72f), x + (w * 0.94f), y + (h * 0.72f));
                g.DrawEllipse(pen, x + (w * 0.18f), y + (h * 0.58f), w * 0.20f, w * 0.20f);
                g.DrawEllipse(pen, x + (w * 0.62f), y + (h * 0.58f), w * 0.20f, w * 0.20f);
            }
        }

        public static void DrawNavigationIcon(Graphics g, Rectangle bounds, string iconKey, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float x = bounds.X + 2f;
            float y = bounds.Y + 2f;
            float w = bounds.Width - 4f;
            float h = bounds.Height - 4f;

            using (Pen pen = new Pen(color, 1.7f))
            {
                pen.LineJoin = LineJoin.Round;
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                switch (iconKey)
                {
                    case "home":
                        g.DrawLines(pen, new[]
                        {
                            new PointF(x, y + (h * 0.45f)),
                            new PointF(x + (w * 0.5f), y),
                            new PointF(x + w, y + (h * 0.45f))
                        });
                        g.DrawRectangle(pen, x + (w * 0.18f), y + (h * 0.44f), w * 0.64f, h * 0.50f);
                        break;

                    case "listings":
                        g.DrawRectangle(pen, x + (w * 0.10f), y + (h * 0.10f), w * 0.80f, h * 0.80f);
                        g.DrawLine(pen, x + (w * 0.28f), y + (h * 0.36f), x + (w * 0.72f), y + (h * 0.36f));
                        g.DrawLine(pen, x + (w * 0.28f), y + (h * 0.54f), x + (w * 0.72f), y + (h * 0.54f));
                        g.DrawLine(pen, x + (w * 0.28f), y + (h * 0.72f), x + (w * 0.58f), y + (h * 0.72f));
                        break;

                    case "favorites":
                        float cx = bounds.X + (bounds.Width / 2f);
                        float cy = bounds.Y + (bounds.Height / 2f);
                        float s = Math.Min(bounds.Width, bounds.Height) * 0.30f;
                        using (GraphicsPath favHeart = new GraphicsPath())
                        {
                            favHeart.AddBezier(cx, cy + (s * 1.15f), cx - (s * 1.6f), cy + (s * 0.15f), cx - (s * 1.3f), cy - (s * 1.1f), cx, cy - (s * 0.35f));
                            favHeart.AddBezier(cx, cy - (s * 0.35f), cx + (s * 1.3f), cy - (s * 1.1f), cx + (s * 1.6f), cy + (s * 0.15f), cx, cy + (s * 1.15f));
                            favHeart.CloseFigure();
                            g.DrawPath(pen, favHeart);
                        }
                        break;

                    case "profile":
                        g.DrawEllipse(pen, x + (w * 0.30f), y + (h * 0.08f), w * 0.40f, h * 0.40f);
                        g.DrawArc(pen, x + (w * 0.12f), y + (h * 0.54f), w * 0.76f, h * 0.55f, 180f, 180f);
                        break;

                    case "logout":
                        g.DrawLines(pen, new[]
                        {
                            new PointF(x + (w * 0.48f), y + (h * 0.12f)),
                            new PointF(x + (w * 0.14f), y + (h * 0.12f)),
                            new PointF(x + (w * 0.14f), y + (h * 0.88f)),
                            new PointF(x + (w * 0.48f), y + (h * 0.88f))
                        });
                        g.DrawLine(pen, x + (w * 0.42f), y + (h * 0.50f), x + (w * 0.88f), y + (h * 0.50f));
                        g.DrawLines(pen, new[]
                        {
                            new PointF(x + (w * 0.68f), y + (h * 0.30f)),
                            new PointF(x + (w * 0.88f), y + (h * 0.50f)),
                            new PointF(x + (w * 0.68f), y + (h * 0.70f))
                        });
                        break;

                    case "search":
                        g.DrawEllipse(pen, x + (w * 0.08f), y + (h * 0.08f), w * 0.62f, h * 0.62f);
                        g.DrawLine(pen, x + (w * 0.60f), y + (h * 0.60f), x + (w * 0.92f), y + (h * 0.92f));
                        break;
                }
            }
        }
    }
}
