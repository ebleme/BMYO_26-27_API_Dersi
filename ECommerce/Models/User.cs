using System.ComponentModel.DataAnnotations;

namespace ECommerce.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, MaxLength(100)]
        public string Email { get; set; }
        public string Password { get; set; }

        [Required, MaxLength(10)]
        public string Role { get; set; } = "User"; // User veya Admin

        public string Hash { get; set; }
        public string Salt { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
