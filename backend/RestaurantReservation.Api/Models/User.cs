using Microsoft.AspNetCore.Identity;

namespace RestaurantReservation.Api.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHasher { get; set; }
        public DateOnly CreatedAt { get; set; }
    }
}
