using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSSystem.Models;

public class Sale
{
    [Key]
    public int SaleId { get; set; }

    [Required]
    [MaxLength(50)]
    public string SaleNumber { get; set; } = string.Empty;

    public int? CustomerId { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public Customer? Customer { get; set; }

    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;

    public DateTime SaleDate { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Tax { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Discount { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }

    [Required]
    [MaxLength(50)]
    public string PaymentMethod { get; set; } = "Efectivo"; // Efectivo, Tarjeta, Crédito

    [MaxLength(50)]
    public string Status { get; set; } = "Completada"; // Completada, Cancelada, Pendiente

    [MaxLength(500)]
    public string? Notes { get; set; }

    // Navigation properties
    public ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
    public Credit? Credit { get; set; }
}
