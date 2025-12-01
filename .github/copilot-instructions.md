# GitHub Copilot Instructions for PRN222_Group2_HRM

## Architecture Overview

This is a **3-layer ASP.NET Core MVC application** for restaurant Human Resource Management with role-based access:

- **PresentationLayer**: ASP.NET Core MVC with Views, Controllers, SignalR Chat Hub
- **BusinessLogicLayer**: Services, DTOs, validation logic, utilities
- **DataAccessLayer**: Entity Framework Core models, DbContext, repositories

## Project Structure Patterns

### Entity & Service Layer Pattern

- All entities inherit from `BaseEntity` or `BaseEntityWithImage` in `DataAccessLayer.Commons.EntityAbstractions`
- Services follow `ICrudService<T>` and `IGetService<T>` interfaces in `BusinessLogicLayer.Interfaces.Base`
- Controllers inherit from `CrudController<T>` or `GetController<T>` abstractions
- Use enums extensively for status fields: `BookingStatusEnum`, `PayrollStatusEnum`, `UserStatusEnum`

### Dependency Injection Setup

Services are registered through extension methods in specific order:

```csharp
// Program.cs pattern
builder.Services.AddInfrastructureServices(configuration); // DbContext + repositories
builder.Services.AddWebAPIServices(configuration); // Web services, middleware, SignalR
```

### Custom Validation Attributes

The project uses **custom validation attributes** with consistent error messaging:

- `[MessageRequired]` instead of `[Required]`
- `[MessageMaxLength(255)]` instead of `[MaxLength]`
- `[NumberPositive]` and `[NumberMustBeEqualOrGreaterThan(0.5)]` for numeric validation

**Always use these custom attributes** when adding validation to models/DTOs.

## Database Patterns

### Entity Framework Configuration

- DbContext: `ApplicationDbContext` with SQL Server
- Audit entities have **soft delete** with global query filters (`e => !e.IsDeleted`)
- Decimal precision: `numeric(10, 2)` for all decimal/double properties via `ConfigureConventions`
- Extensive **seed data** for all entities via `GenerateXXXSeed()` extension methods in `OnModelCreating`

### Key Domain Model Relationships

- **Permission System**: `User` → `Position` → `PositionPermission` (route-based authorization)
- **Booking System**: `User` → `Booking` → `BookingDetail` ← `Dish`
- **HR Features**: `User` → `Attendance`, `WorkSchedule`, `Payroll` (with `Allowance`/`Deduction`)
- **Chat System**: `User` ↔ `UserConversation` ↔ `Conversation` → `Message` (many-to-many)
- **Restaurant**: `Dish` → `DishCategory`, `RecipeIngredient` ← `Ingredient` → `IngredientCategory`

## Key Development Workflows

### Adding New Entities

1. Create model in appropriate `DataAccessLayer/Models/` subfolder (Users/, Bookings/, etc.)
2. Inherit from `BaseEntity` or `BaseEntityWithImage`
3. Add custom validation attributes (`[MessageRequired]`, `[MessageMaxLength]`, etc.)
4. Add DbSet to `ApplicationDbContext`
5. Create seed data method `GenerateXXXSeed()` and call in `OnModelCreating`
6. Run migration: `dotnet ef migrations add MigrationName -p DataAccessLayer -s PresentationLayer`

### Creating Services

1. Define interface in `BusinessLogicLayer/Interfaces/Services/` (use subfolders like UserServices/, BookingServices/)
2. Implement in `BusinessLogicLayer/Implements/Services/` (mirror folder structure)
3. Register in `ServiceScopeExtension.AddServiceScoped()` method

### Adding Controllers

1. Inherit from `CrudController<T>` for full CRUD or `GetController<T>` for read-only
2. Override `SetViewDataForCreateAsync()` and `SetViewDataForUpdateAsync()` for dropdown data (SelectList pattern)
3. Place in role-specific folders: `Controllers/Managers/`, `Controllers/Waiters/`, `Controllers/Marketings/`

## Configuration & External Services

### AppConfiguration Pattern

Configuration is strongly-typed via `AppConfiguration` class with nested config sections:

- `DatabaseConfig` - connection string, cache settings
- `EmailConfig` - SMTP credentials
- `ImgBBConfig` - image upload API key
- `GoogleConfig` - OAuth credentials
- `VietQrConfig` - payment QR code settings

Access via dependency injection as singleton.

### Image Handling

Uses ImgBB for image uploads via `ImageUtil.SaveImageAsync()`. Controllers automatically handle `IFormFile` uploads for entities implementing `IHasImage`.

### SignalR Real-time Communication

- Chat hub at `/chatHub` endpoint (`ChatHub` extends `Hub`)
- Registered via `SignalRExtension.AddSignalRServices()` and `UseSignalRServices()`

## Permission System & Role-Based Controllers

Route-based authorization using `PositionPermission`:

- Each `Position` has multiple `PositionPermission` entries with `PermittedRoute` and `CanWrite` flag
- Routes like `/DishManagement`, `/EmployeeInformationManagement` mapped to positions
- Use `Position.IsAllowRoute(string route)` method for authorization checks
- `RollbackRoute` property defines where to redirect unauthorized users

## Common Patterns & Gotchas

### ViewData Population Pattern

Always override both methods in controllers to populate ViewBag dropdowns:

```csharp
protected override async Task SetViewDataForCreateAsync(Entity? entity = null)
{
    ViewBag.Categories = new SelectList(await categoryService.GetAllAsync(), "Id", "Name");
    await base.SetViewDataForCreateAsync(entity);
}
```

