using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using L3_WMS_API.DBContext;
using L3_WMS_Models;
using L3_WMS_Models.Helper;
using L3_WMS_API.Helpers;
using L3_WMS_API.DTOS;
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
                    .ThenInclude(e => e.Lotes).ThenInclude(l => l.CargoItems).ThenInclude(c => c.Estado)
                .Include(t => t.Embarques)
                    .ThenInclude(e => e.Lotes).ThenInclude(l => l.CargoItems).ThenInclude(c => c.Identificador).ThenInclude(i => i!.Embalaje)
                .Include(t => t.Embarques)
                    .ThenInclude(e => e.Lotes).ThenInclude(l => l.CargoItems).ThenInclude(c => c.Localizacion).ThenInclude(l => l!.Espacio).ThenInclude(e => e!.Almacen)
                .Include(t => t.Embarques)
                    .ThenInclude(e => e.Lotes).ThenInclude(l => l.CargoItems).ThenInclude(c => c.Localizacion).ThenInclude(l => l!.Espacio)
                .Include(t => t.Deliverables)
                    .ThenInclude(d => d.Embarque)
                .Include(t => t.Deliverables)
                    .ThenInclude(d => d.LoteList).ThenInclude(l => l.Lote)
                .Include(t => t.Deliverables)
                    .ThenInclude(d => d.LoteList).ThenInclude(l => l.DeliveryContextInventarioItems).ThenInclude(i => i.InventarioItem).ThenInclude(i => i!.Estancia)
                .Include(t => t.Deliverables)
                    .ThenInclude(d => d.LoteList).ThenInclude(l => l.DeliveryContextInventarioItems).ThenInclude(i => i.InventarioItem).ThenInclude(i => i!.Estancia)
                .Include(t => t.Deliverables)
                    .ThenInclude(d => d.LoteList).ThenInclude(l => l.DeliveryContextInventarioItems).ThenInclude(i => i.InventarioItem).ThenInclude(i => i!.Identificador).ThenInclude(i => i!.Embalaje)
                .Include(t => t.Deliverables)
                    .ThenInclude(d => d.LoteList).ThenInclude(l => l.DeliveryContextInventarioItems).ThenInclude(i => i.InventarioItem).ThenInclude(i => i!.Localizacion).ThenInclude(l => l!.Espacio)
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
                    .ThenInclude(e => e.Lotes).ThenInclude(l => l.CargoItems).ThenInclude(c => c.Identificador)
                .Include(t => t.Embarques)
                    .ThenInclude(e => e.Lotes).ThenInclude(l => l.CargoItems).ThenInclude(c => c.Localizacion).ThenInclude(l => l!.Espacio)
                .AsSplitQuery()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tarja is null)
            {
                return NotFound();
            }

            var cargoItems = (tarja.Embarques ?? new List<Embarque>())
                .SelectMany(e => e.Lotes.SelectMany(l => l.CargoItems).Select(c => (Cargo: c, Embarque: e)))
                .ToList();
            if (cargoItems.Count == 0)
            {
                return BadRequest("La tarja no tiene cargo items para aplicar al inventario.");
            }

            tarja.Status = TarjaEstados.Aplicada;

            if (tarja.TarjaTipoOperacion?.TipoOperacion == TipoOperacionTarja.Salida)
            {
                return await AplicarSalidaAsync(tarja, cargoItems.Select(x => x.Cargo).ToList(), usuarioId);
            }

            var ahora = DateTime.Now;
            var consecutivo = 0;
            var ocupados = new List<(InventarioItem Item, Espacio Espacio)>();
            var creados = new List<(InventarioItem Item, Identificador? Origen)>();
            foreach (var (cargo, embarque) in cargoItems)
            {
                consecutivo++;
                var nombre = $"{tarja.Nombre}-{consecutivo:000}";
                var origen = cargo.Identificador;

                var transaccion = new InventarioItemTransaction
                {
                    Nombre = nombre,
                    FechaTransaccion = ahora,
                    Movimiento = TransactionMovimiento.Entrada,
                    Origen = TransactionOrigen.Tarja,
                    Cantidad = 1,
                    TarjaId = tarja.Id
                };

                var fechaEgreso = new DateTime(1900, 1, 1);
                var finEstancia = fechaEgreso == new DateTime(1900, 1, 1) ? DateTime.Today : fechaEgreso;
                var estancia = new Estancia
                {
                    Nombre = nombre,
                    FechaIngreso = transaccion.FechaTransaccion,
                    FechaEgreso = fechaEgreso,
                    Cantidad = transaccion.Cantidad,
                    Peso = transaccion.Cantidad * (origen?.Peso ?? 0),
                    Tiempo = (finEstancia - transaccion.FechaTransaccion.Date).Days,
                    EstadoId = cargo.EstadoId,
                    Estado = cargo.Estado,
                    Comentario = $"Entrada por Tarja {tarja.Nombre}"
                };

                var item = new InventarioItem
                {
                    Nombre = nombre,
                    ProductoId = tarja.ProductoId,
                    ClasificacionId = tarja.ClasificacionId,
                    CompaniaId = tarja.CompaniaId,
                    Localizacion = cargo.Localizacion?.EspacioId is int espId
                        ? new Localizacion { Nombre = nombre, EspacioId = espId }
                        : null,
                    Estancia = estancia,
                    Transacciones = new List<InventarioItemTransaction> { transaccion },
                    CargoItemId = cargo.Id,
                    IdentificadorId = origen?.Id,
                    TarjaId = tarja.Id
                };
                _context.InventarioItems.Add(item);
                creados.Add((item, origen));

                if (cargo.Localizacion?.Espacio is not null)
                {
                    cargo.Localizacion.Espacio.Estado = EspacioEstado.Ocupado;
                    cargo.Localizacion.Espacio.AlmacenableTipo = "INVENTARIOITEM";
                    ocupados.Add((item, cargo.Localizacion.Espacio));
                }
            }

            await _context.SaveChangesAsync();

            foreach (var (inv, esp) in ocupados)
            {
                esp.AlmacenableId = inv.Id;
            }
            foreach (var (inv, origen) in creados)
            {
                if (origen is not null)
                {
                    origen.InventarioItemId = inv.Id;
                }
            }
            await _context.SaveChangesAsync();

            return Ok(new { creados = cargoItems.Count });
        }

        private async Task<IActionResult> AplicarSalidaAsync(Tarja tarja, List<CargoItem> cargoItems, int? usuarioId)
        {
            var ahora = DateTime.Now;
            var consecutivo = 0;
            var liberados = new List<Espacio>();

            foreach (var cargo in cargoItems)
            {
                consecutivo++;
                var inventarioItem = cargo.Identificador?.InventarioItem;
                if (inventarioItem is null && cargo.Identificador?.InventarioItemId is int inventarioItemId)
                {
                    inventarioItem = await _context.InventarioItems
                        .Include(i => i.Localizacion).ThenInclude(l => l!.Espacio)
                        .FirstOrDefaultAsync(i => i.Id == inventarioItemId);
                }

                if (inventarioItem is null)
                {
                    return BadRequest($"El bulto {cargo.Identificador?.Codigo} no tiene un inventario asignado para dar salida.");
                }

                inventarioItem.Transacciones.Add(new InventarioItemTransaction
                {
                    Nombre = $"{tarja.Nombre}-{consecutivo:000}",
                    FechaTransaccion = ahora,
                    Movimiento = TransactionMovimiento.Salida,
                    Origen = TransactionOrigen.Tarja,
                    Cantidad = 1,
                    TarjaId = tarja.Id
                });

                if (inventarioItem.Localizacion?.Espacio is { } espacio)
                {
                    espacio.Estado = EspacioEstado.Disponible;
                    espacio.AlmacenableId = null;
                    espacio.AlmacenableTipo = null;
                    liberados.Add(espacio);
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new { salidas = cargoItems.Count, liberados = liberados.Count });
        }

        private async Task GuardarDeliverablesAsync(Tarja tarja)
        {
            if (tarja.Deliverables is null) return;

            var enlaces = new List<(DeliveryContextLote Lote, List<int> ItemIds)>();

            foreach (var entrega in tarja.Deliverables)
            {
                entrega.Id = null;
                entrega.Tarja = tarja;
                entrega.Embarque = null;

                foreach (var lote in entrega.LoteList)
                {
                    lote.Lote = null;
                    lote.DeliveryContext = entrega;

                    var itemIds = lote.InventarioItemIds
                        .ToList();

                    lote.DeliveryContextInventarioItems = new List<DeliveryContextInventarioItem>();
                    enlaces.Add((lote, itemIds));
                }
            }

            if (enlaces.Count == 0) return;

            await _context.SaveChangesAsync();

            foreach (var (lote, itemIds) in enlaces)
            {
                if (itemIds.Count == 0) continue;

                var inventarioItems = await _context.InventarioItems
                    .Include(i => i.Estancia)
                    .Where(i => itemIds.Contains(i.Id!.Value))
                        .ToListAsync();
                foreach (var inventarioItem in inventarioItems)
                {
                    _context.DeliveryContextInventarioItems.Add(new DeliveryContextInventarioItem
                    {
                        Nombre = inventarioItem.Nombre,
                        DeliveryContextLoteId = lote.Id,
                        InventarioItemId = inventarioItem.Id,
                        CantidadEntrega = inventarioItem.Estancia?.Cantidad ?? 0,
                        PesoNeto = inventarioItem.Estancia?.Peso ?? 0f
                    });
                }
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutTarja(int? id, TarjaDto dto)
        {
            return await ActualizarTarjaAsync(id, dto.ToTarja());
        }

        [HttpPut("delivery/{id}")]
        public async Task<IActionResult> PutTarjaDelivery(int? id, DTO_tarja_delivery dto)
        {
            var existentes = await _context.DeliveryContexts
                .Include(d => d.LoteList).ThenInclude(l => l.DeliveryContextInventarioItems)
                .Where(d => d.TarjaId == id)
                .ToListAsync();

            _context.DeliveryContexts.RemoveRange(existentes);

            return await ActualizarTarjaAsync(id, dto.ToTarja());
        }

        private async Task<IActionResult> ActualizarTarjaAsync(int? id, Tarja tarja)
        {
            if (id != tarja.Id)
            {
                return BadRequest();
            }

            // Los documentos se administran desde FileManagementOnPremController; evitar que EF intente insertarlos desde el grafo
            tarja.Documentos = new List<UploadedFile>();

            _context.Entry(tarja).State = EntityState.Modified;

            try
            {
                await GuardarDeliverablesAsync(tarja);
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
        public async Task<ActionResult<Tarja>> PostTarja(TarjaDto dto)
        {
            return await CrearTarjaAsync(dto.ToTarja());
        }

        [HttpPost("delivery")]
        public async Task<ActionResult<Tarja>> PostTarjaDelivery(DTO_tarja_delivery dto)
        {
            return await CrearTarjaDeliveryAsync(dto.ToTarja());
        }

        private async Task<ActionResult<Tarja>> CrearTarjaAsync(Tarja tarja)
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

            // Los documentos se administran desde FileManagementOnPremController; evitar que EF intente insertarlos desde el grafo
            tarja.Documentos = new List<UploadedFile>();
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
                    foreach (var cargoItem in embarque.Lotes.SelectMany(l => l.CargoItems))
                    {
                        cargoItem.Estado = null;
                        if (cargoItem.Localizacion is not null)
                        {
                            cargoItem.Localizacion.EspacioId ??= cargoItem.Localizacion.Espacio?.Id;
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
                    foreach (var cargoItem in embarque.Lotes.SelectMany(l => l.CargoItems))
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
                    foreach (var cargoItem in embarque.Lotes.SelectMany(l => l.CargoItems))
                    {
                        if (cargoItem.Localizacion != null)
                        {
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
                    foreach (var lote in embarque.Lotes)
                    {
                        lote.Id = null;
                        foreach (var cargoItem in lote.CargoItems)
                        {
                            cargoItem.Id = null;
                            if (cargoItem.Identificador is not null)
                            {
                                cargoItem.Identificador.Id = null;
                                cargoItem.Identificador.Embarque = embarque;
                                cargoItem.Identificador.Lote = lote;
                            }
                            if (cargoItem.Localizacion is not null)
                            {
                                cargoItem.Localizacion.Id = null;
                            }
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
                await GuardarDeliverablesAsync(tarja);
                await _context.SaveChangesAsync();

                foreach (var cargoItem in tarja.Embarques.SelectMany(e => e.Lotes).SelectMany(l => l.CargoItems))
                {
                    if (cargoItem.Identificador is not null)
                    {
                        cargoItem.Identificador.CargoItemId = cargoItem.Id;
                    }
                }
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









        private async Task<ActionResult<Tarja>> CrearTarjaDeliveryAsync(Tarja tarja)
        {
            if (tarja.TarjaTipoOperacionId <= 0)
            {
                return BadRequest("TarjaTipoOperacionId requerido.");
            }

            if (tarja.CreadaPorId is null or <= 0)
            {
                return BadRequest("CreadaPorId requerido: la tarja debe registrar el usuario que la crea.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var nextFolio = await GetNextFolioAsync(tarja.TarjaTipoOperacionId);
            if (nextFolio is null)
            {
                await transaction.RollbackAsync();
                return BadRequest($"TarjaTipoOperacion no encontrado para Id: {tarja.TarjaTipoOperacionId}.");
            }

            if (!await _context.Usuarios.AnyAsync(u => u.Id == tarja.CreadaPorId))
            {
                await transaction.RollbackAsync();
                return BadRequest($"Usuario no encontrado para CreadaPorId: {tarja.CreadaPorId}.");
            }

            tarja.Id = null;
            tarja.Nombre = nextFolio.Folio;
            tarja.Documentos = new List<UploadedFile>();
            tarja.Embarques = null;//new List<Embarque>();
            tarja.TarjaTipoOperacion = null!;

            try
            {
                _context.Tarjas.Add(tarja);
                await GuardarDeliverablesAsync(tarja);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                var detail = ex.InnerException?.Message ?? ex.Message;
                _logger.LogError(ex, "Error al guardar la Tarja de delivery: {Detail}", detail);
                return Problem(title: "No se pudo guardar la Tarja", detail: detail, statusCode: 500);
            }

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
                foreach (var cargoItem in embarque.Lotes.SelectMany(l => l.CargoItems))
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
            [FromQuery] GridSort? sort = null,
            [FromQuery] TipoOperacionTarja? tipoOperacion = null)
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

            if (tipoOperacion is not null)
            {
                query = query.Where(t => t.TarjaTipoOperacion.TipoOperacion == tipoOperacion);
            }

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