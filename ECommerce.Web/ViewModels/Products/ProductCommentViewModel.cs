using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.ViewModels.Products;

public class ProductCommentViewModel
{
    [Required]
    [Range(1, int.MaxValue,
        ErrorMessage = "Geçerli bir ürün seçilmelidir.")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Yorum yazmanız zorunludur.")]
    [StringLength(500, MinimumLength = 2,
        ErrorMessage = "Yorum 2 ile 500 karakter arasında olmalıdır.")]
    public string Text { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yıldız puanı zorunludur.")]
    [Range(1, 5,
        ErrorMessage = "Yıldız puanı 1 ile 5 arasında olmalıdır.")]
    public int StarCount { get; set; }
}

