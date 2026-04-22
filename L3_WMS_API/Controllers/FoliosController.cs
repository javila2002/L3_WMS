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
    public class FoliosController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public FoliosController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Folio>>> GetFolios()
        {
            return await _context.Folios.ToListAsync();
        }

        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Folio>>> GetFoliosPaged(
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

            IQueryable<Folio> query = _context.Folios;

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Folio), filter.Field);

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

            return new PagedResult<Folio>
            {
                Data = data,
                TotalCount = totalCount
            };
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Folio>> GetFolio(int? id)
        {
            var folio = await _context.Folios.FindAsync(id);

            if (folio == null)
            {
                return NotFound();
            }

            return folio;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutFolio(int? id, Folio folio)
        {
            if (id != folio.Id)
            {
                return BadRequest();
            }

            _context.Entry(folio).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FolioExists(id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Folio>> PostFolio(Folio folio)
        {
            _context.Folios.Add(folio);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetFolio), new { id = folio.Id }, folio);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFolio(int? id)
        {
            var folio = await _context.Folios.FindAsync(id);
            if (folio == null)
            {
                return NotFound();
            }

            _context.Folios.Remove(folio);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FolioExists(int? id)
        {
            return _context.Folios.Any(e => e.Id == id);
        }
    }
}
