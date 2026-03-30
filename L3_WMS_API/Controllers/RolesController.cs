using L3_WMS_API.DBContext;
using L3_WMS_Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace L3_WMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public RolesController(L3_WMSDBContext context)
        {
            _context = context;
        }

        //GetAllRecords
        // GET: api/Roles
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Role>>> GetAllRecordsAsync()
        {
            return await _context.Roles
                .Include(r => r.Privileges)
                .Select(r => new Role
                {
                    Id = r.Id,
                    Name = r.Name,
                    SystemRole = r.SystemRole,
                    Privileges = r.Privileges.Select(p => new Privilege
                        {
                            Id = p.Id,
                            ModuleName = p.ModuleName,
                            PrivilegeName = p.PrivilegeName,
                            Description = p.Description
                        }).ToList()
                })
                .ToListAsync();
        }

        // GET: api/Roles/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Role>> GetRoleById(int? id)
        {
            //TODO: Add Security
            var role = await _context.Roles.FindAsync(id);

            if (role == null)
            {
                return NotFound();
            }

            return role;
        }

        // GET: api/Roles/ByUserId/5
        [HttpGet("ByUserId/{userId}")]
        public async Task<ActionResult<Role>> GetRoleByUserId(int userId)
        {
            // Hay que definir la relacion entre usuarios y Roles
            //TEST DATA
            await Task.Delay(1);
            return new Role()
            {
                Id = userId,
                Name = "TestRole",
                SystemRole = false
            };
        }

        // PUT: api/Roles/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRole(int? id, Role role)
        {
            //TODO: Add security

            var rolePrevState = await _context.Roles.FindAsync(id);
            if (rolePrevState == null)
            {
                return NotFound();
            }

            if (rolePrevState.SystemRole)
            {
                return Conflict($"El Rol ID = {id} no puede ser modificado.");
            }

            if (id != role.Id)
            {
                return BadRequest("IDs de URL y contenido no coinciden.");
            }

            //We make sure system role property cannot be modified by update

            if (role.SystemRole)
            {
                return Conflict("Los roles no pueden ser asignados como de sistema");
            }

            //prev state does not need to be tracked after all verifications
            _context.Entry(rolePrevState).State = EntityState.Detached;

            _context.Entry(role).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RoleExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // PUT: api/Roles/AddPrivilegeToRoleId/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{roleId}/AddPrivilegeWithId/{privilegeId}")]
        public async Task<IActionResult> AddPrivilegeToRole(int? roleId, int? privilegeId)
        {
            //TODO: Add security

            var role = await _context.Roles
                .Include(r => r.Privileges)
                .Where(r => r.Id == roleId)
                .FirstOrDefaultAsync();

            if (role == null)
            {
                return NotFound("Role was not found");
            }

            if (role.SystemRole)
            {
                return Conflict($"El Rol ID = {roleId} no puede ser modificado.");
            }

            Privilege? existingPrivilege = role.Privileges.Find(p => p.Id == privilegeId);
            if (existingPrivilege != null)
            {
                return Conflict($"El Rol ID = {roleId} ya tiene el privilegio.");
            }
            
            var privilege = await _context.Privileges.FindAsync(privilegeId);
            if (privilege == null)
            {
                return NotFound("Privilege was not found");
            }

            role.Privileges.Add(privilege);
            _context.Entry(role).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RoleExists(roleId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Roles
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Role>> PostRole(Role role)
        {
            if (role.SystemRole)
            {
                return Conflict("No se pueden crear roles de sistema.");
            }

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRoleById", new { id = role.Id }, role);
        }


        //// PUT: api/Roles/5
        //// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        //[HttpPut("{id}")]
        //public async Task<IActionResult> PutRole(int? id, Role role)
        //{
        //    if (id != role.Id)
        //    {
        //        return BadRequest();
        //    }

        //    _context.Entry(role).State = EntityState.Modified;

        //    try
        //    {
        //        await _context.SaveChangesAsync();
        //    }
        //    catch (DbUpdateConcurrencyException)
        //    {
        //        if (!RoleExists(id))
        //        {
        //            return NotFound();
        //        }
        //        else
        //        {
        //            throw;
        //        }
        //    }

        //    return NoContent();
        //}

        //// POST: api/Roles
        //// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        //[HttpPost]
        //public async Task<ActionResult<Role>> PostRole(Role role)
        //{
        //    _context.Roles.Add(role);
        //    await _context.SaveChangesAsync();

        //    return CreatedAtAction("GetRole", new { id = role.Id }, role);
        //}

        // DELETE: api/Roles/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(int? id)
        {
            // When deleting a role,
            // we need to delete all related records on RolePrivileges
            var role = await _context.Roles
                .Include(r => r.Privileges)
                .Where(r => r.Id == id)
                .SingleOrDefaultAsync();

            if (role == null)
            {
                return NotFound($"El rol con ID = {id} no existe.");
            }
            else if (role.SystemRole)
            {
                // System Roles can't be deleted or modified
                return Conflict($"El rol {role.Name} es del sistema y no puede ser editado.");
            }

            role.Privileges.Clear();
            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{roleId}/DeletePrivilege/{privilegeId}")]
        public async Task<IActionResult> DeletePrivilegeFromRole(int? roleId, int privilegeId)
        {
            var foundRole = await _context.Roles
                .Include(r => r.Privileges)
                .Where(r => r.Id == roleId)
                .SingleOrDefaultAsync();

            if (foundRole == null)
            {
                return NotFound($"El rol con ID = {roleId} no existe.");
            }

            if (foundRole.SystemRole)
            {
                // System Roles can't be deleted or modified
                return Conflict($"El rol {foundRole.Name} es del sistema y no puede ser editado.");
            }

            var privilegeFound = foundRole.Privileges.FirstOrDefault(p => p.Id == privilegeId);
            if (privilegeFound == null)
            {
                return NotFound($"El privilegio con ID = {privilegeId} no existe.");
            }

            foundRole.Privileges.Remove(privilegeFound);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool RoleExists(int? id)
        {
            return _context.Roles.Any(e => e.Id == id);
        }
    }
}
