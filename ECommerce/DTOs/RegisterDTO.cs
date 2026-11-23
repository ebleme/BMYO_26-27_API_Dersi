using System.ComponentModel.DataAnnotations;

namespace ECommerce.DTOs
{
    public class RegisterDTO
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, MaxLength(100)]
        public string Email { get; set; }
        [Required, MaxLength(50)]

        public string Password { get; set; }
    }
}
