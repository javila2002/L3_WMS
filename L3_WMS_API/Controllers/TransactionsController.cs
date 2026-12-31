using L3_WMS_API.DBContext;
using L3_WMS_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace L3_WMS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public TransactionsController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventarioItemTransaction>>> GetAll()
        {
            return await _context.InventoryItemTransactions
                .AsNoTracking()
                .OrderByDescending(t => t.FechaTransaccion)
                .ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<InventarioItemTransaction>> Get(int id)
        {
            var item = await _context.InventoryItemTransactions
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);
            if (item == null) return NotFound();
            return item;
        }

        [HttpPost]
        public async Task<ActionResult<InventarioItemTransaction>> Create(InventarioItemTransaction input)
        {
            if (string.IsNullOrWhiteSpace(input.Nombre))
            {
                return BadRequest("Nombre requerido.");
            }

            if (input.Cantidad <= 0)
            {
                return BadRequest("Cantidad debe ser mayor a cero.");
            }

            input.Id = null;
            input.FechaTransaccion = DateTime.Now;
            _context.InventoryItemTransactions.Add(input);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = input.Id }, input);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.InventoryItemTransactions.FindAsync(id);
            if (item == null) return NotFound();
            _context.InventoryItemTransactions.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
