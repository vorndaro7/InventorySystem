# Database setup

## Database

The application uses MySQL-compatible MySQL/MariaDB through Pomelo EF Core.
The active database name is `invento`. Configure the connection string using
`ConnectionStrings:DefaultConnection` in local configuration or user secrets;
do not commit real credentials.

## Connection string

The committed default uses the `root` account with an empty password for local
Laragon development. If your local setup uses different credentials, override
`ConnectionStrings:DefaultConnection` with user secrets or the
`ConnectionStrings__DefaultConnection` environment variable. For example:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1;Port=3306;Database=invento;Uid=your_user;Pwd=your_password;"
```

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=127.0.0.1;Port=3306;Database=invento;Uid=your_user;Pwd=your_password;'
```

## Migration chain

Apply the migrations in this order:

1. `20261210152957_InitialIdentityMySQL`
2. `20261214115233_SeedInventoryProducts`
3. `20261214123845_SeedWorkspaceRecords`
4. `20261214130036_AddWarehouseRecords`
5. `20261221040244_AlignInventorySchema`
6. `20261221120000_TrackStockMovements`
7. `20261224093137_AddAuditLogs`

The first migration creates Identity. The second creates the category, product,
and supplier tables and seeds inventory. Later migrations add workspace records,
warehouses, the supplier relationship and stock history, then stock movement
markers. `audit_logs` records creates, updates and deletes for selected
business records without foreign keys to Identity users.

## Setup

1. Start MySQL/MariaDB in Laragon.
2. For a fresh installation or the requested script check, create an empty
   database in HeidiSQL. Use a scratch name such as `invento_test`; do not run
   the full-schema script against the already migrated `invento` database.
3. Generate the complete SQL script from the `Inventory_System` directory:

   ```powershell
   dotnet ef migrations script --output sql/full-schema.sql
   ```

4. Select the empty database in HeidiSQL and execute `sql/full-schema.sql`.
5. For a fresh installation, configure the application connection string for
   that database and run:

   ```powershell
   dotnet run
   ```

Do not use `EnsureCreated`; it bypasses the migration chain. The application
does not apply migrations automatically at startup.
