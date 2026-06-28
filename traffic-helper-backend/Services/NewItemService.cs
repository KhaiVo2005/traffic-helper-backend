using AutoMapper;
using traffic_helper_backend.DTOs.NewItem;
using traffic_helper_backend.Interfaces;
using traffic_helper_backend.Models;

namespace traffic_helper_backend.Services
{
    public class NewItemService : INewItemService
    {
        private readonly INewItemRepository _repository;
        private readonly IMapper _mapper;

        public NewItemService(INewItemRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<NewItemDto>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<NewItemDto>>(items);
        }

        public async Task<NewItemDto?> GetByIdAsync(string id)
        {
            var item = await _repository.GetByIdAsync(id);
            return item == null ? null : _mapper.Map<NewItemDto>(item);
        }

        public async Task<NewItemDto> CreateAsync(CreateNewItemDto dto)
        {
            var newItem = _mapper.Map<NewItem>(dto);
            newItem.Id = Guid.NewGuid().ToString();
            newItem.CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var created = await _repository.CreateAsync(newItem);
            return _mapper.Map<NewItemDto>(created);
        }

        public async Task<NewItemDto?> UpdateAsync(string id, UpdateNewItemDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return null;

            _mapper.Map(dto, existing);
            var updated = await _repository.UpdateAsync(id, existing);
            return updated == null ? null : _mapper.Map<NewItemDto>(updated);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
