using blog_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using student_reg.models;
using System.Reflection.Metadata;



namespace student_reg.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Class_infoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public Class_infoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetClass_info")]
        public async Task<IActionResult> GetClass_info()
        {
            var Class_info = await _context.Class_info.ToListAsync();
            return Ok(Class_info);
        }

        [HttpGet("FindClass_info/{id}")]
        public async Task<IActionResult> FindClass_info(int id)
        {
            var Class_info = await _context.Class_info.FindAsync(id);
            if (Class_info == null)
            {
                return NotFound($"Class information ID {id} does not exist");
            }

            return Ok(Class_info);
        }

        [HttpPost("CreateClass_info")]
        public async Task<IActionResult> CreateClass_info(Class_info Class_info)
        {
            _context.Class_info.Add(Class_info);
            await _context.SaveChangesAsync();
            return Ok(Class_info);

        }

        [HttpPost("EditClass_info")]
        public async Task<IActionResult> EditClass_info(Class_info Class_info)
        {
            var rows = await _context.Class_info
                .Where(x => x.id == Class_info.id)
                .ExecuteUpdateAsync(x => x
                    .SetProperty(u => u.class_id, Class_info.class_id)
                    .SetProperty(u => u.stud_class, Class_info.stud_class));
            return Ok(Class_info);
        }

    }
}