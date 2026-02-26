-- ============================================================
-- CompanyPOS Database Setup Script
-- Version: 1.0
-- Description: Creates and populates the CompanyPOS database
-- ============================================================

SET NOCOUNT ON;
GO

-- ============================================================
-- Step 1: Create Database (if it doesn't exist)
-- ============================================================
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'CompanyPOS')
BEGIN
    CREATE DATABASE CompanyPOS;
    PRINT 'Database ''CompanyPOS'' created.';
END
ELSE
    PRINT 'Database ''CompanyPOS'' already exists.';
GO

USE CompanyPOS;
GO

-- ============================================================
-- Step 2: Drop existing objects (optional – comment out if not wanted)
--    WARNING: This will DELETE ALL DATA!
--    For production, use ALTER/UPDATE instead of drop.
--    Here we drop only if they exist to allow clean re‑creation.
-- ============================================================
/*
-- Uncomment the following block only if you want to reset everything.
IF OBJECT_ID('OrderDetails', 'U') IS NOT NULL DROP TABLE OrderDetails;
IF OBJECT_ID('Orders', 'U') IS NOT NULL DROP TABLE Orders;
IF OBJECT_ID('Customers', 'U') IS NOT NULL DROP TABLE Customers;
IF OBJECT_ID('Users', 'U') IS NOT NULL DROP TABLE Users;
IF OBJECT_ID('Products', 'U') IS NOT NULL DROP TABLE Products;
IF OBJECT_ID('Categories', 'U') IS NOT NULL DROP TABLE Categories;
PRINT 'Existing tables dropped.';
GO
*/

-- ============================================================
-- Step 3: Create Tables with IF NOT EXISTS
-- ============================================================

-- Categories
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'Categories') AND type in (N'U'))
BEGIN
    CREATE TABLE Categories (
        CategoryID INT PRIMARY KEY IDENTITY(1,1),
        CategoryName NVARCHAR(50) NOT NULL,
        Description NVARCHAR(200),
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
    );
    PRINT 'Table ''Categories'' created.';
END
ELSE
    PRINT 'Table ''Categories'' already exists.';

-- Products
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'Products') AND type in (N'U'))
BEGIN
    CREATE TABLE Products (
        ProductID INT PRIMARY KEY IDENTITY(1,1),
        ProductCode NVARCHAR(20) NOT NULL,
        ProductName NVARCHAR(100) NOT NULL,
        CategoryID INT NULL,
        UnitPrice DECIMAL(10,2) NOT NULL,
        CostPrice DECIMAL(10,2) NULL,
        StockQuantity INT NOT NULL DEFAULT 0,
        ReorderLevel INT NOT NULL DEFAULT 10,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedDate DATETIME NULL,
        CONSTRAINT UQ_Products_ProductCode UNIQUE (ProductCode),
        CONSTRAINT FK_Products_Category FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
    );
    PRINT 'Table ''Products'' created.';
END
ELSE
    PRINT 'Table ''Products'' already exists.';

-- Users
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'Users') AND type in (N'U'))
BEGIN
    CREATE TABLE Users (
        UserID INT PRIMARY KEY IDENTITY(1,1),
        Username NVARCHAR(50) NOT NULL,
        PasswordHash NVARCHAR(256) NOT NULL,
        FullName NVARCHAR(100) NOT NULL,
        Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Manager', 'Cashier')),
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT UQ_Users_Username UNIQUE (Username)
    );
    PRINT 'Table ''Users'' created.';
END
ELSE
    PRINT 'Table ''Users'' already exists.';

-- Customers
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'Customers') AND type in (N'U'))
BEGIN
    CREATE TABLE Customers (
        CustomerID INT PRIMARY KEY IDENTITY(1,1),
        CustomerCode NVARCHAR(20) NULL,
        FullName NVARCHAR(100) NOT NULL,
        Phone NVARCHAR(15) NULL,
        Email NVARCHAR(100) NULL,
        Address NVARCHAR(200) NULL,
        LoyaltyPoints INT NOT NULL DEFAULT 0,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT UQ_Customers_CustomerCode UNIQUE (CustomerCode)
    );
    PRINT 'Table ''Customers'' created.';
END
ELSE
    PRINT 'Table ''Customers'' already exists.';

-- Orders
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'Orders') AND type in (N'U'))
BEGIN
    CREATE TABLE Orders (
        OrderID INT PRIMARY KEY IDENTITY(1,1),
        OrderNumber NVARCHAR(20) NOT NULL,
        OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
        CustomerID INT NULL,
        UserID INT NULL,
        SubTotal DECIMAL(10,2) NOT NULL,
        Tax DECIMAL(10,2) NULL,
        Discount DECIMAL(10,2) NOT NULL DEFAULT 0,
        TotalAmount DECIMAL(10,2) NOT NULL,
        PaymentMethod NVARCHAR(20) NULL CHECK (PaymentMethod IN ('Cash', 'Credit Card', 'Debit Card', 'Mobile Payment')),
        PaymentStatus NVARCHAR(20) NOT NULL DEFAULT 'Paid',
        OrderStatus NVARCHAR(20) NOT NULL DEFAULT 'Completed',
        CONSTRAINT UQ_Orders_OrderNumber UNIQUE (OrderNumber),
        CONSTRAINT FK_Orders_Customer FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
        CONSTRAINT FK_Orders_User FOREIGN KEY (UserID) REFERENCES Users(UserID)
    );
    PRINT 'Table ''Orders'' created.';
