using L3_WMS_API.DBContext;
using L3_WMS_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using L3_WMS_Models.Helper;
using L3_WMS_API.Helpers;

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

        // GET: api/ItemEstado/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<ItemEstado>>> GetPaged(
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

            IQueryable<ItemEstado> query = _context.ItemEstados.AsNoTracking();

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(ItemEstado), filter.Field);

                query = PagingHelpers.ApplyFilter(query, filter.Field!, filter.Operator!, value, propertyType);
            }

            if (sort is not null && !string.IsNullOrWhiteSpace(sort.Field))
            {
                var desc = string.Equals(sort.Direction, "desc", StringComparison.OrdinalIgnoreCase);
                query = desc
                    ? query.OrderByDescending(e => EF.Property<object>(e, sort.Field!))
                    : query.OrderBy(e => EF.Property<object>(e, sort.Field!));
            }

            var sql = query.ToQueryString();
            Console.WriteLine(sql);

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<ItemEstado>
            {
                Data = data,
                TotalCount = totalCount
            };
        }
    }
}
