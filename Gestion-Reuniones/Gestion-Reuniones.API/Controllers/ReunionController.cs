using Gestion_Reuniones.Domain.Entities;
using Gestion_Reuniones.Infrastructure.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_Reuniones.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReunionController : ControllerBase
    {
        private readonly GestionReunionesContext _context;
        public ReunionController(GestionReunionesContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _context.Reuniones.OrderByDescending(r => r.FechaHora).ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.Reuniones.FindAsync(id);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Reunion reunion)
        {
            _context.Reuniones.Add(reunion);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = reunion.Id }, reunion);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Reunion reunion)
        {
            if (id != reunion.Id) return BadRequest();
            _context.Entry(reunion).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(reunion);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Reuniones.FindAsync(id);
            if (item is null) return NotFound();
            _context.Reuniones.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
