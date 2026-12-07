
-- ============================================================================
-- NovaStore - Relational Database Schema & Seed Script
-- SQL Server / T-SQL
-- Currency: Egyptian Pound (EGP)
-- Exchange Rate: 1 USD = 50 EGP
-- Free Shipping: Subtotal >= 1500 EGP
-- Standard Shipping: 15 EGP
-- ============================================================================

IF DB_ID(N'NovaStoreDB') IS NULL
BEGIN
    CREATE DATABASE NovaStoreDB;
END
GO

USE NovaStoreDB;
GO

-- ============================================================================
-- 1. CREATE TABLES ONLY IF THEY DO NOT ALREADY EXIST
-- Existing tables and data will NOT be deleted.
-- ============================================================================

-- 1.1 CATEGORY
IF OBJECT_ID(N'dbo.CATEGORY', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CATEGORY (
        CategoryId  INT IDENTITY(1,1) NOT NULL,
        Name        NVARCHAR(80) NOT NULL,
        Description NVARCHAR(300) NULL,
        CONSTRAINT PK_Category PRIMARY KEY CLUSTERED (CategoryId),
        CONSTRAINT UQ_Category_Name UNIQUE (Name)
    );
END
GO

-- 1.2 PRODUCT
IF OBJECT_ID(N'dbo.PRODUCT', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PRODUCT (
        ProductId   INT IDENTITY(1,1) NOT NULL,
        CategoryId  INT NOT NULL,
        Name        NVARCHAR(100) NOT NULL,
        Description NVARCHAR(MAX) NULL,
        Price       DECIMAL(12,2) NOT NULL,
        OldPrice    DECIMAL(12,2) NULL,
        ImageUrl    NVARCHAR(500) NULL,
        Stock       INT NOT NULL CONSTRAINT DF_Product_Stock DEFAULT (20),
        Featured    BIT NOT NULL CONSTRAINT DF_Product_Featured DEFAULT (0),
        Badge       NVARCHAR(40) NULL,
        Rating      DECIMAL(3,2) NOT NULL CONSTRAINT DF_Product_Rating DEFAULT (4.80),

        CONSTRAINT PK_Product PRIMARY KEY CLUSTERED (ProductId),
        CONSTRAINT FK_Product_Category FOREIGN KEY (CategoryId)
            REFERENCES dbo.CATEGORY (CategoryId),
        CONSTRAINT CK_Product_Price CHECK (Price >= 0),
        CONSTRAINT CK_Product_OldPrice CHECK (OldPrice IS NULL OR OldPrice >= 0),
        CONSTRAINT CK_Product_Stock CHECK (Stock >= 0),
        CONSTRAINT CK_Product_Rating CHECK (Rating >= 0 AND Rating <= 5)
    );
END
GO

-- 1.3 CUSTOMER
IF OBJECT_ID(N'dbo.CUSTOMER', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CUSTOMER (
        CustomerId   INT IDENTITY(1,1) NOT NULL,
        FullName     NVARCHAR(120) NOT NULL,
        Email        NVARCHAR(254) NOT NULL,
        Phone        NVARCHAR(30) NOT NULL,
        PasswordHash NVARCHAR(256) NULL,
        CreatedAt    DATETIME2 NOT NULL
            CONSTRAINT DF_Customer_CreatedAt DEFAULT (SYSUTCDATETIME()),

        CONSTRAINT PK_Customer PRIMARY KEY CLUSTERED (CustomerId),
        CONSTRAINT UQ_Customer_Email UNIQUE (Email)
    );
END
GO

-- 1.4 ORDERS
IF OBJECT_ID(N'dbo.ORDERS', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ORDERS (
        OrderId         VARCHAR(30) NOT NULL,
        CustomerId      INT NOT NULL,
        CreatedAt       DATETIME2 NOT NULL
            CONSTRAINT DF_Orders_CreatedAt DEFAULT (SYSUTCDATETIME()),
        ShippingAddress NVARCHAR(300) NOT NULL,
        City            NVARCHAR(100) NOT NULL,
        Notes           NVARCHAR(MAX) NULL,
        PaymentMethod   NVARCHAR(30) NOT NULL
            CONSTRAINT DF_Orders_PaymentMethod DEFAULT (N'Cash'),
        Subtotal        DECIMAL(12,2) NOT NULL,
        Shipping        DECIMAL(12,2) NOT NULL,
        Total           AS (Subtotal + Shipping) PERSISTED,
        Status          NVARCHAR(30) NOT NULL
            CONSTRAINT DF_Orders_Status DEFAULT (N'New'),

        CONSTRAINT PK_Orders PRIMARY KEY CLUSTERED (OrderId),
        CONSTRAINT FK_Orders_Customer FOREIGN KEY (CustomerId)
            REFERENCES dbo.CUSTOMER (CustomerId),
        CONSTRAINT CK_Orders_PaymentMethod
            CHECK (PaymentMethod IN (N'Cash', N'Card', N'Wallet')),
        CONSTRAINT CK_Orders_Subtotal CHECK (Subtotal >= 0),
        CONSTRAINT CK_Orders_Shipping CHECK (Shipping >= 0)
    );
END
GO

-- 1.5 ORDER_ITEM
IF OBJECT_ID(N'dbo.ORDER_ITEM', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ORDER_ITEM (
        OrderItemId         INT IDENTITY(1,1) NOT NULL,
        OrderId             VARCHAR(30) NOT NULL,
        ProductId           INT NULL,
        ProductNameSnapshot NVARCHAR(100) NOT NULL,
        UnitPriceSnapshot   DECIMAL(12,2) NOT NULL,
        ImageUrlSnapshot    NVARCHAR(500) NULL,
        Quantity            INT NOT NULL,

        CONSTRAINT PK_OrderItem PRIMARY KEY CLUSTERED (OrderItemId),
        CONSTRAINT FK_OrderItem_Orders FOREIGN KEY (OrderId)
            REFERENCES dbo.ORDERS (OrderId) ON DELETE CASCADE,
        CONSTRAINT FK_OrderItem_Product FOREIGN KEY (ProductId)
            REFERENCES dbo.PRODUCT (ProductId) ON DELETE SET NULL,
        CONSTRAINT CK_OrderItem_UnitPriceSnapshot
            CHECK (UnitPriceSnapshot >= 0),
        CONSTRAINT CK_OrderItem_Quantity CHECK (Quantity > 0)
    );
END
GO

-- ============================================================================
-- 2. INDEXES
-- ============================================================================

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Product_CategoryId'
      AND object_id = OBJECT_ID(N'dbo.PRODUCT')
)
    CREATE NONCLUSTERED INDEX IX_Product_CategoryId
    ON dbo.PRODUCT (CategoryId);

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Orders_CustomerId'
      AND object_id = OBJECT_ID(N'dbo.ORDERS')
)
    CREATE NONCLUSTERED INDEX IX_Orders_CustomerId
    ON dbo.ORDERS (CustomerId);

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_OrderItem_OrderId'
      AND object_id = OBJECT_ID(N'dbo.ORDER_ITEM')
)
    CREATE NONCLUSTERED INDEX IX_OrderItem_OrderId
    ON dbo.ORDER_ITEM (OrderId);

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_OrderItem_ProductId'
      AND object_id = OBJECT_ID(N'dbo.ORDER_ITEM')
)
    CREATE NONCLUSTERED INDEX IX_OrderItem_ProductId
    ON dbo.ORDER_ITEM (ProductId);
GO

-- ============================================================================
-- 3. SEED CATEGORIES
-- ============================================================================

INSERT INTO dbo.CATEGORY (Name, Description)
SELECT v.Name, v.Description
FROM (VALUES
    (N'Accessories', N'Minimalist watches, eyewear, and everyday personal accessories.'),
    (N'Audio', N'Wireless headphones, earbuds, and portable Bluetooth speakers.'),
    (N'Electronics', N'Cameras, smart wearables, and modern personal devices.'),
    (N'Fashion', N'Everyday sneakers, weekend bags, and functional carry essentials.'),
    (N'Home', N'Contemporary desk lighting and handcrafted ceramic coffee sets.')
) AS v(Name, Description)
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.CATEGORY c
    WHERE c.Name = v.Name
);
GO

