using blog_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using student_reg.models;
using System.Reflection.Metadata;



namespace student_reg.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Exam_infoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public Exam_infoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetExam_info")]
        public async Task<IActionResult> GetExam_info()
        {
            var Exam_info = await _context.Exam_info.ToListAsync();
            return Ok(Exam_info);
        }

        [HttpGet("FindExam_info/{id}")]
        public async Task<IActionResult> FindExam_info(int id)
        {
            var Exam_info = await _context.Exam_info.FindAsync(id);
            if (Exam_info == null)
            {
                return NotFound($"Exam information with ID {id} does not exist");
            }

            return Ok(Exam_info);
        }

        [HttpPost("CreateExam_info")]
        public async Task<IActionResult> CreateExam_info(Exam_info Exam_info )
        {
            _context.Exam_info.Add(Exam_info);
            await _context.SaveChangesAsync();
            return Ok(Exam_info);

        }

        [HttpPost("EditExam_info")]
        public async Task<IActionResult> EditExam_info(Exam_info Exam_info )
        {
            var rows = await _context.Exam_info
                .Where(x => x.id == Exam_info.id)
                .ExecuteUpdateAsync(x => x
                    .SetProperty(u => u.exam_id, Exam_info.exam_id)
                    .SetProperty(u => u.stud_name, Exam_info.stud_name)
                    .SetProperty(u => u.stud_class, Exam_info.stud_class)
                    .SetProperty(u => u.subject, Exam_info.subject)
                    .SetProperty(u => u.score, Exam_info.score));
            return Ok(Exam_info);
        }

    }
}
