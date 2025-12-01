# Restaurant Human Resource Management System

A comprehensive **ASP.NET Core MVC** application designed for managing human resources in restaurant operations. This system provides role-based access control and essential HR functionalities including employee management, attendance tracking, payroll processing, booking management, and real-time communication.

## 🎯 Main Features

- **Employee Management** - Manage staff information, positions, and permissions
- **Attendance Tracking** - Monitor employee work hours and schedules
- **Payroll System** - Process salaries with allowances and deductions
- **Booking Management** - Handle table reservations and customer bookings
- **Dish & Menu Management** - Manage restaurant menu, dishes, and ingredients
- **Real-time Chat** - Built-in messaging system using SignalR
- **Role-based Access Control** - Route-based permissions for different positions
- **Dashboard & Statistics** - Visual insights into business operations

## 🏗️ Architecture

This project follows a **3-layer architecture**:

- **PresentationLayer** - ASP.NET Core MVC with Views, Controllers, SignalR
- **BusinessLogicLayer** - Services, DTOs, validation logic, utilities
- **DataAccessLayer** - Entity Framework Core models, DbContext, repositories

## 🔐 Seed Users for Login

The system comes with pre-configured user accounts for testing. All accounts use the same password: **`Admin@1234`**

| Position      | Email               | Password   | Description                             |
| ------------- | ------------------- | ---------- | --------------------------------------- |
| **Manager**   | manager@gmail.com   | Admin@1234 | Full system access with all permissions |
| **Waiter**    | waiter@gmail.com    | Admin@1234 | Booking and table management access     |
| **Marketing** | marketing@gmail.com | Admin@1234 | Blog and marketing management access    |
| **Chef**      | chef@gmail.com      | Admin@1234 | Kitchen and booking view access         |

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- SQL Server (LocalDB or full version)
- Visual Studio 2022 or VS Code

### Installation

1. Clone the repository:

```bash
git clone https://github.com/shinjuuichi/PRN222_Group2_HRM.git
cd PRN222_Group2_HRM
```

2. Restore dependencies:

```bash
dotnet restore
```

3. Update database connection string in `PresentationLayer/appsettings.json` if needed

4. Apply database migrations:

```bash
dotnet ef database update -p DataAccessLayer -s PresentationLayer
```

5. Run the application:

```bash
dotnet run --project PresentationLayer
```

6. Access the application at `https://localhost:8080`

## 🛠️ Technology Stack

- **Framework**: ASP.NET Core MVC 8.0
- **Database**: SQL Server with Entity Framework Core
- **Real-time Communication**: SignalR
- **Authentication**: Cookie-based with role permissions
- **UI**: Bootstrap 5, jQuery
- **Image Storage**: ImgBB API
- **Payment Integration**: VietQR

## 📝 License

This project is developed as part of PRN222 coursework.
