using L3_WMS_API.DBContext;
using L3_WMS_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace L3_WMS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemEstadoController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public ItemEstadoController(L3_WMSDBContext context)
        {
            _context = context;
        }

        // GET: api/ItemEstado
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ItemEstado>>> GetAll()
        {
            return await _context.ItemEstados.AsNoTracking().ToListAsync();
        }

        // GET: api/ItemEstado/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ItemEstado>> Get(int id)
        {
            var item = await _context.ItemEstados.FindAsync(id);
            if (item == null) return NotFound();
            return item;
        }

        // POST: api/ItemEstado
        [HttpPost]
        public async Task<ActionResult<ItemEstado>> Create(ItemEstado input)
        {
            _context.ItemEstados.Add(input);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = input.Id }, input);
        }

        // PUT: api/ItemEstado/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, ItemEstado input)
        {
            if (id != input.Id) return BadRequest();
            var exists = await _context.ItemEstados.AnyAsync(e => e.Id == id);
            if (!exists) return NotFound();
            _context.Entry(input).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/ItemEstado/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.ItemEstados.FindAsync(id);
            if (item == null) return NotFound();
            _context.ItemEstados.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
