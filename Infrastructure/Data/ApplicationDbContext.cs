using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets
        public DbSet<User> Users { get; set; }

        public DbSet<Notification> Notifications { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<Photo> Photos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // بدل ما تكتب كل العلاقات هنا
            // بتعمل ApplyConfigurationsFromAssembly
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            base.OnModelCreating(modelBuilder);



            // Hardcoded GUIDs for roles
            var Rider = "9E466E21-3B55-4F4D-8D99-123456789001"; // Admin role
            var Driver = "9E466E21-3B55-4F4D-8D99-123456789002"; // Registered role
            var Company = "9E466E21-3B55-4F4D-8D99-123456789003"; // Anonymous role
            var Admin = "9E466E21-3B55-4F4D-8D99-123456789999";
            var SuperAdmin = "9E466E21-3B55-4F4D-8D99-123456789998"; // Registered user



            // Seed roles
            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = Rider, Name = "Rider", NormalizedName = "RIDER" },
                new IdentityRole { Id = Driver, Name = "Driver", NormalizedName = "DRIVER" },
                new IdentityRole { Id = Company, Name = "Company", NormalizedName = "COMPANY" },
                new IdentityRole { Id = Admin, Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Id = SuperAdmin, Name = "SuperAdmin", NormalizedName = "SUPERADMIN" }
            );




        }




    }
}

