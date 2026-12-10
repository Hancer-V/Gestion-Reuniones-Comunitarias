using Gestion_Reuniones.Application.Contract;
using Gestion_Reuniones.Application.Dtos.Residente;
using Microsoft.AspNetCore.Mvc;

namespace Gestion_Reuniones.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResidenteController : ControllerBase
    {
        private readonly IResidenteService _service;
        public ResidenteController(IResidenteService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("filtrar")]
        public async Task<IActionResult> GetByEstado([FromQuery] bool soloActivos = true)
    => Ok(await _service.GetAllAsync(soloActivos));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] ResidenteSaveDto dto)
        {
            var result = await _service.SaveAsync(dto);
            return result.Success ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result) : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ResidenteUpdateDto dto)
        {
            var result = await _service.UpdateAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var result = await _service.RemoveAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }
    }
}