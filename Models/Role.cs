using System.ComponentModel.DataAnnotations;

namespace POSSystem.Models;

public class Role
{
    [Key]
    public int RoleId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Description { get; set; }

    // Permissions stored as JSON string
    // Example: {"CanSell":true,"CanManageInventory":true,"CanViewReports":false}
    public string Permissions { get; set; } = "{}";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation properties
    public ICollection<User> Users { get; set; } = new List<User>();
}
