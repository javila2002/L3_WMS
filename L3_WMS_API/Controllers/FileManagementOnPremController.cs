using L3_WMS.Shared.Code;
using L3_WMS_API.DBContext;
using L3_WMS_Models;
using L3_WMS_Models.Config;
using L3_WMS_Models.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.StaticFiles;
using System.IO;

namespace L3_WMS_API.Controllers
{
    /// <summary>
    /// Flow for file uploads using only the OnPrem file server. If cloud management is needed, change to FileManagementController.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class FileManagementOnPremController : Controller
    {
        private readonly L3_WMSDBContext _context;
        private OnPremServerSettings _onPremServerSettings;

        public FileManagementOnPremController(L3_WMSDBContext context, IOptions<OnPremServerSettings> onPremServerSettings)
        {
            _context = context;
            _onPremServerSettings = onPremServerSettings.Value;
            // Rutas relativas se resuelven contra el directorio de la aplicación
            _onPremServerSettings.FileStoragePath = Path.GetFullPath(_onPremServerSettings.FileStoragePath, AppContext.BaseDirectory);
        }

        [HttpGet("{fileId}/Download")]
        public async Task<ActionResult> DownloadFile(int fileId)
        {
            var provider = new FileExtensionContentTypeProvider();
            string? contentType = "";

            var fileInfo = await _context.UploadedFiles.FindAsync(fileId);
            if (fileInfo == null)
            {
                return BadRequest($"Archivo con id {fileId} no existe.");
            }

            string filePath = Path.Combine(_onPremServerSettings.FileStoragePath, fileInfo.TarjaId.ToString(), fileInfo.Nombre);
            if (System.IO.File.Exists(filePath))
            {
                var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                if (provider.TryGetContentType(fileInfo.Nombre, out contentType))
                {
                    return File(stream, contentType, fileInfo.Nombre);
                }
                else 
                {
                    return BadRequest($"No se pudo obtener el tipo de contenido del archivo {fileInfo.Nombre}");
                }
            }

            return BadRequest("El archivo no se encuentra en la ubicación.");

        }

        [HttpGet("{fileId}/ConfirmSave")]
        public async Task<ActionResult> ConfirmSave(int fileId)
        {
            var fileInfo = await _context.UploadedFiles.FindAsync(fileId);
            if (fileInfo == null)
            {
                return BadRequest($"Archivo con id {fileId} no existe.");
            }

            //We only need to set the status to confirm that the file is officially saved. The file is already up in the server.
            fileInfo.FileStatus = UploadedFileStatus.OnPremises;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{fileId}")]
        public async Task<IActionResult> DeleteFile(int fileId)
        {
            var fileInfo = await _context.UploadedFiles.FindAsync(fileId);
            if (fileInfo == null)
            {
                return BadRequest($"Archivo con id {fileId} no existe.");
            }

            var deleteFileResponse = RemoveFileFromOnPrem(fileInfo);
            if (!deleteFileResponse.IsSuccess)//failure
            {
                return BadRequest($"Error al intentar borrar el archivo de los servidores. Error: {deleteFileResponse.ExceptionMessage}");
            }

            var dbResponse = await DeleteFileRegister(fileInfo);
            if (dbResponse.IsSuccess)
            {
                DeleteIfFolderEmptyOnPrem(fileInfo.TarjaId.ToString());
                return NoContent();
            }
            else
            {
                return BadRequest($"Error al intentar borrar el registro del archivo. Error: {dbResponse.ExceptionMessage}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<UploadedFile?>> UploadFileToOnPrem([FromForm] IFormFile file, [FromForm] string tarjaId, [FromForm] string? descripcion = null)
        {
            if (string.IsNullOrWhiteSpace(tarjaId))
            {
                return BadRequest("ID de Tarja no válido");
            }

            int tarjaIdNum = int.Parse(tarjaId);
            //NOTE: EVEN WITH ONLY ONPREM, we still follow Cloud rules for file names to avoid migration issues.
            var sanitizedFileName = CloudFileManager.SanitizeFileName(file.FileName);

            //This only checks names already used for files related to the ID
            if (await IsNameAlreadyUsed(tarjaIdNum, sanitizedFileName))
            {
                return BadRequest($"Nombre del archivo ya es usado en otros archivos de la Tarja. Cambie el nombre o borre el otro archivo. Nombre de archivo no disponible: {sanitizedFileName}");
            }

            string folderPath = Path.Combine(_onPremServerSettings.FileStoragePath, tarjaId);

            if (file == null || file.Length == 0)
            {
                return BadRequest("No se recibió archivo.");
            }

            try
            {
                EnsureDirectory(folderPath);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return BadRequest($"No se pudo crear la carpeta de almacenamiento '{folderPath}'. Revise OnPremServerSettings:FileStoragePath en appsettings.json. Error: {ex.Message}");
            }

            // FileName
            var filePath = Path.Combine(folderPath, sanitizedFileName);

            // NOTE: We already check for name duplication. To avoid errors where file is uploaded but not registered,
            // we'll leave this unchecked, and on file creation, any repeated file not registered in DB will be overwritten.
            // If this is later not inteded, you can use this code to check if file already exists.
            //if (System.IO.File.Exists(filePath))
            //{
            //    return BadRequest($"Ya existe el archivo con un mismo nombre. Nombre: {sanitizedFileName}");
            //}

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            OperationResultValue<UploadedFile> result = await CreateFileRegister(sanitizedFileName, tarjaIdNum, descripcion?.Trim() ?? string.Empty);

            if (result.IsSuccess)
            {
                return Ok(result.Value);
            }
            else
            {
                return BadRequest($"Hubo un problema en el registro del archivo. Mensaje: {result.ExceptionMessage}");
            }
        }

        private async Task<OperationResultValue<UploadedFile>> CreateFileRegister(string fileName, int tarjaID, string descripcion)
        {
            OperationResultValue<UploadedFile> result = new();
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
                Descripcion = descripcion,
                FileStatus = UploadedFileStatus.Pending
            };

            _context.UploadedFiles.Add(uploadedFile);
            await _context.SaveChangesAsync();

            result.Value = new UploadedFile
            {
                Id = uploadedFile.Id,
                Nombre = uploadedFile.Nombre,
                Descripcion = uploadedFile.Descripcion,
                FileStatus = uploadedFile.FileStatus,
                TarjaId = uploadedFile.TarjaId
            };
            result.IsSuccess = true;
            return result;
        }

        private async Task<OperationResult> DeleteFileRegister(UploadedFile uploadedFile)
        {
            OperationResult result = new();
            try
            {
                _context.UploadedFiles.Remove(uploadedFile);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                result.ExceptionMessage = $"Error al intentar borrar el registro del archivo. Mensaje: {ex.Message}";
                return result;
            }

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

        private void DeleteIfFolderEmptyOnPrem(string folderReference)
        {
            string folderPath = Path.Combine(_onPremServerSettings.FileStoragePath, folderReference);
            try
            {
                if (Directory.Exists(folderPath))
                {
                    bool hasFiles = Directory.EnumerateFiles(folderPath).Any();
                    if (!hasFiles) //empty
                    {
                        Directory.Delete(folderPath);
                    }
                }
            }
            catch { }//TODO: Do we manage this exception?
        }

        private OperationResult RemoveFileFromOnPrem(UploadedFile file)
        {
            OperationResult result = new();
            try
            {
                string filePath = Path.Combine(_onPremServerSettings.FileStoragePath, file.TarjaId.ToString(), file.Nombre);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                } // else: report it as deleted, since it does not exist, and register must be deleted anyway

                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                result.ExceptionMessage = $"Hubo un error al tratar de borrar un archivo desde OnPrem. Mensaje: {ex.Message}";
            }
            return result;
        }

        private async Task<bool> IsNameAlreadyUsed(int tarjaId, string newFileName)
        {
            var res = await _context.UploadedFiles.Where(u => u.Nombre == newFileName).FirstOrDefaultAsync();
            if (res == null)
            {
                return false;
            }
            return true;
        }
    }
}
