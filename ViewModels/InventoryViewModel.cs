using POSSystem.Helpers;
using POSSystem.Models;
using POSSystem.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace POSSystem.ViewModels;

public class InventoryViewModel : BaseViewModel
{
    private readonly InventoryService _inventoryService;
    private Product? _selectedProduct;
    private bool _isEditing;

    public ObservableCollection<Product> Products { get; set; } = new();
    public ObservableCollection<Product> LowStockProducts { get; set; } = new();

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set => SetProperty(ref _selectedProduct, value);
    }

    public bool IsEditing
    {
        get => _isEditing;
        set => SetProperty(ref _isEditing, value);
    }

    public ICommand LoadProductsCommand { get; }
    public ICommand AddProductCommand { get; }
    public ICommand EditProductCommand { get; }
    public ICommand DeleteProductCommand { get; }
    public ICommand SaveProductCommand { get; }
    public ICommand CancelEditCommand { get; }
    public ICommand AdjustStockCommand { get; }

    public InventoryViewModel(InventoryService inventoryService)
    {
        _inventoryService = inventoryService;
        Title = "Gestión de Inventario";

        LoadProductsCommand = new RelayCommand(async () => await LoadProductsAsync());
        AddProductCommand = new RelayCommand(AddProduct);
        EditProductCommand = new RelayCommand(EditProduct);
        DeleteProductCommand = new RelayCommand(async (obj) => await DeleteProductAsync());
        SaveProductCommand = new RelayCommand(async () => await SaveProductAsync());
        CancelEditCommand = new RelayCommand(CancelEdit);
        AdjustStockCommand = new RelayCommand(async (obj) => await AdjustStockAsync());

        _ = LoadProductsAsync();
    }

    private async Task LoadProductsAsync()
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

            var lowStock = await _inventoryService.GetLowStockProductsAsync();
            LowStockProducts.Clear();
            foreach (var product in lowStock)
            {
                LowStockProducts.Add(product);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al cargar productos: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void AddProduct(object? parameter = null)
    {
        SelectedProduct = new Product
        {
            SKU = $"SKU-{DateTime.Now.Ticks}",
            IsActive = true,
            MinStock = 5,
            Unit = "PZA"
        };
        IsEditing = true;
    }

    private void EditProduct(object? parameter = null)
    {
        if (SelectedProduct != null)
        {
            IsEditing = true;
        }
    }

    private async Task DeleteProductAsync()
    {
        if (SelectedProduct == null)
            return;

        var confirm = await Shell.Current.DisplayAlertAsync(
            "Confirmar",
            $"¿Está seguro de eliminar el producto '{SelectedProduct.Name}'?",
            "Sí",
            "No"
        );

        if (!confirm)
            return;

        IsBusy = true;
        try
        {
            await _inventoryService.DeleteProductAsync(SelectedProduct.ProductId);
            await LoadProductsAsync();
            SelectedProduct = null;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al eliminar producto: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task SaveProductAsync()
    {
        if (SelectedProduct == null)
            return;

        IsBusy = true;
        try
        {
            if (SelectedProduct.ProductId == 0)
            {
                await _inventoryService.CreateProductAsync(SelectedProduct);
            }
            else
            {
                await _inventoryService.UpdateProductAsync(SelectedProduct);
            }

            await LoadProductsAsync();
            IsEditing = false;
            SelectedProduct = null;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al guardar producto: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void CancelEdit(object? parameter = null)
    {
        IsEditing = false;
        SelectedProduct = null;
    }

    private async Task AdjustStockAsync()
    {
        if (SelectedProduct == null)
            return;

        var result = await Shell.Current.DisplayPromptAsync(
            "Ajustar Stock",
            $"Stock actual: {SelectedProduct.Stock}\nIngrese nuevo stock:",
            "OK",
            "Cancelar",
            keyboard: Keyboard.Numeric
        );

        if (string.IsNullOrEmpty(result) || !int.TryParse(result, out int newStock))
            return;

        IsBusy = true;
        try
        {
            await _inventoryService.AdjustStockAsync(
                SelectedProduct.ProductId,
                newStock,
                "Ajuste",
                SessionManager.CurrentUser!.UserId,
                notes: "Ajuste manual de inventario"
            );

            await LoadProductsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al ajustar stock: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
