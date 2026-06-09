using System.ComponentModel.DataAnnotations;

namespace FurnitureStore.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        [Range(1, 1000)]
        public int Quantity { get; set; }
    }
}
