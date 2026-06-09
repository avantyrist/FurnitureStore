using System.ComponentModel.DataAnnotations;

namespace FurnitureStore.ViewModels
{
    public class ProductCreateEditViewModel
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = null!;

        [Required, StringLength(2000)]
        public string Description { get; set; } = null!;

        [Range(0, 999999)]
        public decimal Price { get; set; }

        [Range(0, 999999)]
        public decimal? DiscountPrice { get; set; }

        public string? Material { get; set; }
        public string? Color { get; set; }
        public string? Style { get; set; }
        public string? Dimensions { get; set; }
        public double? Weight { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }

        public List<IFormFile>? ImageFiles { get; set; }
    }
}
