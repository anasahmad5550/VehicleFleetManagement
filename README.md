# 🚗 Fleet Management Web Application

A full-stack **Vehicle Fleet Management** system built with **ASP.NET Core (.NET 9)** using **Onion Architecture** and an **Angular 19 + Angular Material** frontend.

It demonstrates secure JWT authentication with BCrypt password hashing, a complete Vehicle CRUD module, and a production-grade data dashboard with server-side **search, column sorting, and pagination**.

---

## ✨ Features

### Authentication & Identity (Part 1)
- Clean **Register** and **Login** screens.
- Passwords hashed with **BCrypt** (work factor 12) before storage — the raw `$2a$...` hash is directly viewable in the database.
- Stateless **JWT bearer tokens** issued on login/registration.
- **Route guarding**: all vehicle screens are protected; unauthenticated users are redirected to `/login`.
- The logged-in user's name & email are shown in the navigation header.

### Vehicle CRUD (Part 2)
Each vehicle has exactly the 10 required properties: **Make, Model, Year, Vehicle Type, Color, VIN (unique), Mileage, Fuel Type, Status, Price**.
- **Create** via a modal form with client-side **and** server-side validation (unique VIN, positive numbers, valid year).
- **Read** in a clean Material data table.
- **Update** via the same modal, pre-populated.
- **Delete** behind an explicit confirmation dialog.

### Search, Sorting & Pagination (Part 3)
- **Global keyword search** across Make, Model, Color, and VIN (debounced, server-side).
- **Column sorting** on every column, ascending/descending.
- **Pagination** with selectable page sizes of **6 and 12**, plus empty-state handling.

---

## 🧱 Architecture (Onion)

```
backend/
├─ FleetManagement.Domain          → Entities, enums (no dependencies — the core)
├─ FleetManagement.Application      → DTOs, service interfaces, business logic, validation
├─ FleetManagement.Infrastructure   → EF Core, repositories, BCrypt, JWT, seeding
└─ FleetManagement.API              → Controllers, middleware, DI composition root
```
Dependencies point **inward**: `API → Infrastructure → Application → Domain`.

**Stack:** ASP.NET Core 9 · EF Core 9 · SQL Server LocalDB · JWT · BCrypt · FluentValidation · Angular 19 · Angular Material · RxJS.

---

## ✅ Prerequisites

| Tool | Version | Notes |
|------|---------|-------|
| [.NET SDK](https://dotnet.microsoft.com/download) | **9.0+** | `dotnet --version` |
| [Node.js](https://nodejs.org) | **20+** | `node --version` |
| [Angular CLI](https://angular.dev) | **19+** | `npm install -g @angular/cli` |
| SQL Server **LocalDB** | (ships with Visual Studio / [SQL Server Express](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb)) | Verify with `sqllocaldb info` |

> **Database:** The connection string in `backend/FleetManagement.API/appsettings.json` targets
> `Server=(localdb)\MSSQLLocalDB;Database=FleetManagementDb`.
> On startup the app **automatically applies EF Core migrations and seeds** the test user + 5 sample vehicles — no manual DB step required.

---

## 🚀 Running the Application

You need **two terminals**: one for the API, one for the Angular app.

### 1. Backend API

```bash
cd backend/FleetManagement.API
dotnet run --launch-profile http
```

- API: **http://localhost:5253**
- Swagger UI: **http://localhost:5253/swagger**

The database is created, migrated, and seeded automatically on first run.

> To apply migrations manually instead:
> ```bash
> dotnet ef database update --project backend/FleetManagement.Infrastructure --startup-project backend/FleetManagement.API
> ```

### 2. Frontend (Angular)

```bash
cd frontend
npm install      # first time only
npm start        # → ng serve
```

- App: **http://localhost:4200** (the API allows CORS from this origin)

---

## 🔑 Default Test User

| Field | Value |
|-------|-------|
| **Email** | `admin@fleet.com` |
| **Password** | `Test@123` |

These credentials are pre-loaded by the database seeder ([`DbSeeder.cs`](backend/FleetManagement.Infrastructure/Persistence/DbSeeder.cs)). You can also register a new account from the UI.

---

## 🔍 Verifying the Hashed Password

Open the database in **SQL Server Object Explorer**, **SSMS**, or **Azure Data Studio**
(`(localdb)\MSSQLLocalDB` → `FleetManagementDb` → `Users`) and inspect the `PasswordHash`
column — you'll see a BCrypt hash beginning with `$2a$12$...`, confirming no plaintext is stored.

Or via CLI:
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -d FleetManagementDb -Q "SELECT Email, PasswordHash FROM Users"
```

---

## 📦 Seeded Sample Data

| Make | Model | Year | Type | Fuel | Status | Price |
|------|-------|------|------|------|--------|-------|
| Toyota | Camry | 2023 | Sedan | Petrol | Available | $24,500 |
| Ford | F-150 | 2022 | Truck | Diesel | Maintenance | $38,900 |
| Tesla | Model 3 | 2024 | Sedan | Electric | Available | $41,990 |
| BMW | X5 | 2021 | SUV | Hybrid | Sold | $47,250 |
| Honda | Odyssey | 2020 | Van | Petrol | Available | $28,750 |

---

## 🔌 API Reference

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/auth/register` | — | Create account, returns JWT |
| POST | `/api/auth/login` | — | Authenticate, returns JWT |
| GET | `/api/auth/me` | ✅ | Current user |
| GET | `/api/vehicles` | ✅ | Paged list — `?search=&sortBy=&sortDir=&page=&pageSize=` |
| GET | `/api/vehicles/{id}` | ✅ | Single vehicle |
| POST | `/api/vehicles` | ✅ | Create |
| PUT | `/api/vehicles/{id}` | ✅ | Update |
| DELETE | `/api/vehicles/{id}` | ✅ | Delete |
