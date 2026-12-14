using System.ComponentModel.DataAnnotations;

namespace ECommerce.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int UserId { get; set; } // Kim yazmış

        public int ProductId { get; set; }
        
        [MaxLength(500)]
        public string Context {  get; set; }
    }
}
