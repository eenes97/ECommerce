
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.Models.Cart;

public class CartAddProductViewModel
{
    [Required(ErrorMessage = "Ürün seçimi zorunludur.")]
    [Range(1, int.MaxValue,
        ErrorMessage = "Geçerli bir ürün seçiniz.")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Ürün adedi zorunludur.")]
    [Range(1, 255,
        ErrorMessage = "Ürün adedi 1 ile 255 arasında olmalıdır.")]
    public int Quantity { get; set; } = 1;
}

