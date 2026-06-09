using System.ComponentModel.DataAnnotations;

namespace FurnitureStore.ViewModels
{
    public class CategoryViewModel
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        public string? ImageUrl { get; set; }
        public int? ParentCategoryId { get; set; }
    }
}
