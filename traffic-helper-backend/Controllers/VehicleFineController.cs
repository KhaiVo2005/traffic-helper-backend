using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using traffic_helper_backend.DTOs.VehicleFine;
using traffic_helper_backend.Interfaces;

namespace traffic_helper_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleFineController : ControllerBase
    {
        private readonly IVehicleFineService _service;

        public VehicleFineController(IVehicleFineService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var fines = await _service.GetAllAsync();
            return Ok(fines);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var fine = await _service.GetByIdAsync(id);
            if (fine == null) return NotFound(new { message = "Không tìm thấy bản ghi phạt." });
            return Ok(fine);
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Create([FromBody] CreateVehicleFineDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateVehicleFineDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            if (updated == null) return NotFound(new { message = "Không tìm thấy bản ghi phạt." });
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result) return NotFound(new { message = "Không tìm thấy bản ghi phạt." });
            return NoContent();
        }

        [HttpGet("search/{plate}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetFinesByPlate(string plate)
        {
            var fines = await _service.GetFinesByPlateAsync(plate);
            return Ok(fines);
        }
    }
}
