using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Api.Models;

namespace RestaurantReservation.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelbuilder)
        {
            base.OnModelCreating(modelbuilder);

            modelbuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        }
    }
}
