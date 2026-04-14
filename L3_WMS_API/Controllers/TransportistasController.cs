using L3_WMS_API.DBContext;
using L3_WMS_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using L3_WMS_Models.Helper;
using L3_WMS_API.Helpers;

namespace L3_WMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransportistasController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public TransportistasController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transportista>>> GetTransportistas()
        {
            return await _context.Transportistas
                .Include(t => t.Operadores)
                .Include(t => t.Vehiculos)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Transportista>> GetTransportistas(int? id)
        {
            var transportista = await _context.Transportistas.FindAsync(id);

            if (transportista == null)
            {
                return NotFound();
            }

            return transportista;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTransportistas(int? id, Transportista transportista)
        {
            if (id != transportista.Id)
            {
                return BadRequest();
            }

            _context.Entry(transportista).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TransportistasExists(id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Transportista>> PostTransportistas(Transportista transportista)
        {
            _context.Transportistas.Add(transportista);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTransportistas), new { id = transportista.Id }, transportista);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransportistas(int? id)
        {
            var transportista = await _context.Transportistas.FindAsync(id);
            if (transportista == null)
            {
                return NotFound();
            }

            _context.Transportistas.Remove(transportista);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Transportistas/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Transportista>>> GetTransportistasPaged(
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

            IQueryable<Transportista> query = _context.Transportistas
                .Include(t => t.Operadores)
                .Include(t => t.Vehiculos);

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Transportista), filter.Field);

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

            return new PagedResult<Transportista>
            {
                Data = data,
                TotalCount = totalCount
            };
        }

        private bool TransportistasExists(int? id)
            => _context.Transportistas.Any(e => e.Id == id);
    }
}