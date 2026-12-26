
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.Models.Profile;

public class ProfileEditViewModel
{
    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(50, MinimumLength = 2,
        ErrorMessage = "Ad en az 2, en fazla 50 karakter olmalıdır.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(50, MinimumLength = 2,
        ErrorMessage = "Soyad en az 2, en fazla 50 karakter olmalıdır.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta adresi zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; } = string.Empty;
}

