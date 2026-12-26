namespace ECommerce.Web.ViewModels.Products;

public class ProductDeleteViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string? Details { get; set; }

    public byte StockAmount { get; set; }
}

