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
                .ToListAsync();
        }

        [HttpGet("disponibles")]
        public async Task<ActionResult<IEnumerable<Espacio>>> GetDisponibles([FromQuery] int? almacenId = null)
        {
            IQueryable<Espacio> query = _context.Set<Espacio>()
                .AsNoTracking()!
                .Include(e => e.Almacen)!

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
            var almacenes = await _context.Almacenes.AsNoTracking()
                .Select(a => new { a.Id, a.CantidadBahias, a.CantidadRacksPorBahia })
                .ToListAsync();

            foreach (var a in almacenes)
            {
                var racksPorBahia = a.CantidadRacksPorBahia > 0 ? a.CantidadRacksPorBahia : 1;
                var existentes = await _context.Espacios
                    .Where(e => EF.Property<int?>(e, "AlmacenId") == a.Id)
                    .Select(e => new { e.BahiaNumero, e.RackNumero })
                    .ToListAsync();
                var set = existentes.Select(e => (e.BahiaNumero, e.RackNumero)).ToHashSet();
                var almacenRef = await _context.Almacenes.FindAsync(a.Id);

                for (var b = 1; b <= a.CantidadBahias; b++)
                {
                    for (var r = 1; r <= racksPorBahia; r++)
                    {
                        if (set.Contains((b, r))) continue;
                        _context.Espacios.Add(new Espacio
                        {
                            Almacen = almacenRef,
                            BahiaNumero = b,
                            RackNumero = r,
                            Nombre = Espacio.BuildNombre(b, r),
                            Estado = EspacioEstado.Disponible
                        });
                    }
                }
            }

            foreach (var desactualizado in await _context.Espacios.ToListAsync())
            {
                var esperado = Espacio.BuildNombre(desactualizado.BahiaNumero, desactualizado.RackNumero);
                if (desactualizado.Nombre != esperado)
                {
                    desactualizado.Nombre = esperado;
                }
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("update-estado")]
        public async Task<IActionResult> UpdateEspacioEstado(UpdateEspacioEstadoRequest request)
        {
            var espacio = await _context.Espacios.FindAsync(request.EspacioId);
            if (espacio is null) return NotFound();

            espacio.Estado = request.Estado;
            espacio.AlmacenableId = request.AlmacenableId;
            espacio.AlmacenableTipo = request.AlmacenableTipo;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("release")]
        public async Task<IActionResult> ReleaseEspacio(ReleaseEspacioRequest request)
        {
            var espacio = await _context.Espacios.FindAsync(request.EspacioId);
            if (espacio is null) return NotFound();

            espacio.Estado = EspacioEstado.Disponible;
            espacio.AlmacenableId = null;
            espacio.AlmacenableTipo = null;
            await _context.SaveChangesAsync();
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
            int EspacioId,
            EspacioEstado Estado,
            int? AlmacenableId,
            string? AlmacenableTipo = null);

        public sealed record ReleaseEspacioRequest(int EspacioId);
    }
}