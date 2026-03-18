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


            // GET: api/PasswordReset?email=asa&resetToken=aasa
        [HttpGet]
        public async Task<ActionResult<bool>> IsEmailAllowedToResetAsync(string email, string resetToken)
        {
            var tokenData = await _context.PasswordResetTokens
                .Where(t => 
                    t.UserEmail == email
                    && t.Token == resetToken)
                .FirstOrDefaultAsync();
            if (tokenData != null && tokenData.TokenExpiry > DateTime.Now)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        [HttpPost("login")]
        public async Task<ActionResult<string>> DoLogin(EmailPasswordData emailData)
        {
            Usuario? user = await _context.Usuarios
                .Where(e => e.Email == emailData.Email)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound();
            }

            PasswordHasher hasher = new();
            if (hasher.Verify(emailData.Password, user.Password))
            {
                return Ok("Login correcto");
            }
            else
            {
                return BadRequest("Login incorrecto");
            }
        }

        [HttpPost]
        public async Task<ActionResult<string>> CreateNewPasswordResetAsync(EmailPasswordData emailData)
        {
            PasswordResetToken tokenData = new();
            tokenData.UserEmail = emailData.Email;
            tokenData.Token = TokenGenerator.GetStringToken();
            tokenData.TokenExpiry = DateTime.UtcNow.AddHours(1);//TODO: Definir cuanto tiempo vamos a dejar para expirar

            _context.PasswordResetTokens.Add(tokenData);
            await _context.SaveChangesAsync();
            return tokenData.Token;
        }

        [HttpPut]
        public async Task<ActionResult> ChangePasswordAsync(UserPasswordData pData)
        {
            // CHECK TOKEN AND EMAIL MATCH AND IS NOT EXPIRED
            PasswordResetToken? tokenData =
                await _context.PasswordResetTokens
                .Where(prt =>
                    prt.UserEmail == pData.UserEmail
                    && prt.Token == pData.Token)
                .FirstOrDefaultAsync();

            if (tokenData == null)
            {
                return NotFound();
            }

            if (DateTime.Now > tokenData.TokenExpiry)
            {
                await RemoveTokenRegisterAsync(tokenData);
                return Unauthorized("El token expiró.");
            }

            // ASSIGN PASSWORD TO USER
            Usuario? user = await _context.Usuarios
                    .Where(u => u.Email == tokenData.UserEmail)
                    .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound($"No hay usuario con email \"{tokenData.UserEmail}\"");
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

    public class EmailPasswordData
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
