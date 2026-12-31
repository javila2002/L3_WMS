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
    public class EmbarquesController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public EmbarquesController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Embarque>>> GetEmbarques()
        {
            return await _context.Embarques.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Embarque>> GetEmbarque(int id)
        {
            var embarque = await _context.Embarques.FindAsync(id);

            if (embarque == null)
            {
                return NotFound();
            }

            return embarque;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmbarque(int id, Embarque embarque)
        {
            if (id != embarque.Id)
            {
                return BadRequest();
            }

            _context.Entry(embarque).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmbarqueExists(id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Embarque>> PostEmbarque(Embarque embarque)
        {
            _context.Embarques.Add(embarque);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmbarque), new { id = embarque.Id }, embarque);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmbarque(int id)
        {
            var embarque = await _context.Embarques.FindAsync(id);
            if (embarque == null)
            {
                return NotFound();
            }

            _context.Embarques.Remove(embarque);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Embarque>>> GetEmbarquesPaged(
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

            IQueryable<Embarque> query = _context.Embarques;

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Embarque), filter.Field);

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

            return new PagedResult<Embarque>
            {
                Data = data,
                TotalCount = totalCount
            };
        }

        [HttpGet("con-existencia")]
        public async Task<ActionResult<IEnumerable<Embarque>>> GetEmbarquesConExistencia()
        {
            return await _context.Embarques
                .AsNoTracking()
                .Where(e => _context.Lotes.Any(l => l.EmbarqueId == e.Id && l.InventarioItems.Any(i => i.Estancia != null && i.Estancia.Cantidad > 0)))
                .ToListAsync();
        }

        private bool EmbarqueExists(int id)
        {
            return _context.Embarques.Any(e => e.Id == id);
        }
    }
}