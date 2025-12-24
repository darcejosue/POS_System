using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSSystem.Models;

public class Expense
{
    [Key]
    public int ExpenseId { get; set; }

    public DateTime Date { get; set; } = DateTime.Now;

    [Required]
    [MaxLength(100)]
    public string Category { get; set; } = string.Empty; // Servicios, Renta, Suministros, etc.

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [MaxLength(50)]
    public string? Reference { get; set; }

    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;

    [MaxLength(500)]
    public string? Notes { get; set; }
}
