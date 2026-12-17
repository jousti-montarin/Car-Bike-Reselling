# Car & Bike Reselling Franchise Management System

> A complete desktop **Franchise Management & E-Commerce Reselling System** built with **C# Windows Forms (.NET 10)**, **ADO.NET (`Microsoft.Data.SqlClient`)**, and **Microsoft.Extensions.Configuration.Json** / **Microsoft SQL Server**, architected with a clean **3-Layer Architecture (UI → BLL → DAL)** and pre-loaded with a realistic **Bangladeshi Franchise Dataset** (`Dhaka`, `Chattogram`, `Sylhet`).

*(সম্পূর্ণ বাংলা গাইডলাইনের জন্য দেখুন: [README.bn.md](README.bn.md))*

---

## Table of Contents

1. [Project Overview & Business Context](#1-project-overview--business-context)
2. [Technology Stack & Project Metadata](#2-technology-stack--project-metadata)
3. [System Architecture (3-Layer Design)](#3-system-architecture-3-layer-design)
4. [Complete Project Structure](#4-complete-project-structure)
5. [User Roles & Role-Based Access Control (RBAC)](#5-user-roles--role-based-access-control-rbac)
6. [Database Design & Entity-Relationship (ER) Diagram](#6-database-design--entity-relationship-er-diagram)
7. [Data Dictionary & Table Specifications](#7-data-dictionary--table-specifications)
8. [Transactional Checkout Stored Procedure (`sp_Checkout`)](#8-transactional-checkout-stored-procedure-sp_checkout)
9. [Core System Workflows & Behavioral Diagrams](#9-core-system-workflows--behavioral-diagrams)
10. [Domain Models & Cross-Cutting Helpers](#10-domain-models--cross-cutting-helpers)
11. [Data Access Layer (DAL) Reference](#11-data-access-layer-dal-reference)
12. [Business Logic Layer (BLL) Reference](#12-business-logic-layer-bll-reference)
13. [UI Design System & Screen Catalog](#13-ui-design-system--screen-catalog)
14. [Bangladeshi Demo Dataset & Credentials](#14-bangladeshi-demo-dataset--credentials)
15. [Installation, SQL Server Setup & Running Guide](#15-installation-sql-server-setup--running-guide)
16. [Security, Non-Functional Requirements & Backup/Restore](#16-security-non-functional-requirements--backuprestore)
17. [Functional Verification & Test Checklist](#17-functional-verification--test-checklist)
18. [Troubleshooting Common Issues](#18-troubleshooting-common-issues)

---

## 1. Project Overview & Business Context

The **Car & Bike Reselling Franchise Management System** is a multi-branch desktop application designed for a used-vehicle reselling company operating under a franchise business model in Bangladesh (`AutoHub Dhaka`, `AutoHub Chattogram`, and `AutoHub Sylhet`).

Because every used car and motorcycle is a **unique physical asset** (Quantity = 1 per Vehicle ID, identified by its unique BRTA registration number), the system enforces strict single-unit inventory control, branch-level administrative isolation, atomic transactional checkouts, and delivery-gated customer reviews.

### Core System Capabilities

- **Company Headquarters (`SuperAdmin` / CEO)**:
  - Creates, edits, and activates/deactivates regional franchises along with each franchise's royalty/commission percentage (`CommissionPct`).
  - Creates and manages Franchise `Admin` accounts, assigning each admin to exactly one franchise.
  - Manages master vehicle brands (`Car` and `Bike`).
  - Monitors company-wide KPIs (active franchises, stock count, orders, total revenue in BDT, average rating), franchise royalty rankings, monthly sales trends, and top brands.
  - Moderates customer reviews across all franchises and exports company-wide reports to CSV.

- **Franchise Showroom (`Admin` / Branch Manager)**:
  - Manages inventory exclusively for their assigned franchise (`WHERE FranchiseId = @FranchiseId`): add, edit, soft-delete (`IsActive = 0`), attach local vehicle images, and manage availability (`Available`, `Reserved`, `Sold`).
  - Processes customer orders for their franchise (`Pending` → `Confirmed` → `Delivered` or `Cancelled`, automatically restoring vehicle availability on cancellation).
  - Replies to or hides/unhides reviews left on their franchise's vehicles.
  - Views branch-specific KPIs and exports branch reports to CSV.

- **End Buyer (`Customer`)**:
  - Self-registers with email, phone, and salted PBKDF2-SHA256 password hashing.
  - Browses and searches available cars and bikes across all active franchises using 11 combinable filters and 6 sorting modes.
  - Inspects complete vehicle specifications, showroom contact info, images, and verified customer reviews.
  - Maintains a persistent database cart (`Carts` + `CartItems`) that prevents duplicate additions and blocks non-available vehicles.
  - Checks out via a single database transaction (`dbo.sp_Checkout`) with support for `COD`, `BankTransfer`, `Card`, `bKash`, and `Nagad` (automatically creating separate franchise orders if a cart spans multiple branches).
  - Tracks order status and writes/edits/deletes 1–5 star reviews **only after** an order reaches `Delivered`.

---

## 2. Technology Stack & Project Metadata

| Component | Technology / Package | Version / Configuration | Purpose |
|---|---|---|---|
| **Runtime & SDK** | .NET Windows Desktop | `net10.0-windows` | Target framework configured in `Car & Bike Reselling.csproj` |
| **Language** | C# | Nullable enabled, Implicit Usings enabled | Core application logic across UI, BLL, DAL, Models, Helpers |
| **UI Framework** | Windows Forms (WinForms) | High-DPI via `ApplicationConfiguration.Initialize()` | Desktop interface with strict 3-color theme (`White`, `Black`, `Blue`) |
| **Database Engine** | Microsoft SQL Server | SQL Server 2019 / 2022 / Express / LocalDB | Relational database `CarBikeFranchiseDB` (10 tables + `sp_Checkout`) |
| **Database Driver** | `Microsoft.Data.SqlClient` | `8.0.0` (NuGet) | Parameterized ADO.NET connectivity, transactions, stored procedures |
| **Configuration** | `Microsoft.Extensions.Configuration.Json` | `11.0.0` (NuGet) | Loads `ConnectionStrings:DefaultConnection` from `appsettings.json` |
| **Password Security** | `System.Security.Cryptography` | PBKDF2-SHA256 (`16`-byte salt, `100,000` iterations) | Salted password hashing & constant-time verification |
| **Root Namespace** | `Car___Bike_Reselling` | Configured in `.csproj` | Preserves compatibility with existing WinForms Designer files |

---

## 3. System Architecture (3-Layer Design)

The application follows a strict **3-Layer Architecture** supported by shared **Domain Models** and **Cross-Cutting Helpers**. Forms never execute SQL queries directly; they communicate exclusively with **BLL Services**, which enforce role-based access control (RBAC) and business validation before delegating to **DAL Repositories**, which execute parameterized SQL via `DbHelper`.

```mermaid
flowchart TD
    subgraph UI["Presentation Layer (Windows Forms - 3-Color Theme)"]
        Login["Login & RegisterForm"]
        Main["MainContainer (Role Menu Shell)"]
        SAUI["SuperAdmin Forms: SADashboard, Franchise, AdminUser, Brand"]
        ADUI["Admin Forms: AdminDashboard, VehicleForm, OrderManageForm"]
        CUUI["Customer Forms: Browse, VehicleDetail, Cart, Checkout, MyOrders, Review"]
        RPUI["Reports & Diagnostics: ReportViewerForm, DatabaseTestForm"]
    end

    subgraph BLL["Business Logic Layer (BLL/Services)"]
        AuthS["AuthService (RBAC + Lockout)"]
        FranS["FranchiseService"]
        BrandS["BrandService"]
        VehS["VehicleService (Admin Scope)"]
        CartS["CartService"]
        OrdS["OrderService"]
        RevS["ReviewService (Delivery Gate)"]
        RepS["ReportService"]
    end

    subgraph DAL["Data Access Layer (DAL)"]
        Helper["DbHelper (appsettings.json + SqlClient + TestConnection)"]
        Repos["8 Repositories: User, Franchise, Brand, Vehicle, Cart, Order, Review, Report"]
    end

    subgraph DB["Microsoft SQL Server (CarBikeFranchiseDB)"]
        Tables["10 Relational Tables + 2 Performance Indexes"]
        Proc["Stored Procedure: dbo.sp_Checkout"]
    end

    subgraph Shared["Cross-Cutting Helpers & Models"]
        Models["10 POCO Models (Models/*.cs)"]
        Helpers["Session, PasswordHasher, Validator, UiTheme, DatabaseSeeder"]
    end

    Login --> AuthS
    Main --> SAUI
    Main --> ADUI
    Main --> CUUI
    Main --> RPUI
    SAUI --> BLL
    ADUI --> BLL
    CUUI --> BLL
    RPUI --> RepS

    AuthS --> Repos
    FranS --> Repos
    BrandS --> Repos
    VehS --> Repos
    CartS --> Repos
    OrdS --> Repos
    RevS --> Repos
    RepS --> Repos

```

### Architectural Layer Responsibilities

1. **Presentation Layer (`Forms/` & root WinForms)**:
   - Captures user input, displays tabular and card/summary data, triggers BLL actions, and presents friendly feedback dialogs.
   - Applies the 3-color palette uniformly through `UiTheme.ApplyToForm(this)`.
2. **Business Logic Layer (`BLL/Services/`)**:
   - Enforces `Session.CurrentUser` role authorization (`SuperAdmin`, `Admin`, `Customer`) independently of the UI (`NFR-01`).
   - Enforces franchise data scoping (`Admin` can only mutate vehicles and orders belonging to `Session.CurrentUser.FranchiseId`).
   - Enforces business rules: 5-attempt / 15-minute account lockout, delivery-gated reviews, empty-cart checks, and stale-cart cleanup on `SqlException 50001`.
3. **Data Access Layer (`DAL/DbHelper.cs` & `DAL/Repositories/`)**:
   - Reads the connection string dynamically from `appsettings.json` in `AppContext.BaseDirectory`.
   - Wraps every connection and command in `using` blocks to guarantee deterministic disposal.
   - Uses parameterized `SqlCommand` queries (`SqlParameter[]`) and `CommandType.StoredProcedure` exclusively to prevent SQL injection (`NFR-02`).

---

## 4. Complete Project Structure

```text
Car & Bike Reselling/
│
├── Car & Bike Reselling.csproj              # .NET 10 WinForms project + NuGet references
├── appsettings.json                         # Externalized SQL Server connection string
├── Program.cs                               # Application entry point + DatabaseSeeder call
├── Login.cs / Login.Designer.cs             # Branded 3-color login screen + demo guide
├── AdminDashboard.cs / .Designer.cs         # Franchise Admin KPI & sales overview form
├── README.md                                # Project documentation & SRS architecture guide
│
├── Assets/                                  # Directory reserved for vehicle/brand media assets
│
├── Database/
│   └── CarBikeFranchiseDB.sql               # Complete idempotent DDL + sp_Checkout + BD seed data
│
├── Helpers/
│   ├── DatabaseSeeder.cs                    # Seeds BD users (PBKDF2), orders, payments, reviews
│   ├── PasswordHasher.cs                    # Salted PBKDF2-SHA256 hash & constant-time verify
│   ├── Session.cs                           # Holds logged-in User session state & Clear()
│   ├── UiTheme.cs                           # Enforces White background, Black text, Blue headers/buttons
│   └── Validator.cs                         # Email, non-empty, positive decimal, rating validators
│
├── Models/
│   ├── Brand.cs                             # BrandId, BrandName, VehicleType
│   ├── Cart.cs                              # CartId, CustomerId, CreatedAt
│   ├── CartItem.cs                          # CartItemId, CartId, VehicleId, AddedAt
│   ├── Franchise.cs                         # FranchiseId, Name, City, Address, Phone, LicenseNo, CommissionPct
│   ├── Order.cs                             # OrderId, CustomerId, FranchiseId, OrderDate, TotalAmount, Status
│   ├── OrderItem.cs                         # OrderItemId, OrderId, VehicleId, UnitPrice
│   ├── Payment.cs                           # PaymentId, OrderId, Method, Amount, Status, PaidAt
│   ├── Review.cs                            # ReviewId, VehicleId, CustomerId, Rating, Comment, AdminReply
│   ├── User.cs                              # UserId, FullName, Email, PasswordHash, Role, FranchiseId, Lockout
│   └── Vehicle.cs                           # VehicleId, FranchiseId, BrandId, Specs, Price, RegistrationNo, Status
│
├── DAL/
│   ├── DbHelper.cs                          # SqlConnection factory, parameterized helpers, TestConnection()
│   └── Repositories/
│       ├── BrandRepository.cs               # Brand CRUD & vehicle-type filtering
│       ├── CartRepository.cs                # GetOrCreateCart, Available-only insert, item removal
│       ├── FranchiseRepository.cs           # Franchise CRUD & active toggle
│       ├── OrderRepository.cs               # sp_Checkout execution, order listing, status transitions
│       ├── ReportRepository.cs              # KPIs, charts data, 6 date-filtered analytical reports
│       ├── ReviewRepository.cs              # Delivery eligibility check, upsert, delete, moderation/reply
│       ├── UserRepository.cs                # Auth lookup, failed attempt tracking, profile/password, admins
│       └── VehicleRepository.cs             # 11-filter search with AVG rating, franchise stock CRUD
│
├── BLL/
│   └── Services/
│       ├── AuthService.cs                   # Login + lockout, customer register, admin creation, profile
│       ├── BrandService.cs                  # SuperAdmin-guarded brand management
│       ├── CartService.cs                   # Customer-guarded cart operations
│       ├── FranchiseService.cs              # SuperAdmin-guarded franchise management
│       ├── OrderService.cs                  # Multi-franchise checkout orchestration & status updates
│       ├── ReportService.cs                 # Role-scoped KPIs & 6 analytical reports
│       ├── ReviewService.cs                 # Delivery-gated reviews & Admin/SuperAdmin moderation
│       └── VehicleService.cs                # Public browse search & Admin-scoped inventory mutations
│
└── Forms/
    ├── Common/
    │   ├── DatabaseTestForm.cs / .Designer.cs # Runs SELECT DB_NAME() & verifies CarBikeFranchiseDB
    │   ├── MainContainer.cs                 # Role-based sidebar menu + embedded child-form host
    │   ├── ProfileForm.cs                   # Update FullName/Phone & change password
    │   └── RegisterForm.cs                  # Customer self-registration dialog
    ├── SuperAdmin/
    │   ├── SADashboardForm.cs               # Company-wide KPIs, franchise ranking, monthly sales, top brands
    │   ├── FranchiseForm.cs                 # Create/edit/activate/deactivate franchises & commission %
    │   ├── AdminUserForm.cs                 # Create franchise Admins & toggle active status
    │   └── BrandForm.cs                     # Create/edit Car & Bike brands
    ├── Admin/
    │   ├── VehicleForm.cs                   # Own-franchise vehicle CRUD, soft-delete & image browse
    │   └── OrderManageForm.cs               # Order status processing + review reply & visibility toggle
    ├── Customer/
    │   ├── BrowseForm.cs                    # 11 filters + 6 sort options + details + Add to Cart
    │   ├── VehicleDetailForm.cs             # Full vehicle specs, showroom phone/city, image & reviews
    │   ├── CartForm.cs                      # Persistent cart grid, total BDT calculation, checkout launch
    │   ├── CheckoutForm.cs                  # Shipping address, 5 payment methods, order confirmation
    │   ├── MyOrdersForm.cs                  # Customer order history, line items, delivery-gated review trigger
    │   └── ReviewForm.cs                    # 1–5 star rating, comment (max 500 chars), edit/delete
    └── Reports/
        └── ReportViewerForm.cs              # Date-range filter, 6 report types & RFC-4180 CSV export
```

---

## 5. User Roles & Role-Based Access Control (RBAC)

Authentication routes every user through `MainContainer`, which builds the left navigation menu dynamically based on `Session.CurrentUser.Role`. In parallel, every BLL service re-validates `Session.CurrentUser` so role rules hold even outside UI event paths.

```mermaid
flowchart LR
    Login["Login Screen"] --> Auth{"AuthService.Login()"}
    Auth -->|"Failed < 5"| Err["Increment FailedLoginAttempts"]
    Auth -->|"Failed >= 5"| Lock["Lock Account 15 Minutes"]
    Auth -->|"Success"| Main["MainContainer (Session.CurrentUser)"]

    Main -->|"Role = SuperAdmin"| SA["SADashboard, Franchises, Admins, Brands, Browse, Orders/Reviews, Reports"]
    Main -->|"Role = Admin"| AD["AdminDashboard, Own Vehicles, Own Orders/Reviews, Browse, Own Reports"]
    Main -->|"Role = Customer"| CU["Browse Vehicles, My Cart, Checkout, My Orders, Reviews"]
```

### Role Permission Matrix

| Feature / Module | SuperAdmin (CEO) | Admin (Franchise Manager) | Customer (Buyer) |
|---|---|---|---|
| **Login / Logout / Profile / Change Password** | Yes | Yes | Yes |
| **Self-Register Account** | No (seeded) | Created by SuperAdmin | Self-register (`RegisterForm`) |
| **Manage Franchises (Add / Edit / Commission % / Toggle)** | Full | View Own (`GetOwnFranchise`) | No |
| **Manage Franchise Admin Accounts** | Full | No | No |
| **Manage Vehicle Brands (`Car` / `Bike`)** | Full | View Only | View Only |
| **Manage Vehicle Inventory** | View All | Full (Own Franchise Only) | View Available Only |
| **Browse & Filter Available Vehicles** | Yes | Yes | Yes |
| **Shopping Cart & Transactional Checkout** | No | No | Yes |
| **Manage Orders (`Pending` → `Confirmed` → `Delivered` / `Cancelled`)** | View & Manage All | Own Franchise Orders Only | View Own Orders Only |
| **Write / Edit / Delete Vehicle Reviews** | No | No | Own Purchased & Delivered Only |
| **Moderate Reviews (Hide/Show & Reply)** | All Franchises | Own Franchise | No |
| **Dashboards & CSV Reports** | Company-Wide (all 6 reports) | Own Franchise (5 scoped reports) | Own Order History |

---

## 6. Database Design & Entity-Relationship (ER) Diagram

The database **`CarBikeFranchiseDB`** models **Organization**, **Inventory**, and **Sales & Reviews** across **10 normalized tables** and **13 foreign keys**, preserving historical sales records by prohibiting cascading deletes on `Orders`, `OrderItems`, `Payments`, `Vehicles`, and `Reviews`.

```mermaid
erDiagram
    Franchises ||--o{ Users : "employs Admins"
    Franchises ||--o{ Vehicles : "owns stock"
    Franchises ||--o{ Orders : "receives"
    Brands ||--o{ Vehicles : "categorizes"
    Users ||--|| Carts : "has 1 active"
    Users ||--o{ Orders : "places"
    Users ||--o{ Reviews : "writes"
    Carts ||--o{ CartItems : "contains"
    Vehicles ||--o{ CartItems : "listed in"
    Orders ||--o{ OrderItems : "includes"
    Vehicles ||--o{ OrderItems : "sold via"
    Orders ||--|| Payments : "settled by"
    Vehicles ||--o{ Reviews : "rated in"

    Franchises {
        int FranchiseId PK
        nvarchar Name
        nvarchar City
        nvarchar Address
        nvarchar Phone
        nvarchar LicenseNo UK
        decimal CommissionPct
        bit IsActive
        datetime2 CreatedAt
    }

    Users {
        int UserId PK
        nvarchar FullName
        nvarchar Email UK
        nvarchar PasswordHash
        nvarchar Phone
        nvarchar Role
        int FranchiseId FK
        int FailedLoginAttempts
        datetime2 LockoutEnd
        bit IsActive
        datetime2 CreatedAt
    }

    Brands {
        int BrandId PK
        nvarchar BrandName UK
        nvarchar VehicleType UK
    }

    Vehicles {
        int VehicleId PK
        int FranchiseId FK
        int BrandId FK
        nvarchar VehicleType
        nvarchar Model
        int ManufactureYear
        decimal Price
        int Mileage
        nvarchar FuelType
        nvarchar Transmission
        nvarchar Color
        nvarchar Condition
        nvarchar RegistrationNo UK
        nvarchar Description
        nvarchar ImageUrl
        nvarchar Status
        bit IsActive
        datetime2 CreatedAt
    }

    Carts {
        int CartId PK
        int CustomerId PK_FK_UK
        datetime2 CreatedAt
    }

    CartItems {
        int CartItemId PK
        int CartId FK
        int VehicleId FK
        datetime2 AddedAt
    }

    Orders {
        int OrderId PK
        int CustomerId FK
        int FranchiseId FK
        datetime2 OrderDate
        decimal TotalAmount
        nvarchar Status
        nvarchar ShippingAddress
    }

    OrderItems {
        int OrderItemId PK
        int OrderId FK
        int VehicleId FK
        decimal UnitPrice
    }

    Payments {
        int PaymentId PK
        int OrderId FK_UK
        nvarchar Method
        decimal Amount
        nvarchar Status
        datetime2 PaidAt
    }

    Reviews {
        int ReviewId PK
        int VehicleId FK
        int CustomerId FK
        tinyint Rating
        nvarchar Comment
        nvarchar AdminReply
        bit IsVisible
        datetime2 CreatedAt
    }
```

---

## 7. Data Dictionary & Table Specifications

Tables are created in strict dependency order inside `Database/CarBikeFranchiseDB.sql`.

### 7.1 `dbo.Franchises`
| Column | SQL Type | Null | Default / Constraints |
|---|---|---|---|
| `FranchiseId` | `INT IDENTITY(1,1)` | NOT NULL | `PRIMARY KEY` |
| `Name` | `NVARCHAR(120)` | NOT NULL | Branch display name |
| `City` | `NVARCHAR(80)` | NOT NULL | Showroom city (e.g., Dhaka, Chattogram, Sylhet) |
| `Address` | `NVARCHAR(250)` | NOT NULL | Street address |
| `Phone` | `NVARCHAR(25)` | NOT NULL | Contact number |
| `LicenseNo` | `NVARCHAR(60)` | NOT NULL | `UNIQUE` trade/BRTA license number |
| `CommissionPct` | `DECIMAL(5,2)` | NOT NULL | `DEFAULT 5.00`, `CHECK (CommissionPct BETWEEN 0.00 AND 100.00)` |
| `IsActive` | `BIT` | NOT NULL | `DEFAULT 1` |
| `CreatedAt` | `DATETIME2` | NOT NULL | `DEFAULT SYSDATETIME()` |

### 7.2 `dbo.Users`
| Column | SQL Type | Null | Default / Constraints |
|---|---|---|---|
| `UserId` | `INT IDENTITY(1,1)` | NOT NULL | `PRIMARY KEY` |
| `FullName` | `NVARCHAR(120)` | NOT NULL | User display name |
| `Email` | `NVARCHAR(150)` | NOT NULL | `UNIQUE` login identifier |
| `PasswordHash` | `NVARCHAR(256)` | NOT NULL | Salted PBKDF2-SHA256 `salt:hash` string |
| `Phone` | `NVARCHAR(25)` | NULL | Optional contact number |
| `Role` | `NVARCHAR(20)` | NOT NULL | `CHECK (Role IN ('SuperAdmin', 'Admin', 'Customer'))` |
| `FranchiseId` | `INT` | NULL | `FK -> Franchises(FranchiseId)`; `CHECK (Role <> 'Admin' OR FranchiseId IS NOT NULL)` |
| `FailedLoginAttempts` | `INT` | NOT NULL | `DEFAULT 0` (locks at 5) |
| `LockoutEnd` | `DATETIME2` | NULL | Timestamp until account unlocks (15 min) |
| `IsActive` | `BIT` | NOT NULL | `DEFAULT 1` |
| `CreatedAt` | `DATETIME2` | NOT NULL | `DEFAULT SYSDATETIME()` |

### 7.3 `dbo.Brands`
| Column | SQL Type | Null | Default / Constraints |
|---|---|---|---|
| `BrandId` | `INT IDENTITY(1,1)` | NOT NULL | `PRIMARY KEY` |
| `BrandName` | `NVARCHAR(80)` | NOT NULL | Composite `UNIQUE (BrandName, VehicleType)` |
| `VehicleType` | `NVARCHAR(10)` | NOT NULL | `CHECK (VehicleType IN ('Car', 'Bike'))` |

### 7.4 `dbo.Vehicles`
| Column | SQL Type | Null | Default / Constraints |
|---|---|---|---|
| `VehicleId` | `INT IDENTITY(1,1)` | NOT NULL | `PRIMARY KEY` |
| `FranchiseId` | `INT` | NOT NULL | `FK -> Franchises(FranchiseId)` |
| `BrandId` | `INT` | NOT NULL | `FK -> Brands(BrandId)` |
| `VehicleType` | `NVARCHAR(10)` | NOT NULL | `CHECK (VehicleType IN ('Car', 'Bike'))` |
| `Model` | `NVARCHAR(100)` | NOT NULL | Model name (e.g., `Corolla Axio`, `R15 V4`) |
| `ManufactureYear` | `INT` | NOT NULL | `CHECK (ManufactureYear BETWEEN 1980 AND 2100)` |
| `Price` | `DECIMAL(18,2)` | NOT NULL | `CHECK (Price > 0)` (BDT) |
| `Mileage` | `INT` | NOT NULL | `CHECK (Mileage >= 0)` (km) |
| `FuelType` | `NVARCHAR(30)` | NOT NULL | `CHECK (FuelType IN ('Petrol', 'Diesel', 'Electric', 'Hybrid', 'CNG', 'Octane'))` |
| `Transmission` | `NVARCHAR(30)` | NOT NULL | `CHECK (Transmission IN ('Manual', 'Automatic', 'CVT', 'Semi-Automatic'))` |
| `Color` | `NVARCHAR(40)` | NOT NULL | Exterior color |
| `Condition` | `NVARCHAR(30)` | NOT NULL | `CHECK (Condition IN ('New', 'Like New', 'Good', 'Fair', 'Used'))` |
| `RegistrationNo` | `NVARCHAR(40)` | NOT NULL | `UNIQUE` BRTA registration plate |
| `Description` | `NVARCHAR(1000)` | NULL | Showroom inspection notes |
| `ImageUrl` | `NVARCHAR(500)` | NULL | Local image file path |
| `Status` | `NVARCHAR(20)` | NOT NULL | `DEFAULT 'Available'`, `CHECK (Status IN ('Available', 'Reserved', 'Sold'))` |
| `IsActive` | `BIT` | NOT NULL | `DEFAULT 1` (soft-delete flag) |
| `CreatedAt` | `DATETIME2` | NOT NULL | `DEFAULT SYSDATETIME()` |

### 7.5 `dbo.Carts` & `dbo.CartItems`
| Table | Column | SQL Type | Constraints |
|---|---|---|---|
| `Carts` | `CartId` | `INT IDENTITY(1,1)` | `PRIMARY KEY` |
| `Carts` | `CustomerId` | `INT NOT NULL` | `UNIQUE`, `FK -> Users(UserId)` (1 cart per customer) |
| `Carts` | `CreatedAt` | `DATETIME2 NOT NULL` | `DEFAULT SYSDATETIME()` |
| `CartItems` | `CartItemId` | `INT IDENTITY(1,1)` | `PRIMARY KEY` |
| `CartItems` | `CartId` | `INT NOT NULL` | `FK -> Carts(CartId) ON DELETE CASCADE` |
| `CartItems` | `VehicleId` | `INT NOT NULL` | `FK -> Vehicles(VehicleId)`, `UNIQUE (CartId, VehicleId)` |
| `CartItems` | `AddedAt` | `DATETIME2 NOT NULL` | `DEFAULT SYSDATETIME()` |

### 7.6 `dbo.Orders`, `dbo.OrderItems`, `dbo.Payments` & `dbo.Reviews`
| Table | Column | SQL Type | Constraints |
|---|---|---|---|
| `Orders` | `OrderId` | `INT IDENTITY(1,1)` | `PRIMARY KEY` |
| `Orders` | `CustomerId`, `FranchiseId` | `INT NOT NULL` | `FK -> Users(UserId)`, `FK -> Franchises(FranchiseId)` |
| `Orders` | `OrderDate`, `TotalAmount` | `DATETIME2`, `DECIMAL(18,2)` | `DEFAULT SYSDATETIME()`, `CHECK (TotalAmount >= 0)` |
| `Orders` | `Status`, `ShippingAddress` | `NVARCHAR(25)`, `NVARCHAR(300)` | `CHECK (Status IN ('Pending', 'Confirmed', 'Delivered', 'Cancelled'))` |
| `OrderItems` | `OrderItemId`, `OrderId`, `VehicleId`, `UnitPrice` | `INT`, `INT`, `INT`, `DECIMAL(18,2)` | `PK`, `FK -> Orders`, `FK -> Vehicles`, `CHECK (UnitPrice > 0)` |
| `Payments` | `PaymentId`, `OrderId` | `INT IDENTITY(1,1)`, `INT NOT NULL` | `PK`, `UNIQUE FK -> Orders(OrderId)` |
| `Payments` | `Method`, `Amount`, `Status`, `PaidAt` | `NVARCHAR(30)`, `DECIMAL(18,2)`, `NVARCHAR(20)`, `DATETIME2` | `Method IN ('COD','BankTransfer','Card','bKash','Nagad')`; `Status IN ('Pending','Paid','Failed','Refunded')` |
| `Reviews` | `ReviewId`, `VehicleId`, `CustomerId` | `INT IDENTITY(1,1)`, `INT`, `INT` | `PK`, `FK -> Vehicles`, `FK -> Users`, `UNIQUE (VehicleId, CustomerId)` |
| `Reviews` | `Rating`, `Comment`, `AdminReply`, `IsVisible`, `CreatedAt` | `TINYINT`, `NVARCHAR(500)`, `NVARCHAR(500)`, `BIT`, `DATETIME2` | `CHECK (Rating BETWEEN 1 AND 5)`, `IsVisible DEFAULT 1` |

### 7.7 Performance Indexes (`NFR-03`)
- `IX_Vehicles_Filter` on `dbo.Vehicles (Status, IsActive, VehicleType, FranchiseId, BrandId, Price) INCLUDE (Model, ManufactureYear, Mileage, FuelType, Transmission, Condition)` — accelerates multi-criteria browsing queries under 2 seconds for large inventories.
- `IX_Orders_Report` on `dbo.Orders (FranchiseId, OrderDate, Status) INCLUDE (CustomerId, TotalAmount)` — accelerates franchise performance, royalty, and date-range sales reports.

---

## 8. Transactional Checkout Stored Procedure (`sp_Checkout`)

Because an order belongs to **one franchise**, `OrderService.CheckoutAllCartFranchises` groups the customer's cart items by `FranchiseId` and invokes `dbo.sp_Checkout` for each distinct franchise.

Inside SQL Server, `sp_Checkout` executes atomically with `UPDLOCK, HOLDLOCK` row locking to prevent two customers from purchasing the same unique vehicle simultaneously:

```mermaid
flowchart TD
    Start(["CALL dbo.sp_Checkout(@CustomerId, @FranchiseId, @Address, @Method)"]) --> Tx["BEGIN TRANSACTION"]
    Tx --> FindCart["Look up @CartId for @CustomerId"]
    FindCart -->|"CartId IS NULL"| ErrEmpty["THROW 50002: Cart is empty -> ROLLBACK"]
    FindCart -->|"CartId Found"| LockCheck["SELECT CartItems JOIN Vehicles WITH (UPDLOCK, HOLDLOCK) WHERE Status <> 'Available' OR IsActive = 0"]
    LockCheck -->|"Any Unavailable"| ErrSold["THROW 50001: Vehicle no longer available -> ROLLBACK"]
    LockCheck -->|"All Available"| CalcTotal["Compute @Total = SUM(v.Price) for @FranchiseId"]
    CalcTotal -->|"Total <= 0"| ErrZero["THROW 50002: No items for franchise -> ROLLBACK"]
    CalcTotal -->|"Total > 0"| InsOrder["INSERT dbo.Orders (Status = 'Pending') -> @OrderId = SCOPE_IDENTITY()"]
    InsOrder --> InsItems["INSERT dbo.OrderItems from CartItems"]
    InsItems --> InsPay["INSERT dbo.Payments (COD = Pending; Others = Paid + PaidAt)"]
    InsPay --> MarkSold["UPDATE dbo.Vehicles SET Status = 'Sold'"]
    MarkSold --> ClearCart["DELETE matched items from dbo.CartItems"]
    ClearCart --> Commit["COMMIT TRANSACTION"]
```

If SQL Server throws error `50001`, `OrderService` catches it, automatically invokes `_cartRepo.RemoveUnavailableItems(customerId)` to purge sold vehicles from the cart, and notifies the customer cleanly.

---

## 9. Core System Workflows & Behavioral Diagrams

### 9.1 Authentication & Account Lockout Sequence (`FR-AUTH-01` to `FR-AUTH-05`)

```mermaid
sequenceDiagram
    actor U as User
    participant L as Login Form
    participant AS as AuthService
    participant UR as UserRepository
    participant PH as PasswordHasher

    U->>L: Enter Email & Password, click Login
    L->>AS: Login(email, password)
    AS->>UR: GetByEmail(email)
    UR-->>AS: User record (or null)
    alt User inactive or LockoutEnd > Now
        AS-->>L: Return false ("Deactivated" or "Locked X min")
    else Active & Not Locked
        AS->>PH: VerifyPassword(password, user.PasswordHash)
        PH-->>AS: PBKDF2-SHA256 FixedTimeEquals result
        alt Password Invalid
            AS->>UR: UpdateFailedLogin(attempts + 1, attempts+1 >= 5 ? Now+15m : null)
            AS-->>L: Return false ("Attempts X/5" or "Locked 15 min")
        else Password Valid
            AS->>UR: ResetFailedLogin(userId)
            AS->>AS: Session.CurrentUser = user
            AS-->>L: Return true -> Open MainContainer
        end
    end
```

### 9.2 Customer Purchase Journey Sequence (`FR-CU-01` to `FR-CT-06`)

```mermaid
sequenceDiagram
    actor C as Customer
    participant BF as BrowseForm
    participant CS as CartService
    participant CF as CartForm / CheckoutForm
    participant OS as OrderService
    participant DB as SQL Server (sp_Checkout)

    C->>BF: Filter by Type, Brand, Price, City, Rating
    BF-->>C: Display matching Available vehicles
    C->>CS: AddToCart(vehicleId)
    CS->>DB: INSERT CartItems only if Status='Available' AND IsActive=1
    DB-->>CS: Success / Duplicate / Unavailable
    C->>CF: Open CartForm -> Proceed to Checkout
    C->>CF: Enter Address & Payment Method (COD/bKash/Nagad/Card/Bank)
    CF->>OS: CheckoutAllCartFranchises(address, method)
    loop For each distinct FranchiseId in Cart
        OS->>DB: EXEC dbo.sp_Checkout
        DB-->>OS: @OrderId (Vehicles marked Sold, Cart cleared)
    end
    OS-->>CF: Return Order IDs -> Show Order Confirmation
```

### 9.3 Vehicle Status State Machine

```mermaid
stateDiagram-v2
    [*] --> Available : Franchise Admin adds vehicle
    Available --> Reserved : Admin marks Reserved
    Reserved --> Available : Reservation released
    Available --> Sold : dbo.sp_Checkout completes
    Reserved --> Sold : Admin marks Sold directly
    Sold --> Available : Admin cancels Order (OrderRepository)
    Available --> SoftDeleted : Admin sets IsActive = 0
```

### 9.4 Order & Payment Status State Machine

```mermaid
stateDiagram-v2
    [*] --> Pending : Checkout completed (COD Payment = Pending; Digital = Paid)
    Pending --> Confirmed : Franchise Admin confirms order
    Confirmed --> Delivered : Franchise Admin delivers vehicle (Payment -> Paid)
    Pending --> Cancelled : Admin cancels (Vehicles -> Available, Payment -> Refunded/Failed)
    Confirmed --> Cancelled : Admin cancels (Vehicles -> Available, Payment -> Refunded/Failed)
    Delivered --> [*] : Customer eligible to write/edit Review
```

### 9.5 Delivery-Gated Review & Moderation Flow (`FR-RV-01` to `FR-RV-06`)

```mermaid
flowchart TD
    Start(["Customer selects Vehicle in MyOrdersForm"]) --> CheckDel{"Order Status = Delivered?"}
    CheckDel -->|"No"| Block["Show Notice: Review allowed only after Delivered"]
    CheckDel -->|"Yes"| OpenRev["Open ReviewForm (Load existing review if present)"]
    OpenRev --> Submit["Customer submits Rating (1-5) & Comment (<=500 chars)"]
    Submit --> Upsert["ReviewRepository.UpsertReview() updates or inserts"]
    Upsert --> Visible["Review visible on VehicleDetailForm & BrowseForm AvgRating"]
    Visible --> Mod{"Admin / SuperAdmin in OrderManageForm"}
    Mod -->|"Post Reply"| Reply["Save AdminReply via ReviewService.ReplyToReview()"]
    Mod -->|"Hide / Show"| Toggle["Toggle IsVisible bit via ReviewService.SetVisibility()"]
```

---

## 10. Domain Models & Cross-Cutting Helpers

### 10.1 Domain Model Class Diagram (`Models/*.cs`)

```mermaid
classDiagram
    class Franchise {
        +int FranchiseId
        +string Name
        +string City
        +string Address
        +string Phone
        +string LicenseNo
        +decimal CommissionPct
        +bool IsActive
        +DateTime CreatedAt
    }

    class User {
        +int UserId
        +string FullName
        +string Email
        +string PasswordHash
        +string? Phone
        +string Role
        +int? FranchiseId
        +int FailedLoginAttempts
        +DateTime? LockoutEnd
        +bool IsActive
        +DateTime CreatedAt
    }

    class Brand {
        +int BrandId
        +string BrandName
        +string VehicleType
    }

    class Vehicle {
        +int VehicleId
        +int FranchiseId
        +int BrandId
        +string VehicleType
        +string Model
        +int ManufactureYear
        +decimal Price
        +int Mileage
        +string FuelType
        +string Transmission
        +string Color
        +string Condition
        +string RegistrationNo
        +string? Description
        +string? ImageUrl
        +string Status
        +bool IsActive
        +DateTime CreatedAt
    }

    class Order {
        +int OrderId
        +int CustomerId
        +int FranchiseId
        +DateTime OrderDate
        +decimal TotalAmount
        +string Status
        +string ShippingAddress
    }

    class OrderItem {
        +int OrderItemId
        +int OrderId
        +int VehicleId
        +decimal UnitPrice
    }

    class Payment {
        +int PaymentId
        +int OrderId
        +string Method
        +decimal Amount
        +string Status
        +DateTime? PaidAt
    }

    class Review {
        +int ReviewId
        +int VehicleId
        +int CustomerId
        +byte Rating
        +string? Comment
        +string? AdminReply
        +bool IsVisible
        +DateTime CreatedAt
    }

    Franchise "1" --> "*" User : FranchiseId
    Franchise "1" --> "*" Vehicle : FranchiseId
    Brand "1" --> "*" Vehicle : BrandId
    User "1" --> "*" Order : CustomerId
    Order "1" --> "*" OrderItem : OrderId
    Order "1" --> "1" Payment : OrderId
    Vehicle "1" --> "*" Review : VehicleId
```

### 10.2 Helpers Breakdown (`Helpers/*.cs`)

| Class | File | Key Members & Purpose |
|---|---|---|
| `Session` | `Helpers/Session.cs` | Holds `static User? CurrentUser`, `IsLoggedIn`, and `Clear()` on logout. |
| `PasswordHasher` | `Helpers/PasswordHasher.cs` | `HashPassword(string)` generates a 16-byte cryptographic salt (`RandomNumberGenerator.GetBytes(16)`) and derives a 32-byte key via `Rfc2898DeriveBytes.Pbkdf2` with `SHA256` and `100,000` iterations, returning `saltBase64:hashBase64`. `VerifyPassword(...)` compares hashes using `CryptographicOperations.FixedTimeEquals`. |
| `Validator` | `Helpers/Validator.cs` | `IsNonEmpty`, `IsValidEmail` (compiled Regex), `IsPositiveDecimal`, `IsValidRating` (`1..5`). |
| `UiTheme` | `Helpers/UiTheme.cs` | Enforces the 3-color UI scheme across all controls (`BackgroundColor = White`, `TextColor = Black`, `PrimaryBlue = RGB(25,118,210)` / `PrimaryBlueDark = RGB(21,101,192)`), including `StyleHeaderPanel`, `StyleButton`, and `StyleGrid`. |
| `DatabaseSeeder` | `Helpers/DatabaseSeeder.cs` | Executed at startup in `Program.cs`. Idempotently creates the 6 Bangladeshi demo user accounts with real PBKDF2 hashes and seeds 2 historical Delivered orders, payments (`BankTransfer`, `bKash`), and reviews if `dbo.Orders` is empty. |

---

## 11. Data Access Layer (DAL) Reference

### 11.1 `DAL/DbHelper.cs`

`DbHelper` centralizes SQL Server configuration and ADO.NET command execution:

- **Configuration Loading**: Uses `ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory).AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)` to read `ConnectionStrings:DefaultConnection`.
- **Connection Management**:
  - `CreateConnection()` returns a configured `SqlConnection`.
  - `OpenConnection()` opens and returns a `SqlConnection`, disposing it automatically if `.Open()` throws.
- **Query Helpers (all parameterized)**:
  - `ExecuteNonQuery(string sql, params SqlParameter[] parameters)`
  - `ExecuteScalar(string sql, params SqlParameter[] parameters)`
  - `ExecuteDataTable(string sql, params SqlParameter[] parameters)`
- **Connectivity Diagnostics**:
  - `GetConnectionTargetSummary()` extracts non-sensitive `DataSource`, `InitialCatalog`, and authentication mode via `SqlConnectionStringBuilder`.
  - `TestConnection(out string connectedDatabase, out string message)` checks for an unconfigured `YOUR_SERVER_NAME` placeholder, opens a connection, runs `SELECT DB_NAME()`, verifies it matches `CarBikeFranchiseDB`, and translates common SQL errors (`4060`, `18456`, `-1`, `2`, `53`) into clear troubleshooting messages.

### 11.2 Repository Summary (`DAL/Repositories/*.cs`)

| Repository | Key Methods | SQL / Transaction Behavior |
|---|---|---|
| `UserRepository` | `GetByEmail`, `GetById`, `CreateUser`, `UpdateFailedLogin`, `ResetFailedLogin`, `UpdateProfile`, `UpdatePassword`, `GetAllAdmins`, `SetUserActive` | Maps `User` rows including lockout state; joins `Franchises` for admin management grids. |
| `FranchiseRepository` | `GetAll(activeOnly)`, `GetById`, `Insert`, `Update`, `SetActive` | Manages franchise records and `IsActive` flag. |
| `BrandRepository` | `GetAll(vehicleType)`, `Insert`, `Update` | Filters brands dynamically by `Car` or `Bike`. |
| `VehicleRepository` | `SearchAvailable(...)`, `GetByFranchise(franchiseId)`, `GetDetailsById`, `Insert`, `Update`, `SoftDelete`, `UpdateStatus` | Joins `Brands`, `Franchises`, and visible `Reviews` (`AVG`, `COUNT`) with 11 optional parameters and safe `switch`-mapped `ORDER BY` clauses. |
| `CartRepository` | `GetOrCreateCartId`, `AddToCart`, `RemoveCartItem`, `RemoveUnavailableItems`, `GetCartItems` | Prevents duplicate vehicles and only inserts if `Status = 'Available' AND IsActive = 1`. |
| `OrderRepository` | `CheckoutFranchise`, `GetCustomerOrders`, `GetFranchiseOrders`, `GetOrderItems`, `UpdateOrderStatus` | Executes `dbo.sp_Checkout`; uses explicit `SqlTransaction` in `UpdateOrderStatus` to mark `Payments` as `Paid` on `Delivered` or revert `Vehicles` to `Available` on `Cancelled`. |
| `ReviewRepository` | `HasDeliveredOrderForVehicle`, `GetOwnReview`, `UpsertReview`, `DeleteOwnReview`, `GetVehicleReviews`, `GetAllReviews`, `SetVisibility`, `SetAdminReply` | Verifies delivered purchase eligibility and supports customer upsert/delete plus admin moderation/reply. |
| `ReportRepository` | `GetDashboardKpis`, `GetMonthlySales`, `GetFranchisePerformance`, `GetCarVsBikeShare`, `GetTopBrands`, `GetSalesReport`, `GetInventoryReport`, `GetOrderReport`, `GetCustomerReport`, `GetReviewReport` | Aggregates KPIs, royalties (`TotalAmount * CommissionPct / 100.0`), and date-filtered analytical tables. |

---

## 12. Business Logic Layer (BLL) Reference

| Service | Primary Business & Security Rules Enforced |
|---|---|
| `AuthService` | Validates email format and minimum 6-char passwords; enforces 5-attempt / 15-minute lockout; restricts `CreateFranchiseAdmin`, `GetAllAdmins`, and `SetAdminActive` to `SuperAdmin`; updates `Session.CurrentUser` on profile/password changes. |
| `FranchiseService` | Restricts `SaveFranchise` and `SetActive` to `SuperAdmin`; validates `CommissionPct` (`0..100`) and required fields (`Name`, `City`, `LicenseNo`). |
| `BrandService` | Restricts `SaveBrand` to `SuperAdmin`; restricts `VehicleType` to `Car` or `Bike`. |
| `VehicleService` | Scopes `GetManageableVehicles` (`SuperAdmin` = all, `Admin` = own franchise); forces `SaveVehicle`, `DeleteVehicle`, and `UpdateStatus` to `Admin` role and pins `v.FranchiseId = Session.CurrentUser.FranchiseId`. |
| `CartService` | Restricts cart operations strictly to `Customer` role. |
| `OrderService` | Splits multi-franchise carts into one `sp_Checkout` transaction per franchise; catches `SqlException 50001` to auto-remove sold items and alert the user; scopes `GetManageableOrders` and `UpdateStatus` by franchise for `Admin`. |
| `ReviewService` | Enforces `Customer` role and `HasDeliveredOrderForVehicle` before accepting ratings (`1..5`) and comments (`<= 500` chars); restricts moderation (`SetVisibility`, `ReplyToReview`) to `Admin` / `SuperAdmin`. |
| `ReportService` | Scopes all KPIs and 5 operational reports to `Session.CurrentUser.FranchiseId` when logged in as `Admin`; restricts `GetFranchisePerformance` and `"Franchise Performance Report"` exclusively to `SuperAdmin`. |

---

## 13. UI Design System & Screen Catalog

### 13.1 Strict 3-Color University Theme (`UiTheme.cs`)

All 19 Windows Forms screens adhere consistently to three core colors for clean academic readability:

| Element | Color | RGB / Value |
|---|---|---|
| **Form & Control Backgrounds** | White | `#FFFFFF` (`Color.White`) |
| **Body Text, Labels, Grid Cells & Inputs** | Black | `#000000` (`Color.Black`) |
| **Headers, Brand Panels, Active Selection & Buttons** | Blue | `#1976D2` (`Color.FromArgb(25, 118, 210)`) with hover `#1565C0` and white text for legibility |

### 13.2 Forms Catalog

#### Common Forms (`/` & `Forms/Common/`)
1. **`Login`** (`Login.cs` / `Login.Designer.cs`): Split-panel login window with Blue branding/demo-accounts panel on the left, White credential form on the right, **Test Database Connection** link, and **New Customer? Register Here** link.
2. **`RegisterForm`**: Customer self-registration modal with password confirmation validation.
3. **`DatabaseTestForm`**: Displays active `Server`, `Database`, and `Auth` summary and executes `DbHelper.TestConnection()` (`SELECT DB_NAME()`).
4. **`MainContainer`**: Top header bar showing logged-in user and role + `Profile` & `Logout` buttons, left role-specific navigation sidebar, and embedded child-form workspace.
5. **`ProfileForm`**: Allows any logged-in user to update `FullName`/`Phone` or change their password.

#### SuperAdmin Forms (`Forms/SuperAdmin/`)
6. **`SADashboardForm`**: 5 company-wide KPI cards (Active Franchises, Vehicles In Stock, Total Orders, Total Revenue in BDT, Avg Rating) + Franchise Performance & Royalty, Monthly Sales, and Top 5 Brands grids.
7. **`FranchiseForm`**: Add, update, and activate/deactivate franchises with `CommissionPct`.
8. **`AdminUserForm`**: Create new Franchise Admin accounts bound to an active franchise and toggle account activation.
9. **`BrandForm`**: Add and update Car/Bike master brands.

#### Franchise Admin Forms (`/` & `Forms/Admin/`)
10. **`AdminDashboard`** (`AdminDashboard.cs` / `AdminDashboard.Designer.cs`): Own-franchise KPI cards (Stock, Pending Orders, Total Orders, Revenue, Avg Rating) + Monthly Sales and Top Selling Brands grids.
11. **`VehicleForm`**: Own-franchise vehicle CRUD, image file picker (`OpenFileDialog`), status switcher (`Available`, `Reserved`, `Sold`), and soft delete.
12. **`OrderManageForm`**: View franchise orders and line items, update order status (`Pending`, `Confirmed`, `Delivered`, `Cancelled`), and moderate/reply to customer reviews.

#### Customer Forms (`Forms/Customer/`)
13. **`BrowseForm`**: Search and filter available vehicles across 11 parameters (`Type`, `Brand`, `Keyword`, `City`, `Fuel`, `Transmission`, `Condition`, `Min/Max Price`, `Min Year`, `Min Rating`) + 6 sort options + `Reset` + result count + `View Details` + `Add to Cart`.
14. **`VehicleDetailForm`**: Shows vehicle photo (`PictureBox`), full specifications, showroom address & phone, average rating, visible customer reviews, and `Add to Cart`.
15. **`CartForm`**: Lists cart items with live total in BDT, `Remove Selected`, and `Proceed to Checkout`.
16. **`CheckoutForm`**: Delivery address input, 5 payment method radio buttons (`COD`, `BankTransfer`, `Card`, `bKash`, `Nagad`), atomic order placement, and order confirmation dialog.
17. **`MyOrdersForm`**: Shows customer order history and line items, plus **Write / Edit Review for Selected Vehicle** button (enabled/validated for `Delivered` orders).
18. **`ReviewForm`**: Create, update, or delete own 1–5 star rating and comment (max 500 chars).

#### Reports (`Forms/Reports/`)
19. **`ReportViewerForm`**: Date-range picker (`From` / `To`), selector for 6 report types (`Sales Report`, `Inventory Report`, `Order Report`, `Customer Report`, `Review Report`, and `Franchise Performance Report` for SuperAdmin), and RFC-4180 **Export CSV** button.

### 13.3 Screen-to-Screen Navigation Map

```mermaid
flowchart TD
    Startup(["Program.cs -> Login"]) -->|"Test DB link"| DbTest["DatabaseTestForm"]
    Startup -->|"Register link"| Reg["RegisterForm"]
    Startup -->|"Valid Login"| Shell["MainContainer"]

    Shell -->|"Top Bar"| Prof["ProfileForm"]
    Shell -->|"Logout"| Startup

    Shell -->|"SuperAdmin"| SA1["SADashboardForm"]
    Shell -->|"SuperAdmin"| SA2["FranchiseForm"]
    Shell -->|"SuperAdmin"| SA3["AdminUserForm"]
    Shell -->|"SuperAdmin"| SA4["BrandForm"]

    Shell -->|"Admin"| AD1["AdminDashboard"]
    Shell -->|"Admin"| AD2["VehicleForm"]
    Shell -->|"Admin / SuperAdmin"| AD3["OrderManageForm"]
    Shell -->|"Admin / SuperAdmin"| RP["ReportViewerForm"]

    Shell -->|"All Roles"| BR["BrowseForm"]
    BR -->|"View Details"| VD["VehicleDetailForm"]
    Shell -->|"Customer"| CT["CartForm"]
    CT -->|"Proceed to Checkout"| CO["CheckoutForm"]
    Shell -->|"Customer"| MO["MyOrdersForm"]
    MO -->|"Write / Edit Review"| RV["ReviewForm"]
```

---

## 14. Bangladeshi Demo Dataset & Credentials

All placeholder records have been removed and replaced with realistic Bangladeshi showroom data.

### 14.1 Demo User Accounts (Auto-Seeded with PBKDF2-SHA256 Hashes)

| Role | Full Name | Email | Password | Phone | Assigned Franchise |
|---|---|---|---|---|---|
| **SuperAdmin** | Tanvir Ahmed (CEO) | `ceo@autohub.com` | `Admin@123` | `01711-000001` | Company-Wide |
| **Admin** | Karim Hossain | `karim@autohub.com` | `Admin@123` | `01711-000002` | AutoHub Dhaka |
| **Admin** | Salam Uddin | `salam@autohub.com` | `Admin@123` | `01811-000003` | AutoHub Chattogram |
| **Admin** | Mahmudul Hasan | `mahmud@autohub.com` | `Admin@123` | `01911-000004` | AutoHub Sylhet |
| **Customer** | Nusrat Jahan | `nusrat@mail.com` | `Customer@123` | `01712-556677` | — |
| **Customer** | Rafiqul Islam | `rafiq@mail.com` | `Customer@123` | `01812-667788` | — |

### 14.2 Seeded Franchises

| Franchise Name | City | Address | Phone | License No | Commission % |
|---|---|---|---|---|---|
| **AutoHub Dhaka** | Dhaka | House 42, Road 11, Gulshan-2, Dhaka 1212 | `01711-223344` | `BRTA-DHK-2024-01` | `5.00%` |
| **AutoHub Chattogram** | Chattogram | 105 CDA Avenue, GEC Circle, Chattogram | `01811-334455` | `BRTA-CTG-2024-02` | `6.00%` |
| **AutoHub Sylhet** | Sylhet | 28 Zindabazar Point, Sylhet 3100 | `01911-445566` | `BRTA-SYL-2024-03` | `5.50%` |

### 14.3 Seeded Brands & Vehicles

- **Car Brands**: `Toyota`, `Honda`, `Nissan`, `Mitsubishi`
- **Bike Brands**: `Yamaha`, `Suzuki`, `Bajaj`, `TVS`

| Franchise | Type | Brand & Model | Year | Price (BDT) | Reg. No | Status |
|---|---|---|---|---|---|---|
| AutoHub Dhaka | Car | Toyota Corolla Axio | 2018 | `1,850,000` | `DHAKA-METRO-GA-11-4521` | `Available` |
| AutoHub Dhaka | Car | Toyota Premio F-EX | 2019 | `3,150,000` | `DHAKA-METRO-GA-14-7788` | `Available` |
| AutoHub Dhaka | Bike | Yamaha R15 V4 | 2022 | `465,000` | `DHAKA-METRO-LA-22-8890` | `Available` |
| AutoHub Dhaka | Bike | Bajaj Pulsar N160 | 2023 | `235,000` | `DHAKA-METRO-LA-25-1199` | `Available` |
| AutoHub Chattogram | Car | Honda Vezel Hybrid | 2019 | `3,200,000` | `CHATTO-METRO-GA-15-3012` | `Available` |
| AutoHub Chattogram | Bike | Suzuki Gixxer SF 155 | 2021 | `275,000` | `CHATTO-METRO-LA-12-4433` | `Available` |
| AutoHub Sylhet | Car | Nissan X-Trail Hybrid | 2018 | `3,450,000` | `SYLHET-METRO-GA-11-9021` | `Available` |
| AutoHub Sylhet | Bike | TVS Apache RTR 160 4V | 2022 | `195,000` | `SYLHET-METRO-LA-14-5520` | `Available` |
| AutoHub Dhaka | Car | Toyota Allion A15 | 2017 | `2,450,000` | `DHAKA-METRO-GA-12-7001` | `Sold` (Delivered Order + 5★ Review) |
| AutoHub Chattogram | Bike | Yamaha FZ-S V3 ABS | 2021 | `215,000` | `CHATTO-METRO-LA-13-8002` | `Sold` (Delivered Order + 4★ Review) |

---

## 15. Installation, SQL Server Setup & Running Guide

### Prerequisites
- Windows 10 or Windows 11
- .NET 10 SDK (`net10.0-windows` Desktop Runtime)
- Microsoft SQL Server (Default `MSSQLSERVER`, `SQLEXPRESS`, or `LocalDB`)
- SQL Server Management Studio (SSMS)
- Visual Studio 2022/2026 or Antigravity IDE

### Step 1: Create the Database in SSMS
1. Open **SQL Server Management Studio (SSMS)**.
2. Connect to your local SQL Server instance (e.g., `localhost`, `.`, `localhost\SQLEXPRESS`, or `(localdb)\MSSQLLocalDB`) using **Windows Authentication**.
3. Open `Database/CarBikeFranchiseDB.sql` (`File > Open > File...`).
4. Click **Execute** (or press `F5`).
5. Right-click **Databases** in Object Explorer → **Refresh**, and verify `CarBikeFranchiseDB` exists with all **10 tables** and stored procedure **`dbo.sp_Checkout`**.

### Step 2: Configure `appsettings.json`
Update `appsettings.json` with your SQL Server instance name (configured by default to `localhost`):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CarBikeFranchiseDB;Integrated Security=True;TrustServerCertificate=True;"
  }
}
```

> **If using SQL Server Authentication (`User Id` / `Password`)**: Do **not** commit real passwords to `appsettings.json`. Use an untracked `appsettings.Development.json`, environment variables, or `dotnet user-secrets`.

### Step 3: Build & Run the Application
From the project folder (`Car & Bike Reselling`):

```powershell
dotnet restore
dotnet build
dotnet run
```

Or open `Car & Bike Reselling.slnx` in **Visual Studio** and press **`F5`**.

### Step 4: Verify Database Connectivity
1. On the **Login** screen, click **Test Database Connection** at the bottom-left.
2. Click **Test Connection** inside `DatabaseTestForm`.
3. Confirm it reports: `Successfully connected to database 'CarBikeFranchiseDB' on server 'localhost'.`

---

## 16. Security, Non-Functional Requirements & Backup/Restore

### Non-Functional Requirements Compliance

| Requirement | Implementation in This Project |
|---|---|
| **NFR-01 (BLL RBAC)** | Every service method (`AuthService`, `FranchiseService`, `BrandService`, `VehicleService`, `CartService`, `OrderService`, `ReviewService`, `ReportService`) validates `Session.CurrentUser.Role` and `FranchiseId`. |
| **NFR-02 (SQL Injection)** | 100% parameterized `SqlParameter[]` queries and `CommandType.StoredProcedure` (`sp_Checkout`); zero string concatenation of user input. |
| **NFR-03 (Performance)** | Covered by `IX_Vehicles_Filter` and `IX_Orders_Report` nonclustered covering indexes. |
| **NFR-04 (Usability)** | Consistent 3-color palette (`UiTheme`), `AcceptButton` on Login/Register, clear validation alerts, and instant demo credential display. |
| **NFR-05 (Reliability)** | `sp_Checkout` and `OrderRepository.UpdateOrderStatus` execute inside ACID SQL Server transactions with automatic rollback on failure. |
| **NFR-06 (Data Integrity)** | `CHECK`, `UNIQUE`, `DEFAULT`, `PRIMARY KEY`, and `ON DELETE NO ACTION` foreign keys preserve financial and historical order integrity. |
| **NFR-07 (Maintainability)** | Clean separation across `Models`, `DAL`, `BLL`, `Forms`, and `Helpers`. |
| **NFR-09 (Backup / Restore)** | Supported via SSMS or T-SQL scripts below. |

### Password Hashing Specification (`Helpers/PasswordHasher.cs`)

Plain-text passwords and weak unsalted hashes are strictly prohibited (`FR-AUTH-02`). Every user credential created via `DatabaseSeeder`, `RegisterForm`, `AdminUserForm`, or `ProfileForm` undergoes:

1. **Cryptographic Salt**: `RandomNumberGenerator.GetBytes(16)` generates a unique 128-bit random salt per password.
2. **Key Derivation**: `Rfc2898DeriveBytes.Pbkdf2` computes a 256-bit (32-byte) derived key using `HashAlgorithmName.SHA256` and `100,000` iterations.
3. **Storage Format**: Stored in `dbo.Users.PasswordHash` as `<Base64Salt>:<Base64Hash>` (`NVARCHAR(256)`).
4. **Verification**: `VerifyPassword` decodes both segments, recomputes the PBKDF2-SHA256 hash using the stored salt and iteration count, and compares byte arrays using `CryptographicOperations.FixedTimeEquals` to prevent timing side-channel attacks.

### Analytical Reports & Royalty Calculation (`ReportRepository.cs`)

| Report Name | Role Scope | Key SQL Aggregation & Purpose |
|---|---|---|
| **Sales Report** | SuperAdmin (All) / Admin (Own) | Joins `Orders`, `OrderItems`, `Vehicles`, `Brands`, `Franchises`, `Users` filtered by `OrderDate`. |
| **Inventory Report** | SuperAdmin (All) / Admin (Own) | Groups active vehicles (`IsActive = 1`) by `Franchise`, `VehicleType`, and `Status`, summing `StockValue`. |
| **Order Report** | SuperAdmin (All) / Admin (Own) | Lists order lifecycle and payment status (`COD`, `bKash`, `Nagad`, `Card`, `BankTransfer`). |
| **Customer Report** | SuperAdmin (All) / Admin (Own) | Counts orders and sums non-cancelled spend (`TotalSpent`) per customer. |
| **Review Report** | SuperAdmin (All) / Admin (Own) | Audits all ratings, comments, moderation visibility (`IsVisible`), and timestamps. |
| **Franchise Performance Report** | SuperAdmin Only | Ranks branches by order count, sales total, and `RoyaltyDue = SUM(o.TotalAmount * f.CommissionPct / 100.0)`. |

### Database Backup & Restore (SSMS / T-SQL)

```sql
-- Full Backup
BACKUP DATABASE CarBikeFranchiseDB
TO DISK = N'C:\Backups\CarBikeFranchiseDB_Full.bak'
WITH FORMAT, INIT, NAME = N'CarBikeFranchiseDB Full Backup';
GO

-- Restore Backup
USE master;
ALTER DATABASE CarBikeFranchiseDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
RESTORE DATABASE CarBikeFranchiseDB
FROM DISK = N'C:\Backups\CarBikeFranchiseDB_Full.bak'
WITH REPLACE;
ALTER DATABASE CarBikeFranchiseDB SET MULTI_USER;
GO
```

---

## 17. Functional Verification & Test Checklist

| Test Case | Steps | Expected Outcome |
|---|---|---|
| **DB Connectivity Test** | Launch app → click **Test Database Connection** → **Test Connection** | Displays `CONNECTED: CarBikeFranchiseDB` |
| **Account Lockout (`FR-AUTH-05`)** | Enter wrong password 5 times for a valid email | Locks account for 15 minutes; 6th attempt shows remaining lockout minutes |
| **Customer Registration** | Click **New Customer? Register Here** → submit valid info | Account created with salted PBKDF2 hash; login succeeds |
| **SuperAdmin Franchise & Admin** | Login as `ceo@autohub.com` → add Franchise & assign Admin | New Admin can log in and see only their assigned franchise |
| **Franchise Admin Isolation** | Login as `karim@autohub.com` → open **Manage Vehicles** | Only AutoHub Dhaka vehicles appear; cannot edit Chattogram/Sylhet stock |
| **Customer Filter & Cart** | Login as `nusrat@mail.com` → filter `Car` + `Dhaka` → Add to Cart | Item added; attempting to add the same vehicle again is blocked |
| **Atomic Checkout** | Open **My Cart** → **Proceed to Checkout** → choose `bKash` → Place Order | Order + Payment (`Paid`) created, vehicle marked `Sold`, cart cleared |
| **Delivery-Gated Review** | Try reviewing a `Pending` order vs. a `Delivered` order | `Pending` order is blocked; `Delivered` order saves 1–5 star review |
| **CSV Report Export** | Login as Admin/SuperAdmin → **Reports (CSV)** → **Generate** → **Export CSV** | Valid `.csv` file saved with headers and rows |

---

## 18. Troubleshooting Common Issues

| Issue / Error | Cause | Resolution |
|---|---|---|
| **`An Application Control policy has blocked this file (0x800711C7)`** | Windows 11 Smart App Control or WDAC is blocking locally compiled unsigned `.exe`/`.dll` binaries when launched from an external shell. | Open `Car & Bike Reselling.slnx` in **Visual Studio** and press **`F5`**, or review **Windows Security → App & browser control → Smart App Control settings**. |
| **SQL Error `4060`: Cannot open database** | `CarBikeFranchiseDB` has not been created on the target SQL instance yet. | Execute `Database/CarBikeFranchiseDB.sql` in SSMS against the instance named in `appsettings.json`. |
| **SQL Error `-1`, `2`, or `53`** | SQL Server service is stopped or `Server=` in `appsettings.json` is wrong. | Verify the running SQL Server instance name in SSMS or `services.msc` (e.g., `localhost` or `localhost\SQLEXPRESS`) and update `appsettings.json`. |
| **SQL Error `18456`: Login failed** | Windows/SQL account lacks permission on `CarBikeFranchiseDB`. | Confirm `Integrated Security=True` or configure valid SQL credentials securely without committing secrets. |
| **`MSB3027` / `MSB3021` during `dotnet build`** | A running instance of `Car & Bike Reselling.exe` is locking the output binary. | Close the open desktop application window and re-run `dotnet build`. |
