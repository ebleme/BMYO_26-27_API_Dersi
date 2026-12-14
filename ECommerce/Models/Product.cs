using System.ComponentModel.DataAnnotations;

namespace ECommerce.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [MaxLength]
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public bool IsActive { get; set; } = true;
        
    
        // Her ürünün bir kategorisi vardır
        public Category Category { get; set; }
        public List<Tag> Tags { get; set; } = new List<Tag>();
    }
}
