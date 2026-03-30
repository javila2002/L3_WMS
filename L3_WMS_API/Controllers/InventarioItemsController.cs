using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using L3_WMS_API.DBContext;
using L3_WMS_Models;

namespace L3_WMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventarioItemsController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public InventarioItemsController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventarioItem>>> GetInventarioItems()
        {
            return await _context.InventarioItems
                .Include(i => i.Producto)
                .Include(i => i.Clasificacion)
                .Include(i => i.Estancia)
                .Include(i => i.Identificador)
                    .ThenInclude(i => i.Embalaje)
                .Include(i => i.Localizacion)
                    .ThenInclude(l => l.Almacen)
                .Include(i => i.Localizacion)
                    .ThenInclude(l => l.Bahia)
                .Include(i => i.Localizacion)
                    .ThenInclude(l => l.Rack)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InventarioItem>> GetInventarioItem(int? id)
        {
            var inventarioItem = await _context.InventarioItems.FindAsync(id);

            if (inventarioItem == null)
            {
                return NotFound();
            }

            return inventarioItem;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutInventarioItem(int? id, InventarioItem inventarioItem)
        {
            if (id != inventarioItem.Id)
            {
                return BadRequest();
            }

            _context.Entry(inventarioItem).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InventarioItemExists(id))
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
        public async Task<ActionResult<InventarioItem>> PostInventarioItem(InventarioItem inventarioItem)
        {
            _context.InventarioItems.Add(inventarioItem);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetInventarioItem", new { id = inventarioItem.Id }, inventarioItem);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInventarioItem(int? id)
        {
            var inventarioItem = await _context.InventarioItems.FindAsync(id);
            if (inventarioItem == null)
            {
                return NotFound();
            }

            _context.InventarioItems.Remove(inventarioItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool InventarioItemExists(int? id)
        {
            return _context.InventarioItems.Any(e => e.Id == id);
        }
    }
}