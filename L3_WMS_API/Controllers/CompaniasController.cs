using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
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
    public class CompaniasController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public CompaniasController(L3_WMSDBContext context)
        {
            _context = context;
        }

        // GET: api/Companias
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Compania>>> GetCompania()
        {
            return await _context.Compania.ToListAsync();
        }

        // GET: api/Companias/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Compania>> GetCompania(int? id)
        {
            var compania = await _context.Compania.FindAsync(id);

            if (compania == null)
            {
                return NotFound();
            }

            return compania;
        }

        // GET: api/Companias/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Compania>>> GetCompaniasPaged(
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

            IQueryable<Compania> query = _context.Compania.AsNoTracking();

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Compania), filter.Field);

                query = PagingHelpers.ApplyFilter(query, filter.Field!, filter.Operator!, value, propertyType);
            }

            if (sort is not null && !string.IsNullOrWhiteSpace(sort.Field))
            {
                var desc = string.Equals(sort.Direction, "desc", StringComparison.OrdinalIgnoreCase);
                query = desc
                    ? query.OrderByDescending(c => EF.Property<object>(c, sort.Field!))
                    : query.OrderBy(c => EF.Property<object>(c, sort.Field!));
            }

            var sql = query.ToQueryString();
            Console.WriteLine(sql);

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Compania>
            {
                Data = data,
                TotalCount = totalCount
            };
        }

        // PUT: api/Companias/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCompania(int? id, Compania compania)
        {
            if (id != compania.Id)
            {
                return BadRequest();
            }

            _context.Entry(compania).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CompaniaExists(id))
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

        // POST: api/Companias
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Compania>> PostCompania(Compania compania)
        {
            _context.Compania.Add(compania);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCompania", new { id = compania.Id }, compania);
        }

        // DELETE: api/Companias/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompania(int? id)
        {
            var compania = await _context.Compania.FindAsync(id);
            if (compania == null)
            {
                return NotFound();
            }

            _context.Compania.Remove(compania);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CompaniaExists(int? id)
        {
            return _context.Compania.Any(e => e.Id == id);
        }
    }
}
