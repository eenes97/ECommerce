
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.Models.ProductComments;

public class CreateProductCommentRequest
{
    [Required]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Yorum metni zorunludur.")]
    [StringLength(500, MinimumLength = 2,
        ErrorMessage = "Yorum 2 ile 500 karakter arasında olmalıdır.")]
    public string Text { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Lütfen 1 ile 5 arasında yıldız seçiniz.")]
    public byte StarCount { get; set; }
}
