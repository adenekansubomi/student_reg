using blog_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using student_reg.models;
using System.Reflection.Metadata;



namespace student_reg.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Subject_infoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public Subject_infoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetSubject_info")]
        public async Task<IActionResult> GetSubject_info()
        {
            var Subject_info = await _context.Subject_info.ToListAsync();
            return Ok(Subject_info);
        }

        [HttpGet("FindSubject_info/{id}")]
        public async Task<IActionResult> FindSubject_info(int id)
        {
            var Subject_info = await _context.Subject_info.FindAsync(id);
            if (Subject_info == null)
            {
                return NotFound($"Subject information with ID {id} does not exist");
            }

            return Ok(Subject_info);
        }

        [HttpPost("CreateSubject_info")]
        public async Task<IActionResult> CreateSubject_info(Subject_info Subject_info)
        {
            _context.Subject_info.Add(Subject_info);
            await _context.SaveChangesAsync();
            return Ok(Subject_info);

        }

        [HttpPost("EditSubject_info")]
        public async Task<IActionResult> EditSubject_info(Subject_info Subject_info)
        {
            var rows = await _context.Subject_info
                .Where(x => x.id == Subject_info.id)
                .ExecuteUpdateAsync(x => x
                    .SetProperty(u => u.subject_id, Subject_info.subject_id)
                    .SetProperty(u => u.subject_name, Subject_info.subject_name));
            return Ok(Subject_info);
        }

    }
}
