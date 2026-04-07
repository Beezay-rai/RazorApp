using Microsoft.EntityFrameworkCore;

namespace Frontend.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<MyRatePolicy> MyRatePolicy { get; set; }
    }
}
