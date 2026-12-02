-- ============================================================================
-- NovaStore - Relational Database Schema & Seed Script (SQL Server / T-SQL)
-- Aligned with NovaStore System Analysis, ERD, and .NET 10 MVC Models
-- Entities (5): CATEGORY, PRODUCT, CUSTOMER, ORDERS, ORDER_ITEM
-- Relationships (4): 1:N across all entity associations
-- ============================================================================

IF DB_ID(N'NovaStoreDB') IS NULL
BEGIN
    CREATE DATABASE NovaStoreDB;
END
GO

USE NovaStoreDB;
GO

-- ============================================================================
-- 1. Drop Existing Tables (Reverse Foreign Key Dependency Order)
-- ============================================================================
IF OBJECT_ID(N'dbo.ORDER_ITEM', N'U') IS NOT NULL DROP TABLE dbo.ORDER_ITEM;
IF OBJECT_ID(N'dbo.ORDERS', N'U')     IS NOT NULL DROP TABLE dbo.ORDERS;
IF OBJECT_ID(N'dbo.PRODUCT', N'U')    IS NOT NULL DROP TABLE dbo.PRODUCT;
IF OBJECT_ID(N'dbo.CUSTOMER', N'U')   IS NOT NULL DROP TABLE dbo.CUSTOMER;
IF OBJECT_ID(N'dbo.CATEGORY', N'U')   IS NOT NULL DROP TABLE dbo.CATEGORY;
GO

-- ============================================================================
-- 2. Create Normalized Tables (3NF + Deliberate Historical Snapshots)
-- ============================================================================

-- 2.1 CATEGORY
CREATE TABLE dbo.CATEGORY (
    CategoryId  INT IDENTITY(1,1) NOT NULL,
    Name        NVARCHAR(80)      NOT NULL,
    Description NVARCHAR(300)     NULL,
    CONSTRAINT PK_Category PRIMARY KEY CLUSTERED (CategoryId),
    CONSTRAINT UQ_Category_Name UNIQUE (Name)
);
GO

-- 2.2 PRODUCT
CREATE TABLE dbo.PRODUCT (
    ProductId   INT IDENTITY(1,1) NOT NULL,
    CategoryId  INT               NOT NULL,
    Name        NVARCHAR(100)     NOT NULL,
    Description NVARCHAR(MAX)     NULL,
    Price       DECIMAL(12,2)     NOT NULL,
    OldPrice    DECIMAL(12,2)     NULL,
    ImageUrl    NVARCHAR(500)     NULL,
    Stock       INT               NOT NULL CONSTRAINT DF_Product_Stock DEFAULT (20),
    Featured    BIT               NOT NULL CONSTRAINT DF_Product_Featured DEFAULT (0),
    Badge       NVARCHAR(40)      NULL,
    Rating      DECIMAL(3,2)      NOT NULL CONSTRAINT DF_Product_Rating DEFAULT (4.80),
    CONSTRAINT PK_Product PRIMARY KEY CLUSTERED (ProductId),
    CONSTRAINT FK_Product_Category FOREIGN KEY (CategoryId)
        REFERENCES dbo.CATEGORY (CategoryId),
    CONSTRAINT CK_Product_Price CHECK (Price >= 0),
    CONSTRAINT CK_Product_OldPrice CHECK (OldPrice IS NULL OR OldPrice >= 0),
    CONSTRAINT CK_Product_Stock CHECK (Stock >= 0),
    CONSTRAINT CK_Product_Rating CHECK (Rating >= 0 AND Rating <= 5)
);
GO

-- 2.3 CUSTOMER
CREATE TABLE dbo.CUSTOMER (
    CustomerId   INT IDENTITY(1,1) NOT NULL,
    FullName     NVARCHAR(120)     NOT NULL,
    Email        NVARCHAR(254)     NOT NULL,
    Phone        NVARCHAR(30)      NOT NULL,
    PasswordHash NVARCHAR(256)     NULL,
    CreatedAt    DATETIME2         NOT NULL CONSTRAINT DF_Customer_CreatedAt DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Customer PRIMARY KEY CLUSTERED (CustomerId),
    CONSTRAINT UQ_Customer_Email UNIQUE (Email)
);
GO

