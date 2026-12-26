using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.ViewModels.Products;

public class ProductEditViewModel
{
    [Required]
    public int Id { get; set; }

    [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
    [Range(1, int.MaxValue,
        ErrorMessage = "Geçerli bir kategori seçiniz.")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "Ürün adı 2 ile 100 karakter arasında olmalıdır.")]
    public string Name { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999",
        ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Ürün fiyatı sıfırdan büyük olmalıdır.")]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    [StringLength(1000,
        ErrorMessage = "Ürün açıklaması en fazla 1000 karakter olabilir.")]
    public string? Details { get; set; }

    [Range(0, 255,
        ErrorMessage = "Stok miktarı 0 ile 255 arasında olmalıdır.")]
    public int StockAmount { get; set; }
}

