using traffic_helper_backend.Models;
using Microsoft.EntityFrameworkCore;

namespace traffic_helper_backend.Data
{
    public class TrafficDbContext : DbContext
    {
        public TrafficDbContext(DbContextOptions<TrafficDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<NewItem> NewItems { get; set; }
        public DbSet<VehicleFine> VehicleFines { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Username = "admin",
                // Pre-hashed value of "admin123" using BCrypt
                PasswordHash = "$2a$11$avL64RPaI4HGg2/xzX/pZeVsAxXCsgwN.Mm7BObMmYq/LMeQKDRf.",
                FullName = "Administrator",
                Role = "admin"
            });
        }
    }
}