-- 2.4 ORDERS
-- Business Rule: Free shipping when Subtotal >= 200.00 USD; otherwise 15.00 USD.
-- Order Total is computed as (Subtotal + Shipping) rather than stored as an editable column.
CREATE TABLE dbo.ORDERS (
    OrderId         VARCHAR(30)   NOT NULL,
    CustomerId      INT           NOT NULL,
    CreatedAt       DATETIME2     NOT NULL CONSTRAINT DF_Orders_CreatedAt DEFAULT (SYSUTCDATETIME()),
    ShippingAddress NVARCHAR(300) NOT NULL,
    City            NVARCHAR(100) NOT NULL,
    Notes           NVARCHAR(MAX) NULL,
    PaymentMethod   NVARCHAR(30)  NOT NULL CONSTRAINT DF_Orders_PaymentMethod DEFAULT (N'Cash'),
    Subtotal        DECIMAL(12,2) NOT NULL,
    Shipping        DECIMAL(12,2) NOT NULL,
    Total           AS (Subtotal + Shipping) PERSISTED,
    Status          NVARCHAR(30)  NOT NULL CONSTRAINT DF_Orders_Status DEFAULT (N'New'),
    CONSTRAINT PK_Orders PRIMARY KEY CLUSTERED (OrderId),
    CONSTRAINT FK_Orders_Customer FOREIGN KEY (CustomerId)
        REFERENCES dbo.CUSTOMER (CustomerId),
    CONSTRAINT CK_Orders_PaymentMethod CHECK (PaymentMethod IN (N'Cash', N'Card', N'Wallet')),
    CONSTRAINT CK_Orders_Subtotal CHECK (Subtotal >= 0),
    CONSTRAINT CK_Orders_Shipping CHECK (Shipping >= 0)
);
GO

