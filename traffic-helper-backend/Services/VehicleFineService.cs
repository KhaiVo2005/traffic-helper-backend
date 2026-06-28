using AutoMapper;
using traffic_helper_backend.DTOs.VehicleFine;
using traffic_helper_backend.Interfaces;
using traffic_helper_backend.Models;

namespace traffic_helper_backend.Services
{
    public class VehicleFineService : IVehicleFineService
    {
        private readonly IVehicleFineRepository _repository;
        private readonly IMapper _mapper;

        public VehicleFineService(IVehicleFineRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<VehicleFineDto>> GetAllAsync()
        {
            var fines = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<VehicleFineDto>>(fines);
        }

        public async Task<VehicleFineDto?> GetByIdAsync(string id)
        {
            var fine = await _repository.GetByIdAsync(id);
            return fine == null ? null : _mapper.Map<VehicleFineDto>(fine);
        }

        public async Task<VehicleFineDto> CreateAsync(CreateVehicleFineDto dto)
        {
            var vehicleFine = _mapper.Map<VehicleFine>(dto);
            vehicleFine.Id = Guid.NewGuid().ToString();
            var created = await _repository.CreateAsync(vehicleFine);
            return _mapper.Map<VehicleFineDto>(created);
        }

        public async Task<VehicleFineDto?> UpdateAsync(string id, UpdateVehicleFineDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return null;

            _mapper.Map(dto, existing);
            var updated = await _repository.UpdateAsync(id, existing);
            return updated == null ? null : _mapper.Map<VehicleFineDto>(updated);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<VehicleFineDto>> GetFinesByPlateAsync(string licensePlate)
        {
            var fines = await _repository.GetByLicensePlateAsync(licensePlate);
            return _mapper.Map<IEnumerable<VehicleFineDto>>(fines);
        }
    }
}
