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
        private readonly ILogger<TarjasController> _logger;

        public TarjasController(L3_WMSDBContext context, ILogger<TarjasController> logger)
        {
            _context = context;
            _logger = logger;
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
                .Include(t => t.CreadaPor)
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
                .Include(t => t.CreadaPor)
                .Include(t => t.TarjaTipoOperacion)
                .Include(t => t.Documentos)
                .Include(t => t.Operador)
                .Include(t => t.Vehiculo)
                .Include(t => t.Embarques)
                    .ThenInclude(e => e.CargoItems).ThenInclude(c => c.Estado)
                .Include(t => t.Embarques)
                    .ThenInclude(e => e.CargoItems).ThenInclude(c => c.Identificador).ThenInclude(i => i!.Embalaje)
                .Include(t => t.Embarques)
                    .ThenInclude(e => e.CargoItems).ThenInclude(c => c.Localizacion).ThenInclude(l => l!.Almacen)
                .Include(t => t.Embarques)
                    .ThenInclude(e => e.CargoItems).ThenInclude(c => c.Localizacion).ThenInclude(l => l!.Espacio)
                .AsSplitQuery()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tarja == null)
            {
                return NotFound();
            }

            return tarja;
        }

        [HttpPost("{id}/aplicar")]
        public async Task<IActionResult> AplicarTarja(int id, [FromQuery] int? usuarioId)
        {
            var tarja = await _context.Tarjas
                .Include(t => t.Embarques)
                    .ThenInclude(e => e.CargoItems).ThenInclude(c => c.Identificador)
                .Include(t => t.Embarques)
                    .ThenInclude(e => e.CargoItems).ThenInclude(c => c.Localizacion).ThenInclude(l => l!.Espacio)
                .AsSplitQuery()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tarja is null)
            {
                return NotFound();
            }

            if (tarja.Status != TarjaEstados.Inspeccion)
            {
                return BadRequest("La tarja debe estar en estado Inspección para aplicarse.");
            }

            var cargoItems = (tarja.Embarques ?? new List<Embarque>()).SelectMany(e => e.CargoItems).ToList();
            if (cargoItems.Count == 0)
            {
                return BadRequest("La tarja no tiene cargo items para aplicar al inventario.");
            }

            var ahora = DateTime.Now;
            var consecutivo = 0;
            var ocupados = new List<(InventarioItem Item, Espacio Espacio)>();
            foreach (var cargo in cargoItems)
            {
                consecutivo++;
                var nombre = $"{tarja.Nombre}-{consecutivo:000}";
                var origen = cargo.Identificador;

                var item = new InventarioItem
                {
                    Nombre = nombre,
                    ProductoId = tarja.ProductoId,
                    ClasificacionId = tarja.ClasificacionId,
                    CompaniaId = tarja.CompaniaId,
                    EspacioId = cargo.Localizacion?.EspacioId,
                    Identificador = new Identificador
                    {
                        Nombre = origen?.Nombre ?? nombre,
                        Codigo = origen?.Codigo ?? string.Empty,
                        EmbalajeId = origen?.EmbalajeId,
                        Embarque = origen?.Embarque ?? string.Empty,
                        Lote = origen?.Lote ?? string.Empty,
                        Peso = origen?.Peso ?? 0
                    },
                    Estancia = new Estancia
                    {
                        Nombre = nombre,
                        FechaIngreso = ahora,
                        Cantidad = 1,
                        Peso = (decimal)(origen?.Peso ?? 0),
                        EstadoId = cargo.EstadoId,
                        Comentario = $"Entrada por Tarja {tarja.Nombre}"
                    }
                };
                _context.InventarioItems.Add(item);

                var transaccion = new InventoryItemTransaction
                {
                    InventarioItem = item,
                    CargoItemId = cargo.Id,
                    TarjaId = tarja.Id,
                    Nombre = nombre,
                    CreadaPorId = usuarioId,
                    CreadaFecha = ahora,
                    Movimiento = Movimiento.Entrada,
                    Origen = Origen.Tarja,
                    Cantidad = 1,
                    Observaciones = $"Entrada por Tarja {tarja.Nombre}"
                };
                _context.InventoryItemTransactions.Add(transaccion);
                cargo.InventoryItemTransaction = transaccion;

                if (cargo.Localizacion?.Espacio is not null)
                {
                    cargo.Localizacion.Espacio.Estado = EspacioEstado.Ocupado;
                    cargo.Localizacion.Espacio.AlmacenableTipo = "INVENTARIOITEM";
                    ocupados.Add((item, cargo.Localizacion.Espacio));
                }
            }

            tarja.Status = TarjaEstados.Aplicada;
            await _context.SaveChangesAsync();

            foreach (var (inv, esp) in ocupados)
            {
                esp.AlmacenableId = inv.Id;
            }
            await _context.SaveChangesAsync();

            return Ok(new { creados = cargoItems.Count });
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

            // El tipo de operación ya está rastreado por GetNextFolioAsync; se usa solo la FK.
            tarja.TarjaTipoOperacion = null!;

            if (tarja.Transportista is not null)
            {
                _context.Entry(tarja.Transportista).State = EntityState.Unchanged;
            }

            if (tarja.Compania is not null)
            {
                if (tarja.Compania.Id is > 0)
                {
                    tarja.CompaniaId = tarja.Compania.Id;
                }
                tarja.Compania = null;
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

            if (tarja.CreadaPor is not null)
            {
                if (tarja.CreadaPor.Id is > 0)
                {
                    tarja.CreadaPorId = tarja.CreadaPor.Id;
                }
                tarja.CreadaPor = null;
            }

            if (tarja.CreadaPorId is null or <= 0)
            {
                await transaction.RollbackAsync();
                return BadRequest("CreadaPorId requerido: la tarja debe registrar el usuario que la crea.");
            }

            if (!await _context.Usuarios.AnyAsync(u => u.Id == tarja.CreadaPorId))
            {
                await transaction.RollbackAsync();
                return BadRequest($"Usuario no encontrado para CreadaPorId: {tarja.CreadaPorId}.");
            }

            try
            {
                foreach (var embarque in tarja.Embarques)
                {
                    foreach (var cargoItem in embarque.CargoItems)
                    {
                        cargoItem.Estado = null;
                        if (cargoItem.Localizacion is not null)
                        {
                            cargoItem.Localizacion.AlmacenId ??= cargoItem.Localizacion.Almacen?.Id;
                            cargoItem.Localizacion.EspacioId ??= cargoItem.Localizacion.Espacio?.Id;
                            cargoItem.Localizacion.Almacen = null;
                            cargoItem.Localizacion.Espacio = null;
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
                            cargoItem.Localizacion!.Espacio = null;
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
                tarja.Id = null;
                foreach (var embarque in tarja.Embarques)
                {
                    embarque.Id = null;
                    foreach (var cargoItem in embarque.CargoItems)
                    {
                        cargoItem.Id = null;
                        if (cargoItem.Identificador is not null)
                        {
                            cargoItem.Identificador.Id = null;
                        }
                        if (cargoItem.Localizacion is not null)
                        {
                            cargoItem.Localizacion.Id = null;
                        }
                    }
                }
            }
            catch (Exception)
            {
            }

            try
            {
                _context.Tarjas.Add(tarja);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                var detail = ex.InnerException?.Message ?? ex.Message;
                _logger.LogError(ex, "Error al guardar la Tarja: {Detail}", detail);
                return Problem(title: "No se pudo guardar la Tarja", detail: detail, statusCode: 500);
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

            var folio = TarjaTipoOperacion.FormatFolio(tipoOperacion.Nomenclatura, tipoOperacion.Consecutivo);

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
                    var espacioId = cargoItem.Localizacion?.EspacioId;
                    if (cargoItem.Id is null || espacioId is null)
                    {
                        continue;
                    }

                    var espacio = await _context.Espacios.FindAsync(espacioId.Value);
                    if (espacio is null)
                    {
                        continue;
                    }

                    espacio.Estado = EspacioEstado.Reservado;
                    espacio.AlmacenableId = cargoItem.Id.Value;
                    espacio.AlmacenableTipo = "CARGO_ITEM";
                }
            }

            await _context.SaveChangesAsync();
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
                .Include(t => t.CreadaPor)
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