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
    public class TarjaCommentsController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public TarjaCommentsController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TarjaComments>>> GetAll()
        {
            return await _context.TarjaComments
                .AsNoTracking()
                .Include(c => c.Usuario)
                .OrderByDescending(c => c.Fecha)
                .ToListAsync();
        }

        [HttpGet("by-tarja/{tarjaId:int}")]
        public async Task<ActionResult<IEnumerable<TarjaComments>>> GetByTarja(int tarjaId)
        {
            return await _context.TarjaComments
                .AsNoTracking()
                .Include(c => c.Usuario).ThenInclude(u => u!.Rol)
                .Where(c => c.TarjaId == tarjaId)
                .OrderByDescending(c => c.Fecha)
                .ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TarjaComments>> Get(int id)
        {
            var item = await _context.TarjaComments
                .AsNoTracking()
                .Include(c => c.Usuario)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (item == null) return NotFound();
            return item;
        }

        [HttpPost]
        public async Task<ActionResult<TarjaComments>> Create(TarjaComments input)
        {
            if (input.TarjaId <= 0)
            {
                return BadRequest("TarjaId requerido.");
            }

            if (input.UsuarioId <= 0)
            {
                return BadRequest("UsuarioId requerido: el comentario debe registrar el usuario que lo crea.");
            }

            if (string.IsNullOrWhiteSpace(input.Comentario))
            {
                return BadRequest("Comentario requerido.");
            }

            if (!await _context.Tarjas.AnyAsync(t => t.Id == input.TarjaId))
            {
                return BadRequest($"Tarja no encontrada para TarjaId: {input.TarjaId}.");
            }

            if (!await _context.Usuarios.AnyAsync(u => u.Id == input.UsuarioId))
            {
                return BadRequest($"Usuario no encontrado para UsuarioId: {input.UsuarioId}.");
            }

            input.Id = null;
            input.Tarja = null;
            input.Usuario = null;
            input.Fecha = input.Fecha == default ? DateTime.Now : input.Fecha;

            _context.TarjaComments.Add(input);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = input.Id }, input);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, TarjaComments input)
        {
            if (id != input.Id) return BadRequest();
            var exists = await _context.TarjaComments.AnyAsync(e => e.Id == id);
            if (!exists) return NotFound();

            input.Tarja = null;
            input.Usuario = null;
            _context.Entry(input).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.TarjaComments.FindAsync(id);
            if (item == null) return NotFound();
            _context.TarjaComments.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<TarjaComments>>> GetPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] GridFilter? filter = null,
            [FromQuery] GridSort? sort = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;

            IQueryable<TarjaComments> query = _context.TarjaComments
                .AsNoTracking()
                .Include(c => c.Usuario);

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(TarjaComments), filter.Field);
                query = PagingHelpers.ApplyFilter(query, filter.Field!, filter.Operator!, value, propertyType);
            }

            if (sort is not null && !string.IsNullOrWhiteSpace(sort.Field))
            {
                var desc = string.Equals(sort.Direction, "desc", StringComparison.OrdinalIgnoreCase);
                query = desc
                    ? query.OrderByDescending(e => EF.Property<object>(e, sort.Field!))
                    : query.OrderBy(e => EF.Property<object>(e, sort.Field!));
            }
            else
            {
                query = query.OrderByDescending(c => c.Fecha);
            }

            var totalCount = await query.CountAsync();
            var data = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<TarjaComments>
            {
                Data = data,
                TotalCount = totalCount
            };
        }
    }
}
