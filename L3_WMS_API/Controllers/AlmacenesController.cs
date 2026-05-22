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
    public class AlmacenesController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public AlmacenesController(L3_WMSDBContext context)
        {
            _context = context;
        }

        // GET: api/Almacenes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Almacen>>> GetAlmacenes()
        {
            return await _context?.Almacenes!
                .Include(a => a.Compania!)
                .Include(a => a.Bahias!)
                .ThenInclude (a =>a.Racks)
                .ToListAsync()!;
        }

        // GET: api/Almacenes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Almacen>> GetAlmacen(int? id)
        {
            var almacen = await _context.Almacenes.FindAsync(id);

            if (almacen == null)
            {
                return NotFound();
            }

            return almacen;
        }

        // PUT: api/Almacenes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAlmacen(int? id, Almacen almacen)
        {
            if (id != almacen.Id)
            {
                return BadRequest();
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                _context.Entry(almacen).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                await SyncWarehouseRooms();

                await transaction.CommitAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();

                if (!AlmacenExists(id))
                {
                    return NotFound();
                }

                throw;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // POST: api/Almacenes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Almacen>> PostAlmacen(Almacen almacen)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {

                if (almacen.Compania is not null)
                {
                    almacen.Compania = null;
                }
                _context.Almacenes.Add(almacen);

                await _context.SaveChangesAsync();

                await SyncWarehouseRooms();

                await transaction.CommitAsync();

                return CreatedAtAction("GetAlmacen", new { id = almacen.Id }, almacen);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // DELETE: api/Almacenes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAlmacen(int? id)
        {
            var almacen = await _context.Almacenes.FindAsync(id);
            if (almacen == null)
            {
                return NotFound();
            }

            _context.Almacenes.Remove(almacen);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Almacenes/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Almacen>>> GetAlmacenesPaged(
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

            IQueryable<Almacen> query = _context.Almacenes
                .Include(a => a.Compania!)
                .Include(a => a.Bahias!)
                    .ThenInclude(a => a.Racks);

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Almacen), filter.Field);

                query = PagingHelpers.ApplyFilter(query, filter.Field!, filter.Operator!, value, propertyType);
            }

            if (sort is not null && !string.IsNullOrWhiteSpace(sort.Field))
            {
                var desc = string.Equals(sort.Direction, "desc", StringComparison.OrdinalIgnoreCase);
                query = desc
                    ? query.OrderByDescending(a => EF.Property<object>(a, sort.Field!))
                    : query.OrderBy(a => EF.Property<object>(a, sort.Field!));
            }

            var sql = query.ToQueryString();
            Console.WriteLine(sql);

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Almacen>
            {
                Data = data,
                TotalCount = totalCount
            };
        }

        private bool AlmacenExists(int? id)
        {
            return _context.Almacenes.Any(e => e.Id == id);
        }

        private Task SyncWarehouseRooms()
        {
            try
            {
                return _context.Database.ExecuteSqlRawAsync("EXEC SyncWareHouseRooms");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing stored procedure: {ex.Message}");
                throw;
            }
        }
    }
}
