using Microsoft.EntityFrameworkCore;
using POSSystem.Data;
using POSSystem.Models;

namespace POSSystem.Services;

public class SalesService
{
    private readonly POSDbContext _context;
    private readonly InventoryService _inventoryService;

    public SalesService(POSDbContext context, InventoryService inventoryService)
    {
        _context = context;
        _inventoryService = inventoryService;
    }

    public async Task<Sale> CreateSaleAsync(int userId, int? customerId, List<SaleDetail> details, decimal discount, string paymentMethod, string? notes = null)
    {
        // Get tax rate from configuration
        var taxConfig = await _context.Configurations.FindAsync("TaxRate");
        decimal taxRate = taxConfig != null ? decimal.Parse(taxConfig.Value) / 100 : 0.16m;

        // Calculate totals
        decimal subtotal = details.Sum(d => d.Subtotal);
        decimal tax = (subtotal - discount) * taxRate;
        decimal total = subtotal - discount + tax;

        // Generate sale number
        var salePrefix = (await _context.Configurations.FindAsync("InvoicePrefix"))?.Value ?? "FAC";
        var lastSale = await _context.Sales.OrderByDescending(s => s.SaleId).FirstOrDefaultAsync();
        int nextNumber = (lastSale?.SaleId ?? 0) + 1;
        string saleNumber = $"{salePrefix}-{nextNumber:D6}";

        // Create sale
        var sale = new Sale
        {
            SaleNumber = saleNumber,
            CustomerId = customerId,
            UserId = userId,
            SaleDate = DateTime.Now,
            Subtotal = subtotal,
            Tax = tax,
            Discount = discount,
            Total = total,
            PaymentMethod = paymentMethod,
            Status = "Completada",
            Notes = notes
        };

        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        // Add sale details and update inventory
        foreach (var detail in details)
        {
            detail.SaleId = sale.SaleId;
            _context.SaleDetails.Add(detail);

            // Update inventory and create kardex entry
            await _inventoryService.AdjustStockAsync(
                detail.ProductId,
                detail.Quantity,
                "Salida",
                userId,
                $"Venta {saleNumber}",
                $"Venta de {detail.Quantity} unidades"
            );
        }

        await _context.SaveChangesAsync();

        // If payment is credit, create credit record
        if (paymentMethod.ToLower() == "crédito" || paymentMethod.ToLower() == "credito")
        {
            if (!customerId.HasValue)
                throw new InvalidOperationException("Se requiere un cliente para ventas a crédito");

            var credit = new Credit
            {
                CustomerId = customerId.Value,
                SaleId = sale.SaleId,
                Amount = total,
                Balance = total,
                CreditDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(30), // Default 30 days
                Status = "Pendiente"
            };

            _context.Credits.Add(credit);

            // Update customer balance
            var customer = await _context.Customers.FindAsync(customerId.Value);
            if (customer != null)
            {
                customer.CurrentBalance += total;
                customer.UpdatedAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();
        }

        return sale;
    }

    public async Task<List<Sale>> GetSalesAsync(DateTime? startDate = null, DateTime? endDate = null, int? customerId = null)
    {
        var query = _context.Sales
            .Include(s => s.Customer)
            .Include(s => s.User)
            .Include(s => s.SaleDetails)
                .ThenInclude(sd => sd.Product)
            .AsQueryable();

        if (startDate.HasValue)
            query = query.Where(s => s.SaleDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(s => s.SaleDate <= endDate.Value);

        if (customerId.HasValue)
            query = query.Where(s => s.CustomerId == customerId.Value);

        return await query
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync();
    }

    public async Task<Sale?> GetSaleByIdAsync(int saleId)
    {
        return await _context.Sales
            .Include(s => s.Customer)
            .Include(s => s.User)
            .Include(s => s.SaleDetails)
                .ThenInclude(sd => sd.Product)
            .FirstOrDefaultAsync(s => s.SaleId == saleId);
    }

    public async Task<bool> CancelSaleAsync(int saleId, int userId)
    {
        var sale = await GetSaleByIdAsync(saleId);
        if (sale == null || sale.Status == "Cancelada")
            return false;

        // Restore inventory
        foreach (var detail in sale.SaleDetails)
        {
            await _inventoryService.AdjustStockAsync(
                detail.ProductId,
                detail.Quantity,
                "Entrada",
                userId,
                $"Cancelación venta {sale.SaleNumber}",
                "Devolución por cancelación de venta"
            );
        }

        sale.Status = "Cancelada";
        await _context.SaveChangesAsync();

        return true;
    }
}
