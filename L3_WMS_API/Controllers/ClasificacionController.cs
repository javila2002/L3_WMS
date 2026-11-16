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
    public class ClasificacionController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public ClasificacionController(L3_WMSDBContext context)
        {
            _context = context;
        }

        // GET: api/Clasificacion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Clasificacion>>> GetAll()
        {
            return await _context.Clasificaciones.AsNoTracking().ToListAsync();
        }

        // GET: api/Clasificacion/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Clasificacion>> Get(int id)
        {
            var item = await _context.Clasificaciones.FindAsync(id);
            if (item == null) return NotFound();
            return item;
        }

        // POST: api/Clasificacion
        [HttpPost]
        public async Task<ActionResult<Clasificacion>> Create(Clasificacion input)
        {
            _context.Clasificaciones.Add(input);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = input.Id }, input);
        }

        // PUT: api/Clasificacion/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Clasificacion input)
        {
            if (id != input.Id) return BadRequest();
            var exists = await _context.Clasificaciones.AnyAsync(e => e.Id == id);
            if (!exists) return NotFound();
            _context.Entry(input).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Clasificacion/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Clasificaciones.FindAsync(id);
            if (item == null) return NotFound();
            _context.Clasificaciones.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // GET: api/Clasificacion/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Clasificacion>>> GetPaged(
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

            IQueryable<Clasificacion> query = _context.Clasificaciones.AsNoTracking();

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Clasificacion), filter.Field);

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

            return new PagedResult<Clasificacion>
            {
                Data = data,
                TotalCount = totalCount
            };
        }
    }
}
