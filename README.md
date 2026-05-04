# RestaurantOS — WinForms Desktop Application

A complete Restaurant Management System built with C# (.NET 8), WinForms, and Entity Framework Core + SQLite.

---

## Requirements

| Tool | Version |
|------|---------|
| .NET SDK | 8.0 or later |
| Windows | 10 / 11 |
| Visual Studio | 2022 (any edition) OR `dotnet` CLI |

Download .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8

---

## Quick Start (Command line)

```bash
cd RestaurantOS
dotnet restore
dotnet run
```

That's it. The SQLite database (`restaurant.db`) is created automatically on first run.

---

## Quick Start (Visual Studio)

1. Open `RestaurantOS.sln`
2. Press **F5** or click **Start**

---

## Default login credentials

| Role  | Username | Password   |
|-------|----------|------------|
| Admin | admin    | admin123   |
| Cashier | cashier | cashier123 |

---

## Features

- **Dashboard** — live stats, recent orders, top-selling products, 7-day revenue chart
- **New order (POS)** — menu grid with category filter, cart with qty controls, payment method, charge button
- **Orders history** — filterable by date and status
- **Products** — add, edit, soft-delete products with category management
- **Inventory** — stock levels, low-stock/out-of-stock alerts, restock dialog
- **Reports** — daily KPIs, bar chart, printable report
- **Users** — create cashiers/admins, activate/deactivate accounts
- **Settings** — restaurant info and system preferences

---

## Project structure

```
RestaurantOS/
├── Models/
│   ├── Enums/Enums.cs          # OrderStatus, PaymentMethod, UserRole
│   └── Models.cs               # All EF entity classes
├── Data/
│   └── RestaurantDbContext.cs  # EF Core context + Fluent API config
├── Services/
│   ├── AuthService.cs          # Login, user management, BCrypt
│   ├── OrderService.cs         # Order creation, stats, history
│   ├── DatabaseSeeder.cs       # Seed data on first run
│   └── ProductInventoryReportService.cs
├── Forms/
│   ├── UIHelper.cs             # Shared colours, fonts, control factories
│   ├── LoginForm.cs
│   ├── MainForm.cs             # Shell with sidebar navigation
│   ├── DashboardPage.cs
│   ├── NewOrderPage.cs
│   ├── OrdersPage.cs
│   ├── ProductsPage.cs
│   ├── InventoryPage.cs
│   ├── ReportsPage.cs
│   └── UsersSettingsPage.cs
└── Program.cs
```

---

## Database

SQLite file is stored next to the executable:  
`bin\Debug\net8.0-windows\restaurant.db`

To reset: delete `restaurant.db` and restart the app. It will be recreated with seed data.
