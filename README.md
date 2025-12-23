# CookieAuthApp

A .NET 10 web application demonstrating cookie-based authentication with Microsoft OAuth integration.

## Features

- Cookie-based authentication
- User registration and login
- Microsoft OAuth login
- Entity Framework Core with MySQL
- Bootstrap UI

## Setup

1. Clone the repository
2. Update `appsettings.json` with your configuration:
   - Database connection string
   - Microsoft OAuth Client ID and Client Secret

3. Run database migrations:
   ```bash
   dotnet ef database update
   ```

4. Run the application:
   ```bash
   dotnet run
   ```

## Configuration

Create your own `appsettings.json` file with:

```json
{
  "ConnectionStrings": {
    "LoginDbContext": "your-mysql-connection-string"
  },
  "Authentication": {
    "Microsoft": {
      "ClientId": "your-microsoft-client-id",
      "ClientSecret": "your-microsoft-client-secret"
    }
  }
}
```

## Microsoft OAuth Setup

1. Register your app in Azure Portal
2. Set redirect URI to: `http://localhost:5186/signin-microsoft`
3. Copy Client ID and Client Secret to your configuration