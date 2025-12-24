using Microsoft.EntityFrameworkCore;
using POSSystem.Data;

namespace POSSystem.Services;

public class ReportService
{
    private readonly POSDbContext _context;

    public ReportService(POSDbContext context)
    {
        _context = context;
    }

    public async Task<SalesReport> GetSalesReportAsync(DateTime startDate, DateTime endDate)
    {
        var sales = await _context.Sales
            .Include(s => s.SaleDetails)
                .ThenInclude(sd => sd.Product)
            .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate && s.Status == "Completada")
            .ToListAsync();

        var totalSales = sales.Sum(s => s.Total);
        var totalCost = sales.SelectMany(s => s.SaleDetails)
            .Sum(sd => sd.Quantity * sd.Product.Cost);
        var grossProfit = totalSales - totalCost;

        return new SalesReport
        {
            StartDate = startDate,
            EndDate = endDate,
            TotalSales = totalSales,
            TotalTransactions = sales.Count,
            TotalCost = totalCost,
            GrossProfit = grossProfit,
            AverageTicket = sales.Count > 0 ? totalSales / sales.Count : 0,
            TopProducts = sales.SelectMany(s => s.SaleDetails)
                .GroupBy(sd => new { sd.ProductId, sd.Product.Name })
                .Select(g => new ProductSalesInfo
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.Name,
                    QuantitySold = g.Sum(sd => sd.Quantity),
                    TotalRevenue = g.Sum(sd => sd.Subtotal)
                })
                .OrderByDescending(p => p.TotalRevenue)
                .Take(10)
                .ToList()
        };
    }

    public async Task<ExpenseReport> GetExpenseReportAsync(DateTime startDate, DateTime endDate)
    {
        var expenses = await _context.Expenses
            .Where(e => e.Date >= startDate && e.Date <= endDate)
            .ToListAsync();

        var totalExpenses = expenses.Sum(e => e.Amount);

        var expensesByCategory = expenses
            .GroupBy(e => e.Category)
            .Select(g => new CategoryExpense
            {
                Category = g.Key,
                TotalAmount = g.Sum(e => e.Amount),
                Count = g.Count()
            })
            .OrderByDescending(c => c.TotalAmount)
            .ToList();

        return new ExpenseReport
        {
            StartDate = startDate,
            EndDate = endDate,
            TotalExpenses = totalExpenses,
            ExpensesByCategory = expensesByCategory
        };
    }

    public async Task<ProfitLossReport> GetProfitLossReportAsync(DateTime startDate, DateTime endDate)
    {
        var salesReport = await GetSalesReportAsync(startDate, endDate);
        var expenseReport = await GetExpenseReportAsync(startDate, endDate);

        var payroll = await _context.PayrollEntries
            .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate)
            .SumAsync(p => p.NetPay);

        var totalExpenses = expenseReport.TotalExpenses + payroll;
        var netProfit = salesReport.GrossProfit - totalExpenses;

        return new ProfitLossReport
        {
            StartDate = startDate,
            EndDate = endDate,
            TotalRevenue = salesReport.TotalSales,
            CostOfGoodsSold = salesReport.TotalCost,
            GrossProfit = salesReport.GrossProfit,
            OperatingExpenses = expenseReport.TotalExpenses,
            PayrollExpenses = payroll,
            TotalExpenses = totalExpenses,
            NetProfit = netProfit,
            ProfitMargin = salesReport.TotalSales > 0 ? (netProfit / salesReport.TotalSales) * 100 : 0
        };
    }

    public async Task<InventoryReport> GetInventoryReportAsync()
    {
        var products = await _context.Products
            .Where(p => p.IsActive)
            .ToListAsync();

        var totalValue = products.Sum(p => p.Stock * p.Cost);
        var totalRetailValue = products.Sum(p => p.Stock * p.Price);
        var lowStockCount = products.Count(p => p.Stock <= p.MinStock);

        return new InventoryReport
        {
            TotalProducts = products.Count,
            TotalInventoryValue = totalValue,
            TotalRetailValue = totalRetailValue,
            LowStockProductsCount = lowStockCount,
            OutOfStockProductsCount = products.Count(p => p.Stock == 0)
        };
    }

    public async Task<List<CustomerCreditReport>> GetCustomerCreditReportAsync()
    {
        var customers = await _context.Customers
            .Include(c => c.Credits)
            .Where(c => c.CurrentBalance > 0)
            .ToListAsync();

        return customers.Select(c => new CustomerCreditReport
        {
            CustomerId = c.CustomerId,
            CustomerName = c.Name,
            TotalCredit = c.CurrentBalance,
            CreditLimit = c.CreditLimit,
            OverdueAmount = c.Credits
                .Where(cr => cr.Status == "Pendiente" && cr.DueDate < DateTime.Now)
                .Sum(cr => cr.Balance)
        })
        .OrderByDescending(c => c.TotalCredit)
        .ToList();
    }
}

// Report DTOs
public class SalesReport
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalSales { get; set; }
    public int TotalTransactions { get; set; }
    public decimal TotalCost { get; set; }
    public decimal GrossProfit { get; set; }
    public decimal AverageTicket { get; set; }
    public List<ProductSalesInfo> TopProducts { get; set; } = new();
}

public class ProductSalesInfo
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class ExpenseReport
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalExpenses { get; set; }
    public List<CategoryExpense> ExpensesByCategory { get; set; } = new();
}

public class CategoryExpense
{
    public string Category { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int Count { get; set; }
}

public class ProfitLossReport
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal CostOfGoodsSold { get; set; }
    public decimal GrossProfit { get; set; }
    public decimal OperatingExpenses { get; set; }
    public decimal PayrollExpenses { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetProfit { get; set; }
    public decimal ProfitMargin { get; set; }
}

public class InventoryReport
{
    public int TotalProducts { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public decimal TotalRetailValue { get; set; }
    public int LowStockProductsCount { get; set; }
    public int OutOfStockProductsCount { get; set; }
}

public class CustomerCreditReport
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalCredit { get; set; }
    public decimal CreditLimit { get; set; }
    public decimal OverdueAmount { get; set; }
}
