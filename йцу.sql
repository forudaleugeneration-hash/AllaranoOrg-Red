IF DB_ID(N'AllarantoTestDb') IS NULL
BEGIN
    CREATE DATABASE [AllarantoTestDb];
END
GO

USE [AllarantoTestDb];
GO

IF OBJECT_ID(N'dbo.TemplateVariants', N'U') IS NULL
CREATE TABLE dbo.TemplateVariants
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TemplateCode NVARCHAR(32) NOT NULL,
    ModelName NVARCHAR(160) NOT NULL,
    Notes NVARCHAR(250) NOT NULL DEFAULT N''
);

IF OBJECT_ID(N'dbo.TypeTemplates', N'U') IS NULL
CREATE TABLE dbo.TypeTemplates
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Code NVARCHAR(32) NOT NULL UNIQUE,
    Name NVARCHAR(160) NOT NULL,
    Category NVARCHAR(64) NOT NULL, -- Оргтехника | Канцелярия
    Unit NVARCHAR(32) NOT NULL,
    Notes NVARCHAR(250) NOT NULL DEFAULT N''
);

IF OBJECT_ID(N'dbo.Locations', N'U') IS NULL
CREATE TABLE dbo.Locations
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Department NVARCHAR(100) NOT NULL,
    Building NVARCHAR(100) NOT NULL,
    Room NVARCHAR(100) NOT NULL
);

IF OBJECT_ID(N'dbo.Workstations', N'U') IS NULL
CREATE TABLE dbo.Workstations
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AccountLogin NVARCHAR(100) NOT NULL,
    EmployeeName NVARCHAR(160) NOT NULL,
    Department NVARCHAR(100) NOT NULL,
    Building NVARCHAR(100) NOT NULL,
    Room NVARCHAR(100) NOT NULL,
    PcInventoryNumber NVARCHAR(64) NOT NULL,
    MonitorInv NVARCHAR(64) NOT NULL,
    KeyboardInv NVARCHAR(64) NOT NULL,
    Motherboard NVARCHAR(120) NOT NULL,
    BiosVendor NVARCHAR(64) NOT NULL,
    Cpu NVARCHAR(120) NOT NULL,
    Ram NVARCHAR(120) NOT NULL,
    Gpu NVARCHAR(120) NOT NULL,
    Storage NVARCHAR(120) NOT NULL,
    Psu NVARCHAR(120) NOT NULL
);

IF OBJECT_ID(N'dbo.EquipmentUnits', N'U') IS NULL
CREATE TABLE dbo.EquipmentUnits
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(120) NOT NULL,
    ModelName NVARCHAR(160) NOT NULL,
    InventoryNumber NVARCHAR(64) NOT NULL,
    SerialNumber NVARCHAR(100) NOT NULL,
    State NVARCHAR(32) NOT NULL DEFAULT N'Рабочая',
    AssignedPerson NVARCHAR(160) NOT NULL,
    Department NVARCHAR(100) NOT NULL,
    Building NVARCHAR(100) NOT NULL,
    Room NVARCHAR(100) NOT NULL,
    RepairLocation NVARCHAR(120) NOT NULL DEFAULT N'—',
    FaultDescription NVARCHAR(300) NOT NULL DEFAULT N'—'
);

IF OBJECT_ID(N'dbo.StationeryStocks', N'U') IS NULL
CREATE TABLE dbo.StationeryStocks
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Sku NVARCHAR(64) NOT NULL,
    TypeName NVARCHAR(100) NOT NULL,
    ItemName NVARCHAR(180) NOT NULL,
    Unit NVARCHAR(32) NOT NULL,
    Quantity INT NOT NULL,
    MinStock INT NOT NULL,
    Warehouse NVARCHAR(160) NOT NULL
);

IF OBJECT_ID(N'dbo.ErrorCriteria', N'U') IS NULL
CREATE TABLE dbo.ErrorCriteria
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    DeviceType NVARCHAR(100) NOT NULL,
    Symptom NVARCHAR(160) NOT NULL,
    DetailOption NVARCHAR(200) NOT NULL,
    ProbableFault NVARCHAR(250) NOT NULL,
    RepairPlace NVARCHAR(100) NOT NULL
);

IF OBJECT_ID(N'dbo.BiosBeepCodes', N'U') IS NULL
CREATE TABLE dbo.BiosBeepCodes
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BiosVendor NVARCHAR(64) NOT NULL,
    Pattern NVARCHAR(120) NOT NULL,
    Meaning NVARCHAR(250) NOT NULL
);

IF OBJECT_ID(N'dbo.BsodCodes', N'U') IS NULL
CREATE TABLE dbo.BsodCodes
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    StopCode NVARCHAR(100) NOT NULL,
    Meaning NVARCHAR(250) NOT NULL
);
GO

