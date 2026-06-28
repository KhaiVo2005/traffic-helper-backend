using traffic_helper_backend.Models;

namespace traffic_helper_backend.Interfaces
{
    public interface INewItemRepository
    {
        Task<IEnumerable<NewItem>> GetAllAsync();
        Task<NewItem?> GetByIdAsync(string id);
        Task<NewItem> CreateAsync(NewItem newItem);
        Task<NewItem?> UpdateAsync(string id, NewItem newItem);
        Task<bool> DeleteAsync(string id);
    }
}
