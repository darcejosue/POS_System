using POSSystem.Data;
using POSSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace POSSystem.Services;

public class PrintService
{
    private readonly POSDbContext _context;

    public PrintService(POSDbContext context)
    {
        _context = context;
    }

    public async Task<string> GenerateInvoiceTextAsync(int saleId)
    {
        var sale = await _context.Sales
            .Include(s => s.Customer)
            .Include(s => s.User)
            .Include(s => s.SaleDetails)
                .ThenInclude(sd => sd.Product)
            .FirstOrDefaultAsync(s => s.SaleId == saleId);

        if (sale == null)
            return string.Empty;

        var sb = new StringBuilder();
        var companyName = (await _context.Configurations.FindAsync("CompanyName"))?.Value ?? "Mi Empresa";
        var companyRFC = (await _context.Configurations.FindAsync("CompanyRFC"))?.Value ?? "";
        var companyAddress = (await _context.Configurations.FindAsync("CompanyAddress"))?.Value ?? "";
        var companyPhone = (await _context.Configurations.FindAsync("CompanyPhone"))?.Value ?? "";

        // Header
        sb.AppendLine("================================");
        sb.AppendLine($"       {companyName}");
        sb.AppendLine("================================");
        if (!string.IsNullOrEmpty(companyRFC))
            sb.AppendLine($"RFC: {companyRFC}");
        if (!string.IsNullOrEmpty(companyAddress))
            sb.AppendLine($"{companyAddress}");
        if (!string.IsNullOrEmpty(companyPhone))
            sb.AppendLine($"Tel: {companyPhone}");
        
        sb.AppendLine("================================");
        sb.AppendLine($"Factura: {sale.SaleNumber}");
        sb.AppendLine($"Fecha: {sale.SaleDate:dd/MM/yyyy HH:mm}");
        sb.AppendLine($"Cajero: {sale.User.FullName}");
        
        if (sale.Customer != null)
            sb.AppendLine($"Cliente: {sale.Customer.Name}");
        
        sb.AppendLine("================================");
        sb.AppendLine("Cant  Producto           Total");
        sb.AppendLine("--------------------------------");

        foreach (var detail in sale.SaleDetails)
        {
            var productName = detail.Product.Name.Length > 15 
                ? detail.Product.Name.Substring(0, 15) 
                : detail.Product.Name.PadRight(15);
            
            sb.AppendLine($"{detail.Quantity,4}  {productName} ${detail.Subtotal,8:F2}");
        }

        sb.AppendLine("================================");
        sb.AppendLine($"Subtotal:            ${sale.Subtotal,8:F2}");
        
        if (sale.Discount > 0)
            sb.AppendLine($"Descuento:          -${sale.Discount,8:F2}");
        
        sb.AppendLine($"IVA:                 ${sale.Tax,8:F2}");
        sb.AppendLine($"TOTAL:               ${sale.Total,8:F2}");
        sb.AppendLine("================================");
        sb.AppendLine($"Pago: {sale.PaymentMethod}");
        sb.AppendLine("================================");
        sb.AppendLine("    ¡Gracias por su compra!");
        sb.AppendLine("================================");
        sb.AppendLine();
        sb.AppendLine();

        return sb.ToString();
    }

    public async Task PrintInvoiceAsync(int saleId)
    {
        var invoiceText = await GenerateInvoiceTextAsync(saleId);
        
        if (string.IsNullOrEmpty(invoiceText))
            throw new Exception("No se pudo generar la factura");

        // For thermal printer, we would send this text directly to the printer
        // For now, we'll save it to a file that can be printed
        var fileName = $"Factura_{saleId}_{DateTime.Now:yyyyMMddHHmmss}.txt";
        var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), fileName);
        
        await File.WriteAllTextAsync(filePath, invoiceText);

        // In a real implementation, you would send this to the thermal printer using:
        // - Windows Print Spooler API
        // - Direct USB/Serial communication
        // - ESC/POS commands for thermal printers
        
        // For demonstration, we'll show the user where the file was saved
        await Shell.Current.DisplayAlertAsync(
            "Factura Generada",
            $"La factura se guardó en:\n{filePath}\n\nPuede imprimirla desde ahí.",
            "OK"
        );
    }

    public async Task<byte[]> GenerateInvoicePdfAsync(int saleId)
    {
        // This would require a PDF library like QuestPDF or iTextSharp
        // For now, return empty array
        await Task.CompletedTask;
        return Array.Empty<byte>();
    }
}