-- ============================================================================
-- 4. PRODUCT PRICE CONVERSION AND SEED DATA
-- Original USD prices are converted using 1 USD = 50 EGP.
-- Existing products are converted only when their prices still match
-- the original values. This prevents repeated multiplication.
-- ============================================================================

DECLARE @ProductPrices TABLE (
    Name NVARCHAR(100),
    CategoryName NVARCHAR(80),
    OriginalPrice DECIMAL(12,2),
    OriginalOldPrice DECIMAL(12,2),
    NewPrice DECIMAL(12,2),
    NewOldPrice DECIMAL(12,2),
    Description NVARCHAR(MAX),
    ImageUrl NVARCHAR(500),
    Stock INT,
    Featured BIT,
    Badge NVARCHAR(40),
    Rating DECIMAL(3,2)
);

INSERT INTO @ProductPrices VALUES
(N'Studio Wireless Headphones', N'Audio', 189, 249, 9450, 12450,
 N'Immersive sound, premium comfort and a beautifully minimal design.',
 N'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=900&q=85', 20, 1, N'BEST SELLER', 4.90),

(N'Minimalist Wrist Watch', N'Accessories', 149, 199, 7450, 9950,
 N'A timeless statement for everyday moments.',
 N'https://images.unsplash.com/photo-1523275335684-37898b6baf30?auto=format&fit=crop&w=900&q=85', 20, 1, N'NEW', 4.80),

