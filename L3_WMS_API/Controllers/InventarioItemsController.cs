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
    public class InventarioItemsController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public InventarioItemsController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventarioItem>>> GetInventarioItems()
        {
            var lista = await _context.InventarioItems
                .Include(i => i.Producto)
                .Include(i => i.Clasificacion)
                .Include(i => i.Compania)
                .Include(i => i.Estancia)
                    .ThenInclude(e => e!.Estado)
                .Include(i => i.Identificador)
                    .ThenInclude(i => i!.Embalaje)
                .Include(i => i.Identificador)
                    .ThenInclude(i => i!.Embarque)
                .Include(i => i.Identificador)
                    .ThenInclude(i => i!.Lote)
                .Include(i => i.Localizacion)
                    .ThenInclude(l => l!.Espacio)
                        .ThenInclude(e => e!.Almacen)
                .Include(i => i.Transacciones)
                .Include(i => i.Tarja)
                .ToListAsync();
            await LlenarOrigenAsync(lista);
            return lista;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InventarioItem>> GetInventarioItem(int? id)
        {
            var inventarioItem = await _context.InventarioItems
                .Include(i => i.Producto)
                .Include(i => i.Clasificacion)
                .Include(i => i.Compania)
                .Include(i => i.Estancia)
                    .ThenInclude(e => e!.Estado)
                .Include(i => i.Identificador)
                    .ThenInclude(i => i.Embalaje)
                .Include(i => i.Identificador)
                    .ThenInclude(i => i.Embarque)
                .Include(i => i.Identificador)
                    .ThenInclude(i => i.Lote)
                .Include(i => i.Localizacion)
                    .ThenInclude(l => l!.Espacio)
                        .ThenInclude(e => e!.Almacen)
                .Include(i => i.Transacciones)
                .Include(i => i.Tarja)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (inventarioItem == null)
            {
                return NotFound();
            }

            await LlenarOrigenAsync(new List<InventarioItem> { inventarioItem });

            return inventarioItem;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutInventarioItem(int? id, InventarioItem inventarioItem)
        {
            if (id != inventarioItem.Id)
            {
                return BadRequest();
            }

            _context.Entry(inventarioItem).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InventarioItemExists(id))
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
        public async Task<ActionResult<InventarioItem>> PostInventarioItem(InventarioItem inventarioItem)
        {

            

            if (inventarioItem.Compania is not null)
            {
                _context.Entry(inventarioItem.Compania).State = EntityState.Unchanged;
            }

            if (inventarioItem.Clasificacion is not null)
            {
                _context.Entry(inventarioItem.Clasificacion).State = EntityState.Unchanged;
            }

            if (inventarioItem.Producto is not null)
            {
                _context.Entry(inventarioItem.Producto).State = EntityState.Unchanged;
            }

            if (inventarioItem.Identificador?.Embalaje is not null)
            {
                _context.Entry(inventarioItem.Identificador.Embalaje).State = EntityState.Unchanged;
            }

            if (inventarioItem.Estancia?.Estado is not null)
            {
                _context.Entry(inventarioItem.Estancia.Estado).State = EntityState.Unchanged;
            }

            if (inventarioItem.Localizacion?.Espacio is not null)
            {
                inventarioItem.Localizacion.EspacioId ??= inventarioItem.Localizacion.Espacio.Id;
                inventarioItem.Localizacion.Espacio = null;
            }

            _context.InventarioItems.Add(inventarioItem);

            _context.InventoryItemTransactions.Add(new InventarioItemTransaction
            {
                InventarioItem = inventarioItem,
                Nombre = inventarioItem.Nombre,
                CreadaFecha = DateTime.Now,
                Movimiento = TransactionMovimiento.Entrada,
                Origen = TransactionOrigen.Manual,
                Cantidad = inventarioItem.Estancia?.Cantidad ?? 0,
                Observaciones = "Entrada Manual"
            });

            await _context.SaveChangesAsync();

            return CreatedAtAction("GetInventarioItem", new { id = inventarioItem.Id }, inventarioItem);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInventarioItem(int? id)
        {
            var inventarioItem = await _context.InventarioItems.FindAsync(id);
            if (inventarioItem == null)
            {
                return NotFound();
            }

            _context.InventarioItems.Remove(inventarioItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }






        // GET: api/InventarioItems/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<InventarioItem>>> GetInventarioItemsPaged(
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

            IQueryable<InventarioItem> query = _context.InventarioItems
                .Include(i => i.Producto)
                .Include(i => i.Clasificacion)
                .Include(i => i.Compania)
                .Include(i => i.Estancia)
                    .ThenInclude(e => e!.Estado)
                .Include(i => i.Identificador)
                    .ThenInclude(i => i.Embalaje)
                .Include(i => i.Identificador)
                    .ThenInclude(i => i.Embarque)
                .Include(i => i.Identificador)
                    .ThenInclude(i => i.Lote)
                .Include(i => i.Localizacion)
                    .ThenInclude(l => l!.Espacio)
                        .ThenInclude(e => e!.Almacen)
                .Include(i => i.Transacciones)
                .Include(i => i.Tarja);

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(InventarioItem), filter.Field);

                query = PagingHelpers.ApplyFilter(query, filter.Field!, filter.Operator!, value, propertyType);
            }

            if (sort is not null && !string.IsNullOrWhiteSpace(sort.Field))
            {
                var desc = string.Equals(sort.Direction, "desc", StringComparison.OrdinalIgnoreCase);
                query = desc
                    ? query.OrderByDescending(i => EF.Property<object>(i, sort.Field!))
                    : query.OrderBy(i => EF.Property<object>(i, sort.Field!));
            }

            var sql = query.ToQueryString();
            Console.WriteLine(sql);

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            await LlenarOrigenAsync(data);

            return new PagedResult<InventarioItem>
            {
                Data = data,
                TotalCount = totalCount
            };
        }
  




        private async Task LlenarOrigenAsync(List<InventarioItem> items)
        {
            var ids = items.Where(i => i.Id != null).Select(i => i.Id).ToList();
            if (ids.Count == 0) return;

            var transacciones = await _context.InventoryItemTransactions
                .Where(t => ids.Contains(t.InventarioItemId) && t.Movimiento == TransactionMovimiento.Entrada && t.Origen == TransactionOrigen.Tarja)
                .OrderBy(t => t.Id)
                .ToListAsync();

            foreach (var item in items)
            {
                var tr = transacciones.FirstOrDefault(t => t.InventarioItemId == item.Id);
                if (tr is null) continue;
                item.TransaccionEntradaId = tr.Id;
            }
        }

        private bool InventarioItemExists(int? id)
        {
            return _context.InventarioItems.Any(e => e.Id == id);
        }
    }
}