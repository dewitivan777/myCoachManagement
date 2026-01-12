# MyCoach Management

A modern SaaS multi-tenant coach management system built with Blazor and .NET 10.

## Overview

MyCoach Management is a comprehensive coaching platform that allows multiple organizations (tenants) to manage their coaches, clients, and coaching sessions in a secure, isolated environment. Each tenant has their own subdomain and data is completely segregated using multi-tenant architecture patterns.

## Features

- **Multi-Tenant Architecture**: Secure tenant isolation with subdomain-based routing
- **Coach Management**: Add, edit, and manage coaching staff with profiles, specializations, and rates
- **Client Management**: Comprehensive client records with contact information and notes
- **Session Scheduling**: Schedule and track coaching sessions with status management
- **Real-Time Updates**: Interactive Blazor Server components for responsive UI
- **Modern Tech Stack**: Built on .NET 10 with Entity Framework Core 10
- **Identity Management**: ASP.NET Core Identity for authentication and authorization

## Technology Stack

- **.NET 10**: Latest framework with performance improvements
- **Blazor Server**: Interactive web UI with real-time updates
- **Entity Framework Core 10**: Data access with multi-tenant support
- **SQL Server**: Relational database with LocalDB support
- **ASP.NET Core Identity**: User authentication and authorization
- **Bootstrap 5**: Responsive UI framework

## Architecture

### Multi-Tenancy

The application implements a shared database, shared schema multi-tenant architecture with:
- Tenant discrimination by subdomain
- Query filters for automatic tenant isolation
- Middleware for tenant context resolution
- Automatic tenant ID assignment on entity creation

### Project Structure

```
src/
├── MyCoachManagement.Web/          # Blazor Server web application
│   ├── Components/
│   │   ├── Pages/                  # Blazor pages/components
│   │   └── Layout/                 # Layout components
│   └── Program.cs                  # Application startup
├── MyCoachManagement.Core/         # Domain entities and interfaces
│   ├── Entities/                   # Domain models
│   └── Interfaces/                 # Service interfaces
└── MyCoachManagement.Infrastructure/ # Data access and services
    ├── Data/                       # DbContext and migrations
    ├── Services/                   # Service implementations
    └── Middleware/                 # Tenant resolution middleware
```

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server or SQL Server LocalDB
- Visual Studio 2022, VS Code, or Rider

### Installation

1. Clone the repository:
```bash
git clone https://github.com/dewitivan777/myCoachManagement.git
cd myCoachManagement
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Update the database connection string in `src/MyCoachManagement.Web/appsettings.json` if needed

4. Create the database and run migrations:
```bash
cd src/MyCoachManagement.Web
dotnet ef database update --project ../MyCoachManagement.Infrastructure
```

5. Run the application:
```bash
dotnet run
```

### Database Migrations

To create a new migration:
```bash
dotnet ef migrations add <MigrationName> --project src/MyCoachManagement.Infrastructure --startup-project src/MyCoachManagement.Web
```

To update the database:
```bash
dotnet ef database update --project src/MyCoachManagement.Infrastructure --startup-project src/MyCoachManagement.Web
```

## Usage

### Multi-Tenant Access

The application uses subdomain-based tenant resolution. To test locally:

1. Add entries to your hosts file for different tenants:
   - Windows: `C:\Windows\System32\drivers\etc\hosts`
   - Mac/Linux: `/etc/hosts`

```
127.0.0.1    acme.localhost
127.0.0.1    contoso.localhost
```

2. Create tenant records in the database:
```sql
INSERT INTO Tenants (Name, Subdomain, IsActive, CreatedDate)
VALUES ('Acme Coaching', 'acme', 1, GETUTCDATE()),
       ('Contoso Fitness', 'contoso', 1, GETUTCDATE());
```

3. Access the application using tenant subdomains:
   - http://acme.localhost:5000
   - http://contoso.localhost:5000

### Managing Coaches

1. Navigate to the "Coaches" page
2. Click "Add New Coach" to create a coach profile
3. Fill in coach details including specialization and hourly rate
4. Save and manage active coaches

### Managing Clients

1. Navigate to the "Clients" page
2. Click "Add New Client" to create a client record
3. Enter client information and notes
4. Track client engagement and history

### Scheduling Sessions

1. Navigate to the "Sessions" page
2. Click "Schedule New Session"
3. Select a coach and client
4. Set date, time, and duration
5. Track session status (Scheduled, Confirmed, In Progress, Completed, etc.)

## Development

### Building the Solution

```bash
dotnet build MyCoachManagement.sln
```

### Running Tests

```bash
dotnet test
```

## Deployment

### Azure App Service

1. Configure connection strings in Azure portal
2. Set up custom domains for each tenant
3. Deploy using Azure DevOps, GitHub Actions, or Visual Studio

### Docker

```bash
docker build -t mycoach-management .
docker run -p 8080:80 mycoach-management
```

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is licensed under the MIT License.

## Comparison with BlazorBookingSystem

This application is a complete rewrite and enhancement of the original BlazorBookingSystem with:
- Multi-tenant SaaS architecture (vs single tenant)
- Latest .NET 10 framework (upgraded from older versions)
- Enhanced data models for coaching scenarios
- Improved UI/UX with modern Bootstrap components
- Scalable architecture for enterprise use
- Better separation of concerns with layered architecture

## Support

For issues, questions, or contributions, please open an issue on GitHub.
