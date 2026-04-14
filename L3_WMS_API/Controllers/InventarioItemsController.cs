using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using L3_WMS_API.DBContext;
using L3_WMS_Models;
using L3_WMS_Models.Helper;
using L3_WMS_API.Helpers;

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
                .Include(i => i.Compania)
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


            inventarioItem.Compania = null;
            inventarioItem.Clasificacion = null;
            inventarioItem.Producto = null;
            inventarioItem.Identificador!.Embalaje = null;
            inventarioItem.Estancia!.Estado = null;

            inventarioItem.Localizacion!.Almacen = null;
            inventarioItem.Localizacion!.Bahia = null;
            inventarioItem.Localizacion!.Rack = null;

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






        // GET: api/InventarioItems/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<InventarioItem>>> GetInventarioItemsPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] GridFilter? filter = null,
            [FromQuery] GridSort? sort = null)
        {
            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            if (pageSize < 1)
            {
                pageSize = 20;
            }

            IQueryable<InventarioItem> query = _context.InventarioItems
                .Include(i => i.Producto)
                .Include(i => i.Clasificacion)
                .Include(i => i.Compania)
                .Include(i => i.Estancia)
                .Include(i => i.Identificador)
                    .ThenInclude(i => i.Embalaje)
                .Include(i => i.Localizacion)
                    .ThenInclude(l => l.Almacen)
                .Include(i => i.Localizacion)
                    .ThenInclude(l => l.Bahia)
                .Include(i => i.Localizacion)
                    .ThenInclude(l => l.Rack);

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(InventarioItem), filter.Field);

                query = PagingHelpers.ApplyFilter(query, filter.Field!, filter.Operator!, value, propertyType);
            }

            if (sort is not null && !string.IsNullOrWhiteSpace(sort.Field))
            {
                var desc = string.Equals(sort.Direction, "desc", StringComparison.OrdinalIgnoreCase);
                query = desc
                    ? query.OrderByDescending(i => EF.Property<object>(i, sort.Field!))
                    : query.OrderBy(i => EF.Property<object>(i, sort.Field!));
            }

            var sql = query.ToQueryString();
            Console.WriteLine(sql);

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<InventarioItem>
            {
                Data = data,
                TotalCount = totalCount
            };
        }
  




        private bool InventarioItemExists(int? id)
        {
            return _context.InventarioItems.Any(e => e.Id == id);
        }
    }
}