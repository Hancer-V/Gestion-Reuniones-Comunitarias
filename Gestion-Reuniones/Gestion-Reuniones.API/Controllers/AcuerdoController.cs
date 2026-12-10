using Gestion_Reuniones.Domain.Entities;
using Gestion_Reuniones.Infrastructure.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_Reuniones.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AcuerdoController : ControllerBase
    {
        private readonly GestionReunionesContext _context;
        public AcuerdoController(GestionReunionesContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _context.Acuerdos.OrderByDescending(a => a.Id).ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.Acuerdos.FindAsync(id);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Acuerdo acuerdo)
        {
            _context.Acuerdos.Add(acuerdo);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = acuerdo.Id }, acuerdo);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Acuerdo acuerdo)
        {
            if (id != acuerdo.Id) return BadRequest();
            _context.Entry(acuerdo).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(acuerdo);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Acuerdos.FindAsync(id);
            if (item is null) return NotFound();
            _context.Acuerdos.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
