using L3_WMS_API.DBContext;
using L3_WMS_API.Helpers;
using L3_WMS_Models;
using L3_WMS_Models.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace L3_WMS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SettingsController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public SettingsController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Settings>>> GetAll([FromQuery] SettingFamily? family = null)
        {
            IQueryable<Settings> query = _context.Settings.AsNoTracking();
            if (family.HasValue)
            {
                query = query.Where(s => s.Family == family.Value);
            }
            return await query.ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Settings>> Get(int id)
        {
            var item = await _context.Settings.FindAsync(id);
            if (item == null) return NotFound();
            return item;
        }

        [HttpPost]
        public async Task<ActionResult<Settings>> Create(Settings input)
        {
            if (input.Id is not null && await _context.Settings.AnyAsync(s => s.Id == input.Id))
            {
                _context.Entry(input).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return input;
            }

            _context.Settings.Add(input);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = input.Id }, input);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Settings input)
        {
            if (id != input.Id) return BadRequest();
            if (!await _context.Settings.AnyAsync(e => e.Id == id)) return NotFound();
            _context.Entry(input).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Settings.FindAsync(id);
            if (item == null) return NotFound();
            _context.Settings.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Settings>>> GetPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] GridFilter? filter = null,
            [FromQuery] GridSort? sort = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;

            IQueryable<Settings> query = _context.Settings.AsNoTracking();

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Settings), filter.Field);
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
            var data = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<Settings> { Data = data, TotalCount = totalCount };
        }
    }
}
