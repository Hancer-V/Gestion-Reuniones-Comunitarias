using Gestion_Reuniones.Application.Contract;
using Gestion_Reuniones.Application.Dtos.Asistencia;
using Microsoft.AspNetCore.Mvc;

namespace Gestion_Reuniones.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AsistenciaController : ControllerBase
    {
        private readonly IAsistenciaService _service;
        public AsistenciaController(IAsistenciaService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("reunion/{reunionId}")]
        public async Task<IActionResult> GetByReunion(int reunionId)
        {
            var result = await _service.GetByReunionIdAsync(reunionId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] AsistenciaSaveDto dto)
        {
            var result = await _service.SaveAsync(dto);
            return result.Success ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result) : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] AsistenciaUpdateDto dto)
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