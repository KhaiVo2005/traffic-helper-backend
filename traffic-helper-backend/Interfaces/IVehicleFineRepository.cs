using traffic_helper_backend.Models;

namespace traffic_helper_backend.Interfaces
{
    public interface IVehicleFineRepository
    {
        Task<IEnumerable<VehicleFine>> GetAllAsync();
        Task<VehicleFine?> GetByIdAsync(string id);
        Task<VehicleFine> CreateAsync(VehicleFine vehicleFine);
        Task<VehicleFine?> UpdateAsync(string id, VehicleFine vehicleFine);
        Task<bool> DeleteAsync(string id);
        Task<IEnumerable<VehicleFine>> GetByLicensePlateAsync(string licensePlate);
    }
}