-- 2.5 ORDER_ITEM
-- Deliberate Snapshot Columns preserve historical purchase name, price, and image.
-- ProductId is nullable (ON DELETE SET NULL) so order history survives product deletion.
CREATE TABLE dbo.ORDER_ITEM (
    OrderItemId         INT IDENTITY(1,1) NOT NULL,
    OrderId             VARCHAR(30)       NOT NULL,
    ProductId           INT               NULL,
    ProductNameSnapshot NVARCHAR(100)     NOT NULL,
    UnitPriceSnapshot   DECIMAL(12,2)     NOT NULL,
    ImageUrlSnapshot    NVARCHAR(500)     NULL,
    Quantity            INT               NOT NULL,
    CONSTRAINT PK_OrderItem PRIMARY KEY CLUSTERED (OrderItemId),
    CONSTRAINT FK_OrderItem_Orders FOREIGN KEY (OrderId)
        REFERENCES dbo.ORDERS (OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItem_Product FOREIGN KEY (ProductId)
        REFERENCES dbo.PRODUCT (ProductId) ON DELETE SET NULL,
    CONSTRAINT CK_OrderItem_UnitPriceSnapshot CHECK (UnitPriceSnapshot >= 0),
    CONSTRAINT CK_OrderItem_Quantity CHECK (Quantity > 0)
);
GO

-- ============================================================================
-- 3. Create Indexes on All Foreign Keys
-- ============================================================================
CREATE NONCLUSTERED INDEX IX_Product_CategoryId   ON dbo.PRODUCT (CategoryId);
CREATE NONCLUSTERED INDEX IX_Orders_CustomerId    ON dbo.ORDERS (CustomerId);
CREATE NONCLUSTERED INDEX IX_OrderItem_OrderId    ON dbo.ORDER_ITEM (OrderId);
CREATE NONCLUSTERED INDEX IX_OrderItem_ProductId  ON dbo.ORDER_ITEM (ProductId);
GO

-- ============================================================================
-- 4. Seed Initial Catalogue & Sample Order Data (Matches JsonStoreRepository)
-- ============================================================================
INSERT INTO dbo.CATEGORY (Name, Description) VALUES
    (N'Accessories', N'Minimalist watches, eyewear, and everyday personal accessories.'),
    (N'Audio',       N'Wireless headphones, earbuds, and portable Bluetooth speakers.'),
    (N'Electronics', N'Cameras, smart wearables, and modern personal devices.'),
    (N'Fashion',     N'Everyday sneakers, weekend bags, and functional carry essentials.'),
    (N'Home',        N'Contemporary desk lighting and handcrafted ceramic coffee sets.');
GO

INSERT INTO dbo.PRODUCT (CategoryId, Name, Description, Price, OldPrice, ImageUrl, Stock, Featured, Badge, Rating) VALUES
    (2, N'Studio Wireless Headphones',    N'Immersive sound, premium comfort and a beautifully minimal design.',                 189.00, 249.00, N'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=900&q=85', 20, 1, N'BEST SELLER', 4.90),
    (1, N'Minimalist Wrist Watch',        N'A timeless statement for everyday moments.',                                        149.00, 199.00, N'https://images.unsplash.com/photo-1523275335684-37898b6baf30?auto=format&fit=crop&w=900&q=85', 20, 1, N'NEW',         4.80),
    (4, N'Urban Everyday Sneakers',       N'Clean silhouettes, lasting comfort and effortless versatility.',                    129.00, 169.00, N'https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=900&q=85', 20, 1, N'HOT',         4.90),
    (5, N'Modern Desk Lamp',              N'Warm up your workspace with sculptural contemporary lighting.',                     89.00,  119.00, N'https://images.unsplash.com/photo-1507473885765-e6ed057f782c?auto=format&fit=crop&w=900&q=85', 20, 0, NULL,           4.70),
    (3, N'Classic Camera',                N'Capture the everyday in extraordinary detail.',                                     429.00, 499.00, N'https://images.unsplash.com/photo-1516035069371-29a1b244cc32?auto=format&fit=crop&w=900&q=85', 20, 1, N'POPULAR',     4.80),
    (4, N'Leather Weekend Bag',           N'Refined utility for your next adventure.',                                          219.00, 289.00, N'https://images.unsplash.com/photo-1553062407-98eeb64c6a62?auto=format&fit=crop&w=900&q=85', 20, 0, NULL,           4.90),
    (3, N'Smart Fitness Watch',           N'Stay connected and move with purpose.',                                             199.00, 259.00, N'https://images.unsplash.com/photo-1579586337278-3befd40fd17a?auto=format&fit=crop&w=900&q=85', 20, 0, N'NEW',         4.70),
    (1, N'Premium Sunglasses',            N'Distinctive eyewear made for sunny days.',                                          79.00,  109.00, N'https://images.unsplash.com/photo-1511499767150-a48a237f0083?auto=format&fit=crop&w=900&q=85', 20, 0, NULL,           4.80),
    (2, N'Portable Bluetooth Speaker',    N'Bold audio in a compact, take-anywhere package.',                                   119.00, 159.00, N'https://images.unsplash.com/photo-1608043152269-423dbba4e7e1?auto=format&fit=crop&w=900&q=85', 20, 0, NULL,           4.60),
    (5, N'Ceramic Coffee Set',            N'Elevate the small rituals of every morning.',                                       59.00,  79.00,  N'https://images.unsplash.com/photo-1514228742587-6b1558fcca3d?auto=format&fit=crop&w=900&q=85', 20, 0, NULL,           4.90),
    (4, N'Everyday Backpack',             N'An essential carry for your everyday essentials.',                                  99.00,  139.00, N'https://images.unsplash.com/photo-1548036328-c9fa89d128fa?auto=format&fit=crop&w=900&q=85', 20, 0, NULL,           4.70),
    (2, N'Wireless Earbuds',              N'Seamless listening with a pocket-sized design.',                                    109.00, 149.00, N'https://images.unsplash.com/photo-1606220588913-b3aacb4d2f46?auto=format&fit=crop&w=900&q=85', 20, 0, N'TRENDING',    4.80),
    (2, N'Acoustic Studio Monitors',      N'Balanced reference sound engineered for desktop studios and home listening.',        279.00, 349.00, N'https://images.unsplash.com/photo-1545454675-3531b543be5d?auto=format&fit=crop&w=900&q=85', 20, 0, N'PRO',         4.90),
    (2, N'Noise-Cancelling Over-Ear Pro', N'Adaptive active noise cancellation with 40-hour battery life and plush ear cushions.', 249.00, 299.00, N'https://images.unsplash.com/photo-1546435770-a3e426bf472b?auto=format&fit=crop&w=900&q=85', 20, 0, N'NEW',         4.80),
    (1, N'Chronograph Leather Watch',     N'Brushed stainless steel case paired with a supple vegetable-tanned leather strap.', 179.00, 229.00, N'https://images.unsplash.com/photo-1524592094714-0f0654e20314?auto=format&fit=crop&w=900&q=85', 20, 0, N'LIMITED',     4.90),
    (1, N'Handcrafted Leather Cardholder',N'Slim full-grain leather wallet built to carry your daily cards with zero bulk.',    49.00,  69.00,  N'https://images.unsplash.com/photo-1627123424574-724758594e93?auto=format&fit=crop&w=900&q=85', 20, 0, N'ESSENTIAL',   4.70),
    (1, N'Botanical Eau de Parfum',       N'Warm cedarwood, bergamot, and amber notes bottled in minimalist apothecary glass.',  95.00,  120.00, N'https://images.unsplash.com/photo-1585386959984-a4155224a1ad?auto=format&fit=crop&w=900&q=85', 20, 0, NULL,           4.80),
    (4, N'Court Classic Low Sneakers',    N'Crisp everyday court sneakers crafted with cushioned insoles for all-day wear.',    139.00, 179.00, N'https://images.unsplash.com/photo-1549298916-b41d501d3772?auto=format&fit=crop&w=900&q=85', 20, 0, N'NEW',         4.80),
    (4, N'Structured Leather Tote',       N'Spacious architectural tote with reinforced handles and interior laptop sleeve.',   239.00, 299.00, N'https://images.unsplash.com/photo-1584917865442-de89df76afd3?auto=format&fit=crop&w=900&q=85', 20, 0, N'BEST SELLER', 4.90),
    (5, N'Nordic Lounge Chair',           N'Sculpted solid wood silhouette bringing calm Scandinavian warmth to any room.',      349.00, 429.00, N'https://images.unsplash.com/photo-1503602642458-232111445657?auto=format&fit=crop&w=900&q=85', 20, 0, N'DESIGN PICK', 4.90),
    (5, N'Botanical Ceramic Planter',     N'Matte stoneware planter with drainage tray, ideal for desks and sunny shelves.',    45.00,  65.00,  N'https://images.unsplash.com/photo-1485955900006-10f4d324d411?auto=format&fit=crop&w=900&q=85', 20, 0, NULL,           4.70),
    (5, N'Amber Glass Soy Candle',        N'Hand-poured natural soy wax candle with subtle notes of sandalwood and vanilla.',   34.00,  44.00,  N'https://images.unsplash.com/photo-1602874801007-bd458bb1b8b6?auto=format&fit=crop&w=900&q=85', 20, 0, N'COZY',        4.80),
    (3, N'Wireless Mechanical Keyboard',  N'Tactile low-profile mechanical switches in a compact aluminum wireless frame.',     159.00, 199.00, N'https://images.unsplash.com/photo-1587829741301-dc798b83add3?auto=format&fit=crop&w=900&q=85', 20, 0, N'HOT',         4.90),
    (3, N'UltraWide Studio Display',      N'Color-accurate 4K workspace monitor with single-cable USB-C connectivity.',         499.00, 599.00, N'https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?auto=format&fit=crop&w=900&q=85', 20, 0, N'PRO',         4.90);
GO

-- Sample Customers
INSERT INTO dbo.CUSTOMER (FullName, Email, Phone, PasswordHash) VALUES
    (N'Omnia Abdel-Hamid', N'omnia.abdelhamid@example.com', N'01012345678', NULL),
    (N'Ibrahim Aiman',     N'ibrahim.aiman@example.com',    N'01123456789', NULL);
GO

-- Sample Orders
-- Order 1: Subtotal = 189.00 (< 200 USD) -> Shipping = 15.00 USD -> Total = 204.00 USD
-- Order 2: Subtotal = 429.00 (>= 200 USD) -> Shipping = 0.00 USD -> Total = 429.00 USD
INSERT INTO dbo.ORDERS (OrderId, CustomerId, ShippingAddress, City, Notes, PaymentMethod, Subtotal, Shipping, Status) VALUES
    ('ORD-2026-0001', 1, N'14 El-Tahrir Street, Dokki', N'Giza',  N'Deliver after 5 PM', N'Cash', 189.00, 15.00, N'Processing'),
    ('ORD-2026-0002', 2, N'22 Abbas El-Akkad, Nasr City', N'Cairo', NULL,                  N'Card', 429.00,  0.00, N'New');
GO

-- Sample Order Items (with Purchase-Time Snapshots)
INSERT INTO dbo.ORDER_ITEM (OrderId, ProductId, ProductNameSnapshot, UnitPriceSnapshot, ImageUrlSnapshot, Quantity) VALUES
    ('ORD-2026-0001', 1, N'Studio Wireless Headphones', 189.00, N'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=900&q=85', 1),
    ('ORD-2026-0002', 5, N'Classic Camera',             429.00, N'https://images.unsplash.com/photo-1516035069371-29a1b244cc32?auto=format&fit=crop&w=900&q=85', 1);
GO

-- ============================================================================
-- 5. Verification Queries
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
INNER JOIN dbo.CATEGORY c ON p.CategoryId = c.CategoryId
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
INNER JOIN dbo.CUSTOMER cu ON o.CustomerId = cu.CustomerId
INNER JOIN dbo.ORDER_ITEM oi ON o.OrderId = oi.OrderId
ORDER BY o.CreatedAt DESC;
GO
