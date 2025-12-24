using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSSystem.Models;

public class CreditPayment
{
    [Key]
    public int PaymentId { get; set; }

    public int CreditId { get; set; }

    [ForeignKey(nameof(CreditId))]
    public Credit Credit { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; } = DateTime.Now;

    [MaxLength(50)]
    public string PaymentMethod { get; set; } = "Efectivo";

    [MaxLength(100)]
    public string? Reference { get; set; }

    public int ReceivedByUserId { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}
