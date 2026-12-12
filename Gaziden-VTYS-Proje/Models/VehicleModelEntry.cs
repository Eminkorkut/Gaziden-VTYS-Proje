using System;

namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// Merkezi taşıt kataloğunda bir markaya bağlı taşıt modelini temsil eden geçici çalışma zamanı modelidir.
    /// Marka adı bu sınıfta bağımsız saklanmaz; BrandId üzerinden katalogdan çözümlenir.
    /// </summary>
    public class VehicleModelEntry
    {
        public int Id { get; set; }
        public int BrandId { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public VehicleModelEntry()
        {
            IsActive = true;
        }
    }
}
