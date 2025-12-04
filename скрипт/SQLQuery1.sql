-- ============================================
-- 1. СОЗДАНИЕ ТАБЛИЦ
-- ============================================

-- Таблица товаров
CREATE TABLE Products (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ArticleNumber NVARCHAR(50) NOT NULL UNIQUE,
    Name NVARCHAR(200) NOT NULL,
    Unit NVARCHAR(50) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    Supplier NVARCHAR(100) NOT NULL,
    Manufacturer NVARCHAR(100) NOT NULL,
    Category NVARCHAR(100) NOT NULL,
    Discount DECIMAL(5,2) NOT NULL DEFAULT 0,
    Quantity INT NOT NULL DEFAULT 0,
    Description NVARCHAR(MAX),
    Photo NVARCHAR(500)
);
GO

-- Таблица пунктов выдачи
CREATE TABLE PickupPoints (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Address NVARCHAR(500) NOT NULL
);
GO

-- Таблица заказов
CREATE TABLE Orders (
    Id INT PRIMARY KEY IDENTITY(1,1),
    OrderNumber INT NOT NULL,
    OrderDate DATE NOT NULL,
    DeliveryDate DATE,
    PickupPointId INT NOT NULL,
    ClientName NVARCHAR(200) NOT NULL,
    PickupCode NVARCHAR(50),
    Status NVARCHAR(50) NOT NULL,
    FOREIGN KEY (PickupPointId) REFERENCES PickupPoints(Id)
);
GO

-- Таблица деталей заказов (СВЯЗЬ через ProductId)
CREATE TABLE OrderDetails (
    Id INT PRIMARY KEY IDENTITY(1,1),
    OrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    FOREIGN KEY (OrderId) REFERENCES Orders(Id) ON DELETE CASCADE,
    FOREIGN KEY (ProductId) REFERENCES Products(Id)
);
GO

-- Таблица пользователей
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Role NVARCHAR(50) NOT NULL,
    FullName NVARCHAR(200) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL
);
GO

