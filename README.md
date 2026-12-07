# Sunwin Inventory

**Inventory, sales and accounting system for an import and wholesale business, built with ASP.NET Core 8 MVC, Entity Framework Core and SQL Server.**

Sunwin Inventory runs the day-to-day operations of Sunwin Ltd., a plastic and electrical insulation trader. It tracks imported shipments with landed cost in RMB and BDT, keeps stock per warehouse, issues sales invoices with **FIFO stock costing**, manages customer receivables, and produces a fund book, income statement and balance sheet. Access is controlled by a **role-based permission system** down to view, create, edit and delete for each menu.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4)
![EF Core](https://img.shields.io/badge/EF%20Core-8.0-6DB33F)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)

---

## Live Demo

| | |
|---|---|
| **URL** | [sunwininventory.runasp.net](http://sunwininventory.runasp.net/Account/Login) |
| **Username** | `admin` |
| **Password** | `00000` |

> Demo data is for testing only. Please don't delete records or change the password, so the demo keeps working for the next visitor.

---

## Screenshots

| Dashboard | Sales Entry |
|---|---|
| ![Dashboard](docs/screenshots/dashboard.png) | ![Sales Entry](docs/screenshots/sales-entry.png) |

| Invoice (PDF) | Stock Movement Report |
|---|---|
| ![Invoice](docs/screenshots/invoice.png) | ![Stock Movement](docs/screenshots/stock-movement.png) |

| Menu Access (Role Permissions) | Login |
|---|---|
| ![Menu Access](docs/screenshots/menu-access.png) | ![Login](docs/screenshots/login.png) |

---

## Technical Highlights

- **Layered architecture:** Controller → Service → Repository → EF Core `DbContext`, with every service and repository behind an interface and registered through dependency injection.
- **FIFO stock costing:** a sale draws stock from the oldest purchase lots first. Each lot used is saved as its own invoice line linked to the original purchase, so cost of goods sold is exact per lot. The whole sale runs in one database transaction and rolls back if stock is short.
- **Landed cost calculation:** each purchase line stores price in RMB and BDT, exchange rate, import tax per kg, and cost per kg, per lb and per piece.
- **Role-based access control:** one `MenuCatalog` class defines every menu, its routes and its permission key. A global action filter checks the session and the role's View/Create/Edit/Delete flag before any action runs. Denied `GET` requests show an Access Denied page; denied `POST` requests return HTTP 403.
- **Financial statements built from operational data:** the income statement combines sales revenue, FIFO cost of goods sold and fund-book expenses. The balance sheet values stock at landed cost and adds receivables and cash, bank and mobile wallet balances.
- **Document generation:** invoices, customer statements and payment receipts as PDF with QuestPDF. Every report exports to Excel with ClosedXML, and purchases can be imported from the client's Excel sheet.
- **Security basics:** session authentication, anti-forgery tokens on forms, a protected Administrator role, and a forced password change on first login.

---

## Features

### Master Setup
- **Warehouse, Product Category, Product Name, Supplier**
- **Shipment:** shipment number and type, vessel, container number, bill of lading number, shipment and arrival dates
- **Purchase Entry:** manual entry or Excel upload with a review step before saving

### Sales
- **Sales Entry:** live stock lookup by warehouse, product, size and colour. Units in pieces, kg, lbs or square feet. Discount, VAT, AIT, cutting and delivery charges. Payment by cash, bank, bKash or Nagad
- **Invoice Print:** invoice list, HTML invoice view, PDF download
- **Receivables:** customer-wise dues, customer ledger, PDF statement, multi-sheet Excel export
- **Customer Payments:** record payments against dues, with PDF receipts

### Accounts
- **Fund Book:** cash, bank and wallet entries under fixed heads, opening balances, and automatic entries for daily sales income and due collections
- **Income Statement:** for any date range
- **Balance Sheet:** as of any date

### Reports (all exportable to Excel)
- Purchase Report
- Sales Report and Sales Register (with payment method split)
- Stock Report
- Monthly Stock Movement (opening, arrivals, sales, closing, per-warehouse view, daily sales columns)

### Administration
- Designations, Roles, Users
- **Menu Access:** set View/Create/Edit/Delete for each role and menu

### Dashboard
- Today's and this month's sales, total receivables, product/customer/warehouse counts, 7-day sales trend, low-stock list

---

## Tech Stack

| Area | Technology |
|---|---|
| Backend | ASP.NET Core 8 MVC, C# |
| Data access | Entity Framework Core 8 (database-first) |
| Database | Microsoft SQL Server |
| Frontend | Razor views, Bootstrap 5, Bootstrap Icons, jQuery, jQuery Validation |
| PDF | QuestPDF |
| Excel | ClosedXML |
| Mapping | AutoMapper |
| Authentication | ASP.NET Core Session with a custom global authorization filter |

---

## Architecture

```
Browser
   │
   ▼
SessionAuthorizeAttribute  ── checks login + role permission for every request
   │
   ▼
Controller  ──>  Service (business rules)  ──>  Repository (EF Core queries)  ──>  SQL Server
                    │
                    └── Pdf services (QuestPDF)
```

### Project structure

```
SunwinInventory/
├── Database/
│   └── RoleMenuPermissions.sql         # Permission table and seed data
└── SunwinInventory/
    ├── Authorization/MenuCatalog.cs    # Menus, routes and permission keys
    ├── Controllers/                    # One controller per module
    ├── Data/SunwinInventoryContext.cs  # EF Core DbContext
    ├── DTOs/                           # View models, grouped by module
    ├── Filters/SessionAuthorizeAttribute.cs
    ├── Models/                         # EF Core entities
    ├── Repositories/                   # Data access + interfaces
    ├── Services/                       # Business logic + interfaces
    │   └── Pdf/                        # Invoice, statement, receipt PDFs
    ├── Views/                          # Razor views
    └── Program.cs                      # DI and middleware setup
```

---

## How It Works

### Purchase to stock
1. A **shipment** is created for each import.
2. **Purchase lines** are entered against the shipment, supplier and warehouse, with landed cost calculated per line.
3. Each purchase line creates a **stock lot** in `StockLedger` with its quantity, weight, unit cost and purchase date.

### Sale with FIFO
1. The user picks a warehouse and product; available lots are loaded by AJAX.
2. On save, quantity is taken from the oldest lots first.
3. One `SalesDetail` row is saved per lot used, linked to its `PurchaseDetailId`.
4. Invoice total = line totals − discount + VAT + AIT + cutting charge + delivery charge. Due = total − amount received.

### Permission check
| Request | Permission needed |
|---|---|
| `GET` any page of a menu | View |
| `POST` Delete | Delete |
| `POST` a create action | Create |
| `POST` an edit action | Edit |

Users in the `Administrator` role have full access.

---

## Getting Started

### Requirements
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server 2019 or later (Express and LocalDB work)
- Visual Studio 2022, or VS Code with C# Dev Kit

### 1. Clone

```bash
git clone https://github.com/somiyaPrity/SunwinInventory.git
cd SunwinInventory
```

### 2. Create the database

```bash
sqlcmd -S <your-server> -Q "CREATE DATABASE SunwinInventoryDB"
sqlcmd -S <your-server> -d SunwinInventoryDB -E -i Database/schema.sql
sqlcmd -S <your-server> -d SunwinInventoryDB -E -i Database/RoleMenuPermissions.sql
```

`schema.sql` creates all tables and a default Administrator user. `RoleMenuPermissions.sql` creates the permission table and gives existing roles view access.

### 3. Set the connection string

Use User Secrets so the connection string stays out of the repository:

```bash
cd SunwinInventory
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=SunwinInventoryDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

Or edit `ConnectionStrings:DefaultConnection` in `appsettings.Development.json`. In production, set the environment variable `ConnectionStrings__DefaultConnection`.

### 4. Run

```bash
dotnet restore
dotnet run --launch-profile https
```

Open **https://localhost:7131** and sign in with the default Administrator account. You'll be asked to change the password on first login.

---

## Configuration

| Setting | Location | Default |
|---|---|---|
| Connection string | `ConnectionStrings:DefaultConnection` | None (must be set) |
| Session timeout | `Program.cs` | 8 hours |
| Max form fields / upload size | `Program.cs` | 10,000 fields / 100 MB |
| QuestPDF licence | `Program.cs` | Community |

---

## Roadmap

- Hash passwords with ASP.NET Core `PasswordHasher<T>`
- Lock accounts automatically after repeated failed logins
- Move to EF Core migrations
- Unit tests for FIFO costing and financial reports
- Stock transfer between warehouses

---

## Author

**Somiya Prity**: [GitHub](https://github.com/somiyaPrity)
