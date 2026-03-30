using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using L3_WMS_API.DBContext;
using L3_WMS_Models;

namespace L3_WMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmbalajesController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public EmbalajesController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Embalaje>>> GetEmbalajes()
        {
            return await _context.Embalajes.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Embalaje>> GetEmbalaje(int? id)
        {
            var embalaje = await _context.Embalajes.FindAsync(id);

            if (embalaje == null)
            {
                return NotFound();
            }

            return embalaje;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmbalaje(int? id, Embalaje embalaje)
        {
            if (id != embalaje.Id)
            {
                return BadRequest();
            }

            _context.Entry(embalaje).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmbalajeExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Embalaje>> PostEmbalaje(Embalaje embalaje)
        {
            _context.Embalajes.Add(embalaje);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEmbalaje", new { id = embalaje.Id }, embalaje);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmbalaje(int? id)
        {
            var embalaje = await _context.Embalajes.FindAsync(id);
            if (embalaje == null)
            {
                return NotFound();
            }

            _context.Embalajes.Remove(embalaje);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EmbalajeExists(int? id)
        {
            return _context.Embalajes.Any(e => e.Id == id);
        }
    }
}