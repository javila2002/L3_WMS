using System.Data;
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
    public class TarjaSolicitudController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public TarjaSolicitudController(L3_WMSDBContext context)
        {
            _context = context;
        }

        private IQueryable<TarjaSolicitud> Full() => _context.TarjaSolicitudes
            .Include(s => s.Clasificacion)
            .Include(s => s.Producto)
            .Include(s => s.Compania)
            .Include(s => s.Vehiculo)
            .Include(s => s.CreadaPor)
            .Include(s => s.Embarques);

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TarjaSolicitud>>> GetAll()
        {
            return await Full().AsNoTracking().ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TarjaSolicitud>> Get(int id)
        {
            var item = await Full().AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
            if (item == null) return NotFound();
            return item;
        }

        [HttpPost]
        public async Task<ActionResult<TarjaSolicitud>> Create(TarjaSolicitud input)
        {
            input.Id = null;
            input.Status = TarjaSolicitudEstados.Inicializada;
            input.Clasificacion = null;
            input.Producto = null;
            input.Compania = null;
            input.Vehiculo = null;
            input.CreadaPor = null;
            input.Tarja = null;
            foreach (var e in input.Embarques) { e.Id = null; e.TarjaSolicitud = null; }

            _context.TarjaSolicitudes.Add(input);
            await _context.SaveChangesAsync();

            input.Nombre = $"SOL-{input.Id:0000}";
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = input.Id }, input);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, TarjaSolicitud input)
        {
            if (id != input.Id) return BadRequest();
            var current = await _context.TarjaSolicitudes.Include(s => s.Embarques).FirstOrDefaultAsync(s => s.Id == id);
            if (current is null) return NotFound();

            current.Nombre = string.IsNullOrWhiteSpace(input.Nombre) ? current.Nombre : input.Nombre;
            current.Descripcion = input.Descripcion;
            current.ClasificacionId = input.ClasificacionId;
            current.ProductoId = input.ProductoId;
            current.CompaniaId = input.CompaniaId;
            current.TipoTransporte = input.TipoTransporte;
            current.VehiculoId = input.VehiculoId;
            current.FechaHoraInicio = input.FechaHoraInicio;
            current.FechaHoraTermino = input.FechaHoraTermino;
            current.Status = input.Status;
            current.NumeroTarja = input.NumeroTarja;
            current.TarjaId = input.TarjaId;

            current.Embarques.Clear();
            foreach (var e in input.Embarques)
            {
                current.Embarques.Add(new TarjaSolicitudEmbarque { Nombre = e.Nombre, Lotes = e.Lotes });
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.TarjaSolicitudes.FindAsync(id);
            if (item == null) return NotFound();
            _context.TarjaSolicitudes.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<TarjaSolicitud>>> GetPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] GridFilter? filter = null,
            [FromQuery] GridSort? sort = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;

            IQueryable<TarjaSolicitud> query = Full().AsNoTracking();

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(TarjaSolicitud), filter.Field);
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

            return new PagedResult<TarjaSolicitud> { Data = data, TotalCount = totalCount };
        }

        [HttpPost("{id:int}/enviar")]
        public async Task<IActionResult> Enviar(int id)
        {
            var item = await _context.TarjaSolicitudes.FirstOrDefaultAsync(s => s.Id == id);
            if (item is null) return NotFound();
            if (item.Status != TarjaSolicitudEstados.Inicializada)
                return BadRequest("Solo se pueden enviar solicitudes en estado Inicializada.");

            item.Status = TarjaSolicitudEstados.Enviada;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{id:int}/generar")]
        public async Task<ActionResult<TarjaSolicitud>> Generar(int id, [FromQuery] int? usuarioId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                var solicitud = await _context.TarjaSolicitudes
                    .Include(s => s.Embarques)
                    .Include(s => s.Vehiculo)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (solicitud is null) return NotFound();
                if (solicitud.Status != TarjaSolicitudEstados.Enviada)
                    return BadRequest("Solo se pueden generar tarjas de solicitudes en estado Enviada.");

                var transportistaId = solicitud.Vehiculo?.TransportistaId;
                if (transportistaId is null)
                    return BadRequest("El transporte seleccionado no tiene transportista asignado.");

                var operadorId = await _context.Operadores
                    .Where(o => o.TransportistaId == transportistaId)
                    .Select(o => o.Id)
                    .FirstOrDefaultAsync();
                if (operadorId is null)
                    return BadRequest("El transportista no tiene operadores registrados.");

                var tipo = await _context.TarjaTipoOperaciones
                    .FirstOrDefaultAsync(t => t.TipoOperacion == TipoOperacionTarja.Salida);
                if (tipo is null)
                    return BadRequest("No existe un tipo de operacion de Salida configurado.");

                var creadorId = usuarioId ?? solicitud.CreadaPorId;
                if (creadorId is null || !await _context.Usuarios.AnyAsync(u => u.Id == creadorId))
                    return BadRequest("Usuario no valido para generar la tarja.");

                tipo.Consecutivo += 1;
                var folio = TarjaTipoOperacion.FormatFolio(tipo.Nomenclatura, tipo.Consecutivo);

                var tarja = new Tarja
                {
                    Nombre = folio,
                    CreadaPorId = creadorId,
                    TarjaTipoOperacionId = tipo.Id!.Value,
                    TransportistaId = transportistaId.Value,
                    OperadorId = operadorId.Value,
                    VehiculoId = solicitud.VehiculoId,
                    FechaHoraInicio = solicitud.FechaHoraInicio,
                    FechaHoraTermino = solicitud.FechaHoraTermino,
                    ProductoId = solicitud.ProductoId,
                    ClasificacionId = solicitud.ClasificacionId,
                    CompaniaId = solicitud.CompaniaId,
                    Embarques = solicitud.Embarques
                        .Select(e => new Embarque { Nombre = e.Nombre, IdEmbarque = e.Nombre })
                        .ToList()
                };

                _context.Tarjas.Add(tarja);
                await _context.SaveChangesAsync();

                solicitud.TarjaId = tarja.Id;
                solicitud.NumeroTarja = folio;
                solicitud.Status = TarjaSolicitudEstados.Generando;
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return solicitud;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return Problem(title: "No se pudo generar la tarja", detail: ex.InnerException?.Message ?? ex.Message, statusCode: 500);
            }
        }

        [HttpPost("sincronizar")]
        public async Task<IActionResult> SincronizarAtendidas()
        {
            var atendidas = await _context.TarjaSolicitudes
                .Where(s => s.Status == TarjaSolicitudEstados.Generando && s.TarjaId != null)
                .ToListAsync();

            foreach (var s in atendidas) s.Status = TarjaSolicitudEstados.Atendida;
            await _context.SaveChangesAsync();
            return Ok(atendidas.Count);
        }
    }
}
