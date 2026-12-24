USE master;
GO
IF DB_ID('StockBookLab') IS NULL
    CREATE DATABASE StockBookLab;
GO
USE StockBookLab;
GO
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(30) NOT NULL UNIQUE,
        Salt BINARY(16) NOT NULL,
        PasswordHash BINARY(32) NOT NULL
    );
END;
GO
IF OBJECT_ID('dbo.Products', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products (
        ProductId INT IDENTITY(1,1) PRIMARY KEY,
        ProductName NVARCHAR(60) NOT NULL,
        Category NVARCHAR(40) NOT NULL,
        Price DECIMAL(10,2) NOT NULL CHECK (Price > 0),
        Quantity INT NOT NULL CHECK (Quantity >= 0)
    );

    INSERT INTO dbo.Products (ProductName, Category, Price, Quantity)
    VALUES ('Notebook A5', 'Stationery', 120, 35),
           ('Gel Pen', 'Stationery', 25, 80),
           ('USB Cable', 'Electronics', 250, 18),
           ('Desk Lamp', 'Electronics', 950, 9),
           ('Water Bottle', 'Accessories', 380, 24);
END;
GO
