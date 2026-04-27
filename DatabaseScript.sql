-- Create Database 
CREATE DATABASE TestSCIProductDb;
GO
USE TestSCIProductDb;
GO

-- 1. Create Table
CREATE TABLE Products (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    Price DECIMAL(18,2) NOT NULL,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Store Procedures for CRUD operations
-- 2. Create Stored Procedure: INSERT
CREATE PROCEDURE sp_InsertProduct
    @Name NVARCHAR(100),
    @Description NVARCHAR(500),
    @Price DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO Products (Name, Description, Price, CreatedDate)
    VALUES (@Name, @Description, @Price, GETDATE());

    -- Return the newly generated Id
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewId;
END
GO

-- 3. Create Stored Procedure: READ ALL
CREATE PROCEDURE sp_GetProducts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Name, Description, Price, CreatedDate 
    FROM Products
    ORDER BY CreatedDate DESC;
END
GO

-- 4. Create Stored Procedure: READ BY ID
CREATE PROCEDURE sp_GetProductById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Name, Description, Price, CreatedDate 
    FROM Products 
    WHERE Id = @Id;
END
GO

-- 5. Create Stored Procedure: UPDATE
CREATE PROCEDURE sp_UpdateProduct
    @Id INT,
    @Name NVARCHAR(100),
    @Description NVARCHAR(500),
    @Price DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Products
    SET Name = @Name,
        Description = @Description,
        Price = @Price
    WHERE Id = @Id;
END
GO

-- 6. Create Stored Procedure: DELETE
CREATE PROCEDURE sp_DeleteProduct
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Products 
    WHERE Id = @Id;
END
GO