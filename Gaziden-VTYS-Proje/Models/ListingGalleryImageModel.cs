using System.Drawing;

namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// İlan detay galerisindeki araç görsellerini tanımlayan geçici önizleme modelidir.
    /// </summary>
    public class ListingGalleryImageModel
    {
        public string PerspectiveKey { get; set; }
        public string Caption { get; set; }
        public Image LocalImage { get; set; }
    }
}
