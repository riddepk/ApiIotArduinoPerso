using Microsoft.EntityFrameworkCore;

namespace MaisonetteAPI.Entities.Contexts
{
    public class MyDbContext:DbContext
    {
        public DbSet<HouseState> HouseState { get; set; }
        public DbSet<User> Users { get; internal set; }

        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyDbContext).Assembly);
        }
    }
}
