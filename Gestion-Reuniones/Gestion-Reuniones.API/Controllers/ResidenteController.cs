using Gestion_Reuniones.Domain.Entities;
using Gestion_Reuniones.Infrastructure.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_Reuniones.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResidenteController : ControllerBase
    {
        private readonly GestionReunionesContext _context;
        public ResidenteController(GestionReunionesContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _context.Residentes.OrderByDescending(r => r.Id).ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.Residentes.FindAsync(id);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Residente residente)
        {
            _context.Residentes.Add(residente);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = residente.Id }, residente);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Residente residente)
        {
            if (id != residente.Id) return BadRequest();
            _context.Entry(residente).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(residente);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Residentes.FindAsync(id);
            if (item is null) return NotFound();
            _context.Residentes.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