-- Наполнение справочников (идемпотентно)
INSERT INTO dbo.TypeTemplates (Code, Name, Category, Unit, Notes)
SELECT v.Code, v.Name, v.Category, v.Unit, v.Notes
FROM (VALUES
    (N'PRN-LAS', N'Принтер лазерный', N'Оргтехника', N'шт.', N'Сетевой/локальный'),
    (N'MFP-A3',  N'МФУ А3 сетевое',   N'Оргтехника', N'шт.', N'Печать/скан/копир'),
    (N'SCN-DOC', N'Сканер поточный',  N'Оргтехника', N'шт.', N'Двусторонний'),
    (N'PC-SYS',  N'Системный блок',   N'Оргтехника', N'шт.', N'АРМ цеха / офиса'),
    (N'MON-24',  N'Монитор',          N'Оргтехника', N'шт.', N'24" IPS FullHD'),
    (N'KBD-IND', N'Клавиатура',       N'Оргтехника', N'шт.', N'USB офисная / цеховая'),
    (N'UPS-1000',N'ИБП',              N'Оргтехника', N'шт.', N'Линейно-интерактивный 1000 ВА'),
    (N'PAP-A4',  N'Бумага офисная А4',N'Канцелярия', N'пачка', N'500 листов'),
    (N'PAP-TH',  N'Термобумага для этикеток', N'Канцелярия', N'рулон', N'Маркировка'),
    (N'TON-BLK', N'Тонер-картридж ч/б', N'Канцелярия', N'шт.', N'Расходник'),
    (N'PEN-GEL', N'Ручка гелевая синяя', N'Канцелярия', N'уп.', N'Письменные принадлежности')
) AS v(Code, Name, Category, Unit, Notes)
WHERE NOT EXISTS (SELECT 1 FROM dbo.TypeTemplates t WHERE t.Code = v.Code);

INSERT INTO dbo.TemplateVariants (TemplateCode, ModelName, Notes)
SELECT v.TemplateCode, v.ModelName, v.Notes
FROM (VALUES
    (N'PRN-LAS', N'HP LaserJet Pro M404dn', N'Базовая модель'),
    (N'PRN-LAS', N'Brother HL-L2350DW', N'Лазерный монохромный'),
    (N'MFP-A3',  N'Ricoh IM 3500', N'Базовая модель'),
    (N'PC-SYS',  N'АРМ Заводской (ASUS / Dell / HP)', N'Базовая модель'),
    (N'MON-24',  N'Dell P2422H 24"', N'Базовая модель'),
    (N'KBD-IND', N'Logitech K120 / Цеховая IP65', N'Базовая модель')
) AS v(TemplateCode, ModelName, Notes)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.TemplateVariants tv
    WHERE tv.TemplateCode = v.TemplateCode AND tv.ModelName = v.ModelName
);

INSERT INTO dbo.Locations (Department, Building, Room)
SELECT v.Department, v.Building, v.Room
FROM (VALUES
    (N'ПТО', N'Корпус №1', N'Каб. 204'),
    (N'Бухгалтерия', N'АБК', N'Каб. 112'),
    (N'Цех №3', N'Корпус №3', N'Пост мастера'),
    (N'КБ', N'АБК', N'Каб. 308'),
    (N'Снабжение', N'АБК', N'Каб. 118')
) AS v(Department, Building, Room)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Locations l
    WHERE l.Department = v.Department AND l.Building = v.Building AND l.Room = v.Room
);

INSERT INTO dbo.Workstations
(AccountLogin, EmployeeName, Department, Building, Room, PcInventoryNumber, MonitorInv, KeyboardInv, Motherboard, BiosVendor, Cpu, Ram, Gpu, Storage, Psu)
SELECT v.AccountLogin, v.EmployeeName, v.Department, v.Building, v.Room, v.PcInventoryNumber, v.MonitorInv, v.KeyboardInv, v.Motherboard, v.BiosVendor, v.Cpu, v.Ram, v.Gpu, v.Storage, v.Psu
FROM (VALUES
    (N'orlov.av', N'Орлов А.В.', N'ПТО', N'Корпус №1', N'Каб. 204', N'INV-0401', N'INV-0501', N'INV-0602', N'ASUS PRIME B660M-K', N'AMI BIOS', N'Intel Core i5-12400', N'16 ГБ DDR4-3200', N'Intel UHD 730', N'Kingston NV2 512 ГБ', N'FSP 500W'),
    (N'kim.ds', N'Ким Д.С.', N'Цех №3', N'Корпус №3', N'Пост мастера', N'INV-0402', N'INV-0501', N'INV-0601', N'MSI PRO H610M-E', N'AMI BIOS', N'Intel Core i3-12100', N'8 ГБ DDR4-2666', N'Intel UHD 730', N'WD Green 256 ГБ', N'Chieftec 450W'),
    (N'morozova.tg', N'Морозова Т.Г.', N'КБ', N'АБК', N'Каб. 308', N'INV-0403', N'INV-0502', N'INV-0603', N'Dell OptiPlex 7090 OEM', N'Dell', N'Intel Core i7-11700', N'32 ГБ DDR4-3200', N'NVIDIA Quadro T600', N'Samsung PM9A1 1 ТБ', N'Dell 300W Platinum')
) AS v(AccountLogin, EmployeeName, Department, Building, Room, PcInventoryNumber, MonitorInv, KeyboardInv, Motherboard, BiosVendor, Cpu, Ram, Gpu, Storage, Psu)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Workstations w WHERE w.AccountLogin = v.AccountLogin);

