using Gestion_Reuniones.Domain.Entities;
using Gestion_Reuniones.Infrastructure.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_Reuniones.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AsistenciaController : ControllerBase
    {
        private readonly GestionReunionesContext _context;
        public AsistenciaController(GestionReunionesContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _context.Asistencias.OrderByDescending(a => a.Id).ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.Asistencias.FindAsync(id);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Asistencia asistencia)
        {
            _context.Asistencias.Add(asistencia);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = asistencia.Id }, asistencia);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Asistencia asistencia)
        {
            if (id != asistencia.Id) return BadRequest();
            _context.Entry(asistencia).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(asistencia);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Asistencias.FindAsync(id);
            if (item is null) return NotFound();
            _context.Asistencias.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
