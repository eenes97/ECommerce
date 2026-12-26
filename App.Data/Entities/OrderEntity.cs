using System.ComponentModel.DataAnnotations;

namespace App.Data.Entities;

public class OrderEntity
{
    public int Id { get; set; }

    public int UserId { get; set; }

    [Required]
    [MinLength(2)]
    public string OrderCode { get; set; } = string.Empty;

    [Required]
    [StringLength(250, MinimumLength = 2)]
    public string Address { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    // Navigation Property
    public UserEntity User { get; set; } = null!;
}