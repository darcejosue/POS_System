using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSSystem.Models;

public class KardexEntry
{
    [Key]
    public int KardexId { get; set; }

    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public Product Product { get; set; } = null!;

    public DateTime Date { get; set; } = DateTime.Now;

    [Required]
    [MaxLength(50)]
    public string Type { get; set; } = string.Empty; // Entrada, Salida, Ajuste

    public int Quantity { get; set; }

    public int BalanceAfter { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitCost { get; set; }

    [MaxLength(200)]
    public string? Reference { get; set; } // Sale number, Order number, etc.

    [MaxLength(500)]
    public string? Notes { get; set; }

    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;
}
