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
    public class PrivilegesController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public PrivilegesController(L3_WMSDBContext context)
        {
            _context = context;
        }

        // GET ALL RECORDS equivalent
        // GET: api/Privileges
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Privilege>>> GetPrivileges()
        {
            return await _context.Privileges.ToListAsync();
        }

        // GET: api/Privileges/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Privilege>> GetPrivilege(int? id)
        {
            var accessModules = await _context.Privileges.FindAsync(id);

            if (accessModules == null)
            {
                return NotFound();
            }

            return accessModules;
        }

        // GET: api/Privileges/ByRoleId/5
        [HttpGet("ByRoleId/{roleId}")]
        public async Task<ActionResult<List<RolePrivilege>>> GetPrivilegeByRoleID(int? roleId)
        {
            //Modify this to get only the privileges list
            var privilegesByRole = 
                await _context.RolePrivileges
                .Where(rp => rp.RoleId == roleId)
                .Include(rp => rp.Privilege) //Load also the reference of each privilege
                .ToListAsync();

            if (privilegesByRole == null)
            {
                return NotFound();
            }
            return privilegesByRole;
        }

        //// PUT: api/AccessModules/5
        //// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        //[HttpPut("{id}")]
        //public async Task<IActionResult> PutAccessModules(int? id, Privilege accessModules)
        //{
        //    if (id != accessModules.Id)
        //    {
        //        return BadRequest();
        //    }

        //    _context.Entry(accessModules).State = EntityState.Modified;

        //    try
        //    {
        //        await _context.SaveChangesAsync();
        //    }
        //    catch (DbUpdateConcurrencyException)
        //    {
        //        if (!AccessModulesExists(id))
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

        //// POST: api/AccessModules
        //// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        //[HttpPost]
        //public async Task<ActionResult<Privilege>> PostAccessModules(Privilege accessModules)
        //{
        //    _context.Privileges.Add(accessModules);
        //    await _context.SaveChangesAsync();

        //    return CreatedAtAction("GetAccessModules", new { id = accessModules.Id }, accessModules);
        //}

        //// DELETE: api/AccessModules/5
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteAccessModules(int? id)
        //{
        //    var accessModules = await _context.Privileges.FindAsync(id);
        //    if (accessModules == null)
        //    {
        //        return NotFound();
        //    }

        //    _context.Privileges.Remove(accessModules);
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}

        private bool AccessModulesExists(int? id)
        {
            return _context.Privileges.Any(e => e.Id == id);
        }
    }
}
