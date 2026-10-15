using System.Data;
using L3_WMS_API.DBContext;
using L3_WMS_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using L3_WMS_Models.Helper;
using L3_WMS_API.Helpers;

namespace L3_WMS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarjaTipoOperacionController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public TarjaTipoOperacionController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TarjaTipoOperacion>>> GetAll()
        {
            return await _context.TarjaTipoOperaciones.AsNoTracking().ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TarjaTipoOperacion>> Get(int id)
        {
            var item = await _context.TarjaTipoOperaciones.FindAsync(id);
            if (item == null) return NotFound();
            return item;
        }

        [HttpPost]
        public async Task<ActionResult<TarjaTipoOperacion>> Create(TarjaTipoOperacion input)
        {
            _context.TarjaTipoOperaciones.Add(input);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = input.Id }, input);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, TarjaTipoOperacion input)
        {
            if (id != input.Id) return BadRequest();
            var exists = await _context.TarjaTipoOperaciones.AnyAsync(e => e.Id == id);
            if (!exists) return NotFound();
            _context.Entry(input).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.TarjaTipoOperaciones.FindAsync(id);
            if (item == null) return NotFound();
            _context.TarjaTipoOperaciones.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<TarjaTipoOperacion>>> GetPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] GridFilter? filter = null,
            [FromQuery] GridSort? sort = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;

            IQueryable<TarjaTipoOperacion> query = _context.TarjaTipoOperaciones.AsNoTracking();

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(TarjaTipoOperacion), filter.Field);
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

            return new PagedResult<TarjaTipoOperacion>
            {
                Data = data,
                TotalCount = totalCount
            };
        }

        [HttpPost("{tipoOperacionId:int}/next-folio")]
        public async Task<ActionResult<NextFolioResponse>> GetNextFolio(int tipoOperacionId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var tipoOperacion = await _context.TarjaTipoOperaciones
                    .FirstOrDefaultAsync(x => x.Id == tipoOperacionId);

                if (tipoOperacion is null)
                {
                    await transaction.RollbackAsync();
                    return NotFound();
                }

                tipoOperacion.Consecutivo += 1;
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var folio = string.IsNullOrWhiteSpace(tipoOperacion.Nomenclatura)
                    ? tipoOperacion.Consecutivo.ToString()
                    : $"{tipoOperacion.Nomenclatura}{tipoOperacion.Consecutivo}";

                return Ok(new NextFolioResponse(
                    tipoOperacion.Id!.Value,
                    tipoOperacion.TipoOperacion,
                    tipoOperacion.Consecutivo,
                    tipoOperacion.Nomenclatura,
                    folio));
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }




        public sealed record NextFolioResponse(
            int TarjaTipoOperacionId,
            TipoOperacionTarja TipoOperacion,
            int Consecutivo,
            string Nomenclatura,
            string Folio);
    }
}