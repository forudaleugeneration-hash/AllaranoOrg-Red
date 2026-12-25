using Avalonia.Controls;
using Avalonia.Interactivity;
using AssetInventory.Desktop.ViewModels;

namespace AssetInventory.Desktop.Views;

public partial class InventoryDashboardView : UserControl
{
    public InventoryDashboardView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel mainVm)
            DataContext = mainVm.Dashboard;
        else
            DataContext ??= new InventoryDashboardViewModel();
    }
}