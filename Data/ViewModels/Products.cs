using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YumBlazor.Data.ViewModels
{
    public class Products
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "1000", ErrorMessage = "Price must be between 0.01 and 1000.", ParseLimitsInInvariantCulture = true)]
        public decimal Price { get; set; }

        public string? Description { get; set; }
        public string? SpecialTag { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Select a category.")]
        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; } = null!;

        public string? ImageUrl { get; set; }
    }
}
