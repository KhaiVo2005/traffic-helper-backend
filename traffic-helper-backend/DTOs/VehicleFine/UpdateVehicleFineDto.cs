using System.ComponentModel.DataAnnotations;

namespace traffic_helper_backend.DTOs.VehicleFine
{
    public class UpdateVehicleFineDto
    {
        [StringLength(20)]
        public string? LicensePlate { get; set; }

        [StringLength(10)]
        public string? VehicleType { get; set; }

        public string? ViolationTime { get; set; }

        [StringLength(250)]
        public string? Location { get; set; }

        public string? Behavior { get; set; }

        public decimal? FineAmount { get; set; }

        [StringLength(10)]
        public string? Status { get; set; }
    }
}
