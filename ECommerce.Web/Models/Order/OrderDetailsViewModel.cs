
namespace ECommerce.Web.Models.Order;

public class OrderDetailsViewModel
{
    public int Id { get; set; }

    public string OrderCode { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public List<OrderDetailsItemViewModel> Items { get; set; } = new();

    public int TotalQuantity =>
        Items.Sum(i => i.Quantity);

    public decimal TotalAmount =>
        Items.Sum(i => i.TotalPrice);
}

public class OrderDetailsItemViewModel
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice => UnitPrice * Quantity;
}
