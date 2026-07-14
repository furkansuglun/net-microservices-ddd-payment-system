# PaymentSystem_

# 💳 Payment Microservices System

Microservices architecture for payment processing, built with **.NET 10**, **DDD**, **Clean Architecture**, and **Event-Driven** design principles.

> Developed as a portfolio project demonstrating real-world patterns used in high-volume payment systems.

---

## 🏗️ Architecture Overview

```
Client (Mobile/Web)
        ↓ HTTP
   [ApiGateway:5000]          ← Ocelot — single entry point
        ↓ HTTP routing
┌───────────────────────────────────────┐
│                                       │
▼                                       ▼
[PaymentService:5001]        [MerchantService:5002]
Clean Architecture           Domain Driven Design (DDD)
CQRS + MediatR               Aggregate Root, Domain Events
PostgreSQL                   PostgreSQL
        ↓ RabbitMQ (Event-Driven)
[NotificationService:5003]   ← Lightweight Event Consumer
MongoDB + MockEmail
```

Each microservice owns its own database — no shared data stores.

---

## 🎯 Design Decisions

| Service | Internal Architecture | Why? |
|---|---|---|
| PaymentService | Clean Architecture + CQRS | Clear layer separation, testability |
| MerchantService | DDD | Complex business rules, lifecycle management |
| NotificationService | Lightweight | Simple consumer, no overhead needed |

> **This is the power of microservices** — each service independently chooses its own architecture.

---

## 🛠️ Tech Stack

### Backend
- **.NET 10** / ASP.NET Core Web API
- **MediatR** — CQRS (Command/Query separation)
- **Entity Framework Core** — ORM
- **Ocelot** — API Gateway

### Messaging
- **RabbitMQ** — Integration events, ACK/NACK, Dead Letter Queue (DLQ)
- Event-Driven communication between services

### Databases
- **PostgreSQL** — PaymentService, MerchantService (ACID transactions)
- **MongoDB** — NotificationService (flexible schema, TTL index — auto-delete after 90 days)
- **Redis** — Cache-Aside Pattern (query acceleration)

### DevOps
- **Docker Compose** — full local infrastructure
- **Git** / PR review workflow

---

## 📐 Key Patterns & Concepts

### Domain Driven Design (DDD)
- **Aggregate Root** — `Payment`, `Merchant` as entry points
- **Value Objects** — `Money`, `CardNumber` (Luhn algorithm), `TaxNumber`
- **Domain Events** — `PaymentCreatedDomainEvent`, `PaymentCompletedDomainEvent`
- **Domain Services** — `MerchantOnboardingService`

### CQRS + MediatR
```csharp
// Command — changes data
InitiatePaymentCommand → InitiatePaymentHandler

// Query — reads only
GetPaymentQuery → GetPaymentHandler (with Redis cache)
```

### Chain of Responsibility — Fraud Check
```
Request → BlacklistHandler → LimitHandler → VelocityHandler → Allowed/Denied
```

### Event-Driven Flow
```
PaymentService completes payment
    → publishes PaymentCompletedEvent to RabbitMQ
    → NotificationService consumes event
    → Sends email notification
    → Saves to MongoDB
    → ACK sent to RabbitMQ
```

### ACK / NACK / Dead Letter Queue
- `autoAck: false` — manual acknowledgment
- On success → `BasicAck` → RabbitMQ deletes message
- On first failure → `BasicNack(requeue: true)` → retry
- On second failure → `BasicNack(requeue: false)` → goes to DLQ
- DLQ → developer inspects and fixes

### Cache-Aside Pattern (Redis)
```
Query received
    → Check Redis first
    → Cache hit? Return immediately
    → Cache miss? Query PostgreSQL → store in Redis → return
```

### MongoDB TTL Index
```javascript
// Notifications auto-deleted after 90 days (GDPR compliance)
expireAfterSeconds: 7776000
```

---

## 🚀 Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Visual Studio 2022](https://visualstudio.microsoft.com/)

### 1. Start Infrastructure

```bash
docker-compose up -d
```

