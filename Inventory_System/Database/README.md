# Database setup

## Required database

The application expects **MySQL-compatible MariaDB/MySQL**, using the Pomelo
Entity Framework Core provider. `Program.cs` calls `UseMySql` with
`ServerVersion.AutoDetect`; no PostgreSQL, SQL Server, Oracle, or SQLite provider
is configured.

The runtime connection string key is:

```text
ConnectionStrings:DefaultConnection
```

The checked-in default is:

```text
Server=127.0.0.1;Port=3306;Database=invento;Uid=root;Pwd=;
```

Override it with normal ASP.NET Core configuration, for example:

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=127.0.0.1;Port=3306;Database=invento;Uid=inventory_app;Pwd=change-me;'
```

The server must be reachable at the configured host and port, the database
must be creatable/accessible by the configured user, and the credentials must
be supplied. There is no `.env.example`, Docker Compose file, or other
database-service definition in this repository.

## Existing authoritative schema artifacts

The EF Core migration chain is already complete and is the source of truth:

1. `20261210152957_InitialIdentityMySQL` creates ASP.NET Core Identity tables.
2. `20261214115233_SeedInventoryProducts` adds product fields and seeds
   categories/products.
3. `20261214123845_SeedWorkspaceRecords` creates and seeds workspace records.
4. `20261214130036_AddWarehouseRecords` creates and seeds warehouses.

EF migration history makes these migrations safe to apply repeatedly through
`dotnet ef database update`; do not run migration `Up` methods manually.

## Required objects

Application tables:

- `categories`: primary key `id`; unique index on `name`.
- `products`: primary key `id`; unique index on `sku`; index on `category_id`;
  nullable foreign key `category_id -> categories.id` with `SET NULL`.
- `suppliers`: primary key `id`.
- `customers`: primary key `Id`; unique index on `Email`.
- `purchase_orders`: primary key `Id`; unique index on `OrderNumber`; indexes
  on `SupplierId` and `ProductId`; restricted foreign keys to `suppliers` and
  `products`.
- `shipments`: primary key `Id`; unique index on `ShipmentNumber`; index on
  `ProductId`; restricted foreign key to `products`.
- `cash_transactions`: primary key `Id`; index on `TransactionDate`.
- `warehouses`: primary key `Id`; unique index on `Name`.

Identity tables required for login/registration:
`AspNetUsers`, `AspNetRoles`, `AspNetUserClaims`, `AspNetUserLogins`,
`AspNetUserRoles`, `AspNetUserTokens`, and `AspNetRoleClaims`, including the
foreign keys and indexes defined by the initial migration.

There are no application-referenced views, stored procedures/functions, or
triggers. Seed data is part of the EF migrations and is separate by migration
purpose from the Identity schema.

## Apply and run

From the repository root:

```powershell
cd Inventory_System
dotnet restore
dotnet ef database update
dotnet run
```

`Program.cs` does not call `Database.Migrate()` or `EnsureCreated()`. The
development migrations endpoint only reports migration/database errors; it
does not replace running `dotnet ef database update`. No live SQL was executed
while preparing this document.

## Findings and ambiguities

- `Inventory_System/app.db` is a SQLite-format file, but it is not used by the
  application and no SQLite package/configuration exists. It should not be
  treated as the runtime database.
- The connection string is currently a working-tree modification from the
  repository version: the database name was corrected from `inevetory_sys` to
  `inventory_sys`. That change was not made by this documentation update.
- The migration names and MySQL annotations agree with the Pomelo/MySQL setup.
- The default password is blank and should be replaced through local/user-secrets
  or environment configuration before using a real database.
