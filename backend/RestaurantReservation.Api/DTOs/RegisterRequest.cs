using System.ComponentModel.DataAnnotations;

namespace RestaurantReservation.Api.DTOs
{
    public class RegisterRequest
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; } = "";

        [Required]
        [EmailAddress]
        [StringLength(254)]
        public string Email { get; set; } = "";

        [Required]
        [MinLength(8)]
        [StringLength(128)]
        public string Password { get; set; } = "";
    }
}
