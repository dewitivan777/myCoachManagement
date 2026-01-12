# Quick Start Guide

Get MyCoach Management running in under 5 minutes!

## Prerequisites

- ✅ [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) installed
- ✅ SQL Server or SQL Server LocalDB (usually comes with Visual Studio)
- ✅ Git for cloning the repository

## Step 1: Clone the Repository

```bash
git clone https://github.com/dewitivan777/myCoachManagement.git
cd myCoachManagement
```

## Step 2: Restore Dependencies

```bash
dotnet restore
```

## Step 3: Update Database Connection (Optional)

If you're not using SQL Server LocalDB, update the connection string in:
```
src/MyCoachManagement.Web/appsettings.json
```

Default connection string:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MyCoachManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

## Step 4: Create the Database

```bash
cd src/MyCoachManagement.Web
dotnet ef database update --project ../MyCoachManagement.Infrastructure
```

This will create the database and apply all migrations.

## Step 5: Run the Application

```bash
dotnet run
```

The application will start and display URLs like:
```
Now listening on: http://localhost:5000
Now listening on: https://localhost:5001
```

## Step 6: Access the Application

Open your browser and navigate to:
```
http://localhost:5000
```

You should see the MyCoach Management dashboard!

## Testing Multi-Tenancy (Optional)

To test the multi-tenant features:

### 1. Add Host Entries

**Windows** - Edit `C:\Windows\System32\drivers\etc\hosts` (as Administrator)
**Mac/Linux** - Edit `/etc/hosts` (with sudo)

Add these lines:
```
127.0.0.1    acme.localhost
127.0.0.1    contoso.localhost
```

### 2. Create Test Tenants

Connect to your database and run:

```sql
USE MyCoachManagementDb;

INSERT INTO Tenants (Name, Subdomain, ContactEmail, IsActive, CreatedDate)
VALUES 
  ('Acme Coaching', 'acme', 'admin@acme.com', 1, GETUTCDATE()),
  ('Contoso Fitness', 'contoso', 'admin@contoso.com', 1, GETUTCDATE());
```

### 3. Access Tenant-Specific URLs

Run the application on port 5000:
```bash
dotnet run --urls "http://localhost:5000"
```

Then visit:
- **Acme Tenant**: http://acme.localhost:5000
- **Contoso Tenant**: http://contoso.localhost:5000

Each tenant will have completely isolated data!

## What to Try First

1. **Add a Coach**
   - Click "Coaches" in the navigation menu
   - Click "Add New Coach"
   - Fill in the details and save

2. **Add a Client**
   - Click "Clients" in the navigation menu
   - Click "Add New Client"
   - Enter client information and save

3. **Schedule a Session**
   - Click "Sessions" in the navigation menu
   - Click "Schedule New Session"
   - Select a coach and client
   - Set date, time, and duration
   - Save the session

## Common Issues

### Port Already in Use
If port 5000 is in use, specify a different port:
```bash
dotnet run --urls "http://localhost:5555"
```

### Database Connection Error
- Ensure SQL Server LocalDB is installed
- Check the connection string in appsettings.json
- Try connecting to the database with SQL Server Management Studio

### Migration Error
If you get a migration error:
```bash
# Remove existing database
dotnet ef database drop --project ../MyCoachManagement.Infrastructure --force

# Recreate database
dotnet ef database update --project ../MyCoachManagement.Infrastructure
```

### Localhost Not Working
If localhost doesn't work:
- Try 127.0.0.1 instead
- Check your firewall settings
- Ensure no other application is using the port

## Next Steps

- Read the full [README.md](README.md) for detailed documentation
- Check out [IMPLEMENTATION.md](IMPLEMENTATION.md) for architecture details
- Explore the code to understand the multi-tenant architecture
- Customize the UI and add new features

## Getting Help

If you run into issues:
1. Check the console output for error messages
2. Review the logs in the application
3. Open an issue on GitHub with details about the problem

## Development Tips

### Hot Reload
The application supports hot reload. Make changes to Razor files and see them instantly!

### Database Changes
After modifying entity models:
```bash
# Create a new migration
dotnet ef migrations add YourMigrationName --project ../MyCoachManagement.Infrastructure --startup-project .

# Apply the migration
dotnet ef database update --project ../MyCoachManagement.Infrastructure
```

### Viewing the Database
Use one of these tools:
- SQL Server Management Studio (SSMS)
- Azure Data Studio
- Visual Studio's SQL Server Object Explorer

Database location: `(localdb)\\mssqllocaldb`
Database name: `MyCoachManagementDb`

## Production Deployment

For production deployment, see:
- [Deployment Guide](README.md#deployment) in the README
- Consider using Azure App Service, Docker, or IIS

## Have Fun!

You now have a fully functional multi-tenant coach management system. Customize it, extend it, and make it your own!

Happy coaching! 🎯
