using System.ComponentModel;
using Avalonia.Controls;
using AssetInventory.Desktop.ViewModels;

namespace AssetInventory.Desktop.Views;

public partial class MainWindow : Window
{
    private MainWindowViewModel? _subscribedVm;

    public MainWindow()
    {
        InitializeComponent();
        Opened += OnWindowOpened;
        Closing += OnWindowClosing;
    }

    private void OnWindowOpened(object? sender, System.EventArgs e)
    {
        DataContext ??= new MainWindowViewModel();
        if (DataContext is MainWindowViewModel vm && _subscribedVm != vm)
        {
            DetachVm();
            _subscribedVm = vm;
            _subscribedVm.PropertyChanged += OnVmPropertyChanged;
            _subscribedVm.SyncHeaderFromDashboard();
        }
    }

    private void OnWindowClosing(object? sender, CancelEventArgs e) => DetachVm();

    private void OnVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainWindowViewModel.CurrentView) && _subscribedVm is not null)
            _subscribedVm.SyncHeaderFromDashboard();
    }

    private void DetachVm()
    {
        if (_subscribedVm is not null)
        {
            _subscribedVm.PropertyChanged -= OnVmPropertyChanged;
            _subscribedVm = null;
        }
    }
}