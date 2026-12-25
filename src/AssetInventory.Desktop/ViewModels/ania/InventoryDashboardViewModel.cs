using AssetInventory.Desktop.ViewModels.ania;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace AssetInventory.Desktop.ViewModels;

public sealed class TemplateVariantItem : ViewModelBase
{
    private string _name = string.Empty;
    private string _size = string.Empty;
    private string _packSpec = string.Empty;
    private string _unit = "шт.";
    private string _notes = string.Empty;

    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public string Size { get => _size; set => SetProperty(ref _size, value); }
    public string PackSpec { get => _packSpec; set => SetProperty(ref _packSpec, value); }
    public string Unit { get => _unit; set => SetProperty(ref _unit, value); }
    public string Notes { get => _notes; set => SetProperty(ref _notes, value); }

    public string DisplayLine =>
        string.Join(" · ", new[] { Name, Size, PackSpec, Unit, Notes }.Where(s => !string.IsNullOrWhiteSpace(s)));
}

public sealed class TypeTemplateRow : ViewModelBase
{
    private string _code = string.Empty;
    private string _name = string.Empty;
    private string _category = string.Empty;
    private string _unit = string.Empty;
    private string _notes = string.Empty;
    private int _inventoryDigit;
    private TemplateVariantItem? _selectedVariant;

    public string Code { get => _code; set => SetProperty(ref _code, value); }
    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public string Category { get => _category; set => SetProperty(ref _category, value); }
    public string Unit { get => _unit; set => SetProperty(ref _unit, value); }
    public string Notes { get => _notes; set => SetProperty(ref _notes, value); }
    public int InventoryDigit { get => _inventoryDigit; set => SetProperty(ref _inventoryDigit, value); }

    public ObservableCollection<TemplateVariantItem> Variants { get; } = [];

    public TemplateVariantItem? SelectedVariant
    {
        get => _selectedVariant;
        set => SetProperty(ref _selectedVariant, value);
    }
}

public sealed class TemplateCategoryGroup : ViewModelBase
{
    private bool _isExpanded = true;

    public string CategoryName { get; init; } = string.Empty;
    public ObservableCollection<string> Criteria { get; } = [];
    public ObservableCollection<TypeTemplateRow> Templates { get; } = [];

    public string SummaryLine => $"Подкатегорий: {Templates.Count} · Критериев: {Criteria.Count}";

    public bool IsExpanded
    {
        get => _isExpanded;
        set => SetProperty(ref _isExpanded, value);
    }

    public void RefreshSummary() => OnPropertyChanged(nameof(SummaryLine));
}

public sealed class StationeryStockRow : ViewModelBase
{
    private string _sku = string.Empty;
    private string _typeName = string.Empty;
    private string _itemName = string.Empty;
    private string _unit = "шт.";
    private int _quantity;
    private int _minStock;
    private string _warehouse = string.Empty;

    public string Sku { get => _sku; set => SetProperty(ref _sku, value); }
    public string TypeName { get => _typeName; set => SetProperty(ref _typeName, value); }
    public string ItemName { get => _itemName; set => SetProperty(ref _itemName, value); }
    public string Unit { get => _unit; set => SetProperty(ref _unit, value); }
    public int Quantity
    {
        get => _quantity;
        set
        {
            if (SetProperty(ref _quantity, value))
                OnPropertyChanged(nameof(StockStatus));
        }
    }
    public int MinStock
    {
        get => _minStock;
        set
        {
            if (SetProperty(ref _minStock, value))
                OnPropertyChanged(nameof(StockStatus));
        }
    }
    public string Warehouse { get => _warehouse; set => SetProperty(ref _warehouse, value); }
    public string StockStatus => Quantity <= MinStock ? "Критично" : "Норма";
}

public sealed class EquipmentUnitDetail : ViewModelBase
{
    private string _inventoryNumber = string.Empty;
    private string _serialNumber = string.Empty;
    private string _state = "Рабочая";
    private string _assignedPerson = string.Empty;
    private string _department = string.Empty;
    private string _building = string.Empty;
    private string _room = string.Empty;
    private string _repairLocation = "—";
    private string _repairLocationSelection = "На заводе";
    private string _serviceCenterName = string.Empty;
    private string _faultDescription = "—";
    private string _repairWorkflowSelection = "В ремонте";
    private string _detectedProblemSelection = "Подтверждена";
    private string _customDetectedProblem = string.Empty;
    private bool _createdFromTicket;

    public IReadOnlyList<string> DetectedProblemOptions { get; init; } = [];

    public string InventoryNumber { get => _inventoryNumber; set => SetProperty(ref _inventoryNumber, value); }
    public string SerialNumber { get => _serialNumber; set => SetProperty(ref _serialNumber, value); }

    public bool CreatedFromTicket
    {
        get => _createdFromTicket;
        set
        {
            if (SetProperty(ref _createdFromTicket, value))
                OnPropertyChanged(nameof(TicketBadgeLabel));
        }
    }

    public string TicketBadgeLabel => CreatedFromTicket ? "Из тикета" : "Ручная";
    public bool IsFaultOrTicketActive => CreatedFromTicket || State != "Рабочая";

