# El Modkhom — Standalone Local Demo

This package runs independently on another computer. It does **not** connect to the developer's laptop or original database. Each recipient uses their own local MySQL database.

## Included demo content

The application contains a `DemoDataSeeder` with sample Tunisian ceramic products, categories, artisan profiles, collections, materials, colors, styles, uses, synonyms and translations. Product image assets are included in `ElModkhom.Web/wwwroot`. On first launch, the app applies its EF Core migrations and seeds this sample catalogue into the recipient's local database.

The package does not include the developer's MySQL database file, MySQL credentials, personal customer database, or a default administrator password. The demo catalogue is sample content, not a copy of a private live database.

## Requirements

- Windows 10/11
- .NET 10 SDK
- MySQL Server 8.x running locally
- MySQL Workbench (for creating the empty database)

## Run on a new computer

1. Extract the ZIP file.
2. Start the local MySQL Server service.
3. Open `Database/create-local-database.sql` in MySQL Workbench and execute it. It creates an empty database named `el_modkhom_demo`.
4. Double-click `RUN-ELMODKHOM.bat`.
5. Enter the username and password for the MySQL account on that computer. The password is entered as a hidden prompt.
6. The script stores the connection string in that Windows user's .NET User Secrets (outside this project folder), restores packages, and starts the application.
7. Open `http://localhost:5085`.

On first startup, the application creates the tables through EF Core migrations and inserts the demo dataset. Later starts reuse that local database.

## Important separation

- Database name: `el_modkhom_demo`
- Database host: `localhost`
- No remote database host is configured.
- The application is restricted to the separate `el_modkhom_demo` database name.
- Each person has their own local data. Orders, accounts and changes made by one person are not shared with another person's computer.

## Optional administrator account

No default administrator account or password is shipped. To create a local development administrator, run these commands from `ElModkhom/ElModkhom.Web` in PowerShell, using credentials you choose for that computer:

```powershell
dotnet user-secrets set "Admin:Email" "your-admin@example.test"
dotnet user-secrets set "Admin:Password" "Choose-A-Strong-Password-123"
```

Then start the app in Development. Never commit these values.

## Manual run

From `ElModkhom/ElModkhom.Web`, after creating the database and setting the connection string in User Secrets:

```powershell
dotnet restore
dotnet run --no-launch-profile --urls http://localhost:5085
```

## Technology

ASP.NET Core MVC / Razor Pages, C# / .NET 10, Entity Framework Core, MySQL, ASP.NET Core Identity, Bootstrap, HTML, CSS and JavaScript.

## Note

This is a development/demo package. Review `SECURITY.md` before any public production deployment.
