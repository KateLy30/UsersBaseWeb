using Microsoft.EntityFrameworkCore;
using WebPractic.Domain.Entity;

namespace WebPractic.Domain
{
    public class DataContext : DbContext 
    {
        public DbSet<User> Users { get; set; }
        public DataContext() { }
        public DataContext(DbContextOptions<DataContext> options) :base(options) { }
    }
}
