
namespace ECommerce.Web.Models.Profile;

public class ProfileDetailsViewModel
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string RoleName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}

