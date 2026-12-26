using System.ComponentModel.DataAnnotations;

namespace App.Data.Entities;

public class CartItemEntity
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ProductId { get; set; }

    [Range(1, byte.MaxValue)]
    public byte Quantity { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation Properties
    public UserEntity User { get; set; } = null!;

    public ProductEntity Product { get; set; } = null!;
}