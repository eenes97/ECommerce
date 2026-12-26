
namespace ECommerce.Web.Models.Profile;

public class ProfileMyOrdersViewModel
{
    public int Id { get; set; }

    public string OrderCode { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public int TotalQuantity { get; set; }

    public decimal TotalAmount { get; set; }
}

