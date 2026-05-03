using L3_WMS_API.DBContext;
using L3_WMS_Models;
using L3_WMS_Models.Config;
using L3_WMS_Models.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace L3_WMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileManagementController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;
        private OnPremServerSettings _onPremServerSettings;

        public FileManagementController(L3_WMSDBContext context, IOptions<OnPremServerSettings>  onPremServerSettings)
        {
            _context = context;
            _onPremServerSettings = onPremServerSettings.Value;
        }

        [HttpPost("uploadOnPrem")]
        public async Task<ActionResult> UploadFileToOnPrem([FromForm]IFormFile file, [FromForm] string tarjaID)
        {
            string folderPath = Path.Combine(_onPremServerSettings.FileStoragePath, tarjaID);

            if (file == null || file.Length == 0)
            {
                return BadRequest("No se recibió archivo.");
            }

            EnsureDirectory(folderPath);

            var filePath = Path.Combine(folderPath, file.FileName); //TODO: SANITIZE FILE NAME
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            OperationResult result = await CreateFileRegister(file.FileName, int.Parse(tarjaID));

            if (result.IsSuccess)
            {
                return Ok("Archivo subido exitosamente.");
            }
            else 
            {
                return BadRequest($"Hubo un problema en el registro del archivo. Mensaje: {result.ExceptionMessage}");
            }

        }

        private async Task<OperationResult> CreateFileRegister(string fileName, int tarjaID)
        {
            OperationResult result = new();
            Tarja? tarja = await _context.Tarjas.FindAsync(tarjaID);

            if (tarja == null)
            {
                result.ExceptionMessage = $"No se encontró la tarja con ID {tarjaID}.";
                return result;
            }

            UploadedFile uploadedFile = new UploadedFile
            {
                Nombre = fileName,
                TarjaId = tarjaID,
                FileStatus = UploadedFileStatus.OnPremises
            };

            _context.UploadedFiles.Add(uploadedFile);
            await _context.SaveChangesAsync();

            result.IsSuccess = true;
            return result;
        }

        private static void EnsureDirectory(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }
    }
}
