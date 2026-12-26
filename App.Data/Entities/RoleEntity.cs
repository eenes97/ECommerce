using System.ComponentModel.DataAnnotations;

namespace App.Data.Entities;

public class RoleEntity
{
    public int Id { get; set; }

    [Required]
    [StringLength(10, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public DateTime CreatedAt { get; set; }
}