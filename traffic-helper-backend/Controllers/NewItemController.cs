using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using traffic_helper_backend.DTOs.NewItem;
using traffic_helper_backend.Interfaces;

namespace traffic_helper_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewItemController : ControllerBase
    {
        private readonly INewItemService _service;

        public NewItemController(INewItemService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound(new { message = "Không tìm thấy bài viết." });
            return Ok(item);
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Create([FromBody] CreateNewItemDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateNewItemDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            if (updated == null) return NotFound(new { message = "Không tìm thấy bài viết." });
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result) return NotFound(new { message = "Không tìm thấy bài viết." });
            return NoContent();
        }
    }
}
