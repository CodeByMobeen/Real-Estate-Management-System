# Real Estate Management System

A Windows Forms application for managing real-estate properties, clients, agents, site visits, bookings, installments, payments, receipts, and reports. The UI uses MaterialSkin and the data is stored in SQL Server.

## Requirements

- Windows 10 or later
- .NET 10 SDK
- SQL Server LocalDB, SQL Server Express, or another SQL Server instance
- SQL Server Management Studio (SSMS) to initialize the database

## Clone the current UI branch

The current MaterialSkin version is on `theme-materialskin`. Clone that branch explicitly:

```powershell
git clone --branch theme-materialskin --single-branch https://github.com/CodeByMobeen/Real-Estate-Management-System.git
cd Real-Estate-Management-System
```

Cloning without `--branch theme-materialskin` checks out the repository's default branch instead.

## Set up the database

1. Install and start SQL Server LocalDB or SQL Server Express.
2. In SSMS, connect to the same SQL Server instance the app will use.
3. Open `schema.sql` from the repository and execute it once. It creates the `RealEstateDB` database, tables, constraints, and demo records. The script is for a fresh database and is not idempotent.
4. The default connection string targets the local default SQL Server instance over named pipes (`np:\\.\pipe\sql\query`). For another SQL Server instance, set `REALESTATE_SQL_CONNECTION_STRING` in the same PowerShell window you will use to build and run:

```powershell
$env:REALESTATE_SQL_CONNECTION_STRING = "Server=.\SQLEXPRESS;Database=RealEstateDB;Integrated Security=True;TrustServerCertificate=True;"
```

For SQL authentication, use a connection string with your own credentials and do not commit it.

## Configure OTP

`email.settings.json` is intentionally ignored by Git. Create your local settings file:

```powershell
Copy-Item .\email.settings.example.json .\email.settings.json
```

The example uses `DemoMode: true`, so the OTP is shown in a local dialog and no email account is needed. To send real email, set `DemoMode` to `false` and enter your SMTP settings and app password in `email.settings.json`. Never commit this file or share its credentials.

## Build and run

From the project directory:

```powershell
dotnet restore
dotnet build
dotnet run --project .\RealEstateApp.csproj
```

The demo database contains these accounts; each has the demo password `123`:

| Username | Role |
| --- | --- |
| `admin` | Admin |
| `agent1` | Agent |
| `accountant1` | Accountant |

Change demo credentials before using the application with non-demo data.

## Notes

- A successful build does not verify the SQL Server connection. The app checks its database connection on startup and shows an error if it cannot connect.
- The database script and sample accounts are for local development/demo use, not production deployment.
- The project targets `net10.0-windows`; it is not a cross-platform desktop app.
