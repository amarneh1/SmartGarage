# SmartGarage – Full-Stack Workshop Management System

SmartGarage is a full-stack workshop (garage) management system built using **Clean Architecture**, **CQRS**, **ASP.NET Core**, **Blazor (Hosted)**, and **.NET Aspire**.

It is designed as a real-world, enterprise-grade system that demonstrates:
- Clean Architecture
- Domain-Driven Design (DDD)
- CQRS with MediatR
- Distributed application orchestration with Aspire
- Blazor-based UI hosted by ASP.NET Core API
- RESTful Web API

This project was built as a technical showcase for evaluation and interviews.

---

## 🧱 Architecture Overview

The solution follows **Clean Architecture** and is split into multiple layers:

- **Domain**  
  Core business logic (Entities, Value Objects, Domain Events, Errors, Result pattern)

- **Application**  
  Use cases, CQRS (Commands & Queries), DTOs, Handlers, Validation

- **Infrastructure**  
  Database, EF Core, external services

- **API (Hosts Blazor UI)**  
  ASP.NET Core Web API and Blazor UI hosting

- **Aspire AppHost**  
  Orchestrates all services, logging, tracing, and dependencies

---

## 🚀 Technologies Used

- .NET 9  
- ASP.NET Core Web API  
- Blazor (Hosted)  
- Entity Framework Core  
- MediatR (CQRS)  
- .NET Aspire  
- OpenTelemetry (Tracing & Logging via Aspire)  
- SQL Server / SQLite (depending on configuration)

---

## 🧩 Solution Structure

```
SmartGarage.Domain
SmartGarage.Application
SmartGarage.Infrastructure
SmartGarage.Api
SmartGarage.AppHost
SmartGarage.ServiceDefaults
```

---

## 🛠 Prerequisites

Before running the project, make sure you have:

- .NET SDK 9.x or higher  
  https://dotnet.microsoft.com

- Visual Studio 2022 or Visual Studio Code

---

## ⚠️ .NET SDK Requirement (Important)

This repository includes a `global.json` file to lock the required .NET SDK version.

- **Aspire AppHost requires .NET SDK 10.0.x**
- Most other projects target **.NET 9.0**

If Aspire fails to start, make sure .NET 10 SDK is installed:
https://dotnet.microsoft.com

---

## ▶ How to Run the Project (with Aspire)

1. Open the solution folder in Visual Studio or VS Code

2. Navigate to the AppHost project:

```
SmartGarage.AppHost
```

3. Run the AppHost:

### Using CLI
```
dotnet run
```

or using Visual Studio  
Set `SmartGarage.AppHost` as Startup Project and press **Run**

---

Aspire will:
- Start the API (which hosts the Blazor UI)
- Configure logging, tracing, and service discovery
- Open the Aspire dashboard

You will see a dashboard showing all running services.

---

## ▶ Run Without Aspire (Optional)

If you want to run the system without Aspire:

### Run the API (this also hosts the Blazor UI)
```
dotnet run --project src/SmartGarage.Api
```

Then open the application using the URL shown in the console output (e.g., `https://localhost:7090`).

---

## 🌐 Accessing the Application

Once Aspire or the API is running:

- Open the Blazor Web UI in your browser using the provided URL
- The API endpoints are available at the same base address

---

## 🔐 Demo Accounts

The system includes pre-configured demo users for evaluation.

### 👨‍💼 Manager Account
- Email: `pm@localhost`
- Password: `pm@localhost`
- Role: Manager

### 👨‍🔧 Worker Account
- Email: `Fadi.labor@localhost`
- Password: `Fadi.labor@localhost`
- Role: Worker

These accounts allow the reviewer to test authorization, role-based access, and system features.

---

## 🧪 Testing the API

You can test endpoints using:
- Swagger UI (if enabled)
- requests.http file
- Postman

---

## 📌 Notes for Reviewers

- This project is built using **real production-grade architecture**, not a simple demo.
- It demonstrates:
  - Clean separation of concerns
  - Domain-driven modeling
  - Result pattern for error handling
  - CQRS with MediatR
  - Aspire-based distributed system setup

---

## 👤 Author

Developed by **Tawfiq Alamarneh**  
Software Developer – .NET & Full-Stack
