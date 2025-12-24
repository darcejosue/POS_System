using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSSystem.Models;

public class PayrollEntry
{
    [Key]
    public int PayrollId { get; set; }

    public int EmployeeId { get; set; }

    [ForeignKey(nameof(EmployeeId))]
    public Employee Employee { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string Period { get; set; } = string.Empty; // e.g., "2025-12", "Quincenal 01-15 Dic 2025"

    public DateTime PaymentDate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal BaseSalary { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Bonuses { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Deductions { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal NetPay { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public int ProcessedByUserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
