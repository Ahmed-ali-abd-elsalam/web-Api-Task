using Microsoft.EntityFrameworkCore;

namespace web_Api_Task
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Dog> Dogs { get; set; }

    }
}
