using Gestion_Reuniones.Application.Contract;
using Gestion_Reuniones.Application.Dtos.Reunion;
using Microsoft.AspNetCore.Mvc;

namespace Gestion_Reuniones.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReunionController : ControllerBase
    {
        private readonly IReunionService _service;
        public ReunionController(IReunionService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("filtrar")]
        public async Task<IActionResult> GetByEstado([FromQuery] string estado)
    => Ok(await _service.GetAllAsync(estado));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] ReunionSaveDto dto)
        {
            var result = await _service.SaveAsync(dto);
            return result.Success ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result) : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ReunionUpdateDto dto)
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