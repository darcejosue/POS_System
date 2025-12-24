using Microsoft.EntityFrameworkCore;
using POSSystem.Data;
using POSSystem.Models;

namespace POSSystem.Services;

public class InventoryService
{
    private readonly POSDbContext _context;

    public InventoryService(POSDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _context.Products
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int productId)
    {
        return await _context.Products.FindAsync(productId);
    }

    public async Task<Product?> GetProductByBarcodeAsync(string barcode)
    {
        return await _context.Products
            .FirstOrDefaultAsync(p => p.Barcode == barcode && p.IsActive);
    }

    public async Task<Product> CreateProductAsync(Product product)
    {
        product.CreatedAt = DateTime.Now;
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<bool> UpdateProductAsync(Product product)
    {
        product.UpdatedAt = DateTime.Now;
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteProductAsync(int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null)
            return false;

        product.IsActive = false;
        product.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AdjustStockAsync(int productId, int quantity, string type, int userId, string? reference = null, string? notes = null)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null)
            return false;

        int oldStock = product.Stock;

        // Adjust stock based on type
        switch (type.ToLower())
        {
            case "entrada":
                product.Stock += quantity;
                break;
            case "salida":
                if (product.Stock < quantity)
                    return false;
                product.Stock -= quantity;
                quantity = -quantity; // Negative for kardex
                break;
            case "ajuste":
                product.Stock = quantity;
                quantity = quantity - oldStock;
                break;
            default:
                return false;
        }

        // Create kardex entry
        var kardexEntry = new KardexEntry
        {
            ProductId = productId,
            Date = DateTime.Now,
            Type = type,
            Quantity = quantity,
            BalanceAfter = product.Stock,
            UnitCost = product.Cost,
            Reference = reference,
            Notes = notes,
            UserId = userId
        };

        _context.KardexEntries.Add(kardexEntry);
        product.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<Product>> GetLowStockProductsAsync()
    {
        return await _context.Products
            .Where(p => p.IsActive && p.Stock <= p.MinStock)
            .OrderBy(p => p.Stock)
            .ToListAsync();
    }

    public async Task<List<KardexEntry>> GetKardexHistoryAsync(int productId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _context.KardexEntries
            .Include(k => k.User)
            .Where(k => k.ProductId == productId);

        if (startDate.HasValue)
            query = query.Where(k => k.Date >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(k => k.Date <= endDate.Value);

        return await query
            .OrderByDescending(k => k.Date)
            .ToListAsync();
    }
}
