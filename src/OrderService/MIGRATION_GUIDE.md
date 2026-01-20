# OrderService Database Migration Guide

## Migration Files Created

The following migration files have been created for the OrderService:

- `Migrations/20260117000000_InitialCreate.cs` - Migration operations (Up/Down)
- `Migrations/20260117000000_InitialCreate.Designer.cs` - Migration metadata
- `Migrations/OrderDbContextModelSnapshot.cs` - Current model snapshot

## Database Schema

### Tables Created

**Orders**
- Id (int, PK, Identity)
- CustomerName (nvarchar(max))
- CustomerEmail (nvarchar(max))
- OrderDate (datetime2)
- TotalAmount (decimal(18,2))
- Status (int) - Maps to OrderStatus enum

**OrderItems**
- Id (int, PK, Identity)
- OrderId (int, FK → Orders.Id with CASCADE DELETE)
- ProductId (int)
- ProductName (nvarchar(max))
- Quantity (int)
- UnitPrice (decimal(18,2))

## How to Apply the Migration

### Prerequisites
1. .NET 9 SDK installed
2. SQL Server running (via docker-compose)
3. Connection string configured in `appsettings.json`

### Option 1: Using EF Core CLI (Recommended for Development)

```bash
# Navigate to OrderService directory
cd src/OrderService

# Apply the migration to create the database
dotnet ef database update

# Verify the migration was applied
dotnet ef migrations list
```

### Option 2: Automatic Migration on Startup (for Development)

Add this code to `Program.cs` before `app.Run()`:

```csharp
// Auto-apply migrations on startup (Development only)
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    await dbContext.Database.MigrateAsync();
}
```

### Option 3: Manual SQL Script (for Production)

```bash
# Generate SQL script from the migration
dotnet ef migrations script -o migration.sql

# Review the generated SQL script
# Apply it manually to your production database
```

## Verify the Database

### Using SQL Server Management Studio (SSMS)

Connect to: `localhost,1433`
- Username: `sa`
- Password: `YourPassword123!`

Check for database: `OrderDb`
Check for tables: `Orders`, `OrderItems`

### Using sqlcmd

```bash
# Connect to SQL Server via Docker
docker exec -it sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P 'YourPassword123!'

# Check databases
SELECT name FROM sys.databases;
GO

# Use OrderDb
USE OrderDb;
GO

# Check tables
SELECT * FROM INFORMATION_SCHEMA.TABLES;
GO
```

## Troubleshooting

### Error: "The EF Core tools version X is older than that of the runtime Y"
```bash
# Update EF Core tools
dotnet tool update --global dotnet-ef
```

### Error: "A connection was successfully established with the server, but..."
- Check if SQL Server container is running: `docker ps`
- Verify connection string in `appsettings.json`
- Check SQL Server logs: `docker logs sqlserver`

### Error: "Login failed for user 'sa'"
- Verify password in both docker-compose.yml and appsettings.json
- Restart SQL Server container: `docker-compose restart sqlserver`

## Remove/Rollback Migration (if needed)

```bash
# Remove the last migration (if not yet applied)
dotnet ef migrations remove

# Rollback to previous migration (if already applied)
dotnet ef database update 0  # Rollback all
# or
dotnet ef database update <PreviousMigrationName>
```

## Next Steps

After applying the migration:

1. ✅ Database schema is created
2. ✅ Start the OrderService: `dotnet run`
3. ✅ Access Swagger UI: `http://localhost:5xxx/swagger`
4. ✅ Test creating orders via API
5. ✅ Verify RabbitMQ integration is working
