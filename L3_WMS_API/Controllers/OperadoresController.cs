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
    public class OperadoresController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public OperadoresController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Operador>>> GetOperadores()
        {
            return await _context.Operadores
                .Include(o => o.Transportista)
                .ToListAsync();
        }

        // GET: api/Operadores/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Operador>>> GetOperadoresPaged(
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

            IQueryable<Operador> query = _context.Operadores
                .Include(o => o.Transportista);

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Operador), filter.Field);

                query = PagingHelpers.ApplyFilter(query, filter.Field!, filter.Operator!, value, propertyType);
            }

            if (sort is not null && !string.IsNullOrWhiteSpace(sort.Field))
            {
                var desc = string.Equals(sort.Direction, "desc", StringComparison.OrdinalIgnoreCase);
                query = desc
                    ? query.OrderByDescending(o => EF.Property<object>(o, sort.Field!))
                    : query.OrderBy(o => EF.Property<object>(o, sort.Field!));
            }

            var sql = query.ToQueryString();
            Console.WriteLine(sql);

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Operador>
            {
                Data = data,
                TotalCount = totalCount
            };
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Operador>> GetOperador(int? id)
        {
            var operador = await _context.Operadores.FindAsync(id);

            if (operador == null)
            {
                return NotFound();
            }

            return operador;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutOperador(int? id, Operador operador)
        {
            if (id != operador.Id)
            {
                return BadRequest();
            }

            _context.Entry(operador).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OperadorExists(id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Operador>> PostOperador(Operador operador)
        {
            _context.Operadores.Add(operador);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOperador), new { id = operador.Id }, operador);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOperador(int? id)
        {
            var operador = await _context.Operadores.FindAsync(id);
            if (operador == null)
            {
                return NotFound();
            }

            _context.Operadores.Remove(operador);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OperadorExists(int? id)
            => _context.Operadores.Any(e => e.Id == id);
    }
}