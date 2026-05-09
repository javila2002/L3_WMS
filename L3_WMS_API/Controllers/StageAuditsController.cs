using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using L3_WMS_API.DBContext;
using L3_WMS_Models;
using L3_WMS_Models.WorkFlowManagement;

namespace L3_WMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StageAuditsController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;

        public StageAuditsController(L3_WMSDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StageAudit<Enum>>>> GetStageAudits()
        {
            return await _context.Set<StageAudit<Enum>>().ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StageAudit<Enum>>> GetStageAudit(int id)
        {
            var audit = await _context.Set<StageAudit<Enum>>().FindAsync(id);

            if (audit == null)
            {
                return NotFound();
            }

            return audit;
        }

        [HttpPost]
        public async Task<ActionResult<StageAudit<Enum>>> PostStageAudit(StageAudit<Enum> audit)
        {
            _context.Set<StageAudit<Enum>>().Add(audit);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStageAudit), new { id = audit.Id }, audit);
        }

        [HttpDelete("{id}")]
        public async Task<Enum> DeleteStageAudit(int id)
        {
            var audit = await _context.Set<StageAudit<Enum>>().FindAsync(id);
            if (audit == null)
            {
                return null!;
            }

            _context.Set<StageAudit<Enum>>().Remove(audit);
            await _context.SaveChangesAsync();

            return null!;
        }
    }
}