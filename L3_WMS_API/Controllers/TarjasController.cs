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
    public class TarjasController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public TarjasController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tarja>>> GetTarjas()
        {
            return await _context.Tarjas
                .Include(t => t.Transportista)
                .Include(t => t.Producto)
                .Include(t => t.Clasificacion)
                .Include(t => t.Contenido)
                        .ThenInclude (s=> s.EstadoMercancia)
                        
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tarja>> GetTarja(int? id)
        {
            var tarja = await _context.Tarjas
                .Include(t => t.Transportista)
                .Include(t => t.Producto)
                .Include(t => t.Clasificacion)
                .Include(t => t.Contenido)
                        .ThenInclude (s=> s.EstadoMercancia)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tarja == null)
            {
                return NotFound();
            }

            return tarja;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTarja(int? id, Tarja tarja)
        {
            if (id != tarja.Id)
            {
                return BadRequest();
            }

            _context.Entry(tarja).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TarjaExists(id))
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
        public async Task<ActionResult<Tarja>> PostTarja(Tarja tarja)
        {
            tarja.Transportista = null;
            tarja.Producto = null;
            tarja.Clasificacion = null;
        

            _context.Tarjas.Add(tarja);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTarja", new { id = tarja.Id }, tarja);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTarja(int? id)
        {
            var tarja = await _context.Tarjas.FindAsync(id);
            if (tarja == null)
            {
                return NotFound();
            }

            _context.Tarjas.Remove(tarja);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Tarjas/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Tarja>>> GetTarjasPaged(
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

            IQueryable<Tarja> query = _context.Tarjas
                .Include(t => t.Transportista)
                .Include(t => t.Producto)
                .Include(t => t.Clasificacion)
                .Include(t => t.Contenido)
                        .ThenInclude (s=> s.EstadoMercancia);

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Tarja), filter.Field);

                query = PagingHelpers.ApplyFilter(query, filter.Field!, filter.Operator!, value, propertyType);
            }

            if (sort is not null && !string.IsNullOrWhiteSpace(sort.Field))
            {
                var desc = string.Equals(sort.Direction, "desc", StringComparison.OrdinalIgnoreCase);
                query = desc
                    ? query.OrderByDescending(t => EF.Property<object>(t, sort.Field!))
                    : query.OrderBy(t => EF.Property<object>(t, sort.Field!));
            }

            var sql = query.ToQueryString();
            Console.WriteLine(sql);

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Tarja>
            {
                Data = data,
                TotalCount = totalCount
            };
        }

        private bool TarjaExists(int? id)
        {
            return _context.Tarjas.Any(e => e.Id == id);
        }
    }
}