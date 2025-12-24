using POSSystem.Helpers;
using POSSystem.Models;
using POSSystem.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;

namespace POSSystem.ViewModels;

public class POSViewModel : BaseViewModel
{
    private readonly InventoryService _inventoryService;
    private readonly SalesService _salesService;
    private readonly PrintService _printService;
    private readonly POSSystem.Data.POSDbContext _context;

    private string _searchText = string.Empty;
    private Product? _selectedProduct;
    private Customer? _selectedCustomer;
    private int _quantity = 1;
    private decimal _discount = 0;
    private string _paymentMethod = "Efectivo";

    public ObservableCollection<Product> Products { get; set; } = new();
    public ObservableCollection<Customer> Customers { get; set; } = new();
    public ObservableCollection<CartItem> CartItems { get; set; } = new();

    public string SearchText
    {
        get => _searchText;
        set
        {
            SetProperty(ref _searchText, value);
            _ = SearchProductsAsync();
        }
    }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set => SetProperty(ref _selectedProduct, value);
    }

    public Customer? SelectedCustomer
    {
        get => _selectedCustomer;
        set => SetProperty(ref _selectedCustomer, value);
    }

    public int Quantity
    {
        get => _quantity;
        set => SetProperty(ref _quantity, value);
    }

    public decimal Discount
    {
        get => _discount;
        set
        {
            SetProperty(ref _discount, value);
            CalculateTotals();
        }
    }

    public string PaymentMethod
    {
        get => _paymentMethod;
        set => SetProperty(ref _paymentMethod, value);
    }

    private decimal _subtotal;
    public decimal Subtotal
    {
        get => _subtotal;
        set => SetProperty(ref _subtotal, value);
    }

    private decimal _tax;
    public decimal Tax
    {
        get => _tax;
        set => SetProperty(ref _tax, value);
    }

    private decimal _total;
    public decimal Total
    {
        get => _total;
        set => SetProperty(ref _total, value);
    }

    public ICommand AddToCartCommand { get; }
    public ICommand RemoveFromCartCommand { get; }
    public ICommand CompleteSaleCommand { get; }
    public ICommand ClearCartCommand { get; }

    public POSViewModel(InventoryService inventoryService, SalesService salesService, PrintService printService, POSSystem.Data.POSDbContext context)
    {
        _inventoryService = inventoryService;
        _salesService = salesService;
        _printService = printService;
        _context = context;

        Title = "Punto de Venta";

        AddToCartCommand = new RelayCommand(AddToCart);
        RemoveFromCartCommand = new RelayCommand(obj => RemoveFromCart(obj as CartItem));
        CompleteSaleCommand = new RelayCommand(async (obj) => await CompleteSaleAsync());
        ClearCartCommand = new RelayCommand(ClearCart);

        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        IsBusy = true;
        try
        {
            var products = await _inventoryService.GetAllProductsAsync();
            Products.Clear();
            foreach (var product in products)
            {
                Products.Add(product);
            }

            var customers = await _context.Customers.Where(c => c.IsActive).ToListAsync();
            Customers.Clear();
            foreach (var customer in customers)
            {
                Customers.Add(customer);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al cargar datos: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task SearchProductsAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            await LoadDataAsync();
            return;
        }

        try
        {
            // Try barcode search first
            var product = await _inventoryService.GetProductByBarcodeAsync(SearchText);
            if (product != null)
            {
                SelectedProduct = product;
                Quantity = 1;
                AddToCart(null);
                SearchText = string.Empty;
                return;
            }

            // Search by name
            var allProducts = await _inventoryService.GetAllProductsAsync();
            var filtered = allProducts.Where(p => 
                p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                p.SKU.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            Products.Clear();
            foreach (var p in filtered)
            {
                Products.Add(p);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error en búsqueda: {ex.Message}";
        }
    }

    private void AddToCart(object? parameter)
    {
        if (SelectedProduct == null || Quantity <= 0)
            return;

        if (SelectedProduct.Stock < Quantity)
        {
            ErrorMessage = $"Stock insuficiente. Disponible: {SelectedProduct.Stock}";
            return;
        }

        var existingItem = CartItems.FirstOrDefault(i => i.ProductId == SelectedProduct.ProductId);
        if (existingItem != null)
        {
            existingItem.Quantity += Quantity;
            existingItem.Subtotal = existingItem.Quantity * existingItem.UnitPrice;
        }
        else
        {
            CartItems.Add(new CartItem
            {
                ProductId = SelectedProduct.ProductId,
                ProductName = SelectedProduct.Name,
                Quantity = Quantity,
                UnitPrice = SelectedProduct.Price,
                Subtotal = Quantity * SelectedProduct.Price
            });
        }

        CalculateTotals();
        Quantity = 1;
        SelectedProduct = null;
        SearchText = string.Empty;
    }

    private void RemoveFromCart(CartItem? item)
    {
        if (item != null)
        {
            CartItems.Remove(item);
            CalculateTotals();
        }
    }

    private void ClearCart(object? parameter = null)
    {
        CartItems.Clear();
        CalculateTotals();
        SelectedCustomer = null;
        Discount = 0;
        PaymentMethod = "Efectivo";
    }

    private void CalculateTotals()
    {
        Subtotal = CartItems.Sum(i => i.Subtotal);
        
        var taxRate = 0.16m; // 16% IVA
        Tax = (Subtotal - Discount) * taxRate;
        Total = Subtotal - Discount + Tax;
    }

    private async Task CompleteSaleAsync()
    {
        if (CartItems.Count == 0)
            return;

        if (PaymentMethod.ToLower().Contains("crédito") && SelectedCustomer == null)
        {
            ErrorMessage = "Debe seleccionar un cliente para ventas a crédito";
            return;
        }

        IsBusy = true;
        ErrorMessage = string.Empty;

        try
        {
            var saleDetails = CartItems.Select(item => new SaleDetail
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                Discount = 0,
                Subtotal = item.Subtotal
            }).ToList();

            var sale = await _salesService.CreateSaleAsync(
                SessionManager.CurrentUser!.UserId,
                SelectedCustomer?.CustomerId,
                saleDetails,
                Discount,
                PaymentMethod
            );

            // Print invoice
            try
            {
                await _printService.PrintInvoiceAsync(sale.SaleId);
            }
            catch (Exception printEx)
            {
                // Don't fail the sale if printing fails
                ErrorMessage = $"Venta completada pero error al imprimir: {printEx.Message}";
            }

            await Shell.Current.DisplayAlertAsync(
                "Éxito",
                $"Venta {sale.SaleNumber} completada\nTotal: ${sale.Total:F2}",
                "OK"
            );

            ClearCart();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al completar venta: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public class CartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
}
