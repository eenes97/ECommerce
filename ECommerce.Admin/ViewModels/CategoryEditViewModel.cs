
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Admin.ViewModels;

public class CategoryEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "Kategori adı 2-100 karakter arasında olmalıdır.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Renk kodu zorunludur.")]
    [RegularExpression(@"^[0-9A-Fa-f]{6}$",
        ErrorMessage = "6 karakterli HEX renk kodu giriniz.")]
    public string Color { get; set; } = string.Empty;

    [Required(ErrorMessage = "İkon CSS sınıfı zorunludur.")]
    [StringLength(50, MinimumLength = 2,
    ErrorMessage = "İkon CSS sınıfı 2 ile 50 karakter arasında olmalıdır.")]
    public string IconCssClass { get; set; } = string.Empty;
}
