# ITI Practice - Distributed Order Processing System

A **.NET gRPC microservices demo** with a **React gRPC-Web frontend**. This project demonstrates inter-service gRPC communication across four independent components: a React SPA, an orchestrating WebAPI, an inventory service, and a payment service.

## Architecture

```
┌───────────────────┐
│   Front-Consumer  │  React SPA (grpc-web)
│   localhost:3000  │
└────────┬──────────┘
         │ gRPC-Web
         ▼
┌───────────────────┐
│  grpc.day1.webapi │  ASP.NET Core WebAPI (Orchestrator)
│   localhost:7299  │  REST + gRPC-Web
└────────┬──────────┘
         │
    ┌────┴────┐
    │         │
    ▼         ▼
┌────────┐ ┌────────┐
│Inventory│ │Payment │  ASP.NET Core gRPC Services
│ :7056   │ │ :7023  │  (HTTP/2 only, in-memory data)
└────────┘ └────────┘
```

### Flow

1. The React frontend submits an order via **gRPC-Web** to the WebAPI.
2. The WebAPI (or REST controller) calls the **Inventory Service** to deduct stock.
3. If stock is available, it calls the **Payment Service** to process payment.
4. If both succeed, the order is confirmed.

## Technologies

| Component | Framework | Communication |
|---|---|---|
| Front-Consumer | React 19 + grpc-web | gRPC-Web (via envoy/proxy) |
| grpc.day1.webapi | .NET 8+ ASP.NET Core | REST + gRPC-Web |
| grpc.day1.inventoryService | .NET 8+ ASP.NET Core gRPC | gRPC (HTTP/2) |
| grpc.day1.paymentService | .NET 8+ ASP.NET Core gRPC | gRPC (HTTP/2) |

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- [Node.js 18+](https://nodejs.org/)
- A gRPC-Web proxy (e.g., [Envoy](https://www.envoyproxy.io/)) for production browser usage; for development, CORS + `UseGrpcWeb()` is enabled on the WebAPI.

## Services & Ports

| Service | URL | Type |
|---|---|---|
| Front-Consumer | `http://localhost:3000` | React dev server |
| grpc.day1.webapi | `https://localhost:7299` | gRPC-Web + REST |
| grpc.day1.inventoryService | `https://localhost:7056` | gRPC |
| grpc.day1.paymentService | `https://localhost:7023` | gRPC |

## Getting Started

### 1. Start the back-end services

Run each in its own terminal (order does not matter):

```bash
# Inventory Service
cd grpc.day1.inventoryService
dotnet run

# Payment Service
cd grpc.day1.paymentService
dotnet run

# WebAPI (orchestrator)
cd grpc.day1.webapi
dotnet run
```

### 2. Start the frontend

```bash
cd Front-Consumer
npm install
npm start
```

Open `http://localhost:3000` in your browser.

## API Reference

### REST Endpoint (WebAPI)

**`POST /api/Order/placeOrder`**

```json
{
  "id": 101,
  "userId": 1,
  "item": { "id": 1, "quantity": 2 }
}
```

**Success response:** `200 OK — "Order placed successfully"`  
**Failure response:** `400 Bad Request` with an error message.

### gRPC Service (WebAPI)

**`OrderService.ProcessOrder(OrderRequest) → OrderResponse`**

Defined in `Protos/OrderService.proto` and exposed via gRPC-Web at `https://localhost:7299`.

### Downstream gRPC Services

| Service | RPC | Address |
|---|---|---|
| InventoryService | `DeductStock(DeductStockRequest) → DeductStockResponse` | `https://localhost:7056` |
| PaymentService | `ProcessPayment(ProcessPaymentRequest) → ProcessPaymentResponse` | `https://localhost:7023` |

## Project Structure

```
SignalR Communication/
├── Front-Consumer/                  # React SPA (grpc-web client)
│   ├── src/
│   │   ├── App.js                   # Main order form component
│   │   ├── generated/               # Compiled protobuf/gRPC-Web stubs
│   │   └── protos/order.proto       # Shared proto definition
│   └── package.json
│
├── grpc.day1.inventoryService/      # gRPC Inventory Service
│   ├── Protos/                      # InventoryModels.proto, InventoryService.proto
│   ├── Services/Inventory.cs        # gRPC service implementation
│   └── Data/InventoryData.cs        # In-memory stock data
│
├── grpc.day1.paymentService/        # gRPC Payment Service
│   ├── Protos/                      # PaymentModels.proto, PaymentService.proto
│   ├── Services/Payment.cs          # gRPC service implementation
│   └── Data/PaymentData.cs          # In-memory payment data
│
└── grpc.day1.webapi/                # Orchestrator WebAPI
    ├── Controllers/OrderController.cs   # REST endpoint
    ├── Services/OrderServiceImplementation.cs  # gRPC orchestrator service
    ├── Protos/                       # OrderModels.proto, OrderService.proto
    └── Models/Order.cs               # REST model
```

## Notes

- All data is stored **in-memory** — no database required. Restarting a service resets its data.
- The Kestrel endpoints for `inventoryService` and `paymentService` are configured for **HTTP/2 only** (see `appsettings.json`).
- CORS is configured to allow all origins (`AllowAnyOrigin`) for development convenience.
- The `OrderController` REST endpoint duplicates the gRPC orchestrator logic found in `OrderServiceImplementation.cs`.