(N'Urban Everyday Sneakers', N'Fashion', 129, 169, 6450, 8450,
 N'Clean silhouettes, lasting comfort and effortless versatility.',
 N'https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=900&q=85', 20, 1, N'HOT', 4.90),

(N'Modern Desk Lamp', N'Home', 89, 119, 4450, 5950,
 N'Warm up your workspace with sculptural contemporary lighting.',
 N'https://images.unsplash.com/photo-1507473885765-e6ed057f782c?auto=format&fit=crop&w=900&q=85', 20, 0, NULL, 4.70),

(N'Classic Camera', N'Electronics', 429, 499, 21450, 24950,
 N'Capture the everyday in extraordinary detail.',
 N'https://images.unsplash.com/photo-1516035069371-29a1b244cc32?auto=format&fit=crop&w=900&q=85', 20, 1, N'POPULAR', 4.80),

(N'Leather Weekend Bag', N'Fashion', 219, 289, 10950, 14450,
 N'Refined utility for your next adventure.',
 N'https://images.unsplash.com/photo-1553062407-98eeb64c6a62?auto=format&fit=crop&w=900&q=85', 20, 0, NULL, 4.90),

(N'Smart Fitness Watch', N'Electronics', 199, 259, 9950, 12950,
 N'Stay connected and move with purpose.',
 N'https://images.unsplash.com/photo-1579586337278-3befd40fd17a?auto=format&fit=crop&w=900&q=85', 20, 0, N'NEW', 4.70),

(N'Premium Sunglasses', N'Accessories', 79, 109, 3950, 5450,
 N'Distinctive eyewear made for sunny days.',
 N'https://images.unsplash.com/photo-1511499767150-a48a237f0083?auto=format&fit=crop&w=900&q=85', 20, 0, NULL, 4.80),

(N'Portable Bluetooth Speaker', N'Audio', 119, 159, 5950, 7950,
 N'Bold audio in a compact, take-anywhere package.',
 N'https://images.unsplash.com/photo-1608043152269-423dbba4e7e1?auto=format&fit=crop&w=900&q=85', 20, 0, NULL, 4.60),

(N'Ceramic Coffee Set', N'Home', 59, 79, 2950, 3950,
 N'Elevate the small rituals of every morning.',
 N'https://images.unsplash.com/photo-1514228742587-6b1558fcca3d?auto=format&fit=crop&w=900&q=85', 20, 0, NULL, 4.90),

