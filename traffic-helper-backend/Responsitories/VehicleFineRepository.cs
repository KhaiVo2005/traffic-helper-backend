using Microsoft.EntityFrameworkCore;
using traffic_helper_backend.Data;
using traffic_helper_backend.Interfaces;
using traffic_helper_backend.Models;

namespace traffic_helper_backend.Responsitories
{
    public class VehicleFineRepository : IVehicleFineRepository
    {
        private readonly TrafficDbContext _context;

        public VehicleFineRepository(TrafficDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<VehicleFine>> GetAllAsync()
        {
            return await _context.VehicleFines.ToListAsync();
        }

        public async Task<VehicleFine?> GetByIdAsync(string id)
        {
            return await _context.VehicleFines.FindAsync(id);
        }

        public async Task<VehicleFine> CreateAsync(VehicleFine vehicleFine)
        {
            _context.VehicleFines.Add(vehicleFine);
            await _context.SaveChangesAsync();
            return vehicleFine;
        }

        public async Task<VehicleFine?> UpdateAsync(string id, VehicleFine vehicleFine)
        {
            var existing = await _context.VehicleFines.FindAsync(id);
            if (existing == null) return null;

            _context.Entry(existing).CurrentValues.SetValues(vehicleFine);
            existing.Id = id;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var vehicleFine = await _context.VehicleFines.FindAsync(id);
            if (vehicleFine == null) return false;

            _context.VehicleFines.Remove(vehicleFine);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<VehicleFine>> GetByLicensePlateAsync(string licensePlate)
        {
            return await _context.VehicleFines
                .Where(f => f.LicensePlate.ToLower() == licensePlate.ToLower())
                .ToListAsync();
        }
    }
}
