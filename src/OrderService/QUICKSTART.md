# OrderService - Quick Start Guide

## 🚀 Running the Service

### Step 1: Start Infrastructure (Docker)

From the root `MicroservicesDemo` directory:

```bash
docker-compose up -d
```

This starts:
- **SQL Server** on `localhost:1433`
- **RabbitMQ** on `localhost:5672` (Management UI: `http://localhost:15672`)

### Step 2: Run the OrderService

```bash
cd src/OrderService
dotnet run
```

The service will:
1. ✅ Automatically apply database migrations (creates `OrderDb` database)
2. ✅ Connect to RabbitMQ
3. ✅ Start listening for events
4. ✅ Launch Swagger UI

### Step 3: Access Swagger UI

Open your browser to: **http://localhost:5XXX/swagger** (check console for actual port)

## 📡 Testing the API

### Create an Order

```bash
POST http://localhost:5XXX/api/orders
Content-Type: application/json

{
  "customerName": "John Doe",
  "customerEmail": "john@example.com",
  "items": [
    {
      "productId": 1,
      "productName": "Laptop",
      "quantity": 2,
      "unitPrice": 1200.00
    },
    {
      "productId": 2,
      "productName": "Mouse",
      "quantity": 1,
      "unitPrice": 25.00
    }
  ]
}
```

**Expected Response:**
```json
{
  "id": 1,
  "customerName": "John Doe",
  "customerEmail": "john@example.com",
  "orderDate": "2026-01-17T18:45:00Z",
  "totalAmount": 2425.00,
  "status": 0,  // Pending
  "items": [...]
}
```

### Get All Orders

```bash
GET http://localhost:5XXX/api/orders
```

### Get Order by ID

```bash
GET http://localhost:5XXX/api/orders/1
```

### Update Order Status

```bash
PATCH http://localhost:5XXX/api/orders/1/status?status=2
```

Status values:
- `0` = Pending
- `1` = InventoryReserved
- `2` = Confirmed
- `3` = Failed
- `4` = Cancelled

## 📨 Event Flow

When you create an order:

1. **OrderService** saves the order with status `Pending`
2. **OrderService** publishes `OrderCreatedEvent` to RabbitMQ
3. **InventoryService** (when implemented) will consume the event
4. **InventoryService** will publish either:
   - `InventoryReservedEvent` → OrderService updates status to `InventoryReserved`
   - `InventoryFailedEvent` → OrderService updates status to `Failed`

### View RabbitMQ Messages

1. Open RabbitMQ Management UI: `http://localhost:15672`
2. Login: `guest` / `guest`
3. Go to **Queues** tab to see message queues
4. Check **Exchanges** to see published events

## 🔍 Monitoring

### Check Database

```bash
# Connect to SQL Server container
docker exec -it sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P 'YourPassword123!'

# Query orders
USE OrderDb;
GO
SELECT * FROM Orders;
GO
SELECT * FROM OrderItems;
GO
```

### Check Logs

The service logs will show:
- Database migration status
- Order creation events
- Event publishing to RabbitMQ
- Incoming event consumption

## 🛠️ Troubleshooting

### Port Already in Use
If you get a port conflict, edit `Properties/launchSettings.json` to change the port.

### Cannot Connect to SQL Server
```bash
# Check if SQL Server is running
docker ps | grep sqlserver

# Check SQL Server logs
docker logs sqlserver

# Restart SQL Server
docker-compose restart sqlserver
```

### Cannot Connect to RabbitMQ
```bash
# Check if RabbitMQ is running
docker ps | grep rabbitmq

# Check RabbitMQ logs
docker logs rabbitmq

# Restart RabbitMQ
docker-compose restart rabbitmq
```

### Migration Issues
The service auto-applies migrations on startup. If you see errors:
- Check SQL Server is running
- Verify connection string in `appsettings.json`
- Check database logs in console

## 🎯 Next Steps

1. ✅ OrderService is running
2. 🔨 Complete InventoryService to handle `OrderCreatedEvent`
3. 🔄 Test the full event-driven flow
4. 📊 Monitor RabbitMQ for event messages
5. 💾 Verify database state changes

## 📚 Additional Resources

- [README.md](./README.md) - Architecture and design details
- [MIGRATION_GUIDE.md](./MIGRATION_GUIDE.md) - Database migration details
- [Swagger UI](http://localhost:5XXX/swagger) - Interactive API documentation
