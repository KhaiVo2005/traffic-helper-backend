using System.ComponentModel.DataAnnotations;

namespace traffic_helper_backend.Models
{
    public class VehicleFine
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();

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

        [Required]
        [StringLength(10)] 
        public string Status { get; set; } = "Unpaid";
    }
}
