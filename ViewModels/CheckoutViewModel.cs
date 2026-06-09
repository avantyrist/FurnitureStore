using System.ComponentModel.DataAnnotations;

namespace FurnitureStore.ViewModels
{
    public class CheckoutViewModel
    {
        [Required]
        [StringLength(300)]
        [Display(Name = "Адрес доставки")]
        public string ShippingAddress { get; set; } = null!;

        [Required]
        [Phone]
        [Display(Name = "Телефон")]
        public string Phone { get; set; } = null!;
    }
}
