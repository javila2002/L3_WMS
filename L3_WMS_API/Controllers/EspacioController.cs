using L3_WMS_API.DBContext;
using L3_WMS_Models;
using L3_WMS_Models.Helper;
using L3_WMS_API.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace L3_WMS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EspacioController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public EspacioController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Espacio>>> GetAll()
        {
            return await _context.Set<Espacio>()
                .AsNoTracking()
                .Include(e => e.Almacen)
                .Include(e => e.Bahia)
                .Include(e => e.Rack)
                .ToListAsync();
        }

        [HttpGet("disponibles")]
        public async Task<ActionResult<IEnumerable<Espacio>>> GetDisponibles([FromQuery] int? almacenId = null)
        {
            IQueryable<Espacio> query = _context.Set<Espacio>()
                .AsNoTracking()!
                .Include(e => e.Almacen)!
                .Include(b => b.Bahia)!
                .Include(r => r.Rack)!

                .Where(e => e.Estado == EspacioEstado.Disponible);

            if (almacenId.HasValue)
            {
                query = query.Where(e => EF.Property<int?>(e, "AlmacenId") == almacenId.Value);
            }

            var data = await query.ToListAsync();

            return data;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Espacio>> Get(int id)
        {
            var item = await _context.Set<Espacio>().FindAsync(id);
            if (item == null) return NotFound();
            return item;
        }

        [HttpPost]
        public async Task<ActionResult<Espacio>> Create(Espacio input)
        {
            _context.Set<Espacio>().Add(input);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = input.Id }, input);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Espacio input)
        {
            if (id != input.Id) return BadRequest();
            var exists = await _context.Set<Espacio>().AnyAsync(e => e.Id == id);
            if (!exists) return NotFound();
            _context.Entry(input).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Set<Espacio>().FindAsync(id);
            if (item == null) return NotFound();
            _context.Set<Espacio>().Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("sync")]
        public async Task<IActionResult> SyncWarehouseRooms()
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC SyncWareHouseRoom");
            return NoContent();
        }

        [HttpPost("update-estado")]
        public async Task<IActionResult> UpdateEspacioEstado(UpdateEspacioEstadoRequest request)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC UpdateEspacioEstado @AlmacenId={0}, @BahiaId={1}, @RackId={2}, @Estado={3}, @PearId={4}, @PearName={5}",
                request.AlmacenId, request.BahiaId, request.RackId, request.Estado, request.PearId, request.PearName);
            return NoContent();
        }

        [HttpPost("release")]
        public async Task<IActionResult> ReleaseEspacio(ReleaseEspacioRequest request)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC ReleaseEspacio @AlmacenId={0}, @BahiaId={1}, @RackId={2}",
                request.AlmacenId, request.BahiaId, request.RackId);
            return NoContent();
        }

        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Espacio>>> GetPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] GridFilter? filter = null,
            [FromQuery] GridSort? sort = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;

            IQueryable<Espacio> query = _context.Set<Espacio>().AsNoTracking();

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Espacio), filter.Field);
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

            return new PagedResult<Espacio>
            {
                Data = data,
                TotalCount = totalCount
            };
        }

        public sealed record UpdateEspacioEstadoRequest(
            int AlmacenId,
            int BahiaId,
            int RackId,
            int Estado,
            int PearId,
            string PearName);

        public sealed record ReleaseEspacioRequest(
            int AlmacenId,
            int BahiaId,
            int RackId);
    }
}