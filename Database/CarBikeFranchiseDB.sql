/*
===============================================================================
  Car & Bike Reselling Franchise Management System
  Database Script: CarBikeFranchiseDB.sql
  Target RDBMS:    Microsoft SQL Server
===============================================================================
*/

IF DB_ID(N'CarBikeFranchiseDB') IS NULL
BEGIN
    CREATE DATABASE CarBikeFranchiseDB;
END
GO

USE CarBikeFranchiseDB;
GO

-- ============================================================================
-- 1. TABLES (IN DEPENDENCY ORDER)
-- ============================================================================

IF OBJECT_ID(N'dbo.Franchises', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Franchises
    (
        FranchiseId   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name          NVARCHAR(120)     NOT NULL,
        City          NVARCHAR(80)      NOT NULL,
        Address       NVARCHAR(250)     NOT NULL,
        Phone         NVARCHAR(25)      NOT NULL,
        LicenseNo     NVARCHAR(60)      NOT NULL UNIQUE,
        CommissionPct DECIMAL(5,2)      NOT NULL DEFAULT (5.00) CHECK (CommissionPct BETWEEN 0.00 AND 100.00),
        IsActive      BIT               NOT NULL DEFAULT (1),
        CreatedAt     DATETIME2         NOT NULL DEFAULT (SYSDATETIME())
    );
END
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        FullName            NVARCHAR(120)     NOT NULL,
        Email               NVARCHAR(150)     NOT NULL UNIQUE,
        PasswordHash        NVARCHAR(256)     NOT NULL,
        Phone               NVARCHAR(25)      NULL,
        Role                NVARCHAR(20)      NOT NULL CHECK (Role IN (N'SuperAdmin', N'Admin', N'Customer')),
        FranchiseId         INT               NULL FOREIGN KEY REFERENCES dbo.Franchises(FranchiseId),
        FailedLoginAttempts INT               NOT NULL DEFAULT (0),
        LockoutEnd          DATETIME2         NULL,
        IsActive            BIT               NOT NULL DEFAULT (1),
        CreatedAt           DATETIME2         NOT NULL DEFAULT (SYSDATETIME()),
        CONSTRAINT CK_Users_AdminFranchise CHECK (Role <> N'Admin' OR FranchiseId IS NOT NULL)
    );
END
GO