(N'Everyday Backpack', N'Fashion', 99, 139, 4950, 6950,
 N'An essential carry for your everyday essentials.',
 N'https://images.unsplash.com/photo-1548036328-c9fa89d128fa?auto=format&fit=crop&w=900&q=85', 20, 0, NULL, 4.70),

(N'Wireless Earbuds', N'Audio', 109, 149, 5450, 7450,
 N'Seamless listening with a pocket-sized design.',
 N'https://images.unsplash.com/photo-1606220588913-b3aacb4d2f46?auto=format&fit=crop&w=900&q=85', 20, 0, N'TRENDING', 4.80),

(N'Acoustic Studio Monitors', N'Audio', 279, 349, 13950, 17450,
 N'Balanced reference sound engineered for desktop studios and home listening.',
 N'https://images.unsplash.com/photo-1545454675-3531b543be5d?auto=format&fit=crop&w=900&q=85', 20, 0, N'PRO', 4.90),

(N'Noise-Cancelling Over-Ear Pro', N'Audio', 249, 299, 12450, 14950,
 N'Adaptive active noise cancellation with 40-hour battery life and plush ear cushions.',
 N'https://images.unsplash.com/photo-1546435770-a3e426bf472b?auto=format&fit=crop&w=900&q=85', 20, 0, N'NEW', 4.80),

(N'Chronograph Leather Watch', N'Accessories', 179, 229, 8950, 11450,
 N'Brushed stainless steel case paired with a supple vegetable-tanned leather strap.',
 N'https://images.unsplash.com/photo-1524592094714-0f0654e20314?auto=format&fit=crop&w=900&q=85', 20, 0, N'LIMITED', 4.90),

(N'Handcrafted Leather Cardholder', N'Accessories', 49, 69, 2450, 3450,
 N'Slim full-grain leather wallet built to carry your daily cards with zero bulk.',
 N'https://images.unsplash.com/photo-1627123424574-724758594e93?auto=format&fit=crop&w=900&q=85', 20, 0, N'ESSENTIAL', 4.70),

(N'Botanical Eau de Parfum', N'Accessories', 95, 120, 4750, 6000,
 N'Warm cedarwood, bergamot, and amber notes bottled in minimalist apothecary glass.',
 N'https://images.unsplash.com/photo-1585386959984-a4155224a1ad?auto=format&fit=crop&w=900&q=85', 20, 0, NULL, 4.80),

(N'Court Classic Low Sneakers', N'Fashion', 139, 179, 6950, 8950,
 N'Crisp everyday court sneakers crafted with cushioned insoles for all-day wear.',
 N'https://images.unsplash.com/photo-1549298916-b41d501d3772?auto=format&fit=crop&w=900&q=85', 20, 0, N'NEW', 4.80),

(N'Structured Leather Tote', N'Fashion', 239, 299, 11950, 14950,
 N'Spacious architectural tote with reinforced handles and interior laptop sleeve.',
 N'https://images.unsplash.com/photo-1584917865442-de89df76afd3?auto=format&fit=crop&w=900&q=85', 20, 0, N'BEST SELLER', 4.90),

(N'Nordic Lounge Chair', N'Home', 349, 429, 17450, 21450,
 N'Sculpted solid wood silhouette bringing calm Scandinavian warmth to any room.',
 N'https://images.unsplash.com/photo-1503602642458-232111445657?auto=format&fit=crop&w=900&q=85', 20, 0, N'DESIGN PICK', 4.90),

(N'Botanical Ceramic Planter', N'Home', 45, 65, 2250, 3250,
 N'Matte stoneware planter with drainage tray, ideal for desks and sunny shelves.',
 N'https://images.unsplash.com/photo-1485955900006-10f4d324d411?auto=format&fit=crop&w=900&q=85', 20, 0, NULL, 4.70),

(N'Amber Glass Soy Candle', N'Home', 34, 44, 1700, 2200,
 N'Hand-poured natural soy wax candle with subtle notes of sandalwood and vanilla.',
 N'https://images.unsplash.com/photo-1602874801007-bd458bb1b8b6?auto=format&fit=crop&w=900&q=85', 20, 0, N'COZY', 4.80),

