using Microsoft.EntityFrameworkCore;
using POSSystem.Models;

namespace POSSystem.Data;

public class POSDbContext : DbContext
{
    public POSDbContext(DbContextOptions<POSDbContext> options) : base(options)
    {
    }

    // DbSets
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<SaleDetail> SaleDetails { get; set; }
    public DbSet<KardexEntry> KardexEntries { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }
    public DbSet<Credit> Credits { get; set; }
    public DbSet<CreditPayment> CreditPayments { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<PayrollEntry> PayrollEntries { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<Configuration> Configurations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        // Product configuration
        modelBuilder.Entity<Product>()
            .HasIndex(p => p.SKU)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Barcode);

        // Sale configuration
        modelBuilder.Entity<Sale>()
            .HasIndex(s => s.SaleNumber)
            .IsUnique();

        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Customer)
            .WithMany(c => c.Sales)
            .HasForeignKey(s => s.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);

        // Order configuration
        modelBuilder.Entity<Order>()
            .HasIndex(o => o.OrderNumber)
            .IsUnique();

        // Credit configuration
        modelBuilder.Entity<Credit>()
            .HasOne(c => c.Sale)
            .WithOne(s => s.Credit)
            .HasForeignKey<Credit>(c => c.SaleId);

        // Configuration key
        modelBuilder.Entity<Configuration>()
            .HasKey(c => c.Key);

        // Seed initial data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Roles
        modelBuilder.Entity<Role>().HasData(
            new Role
            {
                RoleId = 1,
                Name = "Administrador",
                Description = "Acceso total al sistema",
                Permissions = "{\"CanSell\":true,\"CanManageInventory\":true,\"CanManageCustomers\":true,\"CanManageSuppliers\":true,\"CanManageOrders\":true,\"CanManageCredits\":true,\"CanManagePayroll\":true,\"CanViewReports\":true,\"CanManageUsers\":true,\"CanManageSettings\":true}",
                CreatedAt = DateTime.Now
            },
            new Role
            {
                RoleId = 2,
                Name = "Gerente",
                Description = "Acceso a ventas, inventario y reportes",
                Permissions = "{\"CanSell\":true,\"CanManageInventory\":true,\"CanManageCustomers\":true,\"CanManageSuppliers\":true,\"CanManageOrders\":true,\"CanManageCredits\":true,\"CanManagePayroll\":false,\"CanViewReports\":true,\"CanManageUsers\":false,\"CanManageSettings\":false}",
                CreatedAt = DateTime.Now
            },
            new Role
            {
                RoleId = 3,
                Name = "Cajero",
                Description = "Solo puede realizar ventas",
                Permissions = "{\"CanSell\":true,\"CanManageInventory\":false,\"CanManageCustomers\":true,\"CanManageSuppliers\":false,\"CanManageOrders\":false,\"CanManageCredits\":false,\"CanManagePayroll\":false,\"CanViewReports\":false,\"CanManageUsers\":false,\"CanManageSettings\":false}",
                CreatedAt = DateTime.Now
            },
            new Role
            {
                RoleId = 4,
                Name = "Almacenista",
                Description = "Gestión de inventario y pedidos",
                Permissions = "{\"CanSell\":false,\"CanManageInventory\":true,\"CanManageCustomers\":false,\"CanManageSuppliers\":true,\"CanManageOrders\":true,\"CanManageCredits\":false,\"CanManagePayroll\":false,\"CanViewReports\":false,\"CanManageUsers\":false,\"CanManageSettings\":false}",
                CreatedAt = DateTime.Now
            }
        );

        // Seed default admin user (password: admin123)
        modelBuilder.Entity<User>().HasData(
            new User
            {
                UserId = 1,
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                FullName = "Administrador del Sistema",
                Email = "admin@possystem.com",
                RoleId = 1,
                IsActive = true,
                CreatedAt = DateTime.Now
            }
        );

        // Seed default configurations
        modelBuilder.Entity<Configuration>().HasData(
            new Configuration { Key = "CompanyName", Value = "Mi Empresa", Description = "Nombre de la empresa", UpdatedAt = DateTime.Now },
            new Configuration { Key = "CompanyRFC", Value = "XXX000000XXX", Description = "RFC de la empresa", UpdatedAt = DateTime.Now },
            new Configuration { Key = "CompanyAddress", Value = "Dirección de la empresa", Description = "Dirección fiscal", UpdatedAt = DateTime.Now },
            new Configuration { Key = "CompanyPhone", Value = "0000000000", Description = "Teléfono de contacto", UpdatedAt = DateTime.Now },
            new Configuration { Key = "TaxRate", Value = "16", Description = "Tasa de IVA (%)", UpdatedAt = DateTime.Now },
            new Configuration { Key = "Currency", Value = "MXN", Description = "Moneda", UpdatedAt = DateTime.Now },
            new Configuration { Key = "InvoicePrefix", Value = "FAC", Description = "Prefijo para facturas", UpdatedAt = DateTime.Now },
            new Configuration { Key = "OrderPrefix", Value = "ORD", Description = "Prefijo para pedidos", UpdatedAt = DateTime.Now },
            new Configuration { Key = "LowStockAlert", Value = "5", Description = "Alerta de stock bajo", UpdatedAt = DateTime.Now },
            new Configuration { Key = "PrinterName", Value = "", Description = "Nombre de impresora térmica", UpdatedAt = DateTime.Now }
        );
    }
}
