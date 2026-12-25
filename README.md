# Supermarket Production Line Inventory System

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat-square&logo=dotnet)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC%20%26%20API-512BD4?style=flat-square)
![SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core%20%2B%20Dapper-CC2927?style=flat-square&logo=microsoftsqlserver)

A **Production Line Supermarket & Rack Inventory Management System** built with ASP.NET Core 9. Designed for electronics manufacturing lines to manage MPN-to-rack mapping, QR-code-driven scan transactions, project component allocation, and real-time stock traceability.

## Key Features

- **Rack & Bin Management:** Bulk rack creation (`RackController`) and granular MPN-to-location quantity tracking (`ComponentMPNLocation`).
- **QR Code Generation & Scan Transactions:** Dynamic QR label rendering (`QRCoder` / `QRController`) paired with fast barcode/QR scan check-in and check-out workflows (`TransactionController`).
- **Project & Model Component Mapping:** Links electronic components and Manufacturer Part Numbers (MPNs) to production projects (`ProjectController`, `ComponentController`).
- **Excel Export & Reporting:** Seamless inventory and transaction reporting via `ClosedXML`.
- **Hybrid Data Access:** Combines Entity Framework Core 9 for schema migrations and transactional models with `Dapper` for high-speed analytical queries.
- **Secure Auth & Logging:** BCrypt password hashing (`BCrypt.Net-Next`) and structured `Serilog` console/file logging.

## Tech Stack

| Layer | Technology |
| :--- | :--- |
| **Backend** | ASP.NET Core 9.0 MVC & REST API (C#) |
| **Database & ORM** | SQL Server, Entity Framework Core 9, Dapper |
| **QR & Excel** | QRCoder, ClosedXML |
| **Security & Logging** | BCrypt.Net-Next, Serilog |

## Getting Started

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server instance

### Configuration
Set your connection string via `dotnet user-secrets` or `appsettings.json`:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=InventoryProduction_DB;User ID=YOUR_USER;Password=YOUR_PASS;Encrypt=True;TrustServerCertificate=True;"
```

### Run Locally

```bash
dotnet restore
dotnet ef database update
dotnet run
```

## Author

**Bhakti Pradana** — Full-Stack Software Engineer
