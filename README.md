# Nova Store

Nova Store is a .NET 10 ASP.NET Core MVC e-commerce application arranged as a three-project solution:

- `NovaStore.Presentation` contains the MVC controllers, Razor views, static assets, configuration, session cart, and application startup.
- `NovaStore.BusinessLogic` contains store and user service interfaces and implementations.
- `NovaStore.DataAccess` contains the Identity EF Core context, user repository, and the product, category, account, cart, and order models plus the JSON repository.

Dependency direction is `Presentation → BusinessLogic → DataAccess`. Open `NovaStore.slnx` or run `dotnet run --project NovaStore.Presentation`.

## Existing functionality

The storefront supports product browsing, search, category filtering, sorting, product details, cart updates, checkout, customer registration/login/profile, and order history. The admin area supports product CRUD, product details, category management, and order status updates. Authentication uses ASP.NET Core Identity with SQL Server and the `Admin`/`User` roles. All Admin routes require the `Admin` role.

Products, orders, categories, reviews, and customer store-account records retain their JSON format in `App_Data` under the app output folder. Identity users, password hashes, and roles are stored in the separate SQL Server database. On startup, existing JSON customer accounts are imported into Identity and linked to their existing store-account IDs; product, order, favorite, and review data stay in JSON. New passwords are stored only by Identity. When upgrading from the original project output layout, existing JSON files are copied forward if the new output has no corresponding file; the source files are left untouched. The cart remains in ASP.NET Core session.

`ApplicationDbContext` contains the Identity tables only. The `IdentityInitialCreate` EF Core migration creates those tables without changing the JSON-backed store. Startup applies pending EF migrations. The default development connection uses SQL Server LocalDB; configure `ConnectionStrings__IdentityDatabase` for another SQL Server instance.

## Run

Install the .NET 10 SDK and SQL Server LocalDB (or configure another SQL Server), then run:

```powershell
dotnet restore NovaStore.slnx
dotnet build NovaStore.slnx
dotnet run --project NovaStore.Presentation
```

Checkout supports cash on delivery and records card or wallet selections without processing online payments. Product images use Unsplash URLs.

Before first startup, configure `AdminSeedPassword` through a secret provider. The seeder creates the `admin` account without an email address and adds the Admin role once; Identity hashes the configured password. In a local PowerShell session, set the environment variable and then run:

```powershell
$adminSecret = Read-Host "AdminSeedPassword" -AsSecureString
$env:AdminSeedPassword = [System.Net.NetworkCredential]::new("", $adminSecret).Password
Remove-Variable adminSecret
dotnet run --project NovaStore.Presentation
```

For deployment, provide `AdminSeedPassword` from the hosting platform's secret store. Do not commit the password or put it in `appsettings.json`. If `AdminSeedPassword` is missing, startup continues, but the default Admin account is not created.