This starts:
| Service | URL |
|---|---|
| PostgreSQL (PaymentService) | localhost:5432 |
| PostgreSQL (MerchantService) | localhost:5433 |
| RabbitMQ | localhost:5672 |
| RabbitMQ Management UI | http://localhost:15672 (admin/secret) |
| Redis | localhost:6379 |
| MongoDB | localhost:27017 |
| Kafka UI | http://localhost:8080 |

### 2. Run Migrations

```bash
# Package Manager Console
# Default project: PaymentService.Infrastructure
Add-Migration InitialCreate -StartupProject PaymentService.API
Update-Database -StartupProject PaymentService.API

# Default project: MerchantService.Infrastructure
Add-Migration InitialCreate -StartupProject MerchantService.API
Update-Database -StartupProject MerchantService.API
```

### 3. Run Services

Set Multiple Startup Projects in Visual Studio:
- `PaymentService.API` → Start
- `MerchantService.API` → Start
- `NotificationService.API` → Start
- `ApiGateway` → Start

Press **F5**

### 4. Test

```
PaymentService Swagger:    https://localhost:5001/swagger
MerchantService Swagger:   https://localhost:5002/swagger
ApiGateway:                http://localhost:5000
RabbitMQ UI:               http://localhost:15672
```

**Create a payment:**
```json
POST /api/payments
{
  "amount": 250.00,
  "currency": "TRY",
  "cardNumber": "4532015112830366",
  "merchantId": "merchant-001"
}
```

**Complete the payment:**
```json
POST /api/payments/{paymentId}/complete
{
  "transactionReference": "TXN-001"
}
```

**Watch the magic:**
- RabbitMQ UI → Queues → messages flow through
- NotificationService logs → email mock sent
- MongoDB → notification record created with TTL

---

## 📁 Project Structure

```
PluxeePaymentSystem/
├── docker-compose.yml
├── src/
│   ├── ApiGateway/                    ← Ocelot
│   └── Services/
│       ├── PaymentService/
│       │   ├── PaymentService.Domain/         ← Entities, ValueObjects, Events
│       │   ├── PaymentService.Application/    ← CQRS, Handlers, FraudCheck
│       │   ├── PaymentService.Infrastructure/ ← EF Core, RabbitMQ, Redis
│       │   └── PaymentService.API/            ← Controllers, Middleware
│       ├── MerchantService/
│       │   ├── MerchantService.Domain/        ← DDD Aggregates, Domain Services
│       │   ├── MerchantService.Infrastructure/
│       │   └── MerchantService.API/
│       └── NotificationService/
│           ├── NotificationService.Domain/
│           ├── NotificationService.Application/ ← RabbitMQ Consumer
│           ├── NotificationService.Infrastructure/ ← MongoDB
│           └── NotificationService.API/
└── tests/
    ├── PaymentService.Domain.Tests/
    └── PaymentService.Application.Tests/
```

---

## 🧪 Test Card Numbers (Luhn Valid)
```
4532015112830366
4916338506082832
4929210068768203
```

---

## 📊 Database Design

### PaymentService (PostgreSQL)
```sql
payments
├── Id (UUID, PK)
├── amount (decimal 18,2)
├── currency (varchar 3)
├── card_number (varchar 16)
├── Status (varchar 20)
├── MerchantId (varchar 100)
├── CreatedAt, UpdatedAt
├── TransactionReference
└── FailureReason

Indexes:
├── ix_payments_merchant
├── ix_payments_status
├── ix_payments_merchant_date (composite)
└── ix_payments_pending_created (partial — WHERE Status = 'Pending')
```

### NotificationService (MongoDB)
```json
{
  "_id": "UUID",
  "PaymentId": "UUID",
  "MerchantId": "string",
  "Status": "Sent|Failed|Pending",
  "Message": "string",
  "CreatedAt": "datetime",  ← TTL Index (90 days)
  "SentAt": "datetime"
}
```

---

## 🔒 Security Highlights

- Card numbers stored **masked** (`****-****-****-1234`)
- **Luhn algorithm** validation on card input
- **Rate limiting** ready (via Ocelot)
- SQL Injection protected (EF Core parameterized queries)
- Sensitive data never logged

---

## 👤 Author

**Furkan Süğlün** — Senior Software Engineer  
[GitHub](https://github.com/furkansuglun) · [LinkedIn](https://linkedin.com/in/furkan-süğlün-46a338123) · suglunfurkan@gmail.com