    public string State
    {
        get => _state;
        set
        {
            if (!SetProperty(ref _state, value))
                return;

            if (value == "Рабочая")
            {
                _createdFromTicket = false;
                _repairLocation = "—";
                _repairLocationSelection = "На заводе";
                _serviceCenterName = string.Empty;
                _faultDescription = "—";
                _repairWorkflowSelection = "В ремонте";
                _detectedProblemSelection = "Подтверждена";
                _customDetectedProblem = string.Empty;

                OnPropertyChanged(nameof(TicketBadgeLabel));
                OnPropertyChanged(nameof(RepairLocation));
                OnPropertyChanged(nameof(RepairLocationSelection));
                OnPropertyChanged(nameof(RepairLocationLabel));
                OnPropertyChanged(nameof(ServiceCenterName));
                OnPropertyChanged(nameof(IsServiceCenterInputVisible));
                OnPropertyChanged(nameof(FaultDescription));
                OnPropertyChanged(nameof(FaultLabel));
                OnPropertyChanged(nameof(RepairWorkflowSelection));
                OnPropertyChanged(nameof(DetectedProblemSelection));
                OnPropertyChanged(nameof(IsCustomProblemVisible));
                OnPropertyChanged(nameof(CustomDetectedProblem));
            }
            else
            {
                _repairWorkflowSelection = value == "Сломана" ? "Сломана" : "В ремонте";
                if (_repairLocation == "—")
                    _repairLocation = _repairLocationSelection;

                OnPropertyChanged(nameof(RepairWorkflowSelection));
                OnPropertyChanged(nameof(RepairLocation));
                OnPropertyChanged(nameof(RepairLocationLabel));
                OnPropertyChanged(nameof(IsServiceCenterInputVisible));
            }

            OnPropertyChanged(nameof(ConditionLabel));
            OnPropertyChanged(nameof(IsFaultOrTicketActive));
        }
    }

    public string AssignedPerson { get => _assignedPerson; set { if (SetProperty(ref _assignedPerson, value)) OnPropertyChanged(nameof(AssignedTo)); } }
    public string Department { get => _department; set { if (SetProperty(ref _department, value)) OnPropertyChanged(nameof(AssignedTo)); } }
    public string Building { get => _building; set { if (SetProperty(ref _building, value)) OnPropertyChanged(nameof(AssignedTo)); } }
    public string Room { get => _room; set { if (SetProperty(ref _room, value)) OnPropertyChanged(nameof(AssignedTo)); } }

    public string RepairLocation
    {
        get => _repairLocation;
        set
        {
            if (SetProperty(ref _repairLocation, value))
            {
                OnPropertyChanged(nameof(RepairLocationLabel));
                OnPropertyChanged(nameof(IsServiceCenterInputVisible));
            }
        }
    }

    public string RepairLocationSelection
    {
        get => _repairLocationSelection;
        set
        {
            var next = string.Equals(value, "В сервисном центре", StringComparison.OrdinalIgnoreCase)
                ? "В сервисном центре"
                : "На заводе";

            if (!SetProperty(ref _repairLocationSelection, next))
                return;

            if (IsFaultOrTicketActive)
            {
                _repairLocation = next;
                if (next == "На заводе")
                    _serviceCenterName = string.Empty;

                OnPropertyChanged(nameof(RepairLocation));
                OnPropertyChanged(nameof(RepairLocationLabel));
                OnPropertyChanged(nameof(ServiceCenterName));
            }

            OnPropertyChanged(nameof(IsServiceCenterInputVisible));
        }
    }

    public string ServiceCenterName
    {
        get => _serviceCenterName;
        set
        {
            if (SetProperty(ref _serviceCenterName, value))
                OnPropertyChanged(nameof(RepairLocationLabel));
        }
    }

    public bool IsServiceCenterInputVisible =>
        IsFaultOrTicketActive &&
        string.Equals(_repairLocationSelection, "В сервисном центре", StringComparison.OrdinalIgnoreCase);

    public string FaultDescription
    {
        get => _faultDescription;
        set { if (SetProperty(ref _faultDescription, value)) OnPropertyChanged(nameof(FaultLabel)); }
    }

    public string RepairWorkflowSelection
    {
        get => _repairWorkflowSelection;
        set
        {
            var next = string.IsNullOrWhiteSpace(value) ? "В ремонте" : value;
            if (!SetProperty(ref _repairWorkflowSelection, next))
                return;

            switch (next)
            {
                case "Решена на месте":
                    State = "Рабочая";
                    break;
                case "Сломана":
                    _state = "Сломана";
                    if (_repairLocation == "—")
                        _repairLocation = _repairLocationSelection;
                    OnPropertyChanged(nameof(State));
                    OnPropertyChanged(nameof(ConditionLabel));
                    OnPropertyChanged(nameof(RepairLocationLabel));
                    OnPropertyChanged(nameof(IsFaultOrTicketActive));
                    break;
                default:
                    _state = "В ремонте";
                    if (_repairLocation == "—")
                        _repairLocation = _repairLocationSelection;
                    OnPropertyChanged(nameof(State));
                    OnPropertyChanged(nameof(ConditionLabel));
                    OnPropertyChanged(nameof(RepairLocationLabel));
                    OnPropertyChanged(nameof(IsFaultOrTicketActive));
                    break;
            }
        }
    }

    public string DetectedProblemSelection
    {
        get => _detectedProblemSelection;
        set
        {
            var next = string.IsNullOrWhiteSpace(value) ? "Подтверждена" : value;
            if (!SetProperty(ref _detectedProblemSelection, next))
                return;

            OnPropertyChanged(nameof(IsCustomProblemVisible));
        }
    }

    public bool IsCustomProblemVisible =>
        IsFaultOrTicketActive &&
        string.Equals(_detectedProblemSelection, "Другое", StringComparison.OrdinalIgnoreCase);

    public string CustomDetectedProblem
    {
        get => _customDetectedProblem;
        set => SetProperty(ref _customDetectedProblem, value);
    }

    public string ConditionLabel => State;
    public string AssignedTo => $"{AssignedPerson} · {Department} · {Building} · {Room}";

    public string RepairLocationLabel
    {
        get
        {
            if (!IsFaultOrTicketActive || State == "Рабочая")
                return "—";

            if (string.Equals(RepairLocation, "В сервисном центре", StringComparison.OrdinalIgnoreCase))
            {
                return string.IsNullOrWhiteSpace(ServiceCenterName)
                    ? "В сервисном центре"
                    : $"В сервисном центре ({ServiceCenterName.Trim()})";
            }

            return string.IsNullOrWhiteSpace(RepairLocation) ? "На заводе" : RepairLocation;
        }
    }

    public string FaultLabel =>
        !IsFaultOrTicketActive || State == "Рабочая" || string.IsNullOrWhiteSpace(FaultDescription)
            ? "—"
            : FaultDescription;
}

