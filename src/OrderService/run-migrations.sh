#!/bin/bash

# OrderService Migration Script
# This script will run the database migrations for OrderService

echo "=========================================="
echo "OrderService - Database Migration Script"
echo "=========================================="
echo ""

# Check if dotnet is installed
if ! command -v dotnet &> /dev/null
then
    echo "❌ ERROR: .NET SDK is not installed"
    echo "Please install .NET 9 SDK from: https://dotnet.microsoft.com/download"
    exit 1
fi

echo "✅ .NET SDK found"
echo ""

# Check if Docker is running
if ! docker ps &> /dev/null
then
    echo "⚠️  WARNING: Docker is not running or not accessible"
    echo "Please start Docker and ensure SQL Server container is running:"
    echo "  docker-compose up -d"
    echo ""
    read -p "Continue anyway? (y/n) " -n 1 -r
    echo ""
    if [[ ! $REPLY =~ ^[Yy]$ ]]
    then
        exit 1
    fi
fi

# Check if SQL Server is accessible
echo "Checking SQL Server connection..."
if docker exec sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P 'YourPassword123!' -Q "SELECT 1" &> /dev/null
then
    echo "✅ SQL Server is running and accessible"
else
    echo "⚠️  WARNING: Cannot connect to SQL Server"
    echo "Make sure SQL Server container is running:"
    echo "  docker-compose up -d"
    echo ""
fi

echo ""
echo "=========================================="
echo "Applying Database Migrations..."
echo "=========================================="
echo ""

# Navigate to OrderService directory
cd "$(dirname "$0")"

# Option 1: Use EF Core migrations
echo "Option 1: Running 'dotnet ef database update'..."
dotnet ef database update

if [ $? -eq 0 ]; then
    echo ""
    echo "✅ SUCCESS: Migrations applied successfully!"
    echo ""
    echo "Verifying database..."

    # Verify the database was created
    docker exec sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P 'YourPassword123!' -Q "SELECT name FROM sys.databases WHERE name = 'OrderDb'" 2>/dev/null

    echo ""
    echo "To verify tables were created, run:"
    echo "  docker exec -it sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P 'YourPassword123!'"
    echo "  USE OrderDb;"
    echo "  SELECT * FROM INFORMATION_SCHEMA.TABLES;"
    echo "  GO"
    echo ""
else
    echo ""
    echo "❌ ERROR: Migration failed"
    echo ""
    echo "Alternative: Run the service (migrations will auto-apply):"
    echo "  dotnet run"
    echo ""
    exit 1
fi

echo "=========================================="
echo "Migration Complete!"
echo "=========================================="
