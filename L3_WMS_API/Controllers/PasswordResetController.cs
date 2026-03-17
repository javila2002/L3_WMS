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
    public class PasswordResetController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public PasswordResetController(L3_WMSDBContext context)
        {
            _context = context;
        }
        
        [HttpGet("token")]
        public async Task<ActionResult<string>> CreateToken()
        {
            return TokenGenerator.GetStringToken();
        }


            // GET: api/PasswordResetTokens?email=asa,resetToken=aasa
        [HttpGet]
        public async Task<ActionResult<PasswordResetToken>> IsEmailAllowedToReset(string email, string resetToken)
        {
            var tokenData = await _context.PasswordResetTokens.Where(t => t.UserEmail == email).FirstOrDefaultAsync();
            if (tokenData != null)
            {
                return tokenData;
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<string>> CreateNewPasswordResetAsync(string email)
        {
            PasswordResetToken tokenData = new();
            tokenData.UserEmail = email;
            tokenData.Token = TokenGenerator.GetStringToken();
            tokenData.TokenExpiry = DateTime.UtcNow.AddHours(1);//TODO: Definir cuanto tiempo vamos a dejar para expirar

            _context.PasswordResetTokens.Add(tokenData);
            await _context.SaveChangesAsync();
            return tokenData.Token;
        }

        [HttpPut]
        public async Task<ActionResult> ChangePassword(UserPasswordData pData)
        {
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
                await RemoveTokenRegister(tokenData);
                return Unauthorized("Token no longer valid. Request new token.");
            }

            // Email and token are correct. Assign password to user.
            Usuario? user = await _context.Usuarios
                    .Where(u => u.Email == tokenData.UserEmail)
                    .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound($"No hay usuario con email \"{tokenData.UserEmail}\"");
            }

            await RemoveTokenRegister(tokenData);

            return Ok();
        }

        private async Task RemoveTokenRegister(PasswordResetToken tokenData)
        {
            _context.PasswordResetTokens.Remove(tokenData);
            await _context.SaveChangesAsync();
        }

        //Que necesito:
        // Crear un registro (iniciado por un admin), para crear el reset token
        // Confirmar que el email y token están permitidos para resetar el password de el usuario ligado al email
        // obtener email, token y nuevo password para asignarlo - solo se asigna si el email y token son correctos.
    }
}
