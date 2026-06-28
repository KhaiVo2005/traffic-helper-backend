using Microsoft.EntityFrameworkCore;
using traffic_helper_backend.Data;
using traffic_helper_backend.Interfaces;
using traffic_helper_backend.Models;

namespace traffic_helper_backend.Responsitories
{
    public class NewItemRepository : INewItemRepository
    {
        private readonly TrafficDbContext _context;

        public NewItemRepository(TrafficDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<NewItem>> GetAllAsync()
        {
            return await _context.NewItems
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<NewItem?> GetByIdAsync(string id)
        {
            return await _context.NewItems.FindAsync(id);
        }

        public async Task<NewItem> CreateAsync(NewItem newItem)
        {
            _context.NewItems.Add(newItem);
            await _context.SaveChangesAsync();
            return newItem;
        }

        public async Task<NewItem?> UpdateAsync(string id, NewItem newItem)
        {
            var existing = await _context.NewItems.FindAsync(id);
            if (existing == null) return null;

            _context.Entry(existing).CurrentValues.SetValues(newItem);
            existing.Id = id;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var newItem = await _context.NewItems.FindAsync(id);
            if (newItem == null) return false;

            _context.NewItems.Remove(newItem);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
