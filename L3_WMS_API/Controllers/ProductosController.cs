using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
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
    public class ProductosController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public ProductosController(L3_WMSDBContext context)
        {
            _context = context;
        }

        // GET: api/Productos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            return await _context.Productos.Include(p => p.Clasificaciones)
                         .ToListAsync();
        }

        // GET: api/Productos/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Producto>>> GetProductosPaged(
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

            IQueryable<Producto> query = _context.Productos
                .Include(p => p.Clasificaciones);

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Producto), filter.Field);

                query = PagingHelpers.ApplyFilter(query, filter.Field!, filter.Operator!, value, propertyType);
            }

            if (sort is not null && !string.IsNullOrWhiteSpace(sort.Field))
            {
                var desc = string.Equals(sort.Direction, "desc", StringComparison.OrdinalIgnoreCase);
                query = desc
                    ? query.OrderByDescending(p => EF.Property<object>(p, sort.Field!))
                    : query.OrderBy(p => EF.Property<object>(p, sort.Field!));
            }

            var sql = query.ToQueryString();
            Console.WriteLine(sql);

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Producto>
            {
                Data = data,
                TotalCount = totalCount
            };
        }

        // GET: api/Productos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetProducto(int? id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            return producto;
        }

        // PUT: api/Productos/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProducto(int? id, Producto producto)
        {
            if (id != producto.Id)
            {
                return BadRequest();
            }

            var clasificacionIds = (producto.Clasificaciones ?? new()).Where(c => c.Id != null).Select(c => c.Id!.Value).ToList();
            var existente = await _context.Productos.Include(p => p.Clasificaciones).FirstOrDefaultAsync(p => p.Id == id);
            if (existente == null)
            {
                return NotFound();
            }

            _context.Entry(existente).CurrentValues.SetValues(producto);
            existente.Clasificaciones = await _context.Clasificaciones.Where(c => clasificacionIds.Contains(c.Id!.Value)).ToListAsync();

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductoExists(id))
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

        // POST: api/Productos
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Producto>> PostProducto(Producto producto)
        {
            var clasificacionIds = (producto.Clasificaciones ?? new()).Where(c => c.Id != null).Select(c => c.Id!.Value).ToList();

            if (producto.Id is not null)
            {
                var existente = await _context.Productos.Include(p => p.Clasificaciones).FirstOrDefaultAsync(p => p.Id == producto.Id);
                if (existente is not null)
                {
                    _context.Entry(existente).CurrentValues.SetValues(producto);
                    if (clasificacionIds.Count > 0)
                    {
                        existente.Clasificaciones = await _context.Clasificaciones.Where(c => clasificacionIds.Contains(c.Id!.Value)).ToListAsync();
                    }
                    await _context.SaveChangesAsync();
                    return CreatedAtAction("GetProducto", new { id = existente.Id }, existente);
                }
            }

            producto.Clasificaciones = await _context.Clasificaciones.Where(c => clasificacionIds.Contains(c.Id!.Value)).ToListAsync();
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProducto", new { id = producto.Id }, producto);
        }

        // DELETE: api/Productos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int? id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
            {
                return NotFound();
            }

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductoExists(int? id)
        {
            return _context.Productos.Any(e => e.Id == id);
        }
    }
}
