using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSSystem.Models;

public class Credit
{
    [Key]
    public int CreditId { get; set; }

    public int CustomerId { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public Customer Customer { get; set; } = null!;

    public int SaleId { get; set; }

    [ForeignKey(nameof(SaleId))]
    public Sale Sale { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Balance { get; set; }

    public DateTime CreditDate { get; set; } = DateTime.Now;

    public DateTime DueDate { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = "Pendiente"; // Pendiente, Pagado, Vencido

    [MaxLength(500)]
    public string? Notes { get; set; }

    // Navigation properties
    public ICollection<CreditPayment> Payments { get; set; } = new List<CreditPayment>();
}
