using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using L3_WMS_API.DBContext;
using L3_WMS_Models;
using L3_WMS_Models.Helper;
using L3_WMS_API.Helpers;
using L3_WMS_Models.WorkFlowManagement;
using System.Data;

namespace L3_WMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TarjasController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public TarjasController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tarja>>> GetTarjas()
        {
            return await _context.Tarjas
                .Include(t => t.Transportista)
                .Include(t => t.Producto)
                .Include(t => t.Clasificacion)
                //.Include(t => t.Volumenes)
                .Include(t => t.Transportista)
                .Include(t => t.Vehiculo)
                .Include(t => t.TarjaTipoOperacion)
                .Include(t => t.Documentos)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tarja>> GetTarja(int? id)
        {
            var tarja = await _context.Tarjas
                .Include(t => t.Transportista)
                .Include(t => t.Producto)
                .Include(t => t.Clasificacion)
                //.Include(t => t.Volumenes)
                .Include(t => t.TarjaTipoOperacion)
                .Include(t => t.Documentos)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tarja == null)
            {
                return NotFound();
            }

            return tarja;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTarja(int? id, Tarja tarja)
        {
            if (id != tarja.Id)
            {
                return BadRequest();
            }

            _context.Entry(tarja).State = EntityState.Modified;

            if (tarja is IWorkFlowable<TarjaEstados> flow && flow.StageAudits.Count > 0)
            {
                foreach (var audit in flow.StageAudits)
                {
                    _context.Set<StageAudit<TarjaEstados>>().Add(audit);
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TarjaExists(id))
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

        [HttpPost]
        public async Task<ActionResult<Tarja>> PostTarja(Tarja tarja)
        {
            if (tarja.TarjaTipoOperacionId <= 0)
            {
                return BadRequest("TarjaTipoOperacionId requerido.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var nextFolio = await GetNextFolioAsync(tarja.TarjaTipoOperacionId);
            if (nextFolio is null)
            {
                await transaction.RollbackAsync();
                return BadRequest($"TarjaTipoOperacion no encontrado para Id: {tarja.TarjaTipoOperacionId}.");
            }

            tarja.Nombre = nextFolio.Folio;

            if (tarja.Transportista is not null)
            {
                _context.Entry(tarja.Transportista).State = EntityState.Unchanged;
            }

            if (tarja.Producto is not null)
            {
                _context.Entry(tarja.Producto).State = EntityState.Unchanged;
            }

            if (tarja.Clasificacion is not null)
            {
                _context.Entry(tarja.Clasificacion).State = EntityState.Unchanged;
            }

            if (tarja.Operador is not null)
            {
                _context.Entry(tarja.Operador).State = EntityState.Unchanged;
            }

            if (tarja.Vehiculo is not null)
            {
                _context.Entry(tarja.Vehiculo).State = EntityState.Unchanged;
            }

            if (tarja.TarjaTipoOperacion is not null)
            {
                _context.Entry(tarja.TarjaTipoOperacion).State = EntityState.Unchanged;
            }

            try
            {
                foreach (var embarque in tarja.Embarques)
                {
                    foreach (var cargoItem in embarque.CargoItems)
                    {
                        cargoItem.Estado = null;
                    }
                }
            }
            catch (Exception ex)
            {
                int a = 1;
            }

            try
            {
                foreach (var embarque in tarja.Embarques)
                {
                    foreach (var cargoItem in embarque.CargoItems)
                    {
                        cargoItem.Identificador!.Embalaje = null;
                    }
                }
            }
            catch (Exception ex)
            {
                int a = 1;
            }

            try
            {
                foreach (var embarque in tarja.Embarques)
                {
                    foreach (var cargoItem in embarque.CargoItems)
                    {
                        if (cargoItem.Localizacion != null && cargoItem.Localizacion!.Almacen != null)
                        {
                            cargoItem.Localizacion!.Almacen = null;
                            cargoItem.Localizacion!.Bahia = null;
                            cargoItem.Localizacion!.Rack = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                int a = 1;
            }

            try
            {
                _context.Tarjas.Add(tarja);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                int a = 1;
            }

            await UpdateEspaciosFromTarjaAsync(tarja);

            await transaction.CommitAsync();

            return CreatedAtAction("GetTarja", new { id = tarja.Id }, tarja);
        }

        private async Task<TarjaTipoOperacionController.NextFolioResponse?> GetNextFolioAsync(int tipoOperacionId)
        {
            var tipoOperacion = await _context.TarjaTipoOperaciones
                .FirstOrDefaultAsync(x => x.Id == tipoOperacionId);

            if (tipoOperacion is null)
            {
                return null;
            }

            tipoOperacion.Consecutivo += 1;
            await _context.SaveChangesAsync();

            var folio = string.IsNullOrWhiteSpace(tipoOperacion.Nomenclatura)
                ? tipoOperacion.Consecutivo.ToString()
                : $"{tipoOperacion.Nomenclatura}{tipoOperacion.Consecutivo}";

            return new TarjaTipoOperacionController.NextFolioResponse(
                tipoOperacion.Id!.Value,
                tipoOperacion.TipoOperacion,
                tipoOperacion.Consecutivo,
                tipoOperacion.Nomenclatura,
                folio);
        }

        private async Task UpdateEspaciosFromTarjaAsync(Tarja tarja)
        {
            if (tarja.Embarques is null)
            {
                return;
            }

            foreach (var embarque in tarja.Embarques)
            {
                foreach (var cargoItem in embarque.CargoItems)
                {
                    if (!TryGetEspacioUpdateArgs(cargoItem, out var almacenId, out var bahiaId, out var rackId, out var pearId, out var pearName))
                    {
                        continue;
                    }

                    await _context.Database.ExecuteSqlRawAsync(
                        "EXEC UpdateEspacioEstado @AlmacenId={0}, @BahiaId={1}, @RackId={2}, @Estado={3}, @PearId={4}, @PearName={5}",
                        almacenId, bahiaId!, rackId!, (int)EspacioEstado.Reservado, pearId, pearName);
                }
            }
        }

        private static bool TryGetEspacioUpdateArgs(
            CargoItem cargoItem,
            out int almacenId,
            out int? bahiaId,
            out int? rackId,
            out int pearId,
            out string pearName)
        {
            almacenId = 0;
            bahiaId = null;
            rackId = null;
            pearId = 0;
            pearName = string.Empty;

            if (cargoItem.Id is null || cargoItem.Localizacion is null)
            {
                return false;
            }

            if (cargoItem.Localizacion.AlmacenId is null)
            {
                return false;
            }

            almacenId = cargoItem.Localizacion.AlmacenId.Value;
            bahiaId = cargoItem.Localizacion.BahiaId;
            rackId = cargoItem.Localizacion.RackId;
            pearId = cargoItem.Id.Value;
            pearName = cargoItem.Nombre;

            return true;
        }

        // GET: api/Tarjas/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Tarja>>> GetTarjasPaged(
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

            IQueryable<Tarja> query = _context.Tarjas
                .Include(t => t.Transportista)
                .Include(t => t.Producto)
                .Include(t => t.Clasificacion)
                .Include(t => t.Operador)
                //.Include(t => t.Volumenes)
                .Include(t => t.Transportista)
                .Include(t => t.Vehiculo)
                .Include(t => t.TarjaTipoOperacion)
                .Include(t => t.Documentos);

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Tarja), filter.Field);

                query = PagingHelpers.ApplyFilter(query, filter.Field!, filter.Operator!, value, propertyType);
            }

            if (sort is not null && !string.IsNullOrWhiteSpace(sort.Field))
            {
                var desc = string.Equals(sort.Direction, "desc", StringComparison.OrdinalIgnoreCase);
                query = desc
                    ? query.OrderByDescending(t => EF.Property<object>(t, sort.Field!))
                    : query.OrderBy(t => EF.Property<object>(t, sort.Field!));
            }

            var sql = query.ToQueryString();
            Console.WriteLine(sql);

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Tarja>
            {
                Data = data,
                TotalCount = totalCount
            };
        }

        private bool TarjaExists(int? id)
        {
            return _context.Tarjas.Any(e => e.Id == id);
        }
    }
}