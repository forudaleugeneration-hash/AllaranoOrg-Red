using Avalonia.Controls;
using Avalonia.Interactivity;
using AssetInventory.Desktop.ViewModels;

namespace AssetInventory.Desktop.Views;

public partial class DocumentsView : UserControl
{
    public DocumentsView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is InventoryDashboardViewModel dashboard)
            DataContext = new DocumentsViewModel(dashboard);
        else if (DataContext is MainWindowViewModel mainVm)
            DataContext = mainVm.TemplatesVm;
        else
            DataContext ??= new DocumentsViewModel(new InventoryDashboardViewModel());
    }
}