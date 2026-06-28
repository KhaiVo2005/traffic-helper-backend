using traffic_helper_backend.DTOs.VehicleFine;

namespace traffic_helper_backend.Interfaces
{
    public interface IVehicleFineService
    {
        Task<IEnumerable<VehicleFineDto>> GetAllAsync();
        Task<VehicleFineDto?> GetByIdAsync(string id);
        Task<VehicleFineDto> CreateAsync(CreateVehicleFineDto dto);
        Task<VehicleFineDto?> UpdateAsync(string id, UpdateVehicleFineDto dto);
        Task<bool> DeleteAsync(string id);
        Task<IEnumerable<VehicleFineDto>> GetFinesByPlateAsync(string licensePlate);
    }
}