INSERT INTO dbo.EquipmentUnits
(TypeName, ModelName, InventoryNumber, SerialNumber, State, AssignedPerson, Department, Building, Room, RepairLocation, FaultDescription)
SELECT v.TypeName, v.ModelName, v.InventoryNumber, v.SerialNumber, N'Рабочая', v.AssignedPerson, v.Department, v.Building, v.Room, N'—', N'—'
FROM (VALUES
    (N'Принтер лазерный', N'HP LaserJet Pro M404dn', N'INV-0101', N'VNB3R1001', N'Орлов А.В.', N'ПТО', N'Корпус №1', N'Каб. 204'),
    (N'Принтер лазерный', N'HP LaserJet Pro M404dn', N'INV-0102', N'VNB3R1002', N'Смирнова Е.П.', N'Бухгалтерия', N'АБК', N'Каб. 112'),
    (N'Принтер лазерный', N'HP LaserJet Pro M404dn', N'INV-0103', N'VNB3R1003', N'Ким Д.С.', N'Цех №3', N'Корпус №3', N'Пост мастера'),
    (N'МФУ А3 сетевое',   N'Ricoh IM 3500',           N'INV-0201', N'RC994120',   N'Морозова Т.Г.', N'КБ', N'АБК', N'Каб. 308'),
    (N'МФУ А3 сетевое',   N'Ricoh IM 3500',           N'INV-0202', N'RC994121',   N'Громов П.Р.', N'Снабжение', N'АБК', N'Каб. 118'),
    (N'Системный блок',   N'АРМ Заводской (ASUS / Dell / HP)', N'INV-0401', N'PC-PTO-881', N'Орлов А.В.', N'ПТО', N'Корпус №1', N'Каб. 204'),
    (N'Системный блок',   N'АРМ Заводской (ASUS / Dell / HP)', N'INV-0402', N'PC-CEH3-412', N'Ким Д.С.', N'Цех №3', N'Корпус №3', N'Пост мастера'),
    (N'Системный блок',   N'АРМ Заводской (ASUS / Dell / HP)', N'INV-0403', N'PC-KB-109', N'Морозова Т.Г.', N'КБ', N'АБК', N'Каб. 308'),
    (N'Монитор',          N'Dell P2422H 24"',         N'INV-0501', N'CN0P242201', N'Орлов А.В.', N'ПТО', N'Корпус №1', N'Каб. 204'),
    (N'Монитор',          N'Dell P2422H 24"',         N'INV-0502', N'CN0P242202', N'Морозова Т.Г.', N'КБ', N'АБК', N'Каб. 308'),
    (N'Клавиатура',       N'Logitech K120 / Цеховая IP65', N'INV-0601', N'KB-1001', N'Ким Д.С.', N'Цех №3', N'Корпус №3', N'Пост мастера'),
    (N'Клавиатура',       N'Logitech K120 / Цеховая IP65', N'INV-0602', N'KB-1002', N'Орлов А.В.', N'ПТО', N'Корпус №1', N'Каб. 204'),
    (N'Клавиатура',       N'Logitech K120 / Цеховая IP65', N'INV-0603', N'KB-1003', N'Морозова Т.Г.', N'КБ', N'АБК', N'Каб. 308')
) AS v(TypeName, ModelName, InventoryNumber, SerialNumber, AssignedPerson, Department, Building, Room)
WHERE NOT EXISTS (SELECT 1 FROM dbo.EquipmentUnits e WHERE e.InventoryNumber = v.InventoryNumber);

INSERT INTO dbo.StationeryStocks (Sku, TypeName, ItemName, Unit, Quantity, MinStock, Warehouse)
SELECT v.Sku, v.TypeName, v.ItemName, v.Unit, v.Quantity, v.MinStock, v.Warehouse
FROM (VALUES
    (N'PAP-A4-01',  N'Бумага',     N'Снегурочка А4 80 г/м² (500 л.)', N'пачка', 142, 40, N'ЦС-1, Стеллаж А1'),
    (N'PAP-TH-02',  N'Бумага',     N'Термоэтикетка 58×40 мм',         N'рулон', 18,  30, N'ЦС-1, Стеллаж А3'),
    (N'TON-BLK-04', N'Картридж',   N'CF259A / 59A совместимый',      N'шт.',   6,   8,  N'ЦС-2, Шкаф К2'),
    (N'PEN-GEL-09', N'Письменные', N'Ручка гелевая синяя 0.7 мм',    N'уп.',   25,  10, N'ЦС-1, Стеллаж Б1')
) AS v(Sku, TypeName, ItemName, Unit, Quantity, MinStock, Warehouse)
WHERE NOT EXISTS (SELECT 1 FROM dbo.StationeryStocks s WHERE s.Sku = v.Sku);