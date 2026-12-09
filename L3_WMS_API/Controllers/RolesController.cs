using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using L3_WMS_API.DBContext;
using L3_WMS_Models;
using L3_WMS_Models.Helper;
using L3_WMS_API.Helpers;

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

        // GET: api/Roles
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Role>>> GetRoles()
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
                            Description = p.Description,
                            ModuleType = p.ModuleType,
                            CanExecute = p.CanExecute,
                            CanCreate = p.CanCreate,
                            CanModify = p.CanModify,
                            CanDelete = p.CanDelete
                        }).ToList()
                })
                .ToListAsync();
        }

        // GET: api/Roles/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Role>>> GetRolesPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] GridFilter? filter = null,
            [FromQuery] GridSort? sort = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 20;

            IQueryable<Role> query = _context.Roles
                .Include(r => r.Privileges);

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Role), filter.Field);

                query = PagingHelpers.ApplyFilter(query, filter.Field!, filter.Operator!, value, propertyType);
            }

            if (sort is not null && !string.IsNullOrWhiteSpace(sort.Field))
            {
                var desc = string.Equals(sort.Direction, "desc", StringComparison.OrdinalIgnoreCase);
                query = desc
                    ? query.OrderByDescending(i => EF.Property<object>(i, sort.Field!))
                    : query.OrderBy(i => EF.Property<object>(i, sort.Field!));
            }

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Role>
            {
                Data = data,
                TotalCount = totalCount
            };
        }

        // GET: api/Roles/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Role>> GetRole(int id)
        {
            var role = await _context.Roles
                .Include(r => r.Privileges)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null)
            {
                return NotFound();
            }

            return role;
        }

        // PUT: api/Roles/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRole(int id, Role role)
        {
            if (id != role.Id)
            {
                return BadRequest();
            }

            // Load existing role with privileges
            var existing = await _context.Roles
                .Include(r => r.Privileges)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (existing == null)
                return NotFound();

            // Update scalar properties
            existing.Name = role.Name;
            existing.SystemRole = role.SystemRole;

            // Sync privileges: remove old ones not in the updated list, add new ones
            var incomingIds = role.Privileges.Where(p => p.Id != null && p.Id > 0).Select(p => p.Id).ToHashSet();

            // Remove privileges that are no longer in the list
            var toRemove = existing.Privileges.Where(p => !incomingIds.Contains(p.Id)).ToList();
            foreach (var priv in toRemove)
                _context.Privileges.Remove(priv);

            foreach (var incomingPriv in role.Privileges)
            {
                if (incomingPriv.Id == null || incomingPriv.Id == 0)
                {
                    // New privilege - attach to role
                    existing.Privileges.Add(incomingPriv);
                }
                else
                {
                    // Update existing privilege
                    var existingPriv = existing.Privileges.FirstOrDefault(p => p.Id == incomingPriv.Id);
                    if (existingPriv != null)
                    {
                        existingPriv.Name = incomingPriv.Name;
                        existingPriv.ModuleName = incomingPriv.ModuleName;
                        existingPriv.ModuleType = incomingPriv.ModuleType;
                        existingPriv.Description = incomingPriv.Description;
                        existingPriv.CanExecute = incomingPriv.CanExecute;
                        existingPriv.CanCreate = incomingPriv.CanCreate;
                        existingPriv.CanModify = incomingPriv.CanModify;
                        existingPriv.CanDelete = incomingPriv.CanDelete;
                    }
                }
            }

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

        // POST: api/Roles
        [HttpPost]
        public async Task<ActionResult<Role>> PostRole(Role role)
        {
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetRole), new { id = role.Id }, role);
        }

        // DELETE: api/Roles/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var role = await _context.Roles
                .Include(r => r.Privileges)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null)
            {
                return NotFound();
            }

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Roles/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<Role>>> GetRolesPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] GridFilter? filter = null,
            [FromQuery] GridSort? sort = null)
        {
            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            if (pageSize < 1)
            {
                pageSize = 20;
            }

            IQueryable<Role> query = _context.Roles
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
                        Description = p.Description,
                        ModuleType = p.ModuleType,
                        CanExecute = p.CanExecute,
                        CanCreate = p.CanCreate,
                        CanModify = p.CanModify,
                        CanDelete = p.CanDelete
                    }).ToList()
                });

            if (filter is not null && !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Operator))
            {
                var value = filter.Value ?? string.Empty;
                var propertyType = PagingHelpers.ResolvePropertyType(typeof(Role), filter.Field);

                query = PagingHelpers.ApplyFilter(query, filter.Field!, filter.Operator!, value, propertyType);
            }

            if (sort is not null && !string.IsNullOrWhiteSpace(sort.Field))
            {
                var desc = string.Equals(sort.Direction, "desc", StringComparison.OrdinalIgnoreCase);
                query = desc
                    ? query.OrderByDescending(r => EF.Property<object>(r, sort.Field!))
                    : query.OrderBy(r => EF.Property<object>(r, sort.Field!));
            }

            var sql = query.ToQueryString();
            Console.WriteLine(sql);

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Role>
            {
                Data = data,
                TotalCount = totalCount
            };
        }

        private bool RoleExists(int? id)
        {
            return _context.Roles.Any(e => e.Id == id);
        }
    }
}