IF OBJECT_ID(N'dbo.Brands', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Brands
    (
        BrandId     INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        BrandName   NVARCHAR(80)      NOT NULL,
        VehicleType NVARCHAR(10)      NOT NULL CHECK (VehicleType IN (N'Car', N'Bike')),
        CONSTRAINT UQ_Brands_Name_Type UNIQUE (BrandName, VehicleType)
    );
END
GO

IF OBJECT_ID(N'dbo.Vehicles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehicles
    (
        VehicleId       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        FranchiseId     INT               NOT NULL FOREIGN KEY REFERENCES dbo.Franchises(FranchiseId),
        BrandId         INT               NOT NULL FOREIGN KEY REFERENCES dbo.Brands(BrandId),
        VehicleType     NVARCHAR(10)      NOT NULL CHECK (VehicleType IN (N'Car', N'Bike')),
        Model           NVARCHAR(100)     NOT NULL,
        ManufactureYear INT               NOT NULL CHECK (ManufactureYear BETWEEN 1980 AND 2100),
        Price           DECIMAL(18,2)     NOT NULL CHECK (Price > 0),
        Mileage         INT               NOT NULL CHECK (Mileage >= 0),
        FuelType        NVARCHAR(30)      NOT NULL CHECK (FuelType IN (N'Petrol', N'Diesel', N'Electric', N'Hybrid', N'CNG', N'Octane')),
        Transmission    NVARCHAR(30)      NOT NULL CHECK (Transmission IN (N'Manual', N'Automatic', N'CVT', N'Semi-Automatic')),
        Color           NVARCHAR(40)      NOT NULL,
        Condition       NVARCHAR(30)      NOT NULL CHECK (Condition IN (N'New', N'Like New', N'Good', N'Fair', N'Used')),
        RegistrationNo  NVARCHAR(40)      NOT NULL UNIQUE,
        Description     NVARCHAR(1000)    NULL,
        ImageUrl        NVARCHAR(500)     NULL,
        Status          NVARCHAR(20)      NOT NULL DEFAULT (N'Available') CHECK (Status IN (N'Available', N'Reserved', N'Sold')),
        IsActive        BIT               NOT NULL DEFAULT (1),
        CreatedAt       DATETIME2         NOT NULL DEFAULT (SYSDATETIME())
    );
END
GO

IF OBJECT_ID(N'dbo.Carts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Carts
    (
        CartId     INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CustomerId INT               NOT NULL UNIQUE FOREIGN KEY REFERENCES dbo.Users(UserId),
        CreatedAt  DATETIME2         NOT NULL DEFAULT (SYSDATETIME())
    );
END
GO

IF OBJECT_ID(N'dbo.CartItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CartItems
    (
        CartItemId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CartId     INT               NOT NULL FOREIGN KEY REFERENCES dbo.Carts(CartId) ON DELETE CASCADE,
        VehicleId  INT               NOT NULL FOREIGN KEY REFERENCES dbo.Vehicles(VehicleId),
        AddedAt    DATETIME2         NOT NULL DEFAULT (SYSDATETIME()),
        CONSTRAINT UQ_CartItems_Cart_Vehicle UNIQUE (CartId, VehicleId)
    );
END
GO

IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders
    (
        OrderId         INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CustomerId      INT               NOT NULL FOREIGN KEY REFERENCES dbo.Users(UserId),
        FranchiseId     INT               NOT NULL FOREIGN KEY REFERENCES dbo.Franchises(FranchiseId),
        OrderDate       DATETIME2         NOT NULL DEFAULT (SYSDATETIME()),
        TotalAmount     DECIMAL(18,2)     NOT NULL CHECK (TotalAmount >= 0),
        Status          NVARCHAR(25)      NOT NULL DEFAULT (N'Pending') CHECK (Status IN (N'Pending', N'Confirmed', N'Delivered', N'Cancelled')),
        ShippingAddress NVARCHAR(300)     NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderItems
    (
        OrderItemId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        OrderId     INT               NOT NULL FOREIGN KEY REFERENCES dbo.Orders(OrderId),
        VehicleId   INT               NOT NULL FOREIGN KEY REFERENCES dbo.Vehicles(VehicleId),
        UnitPrice   DECIMAL(18,2)     NOT NULL CHECK (UnitPrice > 0)
    );
END
GO

IF OBJECT_ID(N'dbo.Payments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Payments
    (
        PaymentId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        OrderId   INT               NOT NULL UNIQUE FOREIGN KEY REFERENCES dbo.Orders(OrderId),
        Method    NVARCHAR(30)      NOT NULL CHECK (Method IN (N'COD', N'BankTransfer', N'Card', N'bKash', N'Nagad')),
        Amount    DECIMAL(18,2)     NOT NULL CHECK (Amount > 0),
        Status    NVARCHAR(20)      NOT NULL DEFAULT (N'Pending') CHECK (Status IN (N'Pending', N'Paid', N'Failed', N'Refunded')),
        PaidAt    DATETIME2         NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Reviews', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Reviews
    (
        ReviewId   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        VehicleId  INT               NOT NULL FOREIGN KEY REFERENCES dbo.Vehicles(VehicleId),
        CustomerId INT               NOT NULL FOREIGN KEY REFERENCES dbo.Users(UserId),
        Rating     TINYINT           NOT NULL CHECK (Rating BETWEEN 1 AND 5),
        Comment    NVARCHAR(500)     NULL,
        AdminReply NVARCHAR(500)     NULL,
        IsVisible  BIT               NOT NULL DEFAULT (1),
        CreatedAt  DATETIME2         NOT NULL DEFAULT (SYSDATETIME()),
        CONSTRAINT UQ_Reviews_Vehicle_Customer UNIQUE (VehicleId, CustomerId)
    );
END
GO

-- ============================================================================
-- 2. INDEXES
-- ============================================================================

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Vehicles_Filter' AND object_id = OBJECT_ID(N'dbo.Vehicles'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Vehicles_Filter
        ON dbo.Vehicles (Status, IsActive, VehicleType, FranchiseId, BrandId, Price)
        INCLUDE (Model, ManufactureYear, Mileage, FuelType, Transmission, Condition);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Orders_Report' AND object_id = OBJECT_ID(N'dbo.Orders'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Orders_Report
        ON dbo.Orders (FranchiseId, OrderDate, Status)
        INCLUDE (CustomerId, TotalAmount);
END
GO

-- ============================================================================
-- 3. TRANSACTIONAL CHECKOUT STORED PROCEDURE
-- ============================================================================

CREATE OR ALTER PROCEDURE dbo.sp_Checkout
    @CustomerId  INT,
    @FranchiseId INT,
    @Address     NVARCHAR(300),
    @Method      NVARCHAR(30),
    @OrderId     INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @CartId INT = (SELECT CartId FROM dbo.Carts WHERE CustomerId = @CustomerId);
        IF @CartId IS NULL
            THROW 50002, 'Cart is empty.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.CartItems ci
            JOIN dbo.Vehicles v WITH (UPDLOCK, HOLDLOCK) ON v.VehicleId = ci.VehicleId
            WHERE ci.CartId = @CartId
              AND v.FranchiseId = @FranchiseId
              AND (v.Status <> N'Available' OR v.IsActive = 0)
        )
            THROW 50001, 'One or more vehicles are no longer available.', 1;

        DECLARE @Total DECIMAL(18,2) = (
            SELECT ISNULL(SUM(v.Price), 0)
            FROM dbo.CartItems ci
            JOIN dbo.Vehicles v ON v.VehicleId = ci.VehicleId
            WHERE ci.CartId = @CartId AND v.FranchiseId = @FranchiseId
        );

        IF @Total <= 0
            THROW 50002, 'Cart has no items for this franchise.', 1;

        INSERT INTO dbo.Orders (CustomerId, FranchiseId, TotalAmount, Status, ShippingAddress)
        VALUES (@CustomerId, @FranchiseId, @Total, N'Pending', @Address);

        SET @OrderId = SCOPE_IDENTITY();

        INSERT INTO dbo.OrderItems (OrderId, VehicleId, UnitPrice)
        SELECT @OrderId, v.VehicleId, v.Price
        FROM dbo.CartItems ci
        JOIN dbo.Vehicles v ON v.VehicleId = ci.VehicleId
        WHERE ci.CartId = @CartId AND v.FranchiseId = @FranchiseId;

        DECLARE @PayStatus NVARCHAR(20) = CASE WHEN @Method = N'COD' THEN N'Pending' ELSE N'Paid' END;
        DECLARE @PaidAt DATETIME2 = CASE WHEN @Method = N'COD' THEN NULL ELSE SYSDATETIME() END;

        INSERT INTO dbo.Payments (OrderId, Method, Amount, Status, PaidAt)
        VALUES (@OrderId, @Method, @Total, @PayStatus, @PaidAt);

        UPDATE v
        SET v.Status = N'Sold'
        FROM dbo.Vehicles v
        JOIN dbo.OrderItems oi ON oi.VehicleId = v.VehicleId
        WHERE oi.OrderId = @OrderId;

        DELETE ci
        FROM dbo.CartItems ci
        JOIN dbo.Vehicles v ON v.VehicleId = ci.VehicleId
        WHERE ci.CartId = @CartId AND v.FranchiseId = @FranchiseId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- ============================================================================
-- 4. BANGLADESHI DEMO DATA (Franchises, Brands, Vehicles)
-- Note: Demo user accounts (with salted PBKDF2-SHA256 hashes), sample orders,
--       payments, and reviews are seeded by Helpers/DatabaseSeeder.cs on startup.
-- ============================================================================

IF NOT EXISTS (SELECT 1 FROM dbo.Franchises WHERE LicenseNo = N'BRTA-DHK-2024-01')
BEGIN
    INSERT INTO dbo.Franchises (Name, City, Address, Phone, LicenseNo, CommissionPct, IsActive)
    VALUES
        (N'AutoHub Dhaka',      N'Dhaka',      N'House 42, Road 11, Gulshan-2, Dhaka 1212', N'01711-223344', N'BRTA-DHK-2024-01', 5.00, 1),
        (N'AutoHub Chattogram', N'Chattogram', N'105 CDA Avenue, GEC Circle, Chattogram',   N'01811-334455', N'BRTA-CTG-2024-02', 6.00, 1),
        (N'AutoHub Sylhet',     N'Sylhet',     N'28 Zindabazar Point, Sylhet 3100',         N'01911-445566', N'BRTA-SYL-2024-03', 5.50, 1);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Brands WHERE BrandName = N'Toyota' AND VehicleType = N'Car')
    INSERT INTO dbo.Brands (BrandName, VehicleType) VALUES (N'Toyota', N'Car');
IF NOT EXISTS (SELECT 1 FROM dbo.Brands WHERE BrandName = N'Honda' AND VehicleType = N'Car')
    INSERT INTO dbo.Brands (BrandName, VehicleType) VALUES (N'Honda', N'Car');
IF NOT EXISTS (SELECT 1 FROM dbo.Brands WHERE BrandName = N'Nissan' AND VehicleType = N'Car')
    INSERT INTO dbo.Brands (BrandName, VehicleType) VALUES (N'Nissan', N'Car');
IF NOT EXISTS (SELECT 1 FROM dbo.Brands WHERE BrandName = N'Mitsubishi' AND VehicleType = N'Car')
    INSERT INTO dbo.Brands (BrandName, VehicleType) VALUES (N'Mitsubishi', N'Car');
IF NOT EXISTS (SELECT 1 FROM dbo.Brands WHERE BrandName = N'Yamaha' AND VehicleType = N'Bike')
    INSERT INTO dbo.Brands (BrandName, VehicleType) VALUES (N'Yamaha', N'Bike');
IF NOT EXISTS (SELECT 1 FROM dbo.Brands WHERE BrandName = N'Suzuki' AND VehicleType = N'Bike')
    INSERT INTO dbo.Brands (BrandName, VehicleType) VALUES (N'Suzuki', N'Bike');
IF NOT EXISTS (SELECT 1 FROM dbo.Brands WHERE BrandName = N'Bajaj' AND VehicleType = N'Bike')
    INSERT INTO dbo.Brands (BrandName, VehicleType) VALUES (N'Bajaj', N'Bike');
IF NOT EXISTS (SELECT 1 FROM dbo.Brands WHERE BrandName = N'TVS' AND VehicleType = N'Bike')
    INSERT INTO dbo.Brands (BrandName, VehicleType) VALUES (N'TVS', N'Bike');
GO

DECLARE @F1 INT = (SELECT TOP 1 FranchiseId FROM dbo.Franchises WHERE LicenseNo = N'BRTA-DHK-2024-01');
DECLARE @F2 INT = (SELECT TOP 1 FranchiseId FROM dbo.Franchises WHERE LicenseNo = N'BRTA-CTG-2024-02');
DECLARE @F3 INT = (SELECT TOP 1 FranchiseId FROM dbo.Franchises WHERE LicenseNo = N'BRTA-SYL-2024-03');

DECLARE @ToyotaId INT = (SELECT TOP 1 BrandId FROM dbo.Brands WHERE BrandName = N'Toyota' AND VehicleType = N'Car');
DECLARE @HondaId  INT = (SELECT TOP 1 BrandId FROM dbo.Brands WHERE BrandName = N'Honda'  AND VehicleType = N'Car');
DECLARE @NissanId INT = (SELECT TOP 1 BrandId FROM dbo.Brands WHERE BrandName = N'Nissan' AND VehicleType = N'Car');
DECLARE @YamahaId INT = (SELECT TOP 1 BrandId FROM dbo.Brands WHERE BrandName = N'Yamaha' AND VehicleType = N'Bike');
DECLARE @SuzukiId INT = (SELECT TOP 1 BrandId FROM dbo.Brands WHERE BrandName = N'Suzuki' AND VehicleType = N'Bike');
DECLARE @BajajId  INT = (SELECT TOP 1 BrandId FROM dbo.Brands WHERE BrandName = N'Bajaj'  AND VehicleType = N'Bike');
DECLARE @TvsId    INT = (SELECT TOP 1 BrandId FROM dbo.Brands WHERE BrandName = N'TVS'    AND VehicleType = N'Bike');

IF @F1 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Vehicles WHERE RegistrationNo = N'DHAKA-METRO-GA-11-4521')
BEGIN
    INSERT INTO dbo.Vehicles
        (FranchiseId, BrandId, VehicleType, Model, ManufactureYear, Price, Mileage, FuelType, Transmission, Color, Condition, RegistrationNo, Description, Status, IsActive)
    VALUES
        (@F1, @ToyotaId, N'Car',  N'Corolla Axio',      2018, 1850000.00, 52000, N'Octane', N'Automatic', N'Pearl White', N'Good',     N'DHAKA-METRO-GA-11-4521',
         N'Dhaka Metro registered family sedan, first party smart card, fresh AC.', N'Available', 1),
        (@F1, @ToyotaId, N'Car',  N'Premio F-EX',       2019, 3150000.00, 38000, N'Octane', N'Automatic', N'Wine Red',    N'Like New', N'DHAKA-METRO-GA-14-7788',
         N'Push start, wooden interior, updated fitness and tax token.', N'Available', 1),
        (@F1, @YamahaId, N'Bike', N'R15 V4',            2022,  465000.00, 11000, N'Petrol', N'Manual',    N'Racing Blue', N'Like New', N'DHAKA-METRO-LA-22-8890',
         N'Single-owner sports bike with dual-channel ABS and Mirpur BRTA papers.', N'Available', 1),
        (@F1, @BajajId,  N'Bike', N'Pulsar N160',       2023,  235000.00,  7500, N'Petrol', N'Manual',    N'Black',       N'Like New', N'DHAKA-METRO-LA-25-1199',
         N'Fresh commuter bike, 45+ kmpl mileage, digital smart card.', N'Available', 1);
END

IF @F2 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Vehicles WHERE RegistrationNo = N'CHATTO-METRO-GA-15-3012')
BEGIN
    INSERT INTO dbo.Vehicles
        (FranchiseId, BrandId, VehicleType, Model, ManufactureYear, Price, Mileage, FuelType, Transmission, Color, Condition, RegistrationNo, Description, Status, IsActive)
    VALUES
        (@F2, @HondaId,  N'Car',  N'Vezel Hybrid',      2019, 3200000.00, 41000, N'Hybrid', N'Automatic', N'Black',       N'Like New', N'CHATTO-METRO-GA-15-3012',
         N'Fuel-efficient crossover SUV, auction grade 4.5, Chattogram BRTA.', N'Available', 1),
        (@F2, @SuzukiId, N'Bike', N'Gixxer SF 155',     2021,  275000.00, 16500, N'Petrol', N'Manual',    N'Silver',      N'Good',     N'CHATTO-METRO-LA-12-4433',
         N'Smooth sports commuter, updated tax token and smart card.', N'Available', 1);
END

IF @F3 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Vehicles WHERE RegistrationNo = N'SYLHET-METRO-GA-11-9021')
BEGIN
    INSERT INTO dbo.Vehicles
        (FranchiseId, BrandId, VehicleType, Model, ManufactureYear, Price, Mileage, FuelType, Transmission, Color, Condition, RegistrationNo, Description, Status, IsActive)
    VALUES
        (@F3, @NissanId, N'Car',  N'X-Trail Hybrid',    2018, 3450000.00, 47000, N'Hybrid', N'CVT',       N'Silver',      N'Good',     N'SYLHET-METRO-GA-11-9021',
         N'7-seater SUV ideal for highway and Sylhet hill routes.', N'Available', 1),
        (@F3, @TvsId,    N'Bike', N'Apache RTR 160 4V', 2022,  195000.00, 13000, N'Petrol', N'Manual',    N'Matte Blue',  N'Good',     N'SYLHET-METRO-LA-14-5520',
         N'Well-serviced bike, single owner, all documents up to date.', N'Available', 1);
END
GO
