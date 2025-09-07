using blog_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using student_reg.models;
using System.Reflection.Metadata;



namespace student_reg.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class User_profileController : ControllerBase
    {
        private readonly AppDbContext _context;

        public User_profileController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetUser_profile")]
        public async Task<IActionResult> GetUser_profile()
        {
            var User_profile = await _context.User_profile.ToListAsync();
            return Ok(User_profile);
        }

        [HttpGet("FindUser_profile/{id}")]
        public async Task<IActionResult> FindUser_profile(int id)
        {
            var User_profile = await _context.User_profile.FindAsync(id);
            if (User_profile == null)
            {
                return NotFound($"User profile with ID {id} does not exist");
            }

            return Ok(User_profile);
        }

        [HttpPost("CreateUser_profile")]
        public async Task<IActionResult> CreateUser_profile(User_profile User_profile)
        {
            _context.User_profile.Add(User_profile);
            await _context.SaveChangesAsync();
            return Ok(User_profile);

        }

        [HttpPost("EditUser_profile")]
        public async Task<IActionResult> EditUser_profile(User_profile User_profile)
        {
            var rows = await _context.User_profile
                .Where(x => x.id == User_profile.id)
                .ExecuteUpdateAsync(x => x
                    .SetProperty(u => u.user_id, User_profile.user_id)
                    .SetProperty(u => u.profile_pic, User_profile.profile_pic));
            return Ok(User_profile);
        }

    }
}