using System.ComponentModel.DataAnnotations;

namespace Petto.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        [Required]
        public int? ProductId { get; set; }
        public Product? Product { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; } = 1;
    }
}
