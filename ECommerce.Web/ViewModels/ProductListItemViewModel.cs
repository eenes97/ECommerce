
namespace ECommerce.Web.ViewModels;

public class ProductListItemViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public int CategoryId { get; set; }

    public byte StockAmount { get; set; }

    public bool Enabled { get; set; }
}

