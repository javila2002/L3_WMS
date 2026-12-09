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

                if (almacen.Id is not null && await _context.Almacenes.AnyAsync(a => a.Id == almacen.Id))
                {
                    await UpdateAlmacenGraphAsync(almacen);
                }
                else
                {
                    _context.Almacenes.Add(almacen);
                }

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

        private async Task UpdateAlmacenGraphAsync(Almacen almacen)
        {
            var existente = await _context.Almacenes
                .Include(a => a.Bahias!)
                    .ThenInclude(b => b.Racks)
                .FirstAsync(a => a.Id == almacen.Id);

            _context.Entry(existente).CurrentValues.SetValues(almacen);

            var bahiasRecibidas = almacen.Bahias ?? new List<Bahia>();
            existente.Bahias ??= new List<Bahia>();

            foreach (var bahiaExistente in existente.Bahias
                         .Where(b => !bahiasRecibidas.Any(r => r.Id is not null && r.Id == b.Id)).ToList())
            {
                _context.Bahias.Remove(bahiaExistente);
            }

            foreach (var bahiaRecibida in bahiasRecibidas)
            {
                var bahia = bahiaRecibida.Id is null
                    ? null
                    : existente.Bahias.FirstOrDefault(b => b.Id == bahiaRecibida.Id);

                if (bahia is null)
                {
                    bahiaRecibida.Almacen = null;
                    bahiaRecibida.AlmacenId = existente.Id!.Value;
                    foreach (var rackNuevo in bahiaRecibida.Racks ?? new List<Rack>())
                    {
                        rackNuevo.Bahia = null;
                        rackNuevo.BahiaId = null;
                    }
                    existente.Bahias.Add(bahiaRecibida);
                    continue;
                }

                _context.Entry(bahia).CurrentValues.SetValues(bahiaRecibida);
                bahia.AlmacenId = existente.Id!.Value;

                var racksRecibidos = bahiaRecibida.Racks ?? new List<Rack>();
                bahia.Racks ??= new List<Rack>();

                foreach (var rackExistente in bahia.Racks
                             .Where(r => !racksRecibidos.Any(x => x.Id is not null && x.Id == r.Id)).ToList())
                {
                    _context.Racks.Remove(rackExistente);
                }

                foreach (var rackRecibido in racksRecibidos)
                {
                    var rack = rackRecibido.Id is null
                        ? null
                        : bahia.Racks.FirstOrDefault(r => r.Id == rackRecibido.Id);

                    if (rack is null)
                    {
                        rackRecibido.Bahia = null;
                        rackRecibido.BahiaId = bahia.Id;
                        bahia.Racks.Add(rackRecibido);
                    }
                    else
                    {
                        _context.Entry(rack).CurrentValues.SetValues(rackRecibido);
                        rack.BahiaId = bahia.Id;
                    }
                }
            }

            almacen.Id = existente.Id;
        }

        private async Task SyncWarehouseRooms()
        {
            try
            {
                await SyncEspaciosPorTotalAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sincronizando espacios: {ex.Message}");
                throw;
            }
        }

        private async Task SyncEspaciosPorTotalAsync()
        {
            var almacenes = await _context.Almacenes.AsNoTracking()
                .Select(a => new { a.Id, a.CantidadBahias, a.CantidadRacksPorBahia })
                .ToListAsync();

            foreach (var a in almacenes)
            {
                var total = a.CantidadBahias * (a.CantidadRacksPorBahia > 0 ? a.CantidadRacksPorBahia : 1);

                var espacios = await _context.Espacios
                    .Where(e => EF.Property<int?>(e, "AlmacenId") == a.Id)
                    .ToListAsync();

                var diferencia = total - espacios.Count;

                if (diferencia > 0)
                {
                    var almacenRef = await _context.Almacenes.FindAsync(a.Id);
                    for (var i = 0; i < diferencia; i++)
                    {
                        _context.Espacios.Add(new Espacio
                        {
                            Almacen = almacenRef,
                            Estado = EspacioEstado.Disponible
                        });
                    }
                }
                else if (diferencia < 0)
                {
                    var sobrantes = espacios
                        .Where(e => e.Estado == EspacioEstado.Disponible)
                        .OrderByDescending(e => e.Id)
                        .Take(-diferencia)
                        .ToList();
                    _context.Espacios.RemoveRange(sobrantes);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
