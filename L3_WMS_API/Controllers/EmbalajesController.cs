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

        // GET: api/Embalajes/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Embalaje>>> GetEmbalajesPaged(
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

            IQueryable<Embalaje> query = _context.Embalajes.AsNoTracking();

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Embalaje), filter.Field);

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

            return new PagedResult<Embalaje>
            {
                Data = data,
                TotalCount = totalCount
            };
        }

        private bool EmbalajeExists(int? id)
        {
            return _context.Embalajes.Any(e => e.Id == id);
        }
    }
}