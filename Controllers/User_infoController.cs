using blog_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using student_reg.models;
using System.Reflection.Metadata;



namespace student_reg.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class User_infoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public User_infoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetUser_info")]
        public async Task<IActionResult> GetUser_info()
        {
            var User_info = await _context.User_info.ToListAsync();
            return Ok(User_info);
        }

        [HttpGet("FindUser_info/{id}")]
        public async Task<IActionResult> FindUser_info(int id)
        {
            var User_info = await _context.User_info.FindAsync(id);
            if (User_info == null)
            {
                return NotFound($"User information with ID {id} does not exist");
            }

            return Ok(User_info);
        }

        [HttpPost("CreateUser_info")]
        public async Task<IActionResult> CreateUser_info(User_info User_info )
        {
            _context.User_info.Add(User_info);
            await _context.SaveChangesAsync();
            return Ok(User_info);

        }

        [HttpPost("EditUser_info")]
        public async Task<IActionResult> EditUser_info(User_info User_info)
        {
            var rows = await _context.User_info
                .Where(x => x.id == User_info.id)
                .ExecuteUpdateAsync(x => x
                    .SetProperty(u => u.name, User_info.name)
                    .SetProperty(u => u.date_of_birth, User_info.date_of_birth)
                    .SetProperty(u => u.age, User_info.age)
                    .SetProperty(u => u.admision_no, User_info.admision_no)
                    .SetProperty(u => u.stud_class, User_info.stud_class)
                    .SetProperty(u => u.gender, User_info.gender));
            return Ok(User_info);
        }

    }
}
