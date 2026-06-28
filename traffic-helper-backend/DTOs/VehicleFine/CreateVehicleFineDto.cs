using System.ComponentModel.DataAnnotations;

namespace traffic_helper_backend.DTOs.VehicleFine
{
    public class CreateVehicleFineDto
    {
        [Required]
        [StringLength(20)]
        public string LicensePlate { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string VehicleType { get; set; } = string.Empty;

        [Required]
        public string ViolationTime { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Location { get; set; } = string.Empty;

        [Required]
        public string Behavior { get; set; } = string.Empty;

        [Required]
        public decimal FineAmount { get; set; }
    }
}
