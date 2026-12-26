using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.Models.Order;

public class OrderCreateViewModel
{
    [Required(ErrorMessage = "Teslimat adresi zorunludur.")]
    [StringLength(250, MinimumLength = 2,
        ErrorMessage = "Adres 2 ile 250 karakter arasında olmalıdır.")]
    public string Address { get; set; } = string.Empty;

    public List<OrderCreateItemViewModel> Items { get; set; } = new();

    public int TotalQuantity =>
        Items.Sum(i => i.Quantity);

    public decimal TotalAmount =>
        Items.Sum(i => i.TotalPrice);
}

public class OrderCreateItemViewModel
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice => UnitPrice * Quantity;
}

