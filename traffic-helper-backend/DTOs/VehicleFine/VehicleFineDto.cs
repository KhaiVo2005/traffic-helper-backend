namespace traffic_helper_backend.DTOs.VehicleFine
{
    public class VehicleFineDto
    {
        public string Id { get; set; } = string.Empty;
        public string LicensePlate { get; set; } = string.Empty;
        public string VehicleType { get; set; } = string.Empty;
        public string ViolationTime { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Behavior { get; set; } = string.Empty;
        public decimal FineAmount { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
