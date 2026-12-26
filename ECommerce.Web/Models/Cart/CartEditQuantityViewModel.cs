using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.Models.Cart;

public class CartEditQuantityViewModel
{
    [Required(ErrorMessage = "Sepet ürünü zorunludur.")]
    [Range(1, int.MaxValue,
        ErrorMessage = "Geçerli bir sepet ürünü seçiniz.")]
    public int CartItemId { get; set; }

    [Required(ErrorMessage = "Ürün adedi zorunludur.")]
    [Range(1, 255,
        ErrorMessage = "Ürün adedi 1 ile 255 arasında olmalıdır.")]
    public int Quantity { get; set; }
}

