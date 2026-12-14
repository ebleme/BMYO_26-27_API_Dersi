using System.ComponentModel.DataAnnotations;

namespace ECommerce.Models
{
    public class Tag
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }

        public List<Product> Products { get; set; } = new List<Product>();
    }
}
