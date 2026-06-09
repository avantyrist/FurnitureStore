using System.ComponentModel.DataAnnotations;

namespace FurnitureStore.Models
{
    public class ProductImage
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        [Required, StringLength(255)]
        public string ImageUrl { get; set; } = null!;

        public bool IsMain { get; set; }
    }
}
