using L3_WMS_API.DBContext;
using L3_WMS_API.Tools;
using L3_WMS_Models;
using L3_WMS_Models.PasswordManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Tasks;
using Microsoft.EntityFrameworkCore;

namespace L3_WMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordManagementController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public PasswordManagementController(L3_WMSDBContext context)
        {
            _context = context;
        }
        
        [HttpGet("token")]
        public async Task<ActionResult<string>> CreateToken()
        {
            return TokenGenerator.GetStringToken();
        }


        [HttpGet("check-email")]
        public async Task<ActionResult<bool>> CheckEmailExistsAsync([FromQuery] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var cleanEmail = email.Trim().ToLower();

            return await _context.Usuarios
                .AsNoTracking()
                .AnyAsync(u => u.Email.ToLower() == cleanEmail);
        }

        [HttpGet("is-dummy-password")]
        public async Task<ActionResult<bool>> IsDummyPasswordAsync([FromQuery] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            const string dummyPasswordHash =
                "0018F7862596C60EE8618019F984F3325CF9A221D572B9E7F57B58A2A3A19FA1-F3822ADB4E6F5A88BFE13517B75746A9";

            var cleanEmail = email.Trim().ToLower();

            return await _context.Usuarios
                .AsNoTracking()
                .AnyAsync(u =>
                    u.Email.ToLower() == cleanEmail &&
                    u.Password == dummyPasswordHash);
        }

        // GET: api/PasswordReset?email=asa&resetToken=aasa
        [HttpGet]
        public async Task<ActionResult<bool>> IsEmailAllowedToResetAsync(string email, string resetToken)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(resetToken))
                return false;

            var cleanEmail = email.Trim().ToLower();
            var cleanToken = resetToken.Trim().Trim('"');

            var tokenData = await _context.PasswordResetTokens
                .Where(t =>
                    t.UserEmail.ToLower() == cleanEmail
                    && t.Token == cleanToken)
                .FirstOrDefaultAsync();

            return tokenData != null && tokenData.TokenExpiry > DateTime.UtcNow;
        }

        [HttpPost("login")]
        public async Task<ActionResult<Usuario?>> DoLogin(UserPasswordData emailData)
        {
            if (string.IsNullOrWhiteSpace(emailData?.UserEmail))
            {
                return BadRequest();
            }

            var cleanEmail = emailData.UserEmail.Trim().ToLower();

            Usuario? user = await _context.Usuarios
                .Include(u => u.Rol)
                .ThenInclude(r => r.Privileges)
                .Where(u => u.Email.ToLower() == cleanEmail)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound();
            }

            PasswordHasher hasher = new();
            if (hasher.Verify(emailData.Password, user.Password))
            {
                return Ok(user);
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<string>> CreateNewPasswordResetAsync(UserPasswordData emailData)
        {
            if (string.IsNullOrWhiteSpace(emailData?.UserEmail))
            {
                return BadRequest("El correo electrónico es requerido.");
            }

            var cleanEmail = emailData.UserEmail.Trim();

            var userExists = await _context.Usuarios
                .AsNoTracking()
                .AnyAsync(u => u.Email.ToLower() == cleanEmail.ToLower());

            if (!userExists)
            {
                return NotFound($"No existe ningún usuario registrado con el correo \"{cleanEmail}\".");
            }

            // Only one active reset token per user
            var existingTokens = await _context.PasswordResetTokens
                .Where(t => t.UserEmail.ToLower() == cleanEmail.ToLower())
                .ToListAsync();
            if (existingTokens.Count > 0)
            {
                _context.PasswordResetTokens.RemoveRange(existingTokens);
            }

            PasswordResetToken tokenData = new();
            tokenData.UserEmail = cleanEmail;
            tokenData.Token = TokenGenerator.GetStringToken();
            tokenData.TokenExpiry = DateTime.UtcNow.AddDays(1);//TODO: Definir cuanto tiempo vamos a dejar para expirar

            _context.PasswordResetTokens.Add(tokenData);
            await _context.SaveChangesAsync();
            return tokenData.Token;
        }

        [HttpPut]
        public async Task<ActionResult> ChangePasswordAsync(UserPasswordData pData)
        {
            if (string.IsNullOrWhiteSpace(pData?.UserEmail) || string.IsNullOrWhiteSpace(pData?.Token) || string.IsNullOrWhiteSpace(pData?.Password))
            {
                return BadRequest("Datos incompletos para actualizar la contraseña.");
            }

            var cleanEmail = pData.UserEmail.Trim();
            var cleanToken = pData.Token.Trim().Trim('"');

            // CHECK TOKEN AND EMAIL MATCH AND IS NOT EXPIRED
            PasswordResetToken? tokenData =
                await _context.PasswordResetTokens
                .Where(prt =>
                    prt.UserEmail.ToLower() == cleanEmail.ToLower()
                    && prt.Token == cleanToken)
                .FirstOrDefaultAsync();

            if (tokenData == null)
            {
                return NotFound("El enlace o token de restablecimiento no es válido.");
            }

            if (DateTime.UtcNow > tokenData.TokenExpiry)
            {
                await RemoveTokenRegisterAsync(tokenData);
                return Unauthorized("El token expiró.");
            }

            // ASSIGN PASSWORD TO USER
            Usuario? user = await _context.Usuarios
                    .Where(u => u.Email.ToLower() == cleanEmail.ToLower())
                    .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound($"No existe ningún usuario registrado con el correo \"{cleanEmail}\".");
            }

            PasswordHasher passHasher = new();
            user.Password = passHasher.Hash(pData.Password);
            await _context.SaveChangesAsync();

            await RemoveTokenRegisterAsync(tokenData);

            return Ok();
        }

        private async Task RemoveTokenRegisterAsync(PasswordResetToken tokenData)
        {
            _context.PasswordResetTokens.Remove(tokenData);
            await _context.SaveChangesAsync();
        }
    }
}