(N'Wireless Mechanical Keyboard', N'Electronics', 159, 199, 7950, 9950,
 N'Tactile low-profile mechanical switches in a compact aluminum wireless frame.',
 N'https://images.unsplash.com/photo-1587829741301-dc798b83add3?auto=format&fit=crop&w=900&q=85', 20, 0, N'HOT', 4.90),

(N'UltraWide Studio Display', N'Electronics', 499, 599, 24950, 29950,
 N'Color-accurate 4K workspace monitor with single-cable USB-C connectivity.',
 N'https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?auto=format&fit=crop&w=900&q=85', 20, 0, N'PRO', 4.90);

-- Convert existing products only when their prices match the original values.
UPDATE p
SET
    p.Price = v.NewPrice,
    p.OldPrice = CASE
        WHEN p.OldPrice = v.OriginalOldPrice THEN v.NewOldPrice
        ELSE p.OldPrice
    END
FROM dbo.PRODUCT p
INNER JOIN @ProductPrices v ON p.Name = v.Name
WHERE p.Price = v.OriginalPrice
  AND (
      p.OldPrice = v.OriginalOldPrice
      OR p.OldPrice IS NULL
  );

-- Insert products that do not already exist.
INSERT INTO dbo.PRODUCT
    (CategoryId, Name, Description, Price, OldPrice, ImageUrl,
     Stock, Featured, Badge, Rating)
SELECT
    c.CategoryId,
    v.Name,
    v.Description,
    v.NewPrice,
    v.NewOldPrice,
    v.ImageUrl,
    v.Stock,
    v.Featured,
    v.Badge,
    v.Rating
FROM @ProductPrices v
INNER JOIN dbo.CATEGORY c ON c.Name = v.CategoryName
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.PRODUCT p
    WHERE p.Name = v.Name
);
GO

-- ============================================================================
-- 5. SAMPLE CUSTOMERS
-- ============================================================================

INSERT INTO dbo.CUSTOMER (FullName, Email, Phone, PasswordHash)
SELECT N'Omnia Abdel-Hamid', N'omnia.abdelhamid@example.com',
       N'01012345678', NULL
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.CUSTOMER
    WHERE Email = N'omnia.abdelhamid@example.com'
);

INSERT INTO dbo.CUSTOMER (FullName, Email, Phone, PasswordHash)
SELECT N'Ibrahim Aiman', N'ibrahim.aiman@example.com',
       N'01123456789', NULL
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.CUSTOMER
    WHERE Email = N'ibrahim.aiman@example.com'
);
GO

-- ============================================================================
-- 6. SAMPLE ORDERS
-- Shipping is free because both sample subtotals exceed 1500 EGP.
-- ============================================================================

INSERT INTO dbo.ORDERS
    (OrderId, CustomerId, ShippingAddress, City, Notes,
     PaymentMethod, Subtotal, Shipping, Status)
SELECT
    'ORD-2026-0001',
    c.CustomerId,
    N'14 El-Tahrir Street, Dokki',
    N'Giza',
    N'Deliver after 5 PM',
    N'Cash',
    9450.00,
    0.00,
    N'Processing'
FROM dbo.CUSTOMER c
WHERE c.Email = N'omnia.abdelhamid@example.com'
AND NOT EXISTS (
    SELECT 1 FROM dbo.ORDERS
    WHERE OrderId = 'ORD-2026-0001'
);

INSERT INTO dbo.ORDERS
    (OrderId, CustomerId, ShippingAddress, City, Notes,
     PaymentMethod, Subtotal, Shipping, Status)
SELECT
    'ORD-2026-0002',
    c.CustomerId,
    N'22 Abbas El-Akkad, Nasr City',
    N'Cairo',
    NULL,
    N'Card',
    21450.00,
    0.00,
    N'New'