### Entity Validation

Use `entity.TryValidate()` extension method in services before saving to trigger custom validation attributes and throw `ValidationFailureException`.

### Calculated Properties

Entities have calculated methods like `GetTotalBookingPrice()`, `GetTotalBookingQuantity()` - use these instead of manual calculations.

## Build & Run Commands

```bash
# Build solution
dotnet build

# Run with hot reload
dotnet watch run --project PresentationLayer

# Database migrations
dotnet ef migrations add MigrationName -p DataAccessLayer -s PresentationLayer
dotnet ef database update -p DataAccessLayer -s PresentationLayer

# Restore packages
dotnet restore
```

Start with `PresentationLayer` as startup project. Connection string in `appsettings.json`.

## Project Structure Patterns

### Entity & Service Layer Pattern

- All entities inherit from `BaseEntity` or `BaseEntityWithImage` in `DataAccessLayer.Commons.EntityAbstractions`
- Services follow `ICrudService<T>` and `IGetService<T>` interfaces in `BusinessLogicLayer.Interfaces.Base`
- Controllers inherit from `CrudController<T>` or `GetController<T>` abstractions

### Dependency Injection Setup

Services are registered through extension methods:

- `BusinessLogicLayer.DependencyInjection.AddInfrastructureServices()` - registers DbContext + repositories/services
- `PresentationLayer.DependencyInjection.AddWebAPIServices()` - registers web services, middleware, SignalR

### Custom Validation Attributes

The project uses **custom validation attributes** with consistent error messaging:

- `[MessageRequired]` instead of `[Required]`
- `[MessageMaxLength(255)]` instead of `[MaxLength]`
- `[MessageStringLength(10, 11)]` for phone numbers
- `[NumberPositive]` and `[NumberMustBeEqualOrGreaterThan(0.5)]` for numeric validation

**Always use these custom attributes** when adding validation to models/DTOs.

## Database Patterns

### Entity Framework Configuration

- DbContext: `ApplicationDbContext` with SQL Server
- Audit entities have **soft delete** with global query filters (`e => !e.IsDeleted`)
- Decimal precision: `numeric(10, 2)` for all decimal/double properties
- Extensive **seed data** for all entities via `GenerateXXXSeed()` extension methods

### Model Relationships

- Users have Positions (roles) with PositionPermissions for route-based authorization
- Booking system: User → Booking → BookingDetail ← Dish
- HR features: Users have Attendance, WorkSchedule, Payroll with Allowances/Deductions
- Chat system: Conversations with Messages and UserConversations (many-to-many)

## Key Development Workflows

### Adding New Entities

1. Create model in appropriate `DataAccessLayer/Models/` subfolder
2. Inherit from `BaseEntity` or `BaseEntityWithImage`
3. Add custom validation attributes (`[MessageRequired]`, etc.)
4. Add DbSet to `ApplicationDbContext`
5. Create seed data method and call in `OnModelCreating`
6. Run migration: `dotnet ef migrations add MigrationName -p DataAccessLayer -s PresentationLayer`

### Creating Services

1. Define interface in `BusinessLogicLayer/Interfaces/Services/`
2. Implement in `BusinessLogicLayer/Implements/Services/`
3. Register in `ServiceScopeExtension.AddServiceScoped()`

### Adding Controllers

1. Inherit from `CrudController<T>` for full CRUD or `GetController<T>` for read-only
2. Override `SetViewDataForCreateAsync()` and `SetViewDataForEditAsync()` for dropdown data
3. Place in role-specific folders: `Controllers/Managers/`, `Controllers/Waiters/`, etc.

## Configuration & External Services

### AppConfiguration Pattern

Configuration is strongly-typed via `AppConfiguration` class with nested config sections:

- `DatabaseConfig` - connection string, cache settings
- `EmailConfig` - SMTP credentials
- `ImgBBConfig` - image upload API key
- `GoogleConfig` - OAuth credentials
- `VietQrConfig` - payment QR code settings

### Image Handling

Uses ImgBB for image uploads via `ImageUtil.SaveImageAsync()`. Controllers automatically handle `IFormFile` uploads for entities implementing `IHasImage`.

## Permission System

Route-based authorization using `PositionPermission`:

- Each `Position` has multiple `PositionPermission` entries
- Routes like `/EmployeeManagement`, `/BookingManagement` mapped to positions
- Manager position has all permissions; Waiter/Marketing/Chef have specific routes

## Common Gotchas

### View Data Population

Always override `SetViewDataForCreateAsync()` and `SetViewDataForEditAsync()` in controllers to populate ViewBag dropdowns:

```csharp
protected override async Task SetViewDataForCreateAsync(Entity? entity = null)
{
    ViewBag.Categories = new SelectList(await categoryService.GetAllAsync(), "Id", "Name");
}
```

### Entity Validation

Use `entity.TryValidate()` extension method in services before saving to trigger custom validation attributes.

### Soft Delete Awareness

Remember that `AuditableEntity` types have global query filters. Use `.IgnoreQueryFilters()` if you need to include deleted records.

## Build & Run Commands

```bash
# Build solution
dotnet build

# Run with hot reload
dotnet watch run --project PresentationLayer

# Database migrations
dotnet ef migrations add MigrationName -p DataAccessLayer -s PresentationLayer
dotnet ef database update -p DataAccessLayer -s PresentationLayer

# Restore packages
dotnet restore
```

Start with `PresentationLayer` as the startup project. Default connection string points to LocalDB.
