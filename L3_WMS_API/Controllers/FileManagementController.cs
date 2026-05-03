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
                DeleteIfFolderEmpty(fileInfo.TarjaId, fileLocation);
                return NoContent();
            }
            else
            {
                return BadRequest($"Error al intentar borrar el registro del archivo. Error: {dbResponse.ExceptionMessage}");
            }
        }

        //OnPrem Functions -------------------------------------------------------------------------------
        /// <summary>
        /// Uploads a file to an OnPrem site.
        /// </summary>
        /// <param name="file"></param>
        /// <param name="tarjaID"></param>
        /// <returns></returns>
        [HttpPost("onprem")]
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

        private void DeleteIfFolderEmpty(int folderReference, UploadedFileStatus location)
        {
            if (location == UploadedFileStatus.OnPremises)
            {
                DeleteIfFolderEmptyOnPrem(folderReference.ToString());
            }
            else if(location == UploadedFileStatus.OnCloud)
            {
                DeleteIfFolderEmptyOnCloud(folderReference.ToString());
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

        private void DeleteIfFolderEmptyOnCloud(string folderReference)
        {
            throw new NotImplementedException();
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
            throw new NotImplementedException();
        }
    }
}
