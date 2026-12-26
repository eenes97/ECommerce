using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.Models.Cart;

public class CartEditViewModel
{
    public List<CartEditItemViewModel> Items { get; set; } = new();

    public int TotalQuantity =>
        Items.Sum(item => item.Quantity);

    public decimal TotalAmount =>
        Items.Sum(item => item.TotalPrice);
}

public class CartEditItemViewModel
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    [Range(1, 255,
        ErrorMessage = "Ürün adedi 1 ile 255 arasında olmalıdır.")]
    public int Quantity { get; set; }

    public byte StockAmount { get; set; }

    public bool Enabled { get; set; }

    public decimal TotalPrice => UnitPrice * Quantity;
}

