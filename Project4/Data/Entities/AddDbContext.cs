using Microsoft.EntityFrameworkCore;
using Project4.Data;
namespace Project4.Data.Entities
{
    public class AddDbContext : DbContext
    {
        public AddDbContext(DbContextOptions<AddDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
