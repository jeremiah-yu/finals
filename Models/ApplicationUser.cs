using System.ComponentModel.DataAnnotations;

namespace PropertyInventory.Models;

public class ApplicationUser
{
    public int Id { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    public string FullName { get; set; } = string.Empty;

    public bool IsAdmin { get; set; } = true; // All users are admin by default

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

