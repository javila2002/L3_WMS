using L3_WMS_API.DBContext;
using L3_WMS_API.Helpers;
using L3_WMS_Models;
using L3_WMS_Models.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace L3_WMS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LotesController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public LotesController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Lote>>> GetAll()
        {
            return await _context.Lotes.AsNoTracking().ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Lote>> Get(int id)
        {
            var item = await _context.Lotes.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
            if (item == null) return NotFound();
            return item;
        }

        [HttpPost]
        public async Task<ActionResult<Lote>> Create(Lote input)
        {
            input.Id = null;
            input.Embarque = null;
            _context.Lotes.Add(input);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = input.Id }, input);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Lote input)
        {
            if (id != input.Id) return BadRequest();
            var current = await _context.Lotes.FirstOrDefaultAsync(l => l.Id == id);
            if (current is null) return NotFound();

            current.Nombre = string.IsNullOrWhiteSpace(input.Nombre) ? current.Nombre : input.Nombre;
            current.EmbarqueId = input.EmbarqueId;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Lotes.FindAsync(id);
            if (item == null) return NotFound();
            _context.Lotes.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Lote>>> GetPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] GridFilter? filter = null,
            [FromQuery] GridSort? sort = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;

            IQueryable<Lote> query = _context.Lotes.AsNoTracking();

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Lote), filter.Field);
                query = PagingHelpers.ApplyFilter(query, filter.Field!, filter.Operator!, value, propertyType);
            }

            if (sort is not null && !string.IsNullOrWhiteSpace(sort.Field))
            {
                var desc = string.Equals(sort.Direction, "desc", StringComparison.OrdinalIgnoreCase);
                query = desc
                    ? query.OrderByDescending(e => EF.Property<object>(e, sort.Field!))
                    : query.OrderBy(e => EF.Property<object>(e, sort.Field!));
            }

            var totalCount = await query.CountAsync();
            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Lote>
            {
                Data = data,
                TotalCount = totalCount
            };
        }

        [HttpGet("con-existencia")]
        public async Task<ActionResult<IEnumerable<Lote>>> GetConExistencia()
        {
            return await _context.Lotes
                .AsNoTracking()
                .Where(l => l.InventarioItems.Any(i => i.Estancia != null && i.Estancia.Cantidad > 0))
                .ToListAsync();
        }
    }
}