public sealed class EquipmentGroupRow : ViewModelBase
{
    private bool _isExpanded;

    public string Code { get; init; } = string.Empty;
    public int InventoryDigit { get; init; }
    public string TypeName { get; init; } = string.Empty;
    public string ModelName { get; init; } = string.Empty;
    public ObservableCollection<EquipmentUnitDetail> Units { get; } = [];

    public string TemplateName => $"{InventoryDigit} · {Code} — {TypeName}";
    public int TotalCount => Units.Count;
    public int WorkingCount => Units.Count(u => u.State == "Рабочая");
    public int BrokenOrRepairCount => Units.Count(u => u.State != "Рабочая");
    public string SummaryLine => $"Всего: {TotalCount} · Рабочих: {WorkingCount} · Ремонт/сбой: {BrokenOrRepairCount}";

    public bool IsExpanded
    {
        get => _isExpanded;
        set => SetProperty(ref _isExpanded, value);
    }

    public void RefreshCounts()
    {
        OnPropertyChanged(nameof(TotalCount));
        OnPropertyChanged(nameof(WorkingCount));
        OnPropertyChanged(nameof(BrokenOrRepairCount));
        OnPropertyChanged(nameof(SummaryLine));
    }
}

public sealed class SupportTicketRecord
{
    public string TicketId { get; init; } = string.Empty;
    public string CreatedAt { get; init; } = string.Empty;
    public string AuthorSummary { get; init; } = string.Empty;
    public string DeviceSummary { get; init; } = string.Empty;
    public string SymptomChain { get; init; } = string.Empty;
    public string DiagnosedFault { get; init; } = string.Empty;
    public string ReviewStatus { get; init; } = string.Empty;
}

public sealed class EquipmentViewModel : ViewModelBase
{
    public EquipmentViewModel(InventoryDashboardViewModel dashboard) => Dashboard = dashboard;
    public InventoryDashboardViewModel Dashboard { get; }
}

public sealed class StationeryViewModel : ViewModelBase
{
    public StationeryViewModel(InventoryDashboardViewModel dashboard) => Dashboard = dashboard;
    public InventoryDashboardViewModel Dashboard { get; }
}

public sealed class DocumentsViewModel : ViewModelBase
{
    public DocumentsViewModel(InventoryDashboardViewModel dashboard) => Dashboard = dashboard;
    public InventoryDashboardViewModel Dashboard { get; }
}

public sealed class SyncSettingsViewModel : ViewModelBase
{
    public SyncSettingsViewModel(InventoryDashboardViewModel dashboard) => Dashboard = dashboard;
    public InventoryDashboardViewModel Dashboard { get; }
}

public class InventoryDashboardViewModel : ViewModelBase
{
    private string _newTypeCode = string.Empty;
    private string _newTypeName = string.Empty;
    private string _newTypeCategory = "Оргтехника";
    private string _newTypeUnit = "шт.";
    private string _newTypeNotes = string.Empty;
    private string _statusMessage = "3 категории: Оргтехника, Комплектующее, Канцтовары.";

    private string? _selectedTemplateCodeForVariant;
    private string _newVariantName = string.Empty;
    private string _newVariantSize = string.Empty;
    private string _newVariantPackSpec = string.Empty;
    private string _newVariantUnit = "шт.";
    private string _newVariantNotes = string.Empty;
    private string _variantStatusMessage = "Выберите подкатегорию и добавьте вид.";

    private string _newPaperTypeName = string.Empty;
    private string _newPaperSku = string.Empty;
    private string _newPaperUnit = "шт.";
    private string _newPaperZone = "ЦС-1";
    private string _newPaperQuantity = "0";
    private string _newPaperMinQuantity = "0";
    private string _stationeryStatusMessage = "Учёт канцтоваров.";

    private EquipmentGroupRow? _selectedEquipmentGroup;
    private string _unitInventoryNumber = "1-0001";
    private string _unitSerialNumber = string.Empty;
    private string _unitAssignedPerson = string.Empty;
    private string _unitDepartment = string.Empty;
    private string _unitBuilding = string.Empty;
    private string _unitRoom = string.Empty;
    private string _equipmentStatusMessage = "Инвентарный номер формируется автоматически: первая цифра — тип оргтехники.";

    private WorkstationProfile? _selectedWorkstation;
    private string _ticketDeviceType = "Принтеры";
    private string _ticketTargetInventory = string.Empty;
    private string _ticketSymptom = "Полосит при печати";
    private string? _ticketDetailOption = string.Empty;
    private BiosBeepCodeInfo? _ticketSelectedBeep;
    private BsodCodeInfo? _ticketSelectedBsod;
    private string _ticketReviewStatus = "В ремонте";
    private string _ticketServiceCenterName = string.Empty;
    private string _ticketPreviewFault = string.Empty;
    private string _ticketPreviewRepairPlace = "На заводе";
    private string _ticketStatusMessage = "Выберите сотрудника и тип техники.";

    public InventoryDashboardViewModel()
    {
        AddTypeCommand = new RelayCommand(AddTypeTemplate);
        AddTemplateVariantCommand = new RelayCommand(AddTemplateVariant);
        AddPaperTypeCommand = new RelayCommand(AddPaperType);
        ExpandAllEquipmentCommand = new RelayCommand(() => SetAllEquipmentExpanded(true));
        CollapseAllEquipmentCommand = new RelayCommand(() => SetAllEquipmentExpanded(false));
        ExpandAllTemplatesCommand = new RelayCommand(() => SetAllTemplatesExpanded(true));
        CollapseAllTemplatesCommand = new RelayCommand(() => SetAllTemplatesExpanded(false));
        ReceiveOneStationeryCommand = new RelayCommand<StationeryStockRow>(row => AdjustStationery(row, 1));
        ConsumeOneStationeryCommand = new RelayCommand<StationeryStockRow>(row => AdjustStationery(row, -1));

        AddEquipmentUnitCommand = new RelayCommand(AddEquipmentUnit);
        SetUnitWorkingCommand = new RelayCommand<EquipmentUnitDetail>(SetUnitWorking);
        ConfirmDetectedProblemCommand = new RelayCommand<EquipmentUnitDetail>(ConfirmDetectedProblem);
        ApplyServiceCenterCommand = new RelayCommand<EquipmentUnitDetail>(ApplyServiceCenter);
        SubmitSupportTicketCommand = new RelayCommand(SubmitSupportTicket);

        SeedCategoriesAndEquipment();

        _selectedEquipmentGroup = EquipmentGroups.FirstOrDefault();
        UpdateAutoInventoryNumber(_selectedEquipmentGroup);

        _selectedWorkstation = Workstations.FirstOrDefault();
        RefreshTicketInventories();
        RefreshTicketOptions(resetSymptom: true);
    }

