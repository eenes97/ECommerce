using System.ComponentModel.DataAnnotations;

namespace App.Data.Entities;

public class ProductEntity
{
    public int Id { get; set; }

    public int SellerId { get; set; }

    public int CategoryId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    [StringLength(1000)]
    public string? Details { get; set; }

    public byte StockAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool Enabled { get; set; } = true;

    // Navigation Properties
    public UserEntity Seller { get; set; } = null!;

    public CategoryEntity Category { get; set; } = null!;
}