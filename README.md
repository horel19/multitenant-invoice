# Multi-Tenant Invoice & Time Tracking SaaS (MVP)

An end-to-end full-stack SaaS proof-of-concept demonstrating robust multi-tenant data isolation at the database level, a fast and reactive API layer, and an interactive front-end billing dashboard.

This project serves as a functional pipeline MVP—connecting a dockerized **SQL Server 2025** instance, a **.NET 10 Web API**, and an **Angular 21** frontend. It proves the core domain flow of calculating outstanding employer payments based on dynamic hourly rates and locking down finalized billing ledgers.

---

## 🏗️ Architectural & Technical Highlights

* **Automatic Multi-Tenant Data Isolation:** Leverages **EF Core Global Query Filters** (`HasQueryFilter`) in the database context layer. This automatically restricts query results to the active `CurrentTenantId` without requiring developers to append `Where(t => t.TenantId == ...)` across every single controller query.
* **Modern Reactive UI:** Built using **Angular 21** Standalone Components and the new **Angular Signals** (`signal()`) for highly responsive, declarative state management.
* **Automated Environment Seeding:** Includes a preconfigured Docker Compose SQL Server stack complete with raw SQL schema definitions and mock tenant data (`init_invoice_db.sql`) to get the platform running with zero configuration.
* **Billing Finalization & Locking:** Implements an atomic ledger locking mechanism. When a billing period is finalized, outstanding logs are marked `IsInvoiced = true`, preventing double-billing or future modifications.

---

## 🛠️ Tech Stack

| Layer | Technologies Used |
| :--- | :--- |
| **Frontend** | Angular 21, TypeScript, Angular Signals, Standalone Components, Tailwind CSS, Vite, Vitest |
| **Backend** | .NET 10, ASP.NET Core Web API, Entity Framework Core (SQL Server Provider), C# |
| **Database & Infra** | SQL Server 2025, Docker, Docker Compose, Transact-SQL |

---

## 🚀 Quick Start Guide

### 1. Start & Seed the Database
Ensure Docker is running, then start the SQL Server container from the root directory:
```bash
docker-compose up -d
```

Execute the schema definition and seed data inside the container:
```bash
docker exec -i invoice_db sqlcmd -S localhost -U sa -P "abc123???" -C < init_invoice_db.sql
```

### 2. Run the .NET 10 Backend API
Navigate to the backend directory, restore dependencies, and start the development server:
```bash
cd InvoiceBackend
dotnet run
```
*The API will be available locally (usually at `http://localhost:5185` or check console output).*

### 3. Run the Angular Frontend
In a new terminal window, navigate to the frontend folder, install packages, and boot the server:
```bash
cd InvoiceFrontend
npm install
npm start
```
*Open your browser and navigate to **`http://localhost:4200`**.*

---

## 📊 MVP Scope & Features

* **Dynamic Billing Summaries:** The frontend reads outstanding time logs from the database, computes total hours worked, and dynamically updates the calculated total payout in real-time as you adjust the employer's hourly rate input.
* **Ledger Locking:** Finalizing the invoice ledger locks outstanding entries (`IsInvoiced = true`) in the database, demonstrating the core commercial flow.
* **Error & State Handling:** Reactive UI states for loading, network connection failures, empty tenant ledgers, and confirmation alerts.

### 🎯 Roadmap / Future Enhancements
* **Authentication & Authorization:** Integrate JWT-based multi-tenant authentication.
* **Time Log Submission:** Add form inputs for employees to register new timesheet logs directly.
* **PDF Invoice Generation:** Add direct export of finalized ledgers to styled PDF invoices.