    public ObservableCollection<string> CategoryOptions { get; } = ["Оргтехника", "Комплектующее", "Канцтовары"];
    public ObservableCollection<string> RepairLocationOptions { get; } = ["На заводе", "В сервисном центре"];
    public ObservableCollection<string> RepairWorkflowOptions { get; } = ["Сломана", "В ремонте", "Решена на месте"];
    public ObservableCollection<string> TicketDeviceTypes { get; } = [.. ErrorUn.SupportedDeviceTypes];

    public ObservableCollection<TemplateCategoryGroup> TemplateGroups { get; } = [];
    public ObservableCollection<string> TemplateCodeOptions { get; } = [];
    public ObservableCollection<StationeryStockRow> StationeryStocks { get; } = [];
    public ObservableCollection<EquipmentGroupRow> EquipmentGroups { get; } = [];

    public ObservableCollection<WorkstationProfile> Workstations { get; } = [];
    public ObservableCollection<string> TicketTargetInventories { get; } = [];
    public ObservableCollection<string> TicketSymptomOptions { get; } = [];
    public ObservableCollection<string> TicketDetailOptions { get; } = [];
    public ObservableCollection<BiosBeepCodeInfo> TicketBeepOptions { get; } = [];
    public ObservableCollection<BsodCodeInfo> TicketBsodOptions { get; } = [.. ErrorUn.BsodCodes];
    public ObservableCollection<SupportTicketRecord> SubmittedTickets { get; } = [];

