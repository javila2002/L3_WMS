using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using L3_WMS_API.DBContext;
using L3_WMS_Models;

namespace L3_WMS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryBatchFileController : ControllerBase
    {
        private static readonly string[] AllowedExtensions = { ".xlsx", ".xls" };
        private const string FolioName = "INVENTARIO";

        private readonly L3_WMSDBContext _context;
        private readonly IWebHostEnvironment _environment;

        public InventoryBatchFileController(L3_WMSDBContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public async Task<ActionResult<List<InventoryBatchFile>>> GetAll()
        {
            return await _context.InventoryBatchFiles
                .AsNoTracking()
                .OrderByDescending(b => b.UploadedDate)
                .ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<InventoryBatchFile>> GetById(int id)
        {
            var batch = await _context.InventoryBatchFiles.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
            return batch is null ? NotFound() : Ok(batch);
        }

        private async Task<string> GetNextFolioAsync()
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var affected = await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE Folios SET Consecutivo = Consecutivo + 1 WHERE Nombre = {FolioName}");

            if (affected == 0)
            {
                _context.Folios.Add(new Folio { Nombre = FolioName, Nomenclatura = "INV", Consecutivo = 0 });
                await _context.SaveChangesAsync();
                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE Folios SET Consecutivo = Consecutivo + 1 WHERE Nombre = {FolioName}");
            }

            var folio = await _context.Folios
                .AsNoTracking()
                .FirstAsync(f => f.Nombre == FolioName);

            await transaction.CommitAsync();
            return $"{folio.Nomenclatura}-{folio.Consecutivo.ToString().PadLeft(6, '0')}";
        }

        [HttpPost("upload")]
        [RequestSizeLimit(104857600)]
        public async Task<ActionResult<InventoryBatchFile>> Upload(
            IFormFile file,
            [FromForm] string? folio,
            [FromForm] string? observaciones)
        {
            if (file is null || file.Length == 0)
            {
                return BadRequest("El archivo es obligatorio.");
            }
            folio = await GetNextFolioAsync();

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                return BadRequest("Solo se permiten archivos Excel (.xlsx, .xls).");
            }

            var folder = Path.Combine(_environment.ContentRootPath, "Uploads", "InventoryBatch");
            Directory.CreateDirectory(folder);

            var storedName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(folder, storedName);
            await using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var entity = new InventoryBatchFile
            {
                Nombre = folio,
                NombreArchivo = Path.GetFileName(file.FileName),
                RutaArchivo = fullPath,
                Folio = folio,
                Observaciones = observaciones,
                UploadedDate = DateTime.Now,
                Estatus = InventoryBatchStatus.Uploaded
            };

            _context.InventoryBatchFiles.Add(entity);
            await _context.SaveChangesAsync();

            return Ok(entity);
        }

        [HttpPost("process/{id:int}")]
        public async Task<IActionResult> Process(int id)
        {
            var batch = await _context.InventoryBatchFiles.FirstOrDefaultAsync(b => b.Id == id);
            if (batch is null)
            {
                return NotFound();
            }

            batch.Estatus = InventoryBatchStatus.Processed;
            await _context.SaveChangesAsync();
            return Ok(batch);
        }
    }
}
