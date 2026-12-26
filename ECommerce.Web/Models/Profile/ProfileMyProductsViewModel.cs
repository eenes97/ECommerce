
namespace ECommerce.Web.Models.Profile;

public class ProfileMyProductsViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public byte StockAmount { get; set; }

    public bool Enabled { get; set; }

    public DateTime CreatedAt { get; set; }
}

