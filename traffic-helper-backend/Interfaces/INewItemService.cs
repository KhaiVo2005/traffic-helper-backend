using traffic_helper_backend.DTOs.NewItem;

namespace traffic_helper_backend.Interfaces
{
    public interface INewItemService
    {
        Task<IEnumerable<NewItemDto>> GetAllAsync();
        Task<NewItemDto?> GetByIdAsync(string id);
        Task<NewItemDto> CreateAsync(CreateNewItemDto dto);
        Task<NewItemDto?> UpdateAsync(string id, UpdateNewItemDto dto);
        Task<bool> DeleteAsync(string id);
    }
}
