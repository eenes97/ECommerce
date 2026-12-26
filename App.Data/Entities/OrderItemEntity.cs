using System.ComponentModel.DataAnnotations;

namespace App.Data.Entities;

public class OrderItemEntity
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    [Range(1, byte.MaxValue)]
    public byte Quantity { get; set; }

    [DataType(DataType.Currency)]
    public decimal UnitPrice { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation Properties
    public OrderEntity Order { get; set; } = null!;

    public ProductEntity Product { get; set; } = null!;
}