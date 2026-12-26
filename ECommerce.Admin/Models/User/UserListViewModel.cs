
namespace ECommerce.Admin.Models.User;

public class UserListViewModel
{
    public List<UserListItemViewModel> Users { get; set; } = new();
}

public class UserListItemViewModel
{
    public int Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string RoleName { get; set; } = string.Empty;

    public bool Enabled { get; set; }
}

