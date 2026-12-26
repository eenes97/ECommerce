
using System.ComponentModel.DataAnnotations;

namespace App.Data.Entities;

public class PasswordResetTokenEntity
{
    public int Id { get; set; }

    public int UserId { get; set; }

    [Required]
    [MaxLength(64)]
    public string TokenHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime? UsedAtUtc { get; set; }

    // Navigation Property
    public UserEntity User { get; set; } = null!;
}