    public string NewTypeCode { get => _newTypeCode; set => SetProperty(ref _newTypeCode, value); }
    public string NewTypeName { get => _newTypeName; set => SetProperty(ref _newTypeName, value); }
    public string NewTypeCategory { get => _newTypeCategory; set => SetProperty(ref _newTypeCategory, value); }
    public string NewTypeUnit { get => _newTypeUnit; set => SetProperty(ref _newTypeUnit, value); }
    public string NewTypeNotes { get => _newTypeNotes; set => SetProperty(ref _newTypeNotes, value); }
    public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }

    public string? SelectedTemplateCodeForVariant { get => _selectedTemplateCodeForVariant; set => SetProperty(ref _selectedTemplateCodeForVariant, value); }
    public string NewVariantName { get => _newVariantName; set => SetProperty(ref _newVariantName, value); }
    public string NewVariantSize { get => _newVariantSize; set => SetProperty(ref _newVariantSize, value); }
    public string NewVariantPackSpec { get => _newVariantPackSpec; set => SetProperty(ref _newVariantPackSpec, value); }
    public string NewVariantUnit { get => _newVariantUnit; set => SetProperty(ref _newVariantUnit, value); }
    public string NewVariantNotes { get => _newVariantNotes; set => SetProperty(ref _newVariantNotes, value); }
    public string VariantStatusMessage { get => _variantStatusMessage; set => SetProperty(ref _variantStatusMessage, value); }

    public string NewPaperTypeName { get => _newPaperTypeName; set => SetProperty(ref _newPaperTypeName, value); }
    public string NewPaperSku { get => _newPaperSku; set => SetProperty(ref _newPaperSku, value); }
    public string NewPaperUnit { get => _newPaperUnit; set => SetProperty(ref _newPaperUnit, value); }
    public string NewPaperZone { get => _newPaperZone; set => SetProperty(ref _newPaperZone, value); }
    public string NewPaperQuantity { get => _newPaperQuantity; set => SetProperty(ref _newPaperQuantity, value); }
    public string NewPaperMinQuantity { get => _newPaperMinQuantity; set => SetProperty(ref _newPaperMinQuantity, value); }
    public string StationeryStatusMessage { get => _stationeryStatusMessage; set => SetProperty(ref _stationeryStatusMessage, value); }

    public EquipmentGroupRow? SelectedEquipmentGroup
    {
        get => _selectedEquipmentGroup;
        set
        {
            if (SetProperty(ref _selectedEquipmentGroup, value))
                UpdateAutoInventoryNumber(value);
        }
    }

    public string UnitInventoryNumber { get => _unitInventoryNumber; set => SetProperty(ref _unitInventoryNumber, value); }
    public string UnitSerialNumber { get => _unitSerialNumber; set => SetProperty(ref _unitSerialNumber, value); }
    public string UnitAssignedPerson { get => _unitAssignedPerson; set => SetProperty(ref _unitAssignedPerson, value); }
    public string UnitDepartment { get => _unitDepartment; set => SetProperty(ref _unitDepartment, value); }
    public string UnitBuilding { get => _unitBuilding; set => SetProperty(ref _unitBuilding, value); }
    public string UnitRoom { get => _unitRoom; set => SetProperty(ref _unitRoom, value); }
    public string EquipmentStatusMessage { get => _equipmentStatusMessage; set => SetProperty(ref _equipmentStatusMessage, value); }

    public WorkstationProfile? SelectedWorkstation
    {
        get => _selectedWorkstation;
        set
        {
            if (SetProperty(ref _selectedWorkstation, value))
            {
                OnPropertyChanged(nameof(SelectedWorkstationHardware));
                RefreshBeepOptions();
                RefreshTicketInventories();
                RecalculateTicketDiagnosis();
            }
        }
    }
    public string SelectedWorkstationHardware => SelectedWorkstation?.HardwareSummary ?? "Рабочая станция не выбрана";

    public string TicketDeviceType
    {
        get => _ticketDeviceType;
        set
        {
            if (!string.IsNullOrWhiteSpace(value) && SetProperty(ref _ticketDeviceType, value))
            {
                RefreshTicketInventories();
                RefreshTicketOptions(resetSymptom: true);
            }
        }
    }
    public string TicketTargetInventory { get => _ticketTargetInventory; set { if (SetProperty(ref _ticketTargetInventory, value ?? string.Empty)) ValidateTicketAccess(); } }
    public string TicketSymptom { get => _ticketSymptom; set { if (!string.IsNullOrWhiteSpace(value) && SetProperty(ref _ticketSymptom, value)) RefreshTicketDetails(); } }
    public string? TicketDetailOption
    {
        get => _ticketDetailOption;
        set
        {
            var safeValue = value ?? TicketDetailOptions.FirstOrDefault() ?? string.Empty;
            if (SetProperty(ref _ticketDetailOption, safeValue))
            {
                OnPropertyChanged(nameof(IsBeepSelectorVisible));
                OnPropertyChanged(nameof(IsBsodSelectorVisible));
                RecalculateTicketDiagnosis();
            }
        }
    }
    public bool IsBeepSelectorVisible => TicketDeviceType == "Компьютеры" && !string.IsNullOrWhiteSpace(_ticketDetailOption) && _ticketDetailOption.Contains("писк", StringComparison.OrdinalIgnoreCase);
    public bool IsBsodSelectorVisible => TicketDeviceType == "Компьютеры" && !string.IsNullOrWhiteSpace(TicketSymptom) && TicketSymptom.Contains("BSOD", StringComparison.OrdinalIgnoreCase);
    public BiosBeepCodeInfo? TicketSelectedBeep { get => _ticketSelectedBeep; set { if (SetProperty(ref _ticketSelectedBeep, value)) RecalculateTicketDiagnosis(); } }
    public BsodCodeInfo? TicketSelectedBsod { get => _ticketSelectedBsod; set { if (SetProperty(ref _ticketSelectedBsod, value)) RecalculateTicketDiagnosis(); } }
    public string TicketReviewStatus { get => _ticketReviewStatus; set { if (SetProperty(ref _ticketReviewStatus, value)) OnPropertyChanged(nameof(IsTicketServiceCenterVisible)); } }
    public bool IsTicketServiceCenterVisible => string.Equals(_ticketReviewStatus, "В сервисном центре", StringComparison.OrdinalIgnoreCase);
    public string TicketServiceCenterName { get => _ticketServiceCenterName; set => SetProperty(ref _ticketServiceCenterName, value); }
    public string TicketPreviewFault { get => _ticketPreviewFault; set => SetProperty(ref _ticketPreviewFault, value); }
    public string TicketPreviewRepairPlace { get => _ticketPreviewRepairPlace; set => SetProperty(ref _ticketPreviewRepairPlace, value); }
    public string TicketStatusMessage { get => _ticketStatusMessage; set => SetProperty(ref _ticketStatusMessage, value); }

    public int TemplatesTotal => TemplateGroups.Sum(g => g.Templates.Count);
    public int EquipmentTotal => EquipmentGroups.Sum(g => g.TotalCount);
    public int EquipmentWorkingTotal => EquipmentGroups.Sum(g => g.WorkingCount);
    public int EquipmentRepairTotal => EquipmentGroups.Sum(g => g.BrokenOrRepairCount);
    public int StationeryCriticalCount => StationeryStocks.Count(s => s.Quantity <= s.MinStock);
    public int StationeryTotalUnits => StationeryStocks.Sum(s => s.Quantity);

    public IRelayCommand AddTypeCommand { get; }
    public IRelayCommand AddTemplateVariantCommand { get; }
    public IRelayCommand AddPaperTypeCommand { get; }
    public IRelayCommand ExpandAllEquipmentCommand { get; }
    public IRelayCommand CollapseAllEquipmentCommand { get; }
    public IRelayCommand ExpandAllTemplatesCommand { get; }
    public IRelayCommand CollapseAllTemplatesCommand { get; }
    public IRelayCommand<StationeryStockRow> ReceiveOneStationeryCommand { get; }
    public IRelayCommand<StationeryStockRow> ConsumeOneStationeryCommand { get; }
    public IRelayCommand AddEquipmentUnitCommand { get; }
    public IRelayCommand<EquipmentUnitDetail> SetUnitWorkingCommand { get; }
    public IRelayCommand<EquipmentUnitDetail> ConfirmDetectedProblemCommand { get; }
    public IRelayCommand<EquipmentUnitDetail> ApplyServiceCenterCommand { get; }
    public IRelayCommand SubmitSupportTicketCommand { get; }

    private void UpdateAutoInventoryNumber(EquipmentGroupRow? group)
    {
        if (group is null)
            return;

        var nextSeq = group.Units.Count + 1;
        UnitInventoryNumber = $"{group.InventoryDigit}-{nextSeq:0000}";
    }

    private void SeedCategoriesAndEquipment()
    {
        var orgGroup = new TemplateCategoryGroup { CategoryName = "Оргтехника", IsExpanded = true };
        AddRange(orgGroup.Criteria,
        [
            "Питание и запуск (БП, индикация, звуковые сигналы)",
            "Качество вывода / передачи данных (полосы, скан, сеть)",
            "Механический износ и датчики (замятие, подача, кнопки)"
        ]);
        AddRange(orgGroup.Templates,
        [
            new TypeTemplateRow { Code = "PRN-LAS", Name = "Принтеры", Category = "Оргтехника", Unit = "шт.", InventoryDigit = 1, Notes = "Лазерные принтеры" },
            new TypeTemplateRow { Code = "MFP",     Name = "МФУ", Category = "Оргтехника", Unit = "шт.", InventoryDigit = 2, Notes = "Печать / скан / копир" },
            new TypeTemplateRow { Code = "SCN",     Name = "Сканеры", Category = "Оргтехника", Unit = "шт.", InventoryDigit = 3, Notes = "Поточные и планшетные" },
            new TypeTemplateRow { Code = "PLT",     Name = "Плоттеры", Category = "Оргтехника", Unit = "шт.", InventoryDigit = 4, Notes = "Широкоформатная печать" },
            new TypeTemplateRow { Code = "MON",     Name = "Мониторы", Category = "Оргтехника", Unit = "шт.", InventoryDigit = 5, Notes = "Рабочие мониторы" },
            new TypeTemplateRow { Code = "PC",      Name = "Компьютеры", Category = "Оргтехника", Unit = "шт.", InventoryDigit = 6, Notes = "Системные блоки / АРМ" },
            new TypeTemplateRow { Code = "MOU",     Name = "Мыши", Category = "Оргтехника", Unit = "шт.", InventoryDigit = 7, Notes = "Манипуляторы" },
            new TypeTemplateRow { Code = "KEY",     Name = "Клавиатура", Category = "Оргтехника", Unit = "шт.", InventoryDigit = 8, Notes = "Клавиатуры" },
            new TypeTemplateRow { Code = "CAC",     Name = "Калькуляторы", Category = "Оргтехника", Unit = "шт.", InventoryDigit = 9, Notes = "Бухгалтерские / инженерные" }
        ]);

        var compGroup = new TemplateCategoryGroup { CategoryName = "Комплектующее", IsExpanded = true };
        AddRange(compGroup.Criteria,
        [
            "Совместимость и ревизия (сокет, слот, стандарт)",
            "Температурный режим и стабильность под нагрузкой",
            "Целостность контактов, конденсаторов и дорожек"
        ]);
        AddRange(compGroup.Templates,
        [
            new TypeTemplateRow { Code = "CPU", Name = "Процессоры", Category = "Комплектующее", Unit = "шт.", Notes = "Центральные процессоры" },
            new TypeTemplateRow { Code = "GPU", Name = "Видеокарты", Category = "Комплектующее", Unit = "шт.", Notes = "Дискретные графические платы" },
            new TypeTemplateRow { Code = "MOT", Name = "Материнские платы", Category = "Комплектующее", Unit = "шт.", Notes = "Системные платы" },
            new TypeTemplateRow { Code = "RAM", Name = "Оперативная память", Category = "Комплектующее", Unit = "шт.", Notes = "Модули DDR" },
            new TypeTemplateRow { Code = "STO", Name = "Накопители", Category = "Комплектующее", Unit = "шт.", Notes = "SSD / HDD / NVMe" },
            new TypeTemplateRow { Code = "PSU", Name = "Блок питания", Category = "Комплектующее", Unit = "шт.", Notes = "Источники питания" }
        ]);

        var statGroup = new TemplateCategoryGroup { CategoryName = "Канцтовары", IsExpanded = true };
        AddRange(statGroup.Criteria,
        [
            "Соответствие формата, плотности и фасовки",
            "Целостность упаковки и отсутствие влаги/брака",
            "Неснижаемый складской остаток (критичность)"
        ]);

        var paperRow = new TypeTemplateRow { Code = "PAP", Name = "Бумага", Category = "Канцтовары", Unit = "шт.", Notes = "Офисная и специальная бумага" };
        paperRow.Variants.Add(new TemplateVariantItem { Name = "Снежана", Size = "А4", PackSpec = "50 лист.", Unit = "шт.", Notes = "Базовый вид" });
        paperRow.SelectedVariant = paperRow.Variants.First();

        AddRange(statGroup.Templates,
        [
            paperRow,
            new TypeTemplateRow { Code = "PEN", Name = "Ручки", Category = "Канцтовары", Unit = "шт.", Notes = "Шариковые / гелевые" },
            new TypeTemplateRow { Code = "MUL", Name = "Мультифоры", Category = "Канцтовары", Unit = "шт.", Notes = "Файлы-вкладыши" },
            new TypeTemplateRow { Code = "CIP", Name = "Скрепки", Category = "Канцтовары", Unit = "шт.", Notes = "Металлические / биндеры" }
        ]);

        AddRange(TemplateGroups, [orgGroup, compGroup, statGroup]);
        RefreshTemplateCodeOptions();

        AddRange(EquipmentGroups, orgGroup.Templates.Select(t => new EquipmentGroupRow
        {
            Code = t.Code,
            InventoryDigit = t.InventoryDigit,
            TypeName = t.Name,
            ModelName = t.Notes,
            IsExpanded = t.Code is "PRN-LAS" or "PC"
        }));

        AddRange(StationeryStocks,
        [
            new StationeryStockRow { Sku = "PAP-01", TypeName = "Бумага", ItemName = "Снежана · А4 · 50 лист.", Unit = "шт.", Quantity = 120, MinStock = 20, Warehouse = "ЦС-1" },
            new StationeryStockRow { Sku = "PEN-01", TypeName = "Ручки", ItemName = "Ручка синяя 0.7 мм", Unit = "шт.", Quantity = 50, MinStock = 15, Warehouse = "ЦС-1" },
            new StationeryStockRow { Sku = "MUL-01", TypeName = "Мультифоры", ItemName = "Файл А4 глянцевый", Unit = "шт.", Quantity = 100, MinStock = 25, Warehouse = "ЦС-1" },
            new StationeryStockRow { Sku = "CIP-01", TypeName = "Скрепки", ItemName = "Скрепки 28 мм", Unit = "шт.", Quantity = 80, MinStock = 20, Warehouse = "ЦС-1" }
        ]);

        AddRange(Workstations,
        [
            new WorkstationProfile("orlov.av", "Орлов А.В.", "ПТО", "Корпус №1", "Каб. 204", "6-0001", "5-0001", "8-0001", "ASUS PRIME B660M-K", "AMI BIOS", "Intel Core i5-12400", "16 ГБ DDR4-3200", "Intel UHD 730", "Kingston NV2 512 ГБ", "FSP 500W")
        ]);

        NotifyMetricsChanged();
    }

    private void RefreshTemplateCodeOptions()
    {
        TemplateCodeOptions.Clear();
        foreach (var code in TemplateGroups.SelectMany(g => g.Templates).Select(t => t.Code).Distinct())
            TemplateCodeOptions.Add(code);
        _selectedTemplateCodeForVariant ??= TemplateCodeOptions.FirstOrDefault();
        OnPropertyChanged(nameof(SelectedTemplateCodeForVariant));
    }

    public void AddTypeTemplate()
    {
        var cleanName = NewTypeName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(cleanName))
        {
            StatusMessage = "Укажите наименование подкатегории.";
            return;
        }

        var code = string.IsNullOrWhiteSpace(NewTypeCode) ? $"CAT-{TemplatesTotal + 1:00}" : NewTypeCode.Trim().ToUpperInvariant();
        var unit = string.IsNullOrWhiteSpace(NewTypeUnit) ? "шт." : NewTypeUnit.Trim();
        var group = TemplateGroups.FirstOrDefault(g => g.CategoryName == NewTypeCategory) ?? TemplateGroups.First();

        var digit = NewTypeCategory == "Оргтехника" ? Math.Min(9, group.Templates.Count + 1) : 0;

        var row = new TypeTemplateRow
        {
            Code = code,
            Name = cleanName,
            Category = group.CategoryName,
            Unit = unit,
            InventoryDigit = digit,
            Notes = NewTypeNotes?.Trim() ?? string.Empty
        };

        group.Templates.Add(row);
        group.RefreshSummary();
        RefreshTemplateCodeOptions();
        SelectedTemplateCodeForVariant = code;

        if (group.CategoryName == "Оргтехника")
        {
            EquipmentGroups.Add(new EquipmentGroupRow
            {
                Code = row.Code,
                InventoryDigit = row.InventoryDigit,
                TypeName = row.Name,
                ModelName = row.Notes,
                IsExpanded = false
            });
        }

        NewTypeCode = string.Empty;
        NewTypeName = string.Empty;
        NewTypeNotes = string.Empty;
        StatusMessage = $"Добавлена подкатегория «{cleanName}» ({code}) в «{group.CategoryName}».";
        NotifyMetricsChanged();
    }

    public void AddTemplateVariant()
    {
        var code = SelectedTemplateCodeForVariant?.Trim() ?? string.Empty;
        var name = NewVariantName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
        {
            VariantStatusMessage = "Выберите подкатегорию и введите название вида.";
            return;
        }

        var row = TemplateGroups.SelectMany(g => g.Templates).FirstOrDefault(t => t.Code == code);
        if (row is null)
        {
            VariantStatusMessage = $"Подкатегория {code} не найдена.";
            return;
        }

        var variant = new TemplateVariantItem
        {
            Name = name,
            Size = NewVariantSize?.Trim() ?? string.Empty,
            PackSpec = NewVariantPackSpec?.Trim() ?? string.Empty,
            Unit = string.IsNullOrWhiteSpace(NewVariantUnit) ? row.Unit : NewVariantUnit.Trim(),
            Notes = NewVariantNotes?.Trim() ?? string.Empty
        };

        row.Variants.Add(variant);
        row.SelectedVariant = variant;

        NewVariantName = string.Empty;
        NewVariantSize = string.Empty;
        NewVariantPackSpec = string.Empty;
        NewVariantNotes = string.Empty;
        VariantStatusMessage = $"Добавлен вид «{variant.DisplayLine}» в {code}.";
    }

    private void AddEquipmentUnit()
    {
        var group = SelectedEquipmentGroup ?? EquipmentGroups.FirstOrDefault();
        if (group is null)
            return;

        UpdateAutoInventoryNumber(group);

        var unit = new EquipmentUnitDetail
        {
            InventoryNumber = UnitInventoryNumber,
            SerialNumber = string.IsNullOrWhiteSpace(UnitSerialNumber) ? "—" : UnitSerialNumber.Trim(),
            AssignedPerson = string.IsNullOrWhiteSpace(UnitAssignedPerson) ? "Не назначен" : UnitAssignedPerson.Trim(),
            Department = string.IsNullOrWhiteSpace(UnitDepartment) ? "—" : UnitDepartment.Trim(),
            Building = string.IsNullOrWhiteSpace(UnitBuilding) ? "—" : UnitBuilding.Trim(),
            Room = string.IsNullOrWhiteSpace(UnitRoom) ? "—" : UnitRoom.Trim(),
            State = "Рабочая",
            RepairLocation = "—",
            FaultDescription = "—",
            DetectedProblemOptions = BuildDetectedProblemOptions(group.TypeName),
            CreatedFromTicket = false
        };

        group.Units.Add(unit);
        group.IsExpanded = true;
        group.RefreshCounts();
        UpdateAutoInventoryNumber(group);

        UnitSerialNumber = string.Empty;
        EquipmentStatusMessage = $"Добавлена единица {unit.InventoryNumber} ({group.TypeName}).";
        NotifyMetricsChanged();
    }

    private static IReadOnlyList<string> BuildDetectedProblemOptions(string deviceType)
    {
        var list = new List<string> { "Подтверждена" };
        foreach (var item in ErrorUn.Criteria
                     .Where(c => c.DeviceType.Equals(deviceType, StringComparison.OrdinalIgnoreCase))
                     .Select(c => c.ProbableFault)
                     .Distinct())
            list.Add(item);
        list.Add("Другое");
        return list;
    }

    private void RefreshTicketInventories()
    {
        TicketTargetInventories.Clear();
        var group = EquipmentGroups.FirstOrDefault(g => g.TypeName.Equals(TicketDeviceType, StringComparison.OrdinalIgnoreCase));
        if (group is not null)
            foreach (var u in group.Units)
                TicketTargetInventories.Add(u.InventoryNumber);
        _ticketTargetInventory = TicketTargetInventories.FirstOrDefault() ?? string.Empty;
        OnPropertyChanged(nameof(TicketTargetInventory));
    }

    private void ValidateTicketAccess() => TicketStatusMessage = "Готово к проверке тикета.";

    private void RefreshTicketOptions(bool resetSymptom)
    {
        TicketSymptomOptions.Clear();
        AddRange(TicketSymptomOptions, ErrorUn.GetSymptomsForDevice(TicketDeviceType));
        if (resetSymptom || !TicketSymptomOptions.Contains(TicketSymptom))
            _ticketSymptom = TicketSymptomOptions.FirstOrDefault() ?? string.Empty;
        OnPropertyChanged(nameof(TicketSymptom));
        RefreshTicketDetails();
    }

    private void RefreshTicketDetails()
    {
        TicketDetailOptions.Clear();
        AddRange(TicketDetailOptions, ErrorUn.GetDetailsForSymptom(TicketDeviceType, TicketSymptom));
        _ticketDetailOption = TicketDetailOptions.FirstOrDefault() ?? string.Empty;
        OnPropertyChanged(nameof(TicketDetailOption));
        RefreshBeepOptions();
        _ticketSelectedBsod ??= TicketBsodOptions.FirstOrDefault();
        OnPropertyChanged(nameof(TicketSelectedBsod));
        RecalculateTicketDiagnosis();
    }

    private void RefreshBeepOptions()
    {
        TicketBeepOptions.Clear();
        AddRange(TicketBeepOptions, ErrorUn.GetBeepCodesForBios(SelectedWorkstation?.BiosVendor));
        _ticketSelectedBeep = TicketBeepOptions.FirstOrDefault();
        OnPropertyChanged(nameof(TicketSelectedBeep));
    }

    private void RecalculateTicketDiagnosis()
    {
        var res = ErrorUn.Diagnose(TicketDeviceType, TicketSymptom, _ticketDetailOption, TicketSelectedBeep, TicketSelectedBsod, SelectedWorkstation);
        TicketPreviewFault = res.FaultTitle;
        TicketPreviewRepairPlace = res.RepairPlace;
    }

    private void SubmitSupportTicket()
    {
        var ws = SelectedWorkstation;
        if (ws is null)
            return;

        var res = ErrorUn.Diagnose(TicketDeviceType, TicketSymptom, _ticketDetailOption, TicketSelectedBeep, TicketSelectedBsod, ws);
        SubmittedTickets.Insert(0, new SupportTicketRecord
        {
            TicketId = $"TCK-{1000 + SubmittedTickets.Count + 1}",
            CreatedAt = DateTime.Now.ToString("HH:mm:ss"),
            AuthorSummary = $"{ws.EmployeeName} ({ws.AccountLogin})",
            DeviceSummary = $"{TicketDeviceType} [{TicketTargetInventory}]",
            SymptomChain = $"{TicketSymptom} → {_ticketDetailOption ?? "—"}",
            DiagnosedFault = res.TechnicalSummary,
            ReviewStatus = TicketReviewStatus
        });
        TicketStatusMessage = $"Тикет зарегистрирован ({TicketReviewStatus}).";
    }

    private void ConfirmDetectedProblem(EquipmentUnitDetail? unit)
    {
        if (unit is null) return;
        unit.FaultDescription = unit.DetectedProblemSelection == "Другое"
            ? (string.IsNullOrWhiteSpace(unit.CustomDetectedProblem) ? "Другое" : unit.CustomDetectedProblem.Trim())
            : unit.DetectedProblemSelection;
        if (unit.State == "Рабочая") unit.State = "Сломана";
        NotifyMetricsChanged();
    }

    private void ApplyServiceCenter(EquipmentUnitDetail? unit)
    {
        if (unit is null) return;
        unit.RepairLocationSelection = "В сервисном центре";
        NotifyMetricsChanged();
    }

    private void SetUnitWorking(EquipmentUnitDetail? unit)
    {
        if (unit is null) return;
        unit.State = "Рабочая";
        foreach (var g in EquipmentGroups) g.RefreshCounts();
        NotifyMetricsChanged();
    }

    public void AddPaperType()
    {
        var name = NewPaperTypeName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(name)) return;
        var qty = int.TryParse(NewPaperQuantity, out var q) ? Math.Max(0, q) : 0;
        var minQty = int.TryParse(NewPaperMinQuantity, out var m) ? Math.Max(0, m) : 0;
        StationeryStocks.Add(new StationeryStockRow
        {
            Sku = string.IsNullOrWhiteSpace(NewPaperSku) ? $"PAP-{StationeryStocks.Count + 1:00}" : NewPaperSku.Trim(),
            TypeName = "Бумага",
            ItemName = name,
            Unit = string.IsNullOrWhiteSpace(NewPaperUnit) ? "шт." : NewPaperUnit.Trim(),
            Quantity = qty,
            MinStock = minQty,
            Warehouse = NewPaperZone
        });
        NewPaperTypeName = string.Empty;
        NotifyMetricsChanged();
    }

    private void AdjustStationery(StationeryStockRow? row, int delta)
    {
        if (row is null) return;
        row.Quantity = Math.Max(0, row.Quantity + delta);
        NotifyMetricsChanged();
    }

    private void SetAllEquipmentExpanded(bool expanded) { foreach (var g in EquipmentGroups) g.IsExpanded = expanded; }
    private void SetAllTemplatesExpanded(bool expanded) { foreach (var g in TemplateGroups) g.IsExpanded = expanded; }

    private void NotifyMetricsChanged()
    {
        OnPropertyChanged(nameof(TemplatesTotal));
        OnPropertyChanged(nameof(EquipmentTotal));
        OnPropertyChanged(nameof(EquipmentWorkingTotal));
        OnPropertyChanged(nameof(EquipmentRepairTotal));
        OnPropertyChanged(nameof(StationeryCriticalCount));
        OnPropertyChanged(nameof(StationeryTotalUnits));
    }

    private static void AddRange<T>(ObservableCollection<T> target, IEnumerable<T> items)
    {
        foreach (var item in items) target.Add(item);
    }
}