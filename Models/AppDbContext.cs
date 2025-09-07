using Microsoft.EntityFrameworkCore;
using student_reg.models;
using System.Collections.Generic;
namespace blog_api.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<User_profile> User_profile { get; set; }
        public DbSet<Class_info>  Class_info { get; set; }
        public DbSet<Exam_info> Exam_info { get; set; }
        public DbSet<Subject_info> Subject_info { get; set; }
        public DbSet<User_info> User_info { get; set; }
    }
}