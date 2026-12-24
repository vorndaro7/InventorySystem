CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;
ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `AspNetRoles` (
    `Id` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedName` varchar(256) CHARACTER SET utf8mb4 NULL,
    `ConcurrencyStamp` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AspNetRoles` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUsers` (
    `Id` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `UserName` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedUserName` varchar(256) CHARACTER SET utf8mb4 NULL,
    `Email` varchar(256) CHARACTER SET utf8mb4 NULL,
    `NormalizedEmail` varchar(256) CHARACTER SET utf8mb4 NULL,
    `EmailConfirmed` tinyint(1) NOT NULL,
    `PasswordHash` longtext CHARACTER SET utf8mb4 NULL,
    `SecurityStamp` longtext CHARACTER SET utf8mb4 NULL,
    `ConcurrencyStamp` longtext CHARACTER SET utf8mb4 NULL,
    `PhoneNumber` longtext CHARACTER SET utf8mb4 NULL,
    `PhoneNumberConfirmed` tinyint(1) NOT NULL,
    `TwoFactorEnabled` tinyint(1) NOT NULL,
    `LockoutEnd` datetime(6) NULL,
    `LockoutEnabled` tinyint(1) NOT NULL,
    `AccessFailedCount` int NOT NULL,
    CONSTRAINT `PK_AspNetUsers` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetRoleClaims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `RoleId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `ClaimType` longtext CHARACTER SET utf8mb4 NULL,
    `ClaimValue` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AspNetRoleClaims` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserClaims` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `UserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `ClaimType` longtext CHARACTER SET utf8mb4 NULL,
    `ClaimValue` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AspNetUserClaims` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AspNetUserClaims_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserLogins` (
    `LoginProvider` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
    `ProviderKey` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
    `ProviderDisplayName` longtext CHARACTER SET utf8mb4 NULL,
    `UserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_AspNetUserLogins` PRIMARY KEY (`LoginProvider`, `ProviderKey`),
    CONSTRAINT `FK_AspNetUserLogins_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserRoles` (
    `UserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `RoleId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_AspNetUserRoles` PRIMARY KEY (`UserId`, `RoleId`),
    CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_AspNetUserRoles_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `AspNetUserTokens` (
    `UserId` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
    `LoginProvider` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
    `Name` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
    `Value` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_AspNetUserTokens` PRIMARY KEY (`UserId`, `LoginProvider`, `Name`),
    CONSTRAINT `FK_AspNetUserTokens_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE INDEX `IX_AspNetRoleClaims_RoleId` ON `AspNetRoleClaims` (`RoleId`);

CREATE UNIQUE INDEX `RoleNameIndex` ON `AspNetRoles` (`NormalizedName`);

CREATE INDEX `IX_AspNetUserClaims_UserId` ON `AspNetUserClaims` (`UserId`);

CREATE INDEX `IX_AspNetUserLogins_UserId` ON `AspNetUserLogins` (`UserId`);

CREATE INDEX `IX_AspNetUserRoles_RoleId` ON `AspNetUserRoles` (`RoleId`);

CREATE INDEX `EmailIndex` ON `AspNetUsers` (`NormalizedEmail`);

CREATE UNIQUE INDEX `UserNameIndex` ON `AspNetUsers` (`NormalizedUserName`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261210152957_InitialIdentityMySQL', '9.0.17');

CREATE TABLE `categories` (
    `id` int NOT NULL AUTO_INCREMENT,
    `name` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `description` varchar(255) CHARACTER SET utf8mb4 NULL,
    `created_at` datetime(6) NOT NULL,
    CONSTRAINT `PK_categories` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `suppliers` (
    `id` int NOT NULL AUTO_INCREMENT,
    `name` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `contact_email` varchar(150) CHARACTER SET utf8mb4 NULL,
    `phone` varchar(50) CHARACTER SET utf8mb4 NULL,
    `address` varchar(255) CHARACTER SET utf8mb4 NULL,
    `created_at` datetime NOT NULL,
    CONSTRAINT `PK_suppliers` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `products` (
    `id` int NOT NULL AUTO_INCREMENT,
    `name` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `sku` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `price` decimal(10,2) NOT NULL,
    `stock_quantity` int NOT NULL,
    `low_stock_threshold` int NOT NULL,
    `category_id` int NULL,
    `created_at` datetime(6) NOT NULL,
    `updated_at` datetime(6) NULL,
    CONSTRAINT `PK_products` PRIMARY KEY (`id`),
    CONSTRAINT `fk_products_category` FOREIGN KEY (`category_id`) REFERENCES `categories` (`id`) ON DELETE SET NULL
) CHARACTER SET=utf8mb4;

CREATE UNIQUE INDEX `name` ON `categories` (`name`);

CREATE UNIQUE INDEX `sku` ON `products` (`sku`);

CREATE INDEX `fk_products_category` ON `products` (`category_id`);

ALTER TABLE `products` ADD `location` varchar(100) CHARACTER SET utf8mb4 NOT NULL DEFAULT 'Warehouse A';

ALTER TABLE `products` ADD `icon` varchar(32) CHARACTER SET utf8mb4 NOT NULL DEFAULT 'shirt';

INSERT INTO `categories` (`id`, `created_at`, `description`, `name`)
VALUES (1, TIMESTAMP '2026-01-01 00:00:00', 'Electronic devices and audio equipment', 'Electronics'),
(2, TIMESTAMP '2026-01-01 00:00:00', 'Clothing and wearable items', 'Apparel'),
(3, TIMESTAMP '2026-01-01 00:00:00', 'Bags and personal accessories', 'Accessories');

INSERT INTO `products` (`id`, `category_id`, `created_at`, `icon`, `location`, `low_stock_threshold`, `name`, `price`, `sku`, `stock_quantity`, `updated_at`)
VALUES (1, 1, TIMESTAMP '2026-01-01 00:00:00', 'headphones', 'Warehouse A', 150, 'Wireless Headphones', 89.99, 'HP-401', 1245, NULL),
(2, 2, TIMESTAMP '2026-01-01 00:00:00', 'dress', 'Warehouse B', 150, 'Women''s Pleated Dress', 54.99, 'HB-552', 346, NULL),
(3, 3, TIMESTAMP '2026-01-01 00:00:00', 'bag', 'Warehouse C', 150, 'Leather Handbag', 129.99, 'WD-218', 102, NULL),
(4, 2, TIMESTAMP '2026-01-01 00:00:00', 'shirt', 'Warehouse D', 150, 'Graphic Sweatshirt', 44.99, 'SW-309', 246, NULL),
(5, 2, TIMESTAMP '2026-01-01 00:00:00', 'dress', 'Warehouse E', 20, 'Kids Party Dress', 39.99, 'KD-114', 8, NULL),
(6, 1, TIMESTAMP '2026-01-01 00:00:00', 'speaker', 'Warehouse A', 25, 'Studio Monitor Speaker', 199.99, 'AU-710', 0, NULL),
(7, 3, TIMESTAMP '2026-01-01 00:00:00', 'bag', 'Warehouse C', 100, 'Canvas Travel Backpack', 69.99, 'BG-882', 58, NULL),
(8, 2, TIMESTAMP '2026-01-01 00:00:00', 'shirt', 'Warehouse B', 100, 'Everyday Cotton Tee', 24.99, 'AP-205', 913, NULL),
(9, 1, TIMESTAMP '2026-01-01 00:00:00', 'speaker', 'Warehouse A', 100, 'Bluetooth Portable Speaker', 59.99, 'AU-825', 74, NULL),
(10, 3, TIMESTAMP '2026-01-01 00:00:00', 'bag', 'Warehouse C', 100, 'Classic Leather Wallet', 34.99, 'AC-440', 520, NULL),
(11, 2, TIMESTAMP '2026-01-01 00:00:00', 'shirt', 'Warehouse D', 50, 'Running Performance Tee', 29.99, 'AP-316', 0, NULL);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261214115233_SeedInventoryProducts', '9.0.17');

CREATE TABLE `cash_transactions` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Type` varchar(16) CHARACTER SET utf8mb4 NOT NULL,
    `Amount` decimal(10,2) NOT NULL,
    `Description` varchar(200) CHARACTER SET utf8mb4 NOT NULL,
    `Reference` varchar(40) CHARACTER SET utf8mb4 NULL,
    `TransactionDate` datetime NOT NULL,
    CONSTRAINT `PK_cash_transactions` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `customers` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Email` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `Phone` varchar(50) CHARACTER SET utf8mb4 NULL,
    `Address` varchar(255) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime NOT NULL,
    CONSTRAINT `PK_customers` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `shipments` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `ShipmentNumber` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `ProductId` int NOT NULL,
    `Quantity` int NOT NULL,
    `Status` varchar(24) CHARACTER SET utf8mb4 NOT NULL,
    `Destination` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ShippedAt` datetime NOT NULL,
    `ExpectedDelivery` datetime NOT NULL,
    CONSTRAINT `PK_shipments` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_shipments_products_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `products` (`id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `purchase_orders` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `OrderNumber` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `SupplierId` int NOT NULL,
    `ProductId` int NOT NULL,
    `Quantity` int NOT NULL,
    `UnitCost` decimal(10,2) NOT NULL,
    `Status` varchar(24) CHARACTER SET utf8mb4 NOT NULL,
    `OrderDate` datetime NOT NULL,
    `ExpectedDate` datetime NOT NULL,
    CONSTRAINT `PK_purchase_orders` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_purchase_orders_products_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `products` (`id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_purchase_orders_suppliers_SupplierId` FOREIGN KEY (`SupplierId`) REFERENCES `suppliers` (`id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

INSERT INTO `cash_transactions` (`Id`, `Amount`, `Description`, `Reference`, `TransactionDate`, `Type`)
VALUES (1, 2450.0, 'Customer sale - River Market Demo', 'INV-2026-021', TIMESTAMP '2026-12-02 00:00:00', 'Income'),
(2, 1500.0, 'Purchase order - Mekong Audio Supply', 'PO-2026-031', TIMESTAMP '2026-12-03 00:00:00', 'Expense'),
(3, 1180.0, 'Customer sale - Sunrise Boutique Demo', 'INV-2026-022', TIMESTAMP '2026-12-06 00:00:00', 'Income'),
(4, 675.0, 'Purchase order - Atelier Apparel Co.', 'PO-2026-032', TIMESTAMP '2026-12-07 00:00:00', 'Expense'),
(5, 920.0, 'Customer sale - North Star Retail Demo', 'INV-2026-023', TIMESTAMP '2026-12-11 00:00:00', 'Income'),
(6, 760.0, 'Purchase order - Urban Goods Wholesale', 'PO-2026-033', TIMESTAMP '2026-12-12 00:00:00', 'Expense');

INSERT INTO `customers` (`Id`, `Address`, `CreatedAt`, `Email`, `Name`, `Phone`)
VALUES (1, 'Phnom Penh', TIMESTAMP '2026-02-01 00:00:00', 'buyer@river-market.example', 'River Market Demo', '+855 00 100 001'),
(2, 'Siem Reap', TIMESTAMP '2026-03-12 00:00:00', 'orders@sunrise-boutique.example', 'Sunrise Boutique Demo', '+855 00 100 002'),
(3, 'Battambang', TIMESTAMP '2026-04-08 00:00:00', 'contact@north-star-retail.example', 'North Star Retail Demo', '+855 00 100 003'),
(4, 'Kampot', TIMESTAMP '2026-05-20 00:00:00', 'hello@lotus-corner.example', 'Lotus Corner Shop Demo', '+855 00 100 004'),
(5, 'Phnom Penh', TIMESTAMP '2026-06-05 00:00:00', 'purchasing@canvas-co.example', 'Canvas & Co. Demo', '+855 00 100 005');

INSERT INTO `shipments` (`Id`, `Destination`, `ExpectedDelivery`, `ProductId`, `Quantity`, `ShipmentNumber`, `ShippedAt`, `Status`)
VALUES (1, 'River Market Demo, Phnom Penh', TIMESTAMP '2026-12-04 00:00:00', 1, 18, 'SHP-2026-074', TIMESTAMP '2026-12-01 00:00:00', 'Delivered'),
(2, 'North Star Retail Demo, Battambang', TIMESTAMP '2026-12-16 00:00:00', 10, 12, 'SHP-2026-075', TIMESTAMP '2026-12-08 00:00:00', 'In transit'),
(3, 'Sunrise Boutique Demo, Siem Reap', TIMESTAMP '2026-12-19 00:00:00', 4, 24, 'SHP-2026-076', TIMESTAMP '2026-12-12 00:00:00', 'Preparing'),
(4, 'Canvas & Co. Demo, Phnom Penh', TIMESTAMP '2026-12-18 00:00:00', 8, 40, 'SHP-2026-077', TIMESTAMP '2026-12-13 00:00:00', 'In transit');

INSERT INTO `suppliers` (`id`, `address`, `contact_email`, `created_at`, `name`, `phone`)
VALUES (1, 'Phnom Penh', 'orders@mekong-audio.example', TIMESTAMP '2026-01-01 00:00:00', 'Mekong Audio Supply', '+855 00 000 001'),
(2, 'Phnom Penh', 'sales@atelier-apparel.example', TIMESTAMP '2026-01-01 00:00:00', 'Atelier Apparel Co.', '+855 00 000 002'),
(3, 'Siem Reap', 'hello@urban-goods.example', TIMESTAMP '2026-01-01 00:00:00', 'Urban Goods Wholesale', '+855 00 000 003'),
(4, 'Battambang', 'contact@general-trading.example', TIMESTAMP '2026-01-01 00:00:00', 'General Trading Demo', '+855 00 000 004');

INSERT INTO `purchase_orders` (`Id`, `ExpectedDate`, `OrderDate`, `OrderNumber`, `ProductId`, `Quantity`, `Status`, `SupplierId`, `UnitCost`)
VALUES (1, TIMESTAMP '2026-12-20 00:00:00', TIMESTAMP '2026-12-01 00:00:00', 'PO-2026-031', 6, 10, 'In transit', 1, 150.0),
(2, TIMESTAMP '2026-12-22 00:00:00', TIMESTAMP '2026-12-04 00:00:00', 'PO-2026-032', 5, 30, 'Approved', 2, 22.5),
(3, TIMESTAMP '2026-12-10 00:00:00', TIMESTAMP '2026-11-28 00:00:00', 'PO-2026-033', 7, 20, 'Received', 3, 38.0),
(4, TIMESTAMP '2026-12-28 00:00:00', TIMESTAMP '2026-12-10 00:00:00', 'PO-2026-034', 9, 15, 'Pending', 1, 32.0);

CREATE INDEX `IX_cash_transactions_TransactionDate` ON `cash_transactions` (`TransactionDate`);

CREATE UNIQUE INDEX `IX_customers_Email` ON `customers` (`Email`);

CREATE UNIQUE INDEX `IX_purchase_orders_OrderNumber` ON `purchase_orders` (`OrderNumber`);

CREATE INDEX `IX_purchase_orders_ProductId` ON `purchase_orders` (`ProductId`);

CREATE INDEX `IX_purchase_orders_SupplierId` ON `purchase_orders` (`SupplierId`);

CREATE INDEX `IX_shipments_ProductId` ON `shipments` (`ProductId`);

CREATE UNIQUE INDEX `IX_shipments_ShipmentNumber` ON `shipments` (`ShipmentNumber`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261214123845_SeedWorkspaceRecords', '9.0.17');

CREATE TABLE `warehouses` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `Address` varchar(255) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime NOT NULL,
    CONSTRAINT `PK_warehouses` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

INSERT INTO `warehouses` (`Id`, `Address`, `CreatedAt`, `Name`)
VALUES (1, 'Phnom Penh', TIMESTAMP '2026-01-01 00:00:00', 'Warehouse A'),
(2, 'Phnom Penh', TIMESTAMP '2026-01-01 00:00:00', 'Warehouse B'),
(3, 'Siem Reap', TIMESTAMP '2026-01-01 00:00:00', 'Warehouse C'),
(4, 'Battambang', TIMESTAMP '2026-01-01 00:00:00', 'Warehouse D'),
(5, 'Kampot', TIMESTAMP '2026-01-01 00:00:00', 'Warehouse E');

CREATE UNIQUE INDEX `IX_warehouses_Name` ON `warehouses` (`Name`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261214130036_AddWarehouseRecords', '9.0.17');

ALTER TABLE `products` ADD `supplier_id` int NULL;

CREATE INDEX `fk_products_supplier` ON `products` (`supplier_id`);

CREATE TABLE `stock_transactions` (
    `id` int NOT NULL AUTO_INCREMENT,
    `product_id` int NOT NULL,
    `transaction_type` enum('IN','OUT') CHARACTER SET utf8mb4 NOT NULL,
    `quantity` int NOT NULL,
    `notes` varchar(255) CHARACTER SET utf8mb4 NULL,
    `user_id` varchar(255) CHARACTER SET utf8mb4 NULL,
    `transaction_date` datetime NOT NULL,
    CONSTRAINT `PK_stock_transactions` PRIMARY KEY (`id`),
    CONSTRAINT `fk_transactions_product` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE INDEX `fk_transactions_product` ON `stock_transactions` (`product_id`);

ALTER TABLE `products` ADD CONSTRAINT `fk_products_supplier` FOREIGN KEY (`supplier_id`) REFERENCES `suppliers` (`id`) ON DELETE SET NULL;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261221040244_AlignInventorySchema', '9.0.17');

ALTER TABLE `purchase_orders` ADD `stock_applied` tinyint(1) NOT NULL DEFAULT FALSE;

ALTER TABLE `shipments` ADD `stock_applied` tinyint(1) NOT NULL DEFAULT FALSE;

UPDATE purchase_orders SET stock_applied = 1 WHERE Status = 'Received';

UPDATE shipments SET stock_applied = 1 WHERE Status IN ('In transit', 'Delivered');

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261221120000_TrackStockMovements', '9.0.17');

CREATE TABLE `audit_logs` (
    `id` int NOT NULL AUTO_INCREMENT,
    `created_at` datetime NOT NULL,
    `user_id` varchar(255) CHARACTER SET utf8mb4 NULL,
    `user_name` varchar(256) CHARACTER SET utf8mb4 NULL,
    `action` varchar(16) CHARACTER SET utf8mb4 NOT NULL,
    `entity_name` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `entity_id` int NULL,
    `entity_label` varchar(200) CHARACTER SET utf8mb4 NOT NULL,
    `changes` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_audit_logs` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

CREATE INDEX `ix_audit_logs_created_at` ON `audit_logs` (`created_at`);

CREATE INDEX `ix_audit_logs_entity_name_entity_id` ON `audit_logs` (`entity_name`, `entity_id`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261224093137_AddAuditLogs', '9.0.17');

COMMIT;

