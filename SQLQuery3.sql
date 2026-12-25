USE [AllarantoTestDb];
GO

IF OBJECT_ID(N'dbo.CategoryCriteria', N'U') IS NULL
CREATE TABLE dbo.CategoryCriteria
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(64) NOT NULL,
    SubcategoryCode NVARCHAR(32) NOT NULL,
    CriterionText NVARCHAR(300) NOT NULL
);

IF OBJECT_ID(N'dbo.SubcategoryItems', N'U') IS NULL
CREATE TABLE dbo.SubcategoryItems
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(64) NOT NULL,
    SubcategoryCode NVARCHAR(32) NOT NULL,
    Title NVARCHAR(160) NOT NULL,
    FormatSize NVARCHAR(64) NOT NULL DEFAULT N'',
    PackSpec NVARCHAR(100) NOT NULL DEFAULT N'',
    Unit NVARCHAR(32) NOT NULL DEFAULT N'шт.'
);
GO

-- Пример вида в подкатегории Бумага (PAP): "Снежана", А4, 50 лист, шт.
IF NOT EXISTS (SELECT 1 FROM dbo.SubcategoryItems WHERE SubcategoryCode = N'PAP' AND Title = N'Снежана')
INSERT INTO dbo.SubcategoryItems (CategoryName, SubcategoryCode, Title, FormatSize, PackSpec, Unit)
VALUES (N'Канцтовары', N'PAP', N'Снежана', N'А4', N'50 лист', N'шт.');