FROM dbo.CUSTOMER c
WHERE c.Email = N'ibrahim.aiman@example.com'
AND NOT EXISTS (
    SELECT 1 FROM dbo.ORDERS
    WHERE OrderId = 'ORD-2026-0002'
);
GO

-- ============================================================================
-- 7. SAMPLE ORDER ITEMS
-- ============================================================================

INSERT INTO dbo.ORDER_ITEM
    (OrderId, ProductId, ProductNameSnapshot,
     UnitPriceSnapshot, ImageUrlSnapshot, Quantity)
SELECT
    'ORD-2026-0001',
    p.ProductId,
    p.Name,
    9450.00,
    p.ImageUrl,
    1
FROM dbo.PRODUCT p
WHERE p.Name = N'Studio Wireless Headphones'
AND EXISTS (
    SELECT 1 FROM dbo.ORDERS
    WHERE OrderId = 'ORD-2026-0001'
)
AND NOT EXISTS (
    SELECT 1 FROM dbo.ORDER_ITEM
    WHERE OrderId = 'ORD-2026-0001'
);

INSERT INTO dbo.ORDER_ITEM
    (OrderId, ProductId, ProductNameSnapshot,
     UnitPriceSnapshot, ImageUrlSnapshot, Quantity)
SELECT
    'ORD-2026-0002',
    p.ProductId,
    p.Name,
    21450.00,
    p.ImageUrl,
    1
FROM dbo.PRODUCT p
WHERE p.Name = N'Classic Camera'
AND EXISTS (
    SELECT 1 FROM dbo.ORDERS
    WHERE OrderId = 'ORD-2026-0002'
)
AND NOT EXISTS (
    SELECT 1 FROM dbo.ORDER_ITEM
    WHERE OrderId = 'ORD-2026-0002'
);
GO

-- ============================================================================
-- 8. UPDATE ONLY THE TWO KNOWN SAMPLE ORDERS IF THEY STILL HAVE OLD VALUES
-- Historical customer orders are not modified.
-- ============================================================================

UPDATE dbo.ORDERS
SET Subtotal = 9450.00,
    Shipping = 0.00
WHERE OrderId = 'ORD-2026-0001'
  AND Subtotal = 189.00
  AND Shipping = 15.00;

UPDATE dbo.ORDERS
SET Subtotal = 21450.00,
    Shipping = 0.00
WHERE OrderId = 'ORD-2026-0002'
  AND Subtotal = 429.00
  AND Shipping = 0.00;

UPDATE dbo.ORDER_ITEM
SET UnitPriceSnapshot = 9450.00
WHERE OrderId = 'ORD-2026-0001'
  AND ProductNameSnapshot = N'Studio Wireless Headphones'
  AND UnitPriceSnapshot = 189.00;

UPDATE dbo.ORDER_ITEM
SET UnitPriceSnapshot = 21450.00
WHERE OrderId = 'ORD-2026-0002'
  AND ProductNameSnapshot = N'Classic Camera'
  AND UnitPriceSnapshot = 429.00;
GO

-- ============================================================================
-- 9. VERIFICATION QUERIES
-- ============================================================================

SELECT
    p.ProductId,
    c.Name AS CategoryName,
    p.Name AS ProductName,
    p.Price,
    p.OldPrice,
    p.Stock,
    p.Badge,
    p.Rating
FROM dbo.PRODUCT p
INNER JOIN dbo.CATEGORY c
    ON p.CategoryId = c.CategoryId
ORDER BY p.ProductId;

SELECT
    o.OrderId,
    cu.FullName AS CustomerName,
    cu.Phone,
    o.City,
    o.PaymentMethod,
    o.Subtotal,
    o.Shipping,
    o.Total,
    o.Status,
    oi.ProductNameSnapshot,
    oi.UnitPriceSnapshot,
    oi.Quantity
FROM dbo.ORDERS o
INNER JOIN dbo.CUSTOMER cu
    ON o.CustomerId = cu.CustomerId
INNER JOIN dbo.ORDER_ITEM oi
    ON o.OrderId = oi.OrderId
ORDER BY o.CreatedAt DESC;
GO
