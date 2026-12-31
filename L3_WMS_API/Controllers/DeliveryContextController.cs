using L3_WMS_API.DBContext;
using L3_WMS_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace L3_WMS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeliveryContextController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public DeliveryContextController(L3_WMSDBContext context)
        {
            _context = context;
        }

        private IQueryable<DeliveryContext> Full() => _context.DeliveryContexts
            .Include(d => d.Embarque)
            .Include(d => d.LoteList)
                .ThenInclude(l => l.DeliveryContextInventarioItems).ThenInclude(i => i.InventarioItem);

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DeliveryContext>>> GetAll()
        {
            return await Full().AsNoTracking().ToListAsync();
        }

        [HttpGet("tarja/{tarjaId:int}")]
        public async Task<ActionResult<IEnumerable<DeliveryContext>>> GetByTarja(int tarjaId)
        {
            return await Full().AsNoTracking().Where(d => d.TarjaId == tarjaId).ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<DeliveryContext>> Get(int id)
        {
            var item = await Full().AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
            if (item == null) return NotFound();
            return item;
        }

        [HttpPost]
        public async Task<ActionResult<DeliveryContext>> Create(DeliveryContext input)
        {
            input.Id = null;
            input.Tarja = null;
            foreach (var l in input.LoteList) { l.Id = null; l.DeliveryContext = null; }
            _context.DeliveryContexts.Add(input);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = input.Id }, input);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, DeliveryContext input)
        {
            if (id != input.Id) return BadRequest();
            var current = await _context.DeliveryContexts.FirstOrDefaultAsync(d => d.Id == id);
            if (current is null) return NotFound();

            current.Nombre = string.IsNullOrWhiteSpace(input.Nombre) ? current.Nombre : input.Nombre;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.DeliveryContexts.FindAsync(id);
            if (item == null) return NotFound();
            _context.DeliveryContexts.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
