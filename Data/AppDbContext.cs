using EF_Core_Series.Model;
using Microsoft.EntityFrameworkCore;

namespace EF_Core_Series.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
    }
}
