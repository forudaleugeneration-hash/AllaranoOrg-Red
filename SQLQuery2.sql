USE [AllarantoTestDb];
GO

IF OBJECT_ID(N'dbo.CategorySubcategories', N'U') IS NULL
CREATE TABLE dbo.CategorySubcategories
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(64) NOT NULL,      -- Оргтехника | Комплектующее | Канцтовары
    Code NVARCHAR(32) NOT NULL UNIQUE,        -- PRN-LAS, CPU, PAP и т.д.
    Name NVARCHAR(120) NOT NULL,
    InventoryPrefixDigit INT NOT NULL DEFAULT 0,
    Unit NVARCHAR(32) NOT NULL DEFAULT N'шт.'
);

IF OBJECT_ID(N'dbo.CategoryItems', N'U') IS NULL
CREATE TABLE dbo.CategoryItems
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    SubcategoryCode NVARCHAR(32) NOT NULL,
    Name NVARCHAR(160) NOT NULL,
    SizeSpec NVARCHAR(80) NOT NULL DEFAULT N'',
    PackSpec NVARCHAR(80) NOT NULL DEFAULT N'',
    Unit NVARCHAR(32) NOT NULL DEFAULT N'шт.'
);

IF OBJECT_ID(N'dbo.CategoryCriteria', N'U') IS NULL
CREATE TABLE dbo.CategoryCriteria
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(64) NOT NULL,
    CriterionTitle NVARCHAR(160) NOT NULL,
    CheckRule NVARCHAR(300) NOT NULL,
    DefaultRepairPlace NVARCHAR(100) NOT NULL
);
GO

INSERT INTO dbo.CategorySubcategories (CategoryName, Code, Name, InventoryPrefixDigit, Unit)
SELECT v.CategoryName, v.Code, v.Name, v.InventoryPrefixDigit, v.Unit
FROM (VALUES
    (N'Оргтехника', N'PRN-LAS', N'Принтеры', 1, N'шт.'),
    (N'Оргтехника', N'MFP',     N'МФУ', 2, N'шт.'),
    (N'Оргтехника', N'SCN',     N'Сканеры', 3, N'шт.'),
    (N'Оргтехника', N'PLT',     N'Плоттеры', 4, N'шт.'),
    (N'Оргтехника', N'MON',     N'Мониторы', 5, N'шт.'),
    (N'Оргтехника', N'PC',      N'Компьютеры', 6, N'шт.'),
    (N'Оргтехника', N'MOU',     N'Мыши', 7, N'шт.'),
    (N'Оргтехника', N'KEY',     N'Клавиатура', 8, N'шт.'),
    (N'Оргтехника', N'CAC',     N'Калькуляторы', 9, N'шт.'),

    (N'Комплектующее', N'CPU', N'Процессоры', 0, N'шт.'),
    (N'Комплектующее', N'GPU', N'Видеокарты', 0, N'шт.'),
    (N'Комплектующее', N'MOT', N'Материнские платы', 0, N'шт.'),
    (N'Комплектующее', N'RAM', N'Оперативная память', 0, N'шт.'),
    (N'Комплектующее', N'STO', N'Накопители', 0, N'шт.'),
    (N'Комплектующее', N'PSU', N'Блок питания', 0, N'шт.'),

    (N'Канцтовары', N'PAP', N'Бумага', 0, N'шт.'),
    (N'Канцтовары', N'PEN', N'Ручки', 0, N'шт.'),
    (N'Канцтовары', N'MUL', N'Мультифоры', 0, N'шт.'),
    (N'Канцтовары', N'CIP', N'Скрепки', 0, N'шт.')
) AS v(CategoryName, Code, Name, InventoryPrefixDigit, Unit)
WHERE NOT EXISTS (SELECT 1 FROM dbo.CategorySubcategories s WHERE s.Code = v.Code);

INSERT INTO dbo.CategoryItems (SubcategoryCode, Name, SizeSpec, PackSpec, Unit)
SELECT v.SubcategoryCode, v.Name, v.SizeSpec, v.PackSpec, v.Unit
FROM (VALUES
    (N'PAP', N'Снежана', N'А4', N'50 лист', N'шт.')
) AS v(SubcategoryCode, Name, SizeSpec, PackSpec, Unit)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.CategoryItems ci
    WHERE ci.SubcategoryCode = v.SubcategoryCode AND ci.Name = v.Name AND ci.SizeSpec = v.SizeSpec
);

INSERT INTO dbo.CategoryCriteria (CategoryName, CriterionTitle, CheckRule, DefaultRepairPlace)
SELECT v.CategoryName, v.CriterionTitle, v.CheckRule, v.DefaultRepairPlace
FROM (VALUES
    (N'Оргтехника', N'Ресурс и подача', N'Замятие, полосы, питание, сетевой отклик, инв. № по префиксу типа', N'На заводе'),
    (N'Комплектующее', N'Совместимость и стресс-тест', N'Температуры, SMART/MEMTEST, POST-коды, гарантийная пломба', N'В сервисном центре'),
    (N'Канцтовары', N'Целостность и неснижаемый остаток', N'Плотность/формат, сухая упаковка, контроль минимума на складе', N'Решена на месте')
) AS v(CategoryName, CriterionTitle, CheckRule, DefaultRepairPlace)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.CategoryCriteria cc
    WHERE cc.CategoryName = v.CategoryName AND cc.CriterionTitle = v.CriterionTitle
);