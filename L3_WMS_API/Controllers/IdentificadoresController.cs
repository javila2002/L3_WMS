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
    public class IdentificadoresController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public IdentificadoresController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Identificador>>> GetIdentificadores()
        {
            return await _context.Identificadores
                .Include(i => i.Embalaje)
                .Include(i => i.InventarioItem)
                .ToListAsync();
        }

        [HttpGet("con-existencia")]
        public async Task<ActionResult<IEnumerable<Identificador>>> GetIdentificadoresConExistencia()
        {
            var inventarios = await _context.InventarioItems
                .Include(ii => ii.Estancia)
                .Include(ii => ii.Localizacion)
                .Include(ii => ii.Identificador).ThenInclude(i => i!.Embarque)
                .Include(ii => ii.Identificador).ThenInclude(i => i!.Lote)
                .Where(ii => ii.Estancia != null && ii.Estancia.Cantidad > 0 && ii.Identificador != null)
                .ToListAsync();

            return inventarios
                .Select(ii =>
                {
                    var identificador = ii.Identificador!;
                    identificador.InventarioItem = ii;
                    return identificador;
                })
                .ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Identificador>> GetIdentificador(int id)
        {
            var identificador = await _context.Identificadores
                .Include(i => i.Embalaje)
                .Include(i => i.InventarioItem)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (identificador == null)
            {
                return NotFound();
            }

            return identificador;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutIdentificador(int id, Identificador identificador)
        {
            if (id != identificador.Id)
            {
                return BadRequest();
            }

            _context.Entry(identificador).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!IdentificadorExists(id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Identificador>> PostIdentificador(Identificador identificador)
        {
            if (identificador.Embalaje is not null)
            {
                _context.Entry(identificador.Embalaje).State = EntityState.Unchanged;
            }

            _context.Identificadores.Add(identificador);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetIdentificador), new { id = identificador.Id }, identificador);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIdentificador(int id)
        {
            var identificador = await _context.Identificadores.FindAsync(id);
            if (identificador == null)
            {
                return NotFound();
            }

            _context.Identificadores.Remove(identificador);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Identificador>>> GetIdentificadoresPaged(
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

            IQueryable<Identificador> query = _context.Identificadores
                .Include(i => i.Embalaje)
                .Include(i => i.InventarioItem);

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Identificador), filter.Field);

                query = PagingHelpers.ApplyFilter(query, filter.Field!, filter.Operator!, value, propertyType);
            }

            if (sort is not null && !string.IsNullOrWhiteSpace(sort.Field))
            {
                var desc = string.Equals(sort.Direction, "desc", StringComparison.OrdinalIgnoreCase);
                query = desc
                    ? query.OrderByDescending(i => EF.Property<object>(i, sort.Field!))
                    : query.OrderBy(i => EF.Property<object>(i, sort.Field!));
            }

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Identificador>
            {
                Data = data,
                TotalCount = totalCount
            };
        }

        private bool IdentificadorExists(int id)
        {
            return _context.Identificadores.Any(e => e.Id == id);
        }
    }
}