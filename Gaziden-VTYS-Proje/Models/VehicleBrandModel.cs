using System;

namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// Merkezi taşıt kataloğundaki araç markasını temsil eden geçici çalışma zamanı modelidir.
    /// </summary>
    public class VehicleBrandModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public VehicleBrandModel()
        {
            IsActive = true;
        }
    }
}
