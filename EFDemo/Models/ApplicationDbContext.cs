using Microsoft.EntityFrameworkCore;
namespace EFDemo.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options):base(options) 
        { 
        }

        //DbSet properties map to tables in the database
        public DbSet<Blog> Blogs { get; set; }  

        public DbSet<Post> Posts { get; set; }

    }
}
