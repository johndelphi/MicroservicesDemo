# OrderService

## Overview

OrderService is a microservice responsible for managing customer orders in the MicroservicesDemo project. It communicates with other services via RabbitMQ events using MassTransit.

## Architecture

### Domain Models

- **Order**: Represents a customer order with status tracking
  - Properties: Id, CustomerName, CustomerEmail, OrderDate, TotalAmount, Status
  - Status values: Pending, InventoryReserved, Confirmed, Failed, Cancelled
- **OrderItem**: Represents individual items within an order
  - Properties: Id, OrderId, ProductId, ProductName, Quantity, UnitPrice

### Layers

#### 1. Data Layer

- **OrderDbContext**: Entity Framework Core DbContext for SQL Server
- **Migrations**: Database schema management

#### 2. Repository Layer

- **IOrderRepository / OrderRepository**: Data access abstraction
  - GetByIdAsync(int id)
  - GetAllAsync()
  - CreateAsync(Order order)
  - UpdateStatusAsync(int orderId, OrderStatus status)

#### 3. Service Layer

- **IOrderService / OrderService**: Business logic
  - CreateOrderAsync(CreateOrderRequest request)
    - Validates order items
    - Calculates total amount
    - Saves order to database
    - Publishes OrderCreatedEvent to RabbitMQ

#### 4. API Layer (Endpoints)

- **OrderEndpoints**: REST API endpoints
  - `GET /api/orders` - Get all orders
  - `GET /api/orders/{id}` - Get order by ID
  - `POST /api/orders` - Create new order
  - `PATCH /api/orders/{id}/status` - Update order status

#### 5. Event Consumers

- **InventoryReservedConsumer**: Handles InventoryReservedEvent
  - Updates order status to InventoryReserved
- **InventoryFailedConsumer**: Handles InventoryFailedEvent
  - Updates order status to Failed

### Events

#### Published Events

- **OrderCreatedEvent**: Published when a new order is created
  - Contains: OrderId, CustomerName, Items (ProductId, Quantity, etc.), CreatedAt

#### Consumed Events

- **InventoryReservedEvent**: Received when inventory is successfully reserved
- **InventoryFailedEvent**: Received when inventory reservation fails

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=OrderDb;User Id=sa;Password=YourPassword123!;TrustServerCertificate=True;Encrypt=False"
  },
  "RabbitMQ": {
    "Host": "localhost",
    "Username": "guest",
    "Password": "guest"
  }
}
```

## Dependencies

- **Microsoft.EntityFrameworkCore.SqlServer** (9.0.0) - Database access
- **MassTransit** (9.0.0) - Message broker abstraction
- **MassTransit.RabbitMQ** (9.0.0) - RabbitMQ integration
- **Swashbuckle.AspNetCore** (7.2.0) - API documentation

## Running the Service

### Prerequisites

1. SQL Server running on localhost:1433 (via Docker Compose)
2. RabbitMQ running on localhost:5672 (via Docker Compose)

### Start Infrastructure

```bash
docker-compose up -d
```

### Run the Service

```bash
cd src/OrderService
dotnet run
```

### Access Swagger UI

<http://localhost:{port}/swagger>

## Event Flow Example

1. Client creates order via `POST /api/orders`
2. OrderService saves order with status "Pending"
3. OrderService publishes **OrderCreatedEvent** to RabbitMQ
4. InventoryService consumes event and attempts to reserve inventory
5. InventoryService publishes either:
   - **InventoryReservedEvent** → OrderService updates status to "InventoryReserved"
   - **InventoryFailedEvent** → OrderService updates status to "Failed"

## Database Schema

### Orders Table

- Id (int, PK, Identity)
- CustomerName (nvarchar)
- CustomerEmail (nvarchar)
- OrderDate (datetime2)
- TotalAmount (decimal(18,2))
- Status (int - enum)

### OrderItems Table

- Id (int, PK, Identity)
- OrderId (int, FK → Orders.Id, CASCADE DELETE)
- ProductId (int)
- ProductName (nvarchar)
- Quantity (int)
- UnitPrice (decimal(18,2))
