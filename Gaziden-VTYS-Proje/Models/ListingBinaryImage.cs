using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;

namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// PostgreSQL listing_images tablosundan okunan ham görsel kaydını temsil eder.
    /// </summary>
    public sealed class ListingBinaryImage
    {
        public int ImageId { get; set; }
        public int ListingId { get; set; }
        public byte[] ImageData { get; set; }
        public string FileName { get; set; }
        public string MimeType { get; set; }
        public short DisplayOrder { get; set; }
    }

    /// <summary>
    /// BYTEA görsel verilerini MemoryStream'den bağımsız, güvenli şekilde Dispose edilebilir Bitmap'e çevirir.
    /// Bozuk/geçersiz görsel verilerinde istisna fırlatmak yerine null döndürür.
    /// </summary>
    public static class ListingImageDecoder
    {
        public const int DefaultCardMaxWidth = 360;
        public const int DefaultCardMaxHeight = 240;
        public const int DefaultGalleryMaxWidth = 1200;
        public const int DefaultGalleryMaxHeight = 800;

        public static Bitmap DecodeToOwnedBitmap(byte[] imageData, int maxWidth, int maxHeight)
        {
            if (imageData == null || imageData.Length == 0 || maxWidth <= 0 || maxHeight <= 0)
            {
                return null;
            }

            try
            {
                using (MemoryStream ms = new MemoryStream(imageData, writable: false))
                using (Image source = Image.FromStream(ms, useEmbeddedColorManagement: false, validateImageData: true))
                {
                    if (source.Width <= 0 || source.Height <= 0)
                    {
                        return null;
                    }

                    int targetWidth = source.Width;
                    int targetHeight = source.Height;

                    if (source.Width > maxWidth || source.Height > maxHeight)
                    {
                        double ratioX = (double)maxWidth / source.Width;
                        double ratioY = (double)maxHeight / source.Height;
                        double ratio = Math.Min(ratioX, ratioY);
                        targetWidth = Math.Max(1, (int)Math.Round(source.Width * ratio));
                        targetHeight = Math.Max(1, (int)Math.Round(source.Height * ratio));
                    }

                    Bitmap ownedBitmap = new Bitmap(targetWidth, targetHeight);
                    try
                    {
                        using (Graphics g = Graphics.FromImage(ownedBitmap))
                        {
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            g.SmoothingMode = SmoothingMode.HighQuality;
                            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            g.CompositingQuality = CompositingQuality.HighQuality;
                            g.DrawImage(source, 0, 0, targetWidth, targetHeight);
                        }

                        return ownedBitmap;
                    }
                    catch
                    {
                        ownedBitmap.Dispose();
                        throw;
                    }
                }
            }
            catch (ArgumentException)
            {
                return null;
            }
            catch (ExternalException)
            {
                return null;
            }
            catch (OutOfMemoryException)
            {
                return null;
            }
        }
    }
}