END
ELSE
    PRINT 'Table ''Orders'' already exists.';

-- OrderDetails
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'OrderDetails') AND type in (N'U'))
BEGIN
    CREATE TABLE OrderDetails (
        OrderDetailID INT PRIMARY KEY IDENTITY(1,1),
        OrderID INT NOT NULL,
        ProductID INT NOT NULL,
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(10,2) NOT NULL,
        Discount DECIMAL(10,2) NOT NULL DEFAULT 0,
        LineTotal DECIMAL(10,2) NOT NULL,
        CONSTRAINT FK_OrderDetails_Order FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
        CONSTRAINT FK_OrderDetails_Product FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
    );
    PRINT 'Table ''OrderDetails'' created.';
END
ELSE
    PRINT 'Table ''OrderDetails'' already exists.';

-- ============================================================
-- Step 4: Create Indexes for Performance
-- ============================================================
PRINT 'Creating indexes...';

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_CategoryID' AND object_id = OBJECT_ID('Products'))
    CREATE INDEX IX_Products_CategoryID ON Products(CategoryID);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_ProductCode' AND object_id = OBJECT_ID('Products'))
    CREATE INDEX IX_Products_ProductCode ON Products(ProductCode);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Orders_OrderDate' AND object_id = OBJECT_ID('Orders'))
    CREATE INDEX IX_Orders_OrderDate ON Orders(OrderDate);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Orders_CustomerID' AND object_id = OBJECT_ID('Orders'))
    CREATE INDEX IX_Orders_CustomerID ON Orders(CustomerID);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Orders_UserID' AND object_id = OBJECT_ID('Orders'))
    CREATE INDEX IX_Orders_UserID ON Orders(UserID);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_OrderDetails_OrderID' AND object_id = OBJECT_ID('OrderDetails'))
    CREATE INDEX IX_OrderDetails_OrderID ON OrderDetails(OrderID);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_OrderDetails_ProductID' AND object_id = OBJECT_ID('OrderDetails'))
    CREATE INDEX IX_OrderDetails_ProductID ON OrderDetails(ProductID);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Customers_FullName' AND object_id = OBJECT_ID('Customers'))
    CREATE INDEX IX_Customers_FullName ON Customers(FullName);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Users_Username' AND object_id = OBJECT_ID('Users'))
    CREATE INDEX IX_Users_Username ON Users(Username);

PRINT 'Indexes created (if missing).';

-- ============================================================
-- Step 5: Seed Initial Data (idempotent using MERGE)
-- ============================================================
PRINT 'Seeding initial data...';

-- Categories
MERGE INTO Categories AS target
USING (VALUES 
    ('Beverages', 'Drinks and refreshments'),
    ('Food', 'Food items'),
    ('Electronics', 'Electronic gadgets')
) AS source (CategoryName, Description)
ON target.CategoryName = source.CategoryName
WHEN NOT MATCHED THEN
    INSERT (CategoryName, Description) VALUES (source.CategoryName, source.Description);

-- Users (passwords are plaintext for demo only – use hashing in production!)
MERGE INTO Users AS target
USING (VALUES 
    ('admin', 'admin123', 'System Admin', 'Admin'),
    ('cashier1', 'pass123', 'John Doe', 'Cashier')
) AS source (Username, PasswordHash, FullName, Role)
ON target.Username = source.Username
WHEN NOT MATCHED THEN
    INSERT (Username, PasswordHash, FullName, Role) VALUES (source.Username, source.PasswordHash, source.FullName, source.Role);

-- Products
MERGE INTO Products AS target
USING (VALUES 
    ('BEV001', 'Coca Cola', (SELECT CategoryID FROM Categories WHERE CategoryName = 'Beverages'), 1.50, 0.80, 100, 10),
    ('BEV002', 'Mineral Water', (SELECT CategoryID FROM Categories WHERE CategoryName = 'Beverages'), 1.00, 0.50, 200, 20),
    ('FOOD001', 'Sandwich', (SELECT CategoryID FROM Categories WHERE CategoryName = 'Food'), 5.99, 3.50, 50, 5)
) AS source (ProductCode, ProductName, CategoryID, UnitPrice, CostPrice, StockQuantity, ReorderLevel)
ON target.ProductCode = source.ProductCode
WHEN NOT MATCHED THEN
    INSERT (ProductCode, ProductName, CategoryID, UnitPrice, CostPrice, StockQuantity, ReorderLevel)
    VALUES (source.ProductCode, source.ProductName, source.CategoryID, source.UnitPrice, source.CostPrice, source.StockQuantity, source.ReorderLevel);

PRINT 'Seeding completed.';

-- ============================================================
-- Step 6: Verify the setup
-- ============================================================
SELECT 'Categories' AS TableName, COUNT(*) AS Rows FROM Categories
UNION ALL
SELECT 'Products', COUNT(*) FROM Products
UNION ALL
SELECT 'Users', COUNT(*) FROM Users
UNION ALL
SELECT 'Customers', COUNT(*) FROM Customers
UNION ALL
SELECT 'Orders', COUNT(*) FROM Orders
UNION ALL
SELECT 'OrderDetails', COUNT(*) FROM OrderDetails;

PRINT 'CompanyPOS database setup complete.';
GO