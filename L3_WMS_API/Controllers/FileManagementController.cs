using L3_WMS.Shared.Code;
using L3_WMS_API.DBContext;
using L3_WMS_Models;
using L3_WMS_Models.Config;
using L3_WMS_Models.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace L3_WMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileManagementController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;
        private OnPremServerSettings _onPremServerSettings;
        private CloudFileManager _cloudFileManager;

        public FileManagementController(L3_WMSDBContext context, IOptions<OnPremServerSettings>  onPremServerSettings, CloudFileManager cloudFileManager)
        {
            _context = context;
            _onPremServerSettings = onPremServerSettings.Value;
            _cloudFileManager = cloudFileManager;
        }

        [HttpGet("link/{fileId}")]
        public async Task<ActionResult<string>> GenerateSASURL(int fileId)
        {
            var fileInfo = await _context.UploadedFiles.FindAsync(fileId);
            if (fileInfo == null)
            {
                return BadRequest("El archivo requerido no existe");
            }

            if (fileInfo.FileStatus != UploadedFileStatus.OnCloud)
            {
                return BadRequest("El archivo aun no se guarda como parte de la Tarja.");
            }

            string link = "";
            try
            {
                link = _cloudFileManager.GetFileSASURL(fileInfo.TarjaId.ToString(), fileInfo.Nombre);
            }
            catch(Exception e)
            {
                return BadRequest($"Hubo un error al intentar obtener el link del archivo: {e.Message}");
            }

            return link;
        }

        /// <summary>
        /// - Copy file from OnPrem to Cloud
        /// - File register status changes to OnCloud 
        /// - Removes File from OnPrem
        /// - OnPrem Folder removed if empty
        /// </summary>
        /// <param name="fileId"></param>
        /// <returns></returns>
        [HttpGet("toCloud/{fileId}")]
        public async Task<ActionResult> MoveFileToCloud(int fileId)
        {
            OperationResult result;
            var fileInfo = await _context.UploadedFiles.FindAsync(fileId);
            if (fileInfo == null)
            {
                return BadRequest($"Archivo con id {fileId} no existe.");
            }

            if (fileInfo.FileStatus != UploadedFileStatus.OnPremises)
            {
                return BadRequest($"El archivo ya no se encuentra en Servidores OnPrem");
            }

            string filePath = Path.Combine(_onPremServerSettings.FileStoragePath, fileInfo.TarjaId.ToString(), fileInfo.Nombre);

            string sanitizedFileName = CloudFileManager.SanitizeFileName(fileInfo.Nombre);
            result = await _cloudFileManager.UploadFile(System.IO.File.OpenRead(filePath), sanitizedFileName, fileInfo.TarjaId.ToString());

            if (result.IsSuccess)
            {
                fileInfo.FileStatus = UploadedFileStatus.OnCloud;
                fileInfo.Nombre = sanitizedFileName;
                await _context.SaveChangesAsync();
            }
            else
            {
                return StatusCode(500, result.ExceptionMessage);
            }

            result = RemoveFileFromOnPrem(fileInfo);
            if (result.IsSuccess)
            {
                DeleteIfFolderEmptyOnPrem(Path.Combine(_onPremServerSettings.FileStoragePath, fileInfo.TarjaId.ToString()));
            }
            else
            {
                return StatusCode(500, result.ExceptionMessage);
            }
            return Ok();
            
        }

        /// <summary>
        /// Deletes a file by ID, no matter if is onPrem or onCloud.
        /// If the folder gets empty, it is also deleted.
        /// </summary>
        /// <param name="fileId"></param>
        /// <returns></returns>
        [HttpDelete("{fileId}")]
        public async Task<IActionResult> DeleteFile(int fileId)
        {
            var fileInfo = await _context.UploadedFiles.FindAsync(fileId);
            if (fileInfo == null)
            {
                return BadRequest($"Archivo con id {fileId} no existe.");
            }
            var fileLocation = fileInfo.FileStatus;

            var deleteFileResponse = await RemoveFileFromServer(fileInfo);
            if (!deleteFileResponse.IsSuccess)//failure
            {
                return BadRequest($"Error al intentar borrar el archivo de los servidores. Error: {deleteFileResponse.ExceptionMessage}");
            }

            var dbResponse = await DeleteFileRegister(fileInfo);
            if (dbResponse.IsSuccess)
            {
                await DeleteIfFolderEmpty(fileInfo.TarjaId, fileLocation);
                return NoContent();
            }
            else
            {
                return BadRequest($"Error al intentar borrar el registro del archivo. Error: {dbResponse.ExceptionMessage}");
            }
        }

        
        /// <summary>
        /// Uploads a file to an OnPrem site.
        /// </summary>
        /// <param name="file"></param>
        /// <param name="tarjaId"></param>
        /// <returns></returns>
        [HttpPost("onprem")]
        public async Task<ActionResult<UploadedFile?>> UploadFileToOnPrem([FromForm]IFormFile file, [FromForm] string tarjaId)
        {
            if (string.IsNullOrWhiteSpace(tarjaId))
            {
                return BadRequest("ID de Tarja no válido");
            }

            int tarjaIdNum = int.Parse(tarjaId);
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

            EnsureDirectory(folderPath);

            // FileName Sanitization must comply with cloud rules which are more strict than onprem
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

            OperationResultValue<UploadedFile> result = await CreateFileRegister(sanitizedFileName, tarjaIdNum);

            if (result.IsSuccess)
            {
                return Ok(result.Value);
            }
            else 
            {
                return BadRequest($"Hubo un problema en el registro del archivo. Mensaje: {result.ExceptionMessage}");
            }

        }

        private async Task<OperationResult> RemoveFileFromServer(UploadedFile uploadedFile)
        {
            OperationResult result = new();
            
            if (uploadedFile.FileStatus == UploadedFileStatus.OnPremises)
            {
                result = RemoveFileFromOnPrem(uploadedFile);
            }
            else if(uploadedFile.FileStatus == UploadedFileStatus.OnCloud)
            {
                result = await RemoveFileFromCloud(uploadedFile);
            }
            return result;
        }

        private async Task<OperationResultValue<UploadedFile>> CreateFileRegister(string fileName, int tarjaID)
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
                FileStatus = UploadedFileStatus.OnPremises
            };

            _context.UploadedFiles.Add(uploadedFile);
            await _context.SaveChangesAsync();

            result.Value = uploadedFile;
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

        private async Task DeleteIfFolderEmpty(int folderReference, UploadedFileStatus location)
        {
            if (location == UploadedFileStatus.OnPremises)
            {
                DeleteIfFolderEmptyOnPrem(folderReference.ToString());
            }
            else if(location == UploadedFileStatus.OnCloud)
            {
                await DeleteIfFolderEmptyOnCloud(folderReference.ToString());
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

        private async Task DeleteIfFolderEmptyOnCloud(string folderReference)
        {
            await _cloudFileManager.RemoveFolderPath(folderReference);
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

        private async Task<OperationResult> RemoveFileFromCloud(UploadedFile file)
        {
            OperationResult result;
            result = await _cloudFileManager.RemoveFile(file.TarjaId.ToString(), file.Nombre);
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
