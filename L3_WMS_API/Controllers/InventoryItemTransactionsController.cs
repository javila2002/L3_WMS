using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using L3_WMS_API.DBContext;
using L3_WMS_Models;

namespace L3_WMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryItemTransactionsController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public InventoryItemTransactionsController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<InventarioItemTransaction>> Post(InventarioItemTransaction transaction)
        {
            transaction.CreadaPor = null;
            transaction.InventarioItem = null;
            transaction.CreadaFecha = DateTime.Now;

            var item = await _context.InventarioItems.Include(i => i.Estancia).FirstOrDefaultAsync(i => i.Id == transaction.InventarioItemId);
            var estancia = item?.Estancia;
            if (estancia != null)
            {
                var nueva = transaction.Movimiento == TransactionMovimiento.Entrada
                    ? estancia.Cantidad + transaction.Cantidad
                    : estancia.Cantidad - transaction.Cantidad;
                if (nueva < 0)
                {
                    return BadRequest("La cantidad resultante no puede ser negativa.");
                }
                estancia.Cantidad = nueva;
            }
            _context.InventoryItemTransactions.Add(transaction);
            await _context.SaveChangesAsync();
            return Ok(transaction);
        }
    }
}
