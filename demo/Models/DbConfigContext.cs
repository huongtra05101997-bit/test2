using Microsoft.EntityFrameworkCore;

namespace demo.Models
{
    public class DbConfigContext : DbContext
    {
        public DbConfigContext(DbContextOptions<DbConfigContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }  // ánh xạ đến bảng user
    }
}
