namespace AssetInventory.Desktop.ViewModels.ania;

public sealed class EquipmentViewModel : ViewModelBase
{
    public EquipmentViewModel(InventoryDashboardViewModel dashboard) => Dashboard = dashboard;

    public InventoryDashboardViewModel Dashboard { get; }
}