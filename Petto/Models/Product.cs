using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petto.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Range(0, 10000)]
        public int StockQuantity { get; set; }

        [MaxLength(300)]
        public string? Picture { get; set; }

        [NotMapped]
        public IFormFile? PictureFile { get; set; }

        [NotMapped]
        [Url]
        public string? PictureUrl { get; set; }

        public string? Description { get; set; }
        public bool IsAvailable { get; set; } = true;

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
