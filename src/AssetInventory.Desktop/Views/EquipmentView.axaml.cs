using Avalonia.Controls;
using Avalonia.Interactivity;
using AssetInventory.Desktop.ViewModels;

namespace AssetInventory.Desktop.Views;

public partial class EquipmentView : UserControl
{
    public EquipmentView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is InventoryDashboardViewModel dashboard)
            DataContext = new EquipmentViewModel(dashboard);
        else if (DataContext is MainWindowViewModel mainVm)
            DataContext = mainVm.EquipmentVm;
        else
            DataContext ??= new EquipmentViewModel(new InventoryDashboardViewModel());
    }
}