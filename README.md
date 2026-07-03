# eCommerceSolution.InventoryService

A decoupled, event-driven **Inventory Management Microservice** built with .NET Core. This service operates asynchronously within the `eCommerceSolution` ecosystem, consuming order placement events to handle real-time product stock updates and database tracking.

## 🚀 Features

* **Event-Driven Architecture:** Asynchronously consumes `ProductStock` messages published across the ecosystem using **RabbitMQ** and **MassTransit**.
* **Automatic Stock Management:** Listens for backend updates to calculate, update, and persist current warehouse quantities.
* **Database Isolation:** Features a dedicated data layer utilizing **MS SQL Server** and Entity Framework Core to enforce strict transactional ACID compliance for stock levels.
* **Resilient Processing:** Leverages MassTransit's fault-tolerant mechanics to process background message pipelines safely.

---

## 🛠️ Tech Stack

* **Runtime:** .NET Core 8.0 / 9.0
* **Message Broker:** RabbitMQ
* **Transit Framework:** MassTransit
* **Database & ORM:** MS SQL Server & Entity Framework Core (EF Core)
* **Logging:** Microsoft.Extensions.Logging (with structural time-tracking via `Stopwatch`)

---

## ⚙️ Getting Started

### Prerequisites

* [.NET SDK](https://dotnet.microsoft.com/download)
* [Docker Desktop](https://www.docker.com/products/docker-desktop/) (For running localized infrastructure)

### 1. Run Infrastructure via Docker
Ensure you have a running instance of RabbitMQ and MS SQL Server. If you are running this service locally outside of the main `docker-compose` ecosystem, you can launch isolated instances using Docker:

```bash
# Run RabbitMQ with Management Plugin
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management

# Run MS SQL Server (Mapped to port 1434 to prevent conflicts with the Product DB)
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=MangoSecurePassword47!" -p 1434:1433 -d [mcr.microsoft.com/mssql/server:2025-latest](https://mcr.microsoft.com/mssql/server:2025-latest)
