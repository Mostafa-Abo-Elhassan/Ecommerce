# 🚀 Boilerplate .NET API – Onion Architecture

This is a complete **Boilerplate Project** built with **Onion Architecture** for **ASP.NET Core API**.  
The goal is to provide a ready-to-use **Basic Setup** so you can focus on business logic instead of repeating the same configurations every time.  

---

## 🔹 Features
- Onion Architecture + Repository & Unit of Work  
- JWT Authentication & Authorization  
- Register / Login / Forgot Password / OTP Verification / Google Login  
- Refresh Token  
- Swagger Documentation ready  
- Structured Foldering (Presentation, Repository, Data, …)  
- Ready for Extension & Scaling  

---

## 📂 Layer by Layer Breakdown

### 🟢 Presentation Layer
- Controllers (Ready for REST APIs)  
- Swagger (API Documentation ready)  
- Logs Folder (Centralized Logging ready)  

### 🔵 Application Layer
- CQRS Pattern (Queries & Commands separated)  
- MediatR (Request/Response handling)  
- FluentValidation (Validation layer ready)  
- Middleware (Exception / Error Handling)  
- Response Handler (Standardized API responses)  
- AutoMapper Configurations ready  
- SignalR Hubs (Real-time communication)  

### 🟡 Infrastructure Layer
- AuthRepository (Authentication implementation)  
- Generic Repository Pattern implemented  
- UnitOfWork (Transaction management)  
- ServiceRegistration (Dependency Injection ready)  
- EF Core Data Context  
- EF Core Migrations ready  
- SQL Database Integration  

### 🟠 Domain Layer
- ServiceRegistration (Dependency Injection ready)  
- Entities  

### 🔴 Cross-cutting Concerns
- Authentication Endpoints:  
  - JWT Authentication  
  - OTP (Forgot / Verify)  
  - Google Login  
  - Refresh Token  
  - Password Management (Reset / Change)  

### 🟣 Test Layer
- xUnit + Moq setup  
- Unit & Integration Tests Project ready  

---

## 💡 Goal
To make starting a new project faster by having all **essential setup ready** out of the box.  

---

## 📌 Getting Started

### 1️⃣ Clone the Repository
```bash
git clone https://github.com/your-username/boilerplate-dotnet-api.git
