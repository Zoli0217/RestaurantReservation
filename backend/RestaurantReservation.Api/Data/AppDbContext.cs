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
    }
}
