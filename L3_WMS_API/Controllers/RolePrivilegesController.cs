using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using L3_WMS_API.DBContext;
using L3_WMS_Models;

namespace L3_WMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolePrivilegesController : ControllerBase
    {
        //NOTA: ESTA CONTROLADOR YA NO SE USA

        //private readonly L3_WMSDBContext _context;

        //public RolePrivilegesController(L3_WMSDBContext context)
        //{
        //    _context = context;
        //}

        //// GET: api/RolePrivileges/5
        //[HttpGet("{id}")]
        //public async Task<ActionResult<RolePrivilege>> GetRolePrivilege(int id)
        //{
        //    var rolePrivilege = await _context.RolePrivileges
        //        .Include(rp => rp.Role)
        //        .Include(rp => rp.Privilege)
        //        .FirstOrDefaultAsync(rp => rp.Id == id);

        //    if (rolePrivilege == null)
        //    {
        //        return NotFound();
        //    }

        //    return rolePrivilege;
        //}

        //// GET: api/RolePrivileges/ByRoleId/5
        //[HttpGet("ByRoleId/{roleId}")]
        //public async Task<ActionResult<List<RolePrivilege>>> GetPrivilegeByRoleID(int? roleId)
        //{
        //    //Modify this to get only the privileges list
        //    Role? role = await _context.Roles.FindAsync(roleId);
        //    if (role == null)
        //    {
        //        return NotFound($"El rol con ID = {roleId} no existe.");
        //    }

        //    var privilegesByRole =
        //        await _context.RolePrivileges
        //        .Where(rp => rp.RoleId == roleId)
        //        .Include(rp => rp.Privilege) //Load also the reference of each privilege
        //        .ToListAsync();

        //    if (privilegesByRole == null)
        //    {
        //        return NotFound();
        //    }
        //    return privilegesByRole;
        //}

        //// POST: api/RolePrivileges
        //// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        //[HttpPost]
        //public async Task<ActionResult<RolePrivilege>> PostRolePrivilege(RolePrivilege rolePrivilege)
        //{
        //    //Ensure privilege is not already added to the role
        //    RolePrivilege? result =
        //        await _context.RolePrivileges
        //        .Where(rp =>
        //            rp.RoleId == rolePrivilege.RoleId
        //            && rp.PrivilegeId == rolePrivilege.PrivilegeId)
        //        .Include(rp => rp.Role)
        //        .Include(rp => rp.Privilege)
        //        .FirstOrDefaultAsync();

        //    if (result != null)
        //    {
        //        //we can not add duplicated privileges
        //        return Conflict("No se puede agregar el mismo permiso a un rol.");
        //    }

        //    //Ensure requested role and privilege exists
        //    Role? requestedRole = await _context.Roles.Where(r => r.Id == rolePrivilege.RoleId).FirstOrDefaultAsync();
        //    Privilege? requestedPrivilege = await _context.Privileges.Where(p => p.Id == rolePrivilege.PrivilegeId).FirstOrDefaultAsync();
        //    if (requestedRole == null)
        //    {
        //        return NotFound($"El rol requerido no fue encontrado. ID: {rolePrivilege.RoleId}");
        //    }
        //    if (requestedRole.SystemRole)
        //    {
        //        return Conflict("Los roles de sistema no pueden modificarse");
        //    }
        //    if (requestedPrivilege == null)
        //    {
        //        return NotFound($"El privilegio requerido no fue encontrado. ID: {rolePrivilege.PrivilegeId}");
        //    }

        //    rolePrivilege.Role = requestedRole;
        //    rolePrivilege.Privilege = requestedPrivilege;
        //    _context.RolePrivileges.Add(rolePrivilege);
        //    await _context.SaveChangesAsync();

        //    return CreatedAtAction("GetRolePrivilege", new { id = rolePrivilege.Id }, rolePrivilege);
        //}

        //// DELETE: api/RolePrivileges/5
        //[HttpDelete("ByRoleId/{roleId}")]
        //public async Task<IActionResult> DeleteAllPrivilegesFromRole(int roleId)
        //{
        //    var rolePrivilege = 
        //        await _context.RolePrivileges
        //        .Where(rp => rp.RoleId == roleId)
        //        .ToListAsync();

        //    if (rolePrivilege == null)
        //    {
        //        return NotFound();
        //    }

        //    _context.RolePrivileges.RemoveRange(rolePrivilege);
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}

        //// DELETE: api/RolePrivileges/1/FromRoleId/1
        //[HttpDelete("{privilegeId}/FromRoleId/{roleId}")]
        //public async Task<IActionResult> DeleteAllPrivilegesFromRole(int privilegeId, int roleId)
        //{
        //    RolePrivilege? rolePrivilege =
        //        await _context.RolePrivileges
        //        .Where(rp => rp.RoleId == roleId && rp.PrivilegeId == privilegeId)
        //        .Include(rp => rp.Role)
        //        .FirstOrDefaultAsync();

        //    if (rolePrivilege == null)
        //    {
        //        return NotFound();
        //    }
        //    else if(rolePrivilege.Role.SystemRole)
        //    {
        //        //System roles are forbidden from deletion
        //        return StatusCode(403);
        //    }

        //    _context.RolePrivileges.Remove(rolePrivilege);
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}

        ////// GET: api/RolePrivileges
        ////[HttpGet]
        ////public async Task<ActionResult<IEnumerable<RolePrivilege>>> GetRolePrivileges()
        ////{
        ////    return await _context.RolePrivileges.ToListAsync();
        ////}

        ////// GET: api/RolePrivileges/5
        ////[HttpGet("{id}")]
        ////public async Task<ActionResult<RolePrivilege>> GetRolePrivilege(int id)
        ////{
        ////    var rolePrivilege = await _context.RolePrivileges.FindAsync(id);

        ////    if (rolePrivilege == null)
        ////    {
        ////        return NotFound();
        ////    }

        ////    return rolePrivilege;
        ////}

        ////// PUT: api/RolePrivileges/5
        ////// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        ////[HttpPut("{id}")]
        ////public async Task<IActionResult> PutRolePrivilege(int id, RolePrivilege rolePrivilege)
        ////{
        ////    if (id != rolePrivilege.Id)
        ////    {
        ////        return BadRequest();
        ////    }

        ////    _context.Entry(rolePrivilege).State = EntityState.Modified;

        ////    try
        ////    {
        ////        await _context.SaveChangesAsync();
        ////    }
        ////    catch (DbUpdateConcurrencyException)
        ////    {
        ////        if (!RolePrivilegeExists(id))
        ////        {
        ////            return NotFound();
        ////        }
        ////        else
        ////        {
        ////            throw;
        ////        }
        ////    }

        ////    return NoContent();
        ////}

        ////// POST: api/RolePrivileges
        ////// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        ////[HttpPost]
        ////public async Task<ActionResult<RolePrivilege>> PostRolePrivilege(RolePrivilege rolePrivilege)
        ////{
        ////    _context.RolePrivileges.Add(rolePrivilege);
        ////    await _context.SaveChangesAsync();

        ////    return CreatedAtAction("GetRolePrivilege", new { id = rolePrivilege.Id }, rolePrivilege);
        ////}

        ////// DELETE: api/RolePrivileges/5
        ////[HttpDelete("{id}")]
        ////public async Task<IActionResult> DeleteRolePrivilege(int id)
        ////{
        ////    var rolePrivilege = await _context.RolePrivileges.FindAsync(id);
        ////    if (rolePrivilege == null)
        ////    {
        ////        return NotFound();
        ////    }

        ////    _context.RolePrivileges.Remove(rolePrivilege);
        ////    await _context.SaveChangesAsync();

        ////    return NoContent();
        ////}

        //private bool RolePrivilegeExists(int id)
        //{
        //    return _context.RolePrivileges.Any(e => e.Id == id);
        //}
    }
}
