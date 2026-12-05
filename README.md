# Todo_Project_dotnetfullstack

A full-stack todo application with an ASP.NET Core Web API and an Angular client.

## Features

- Register and sign in with JWT-based authentication
- Create, complete, and delete todo items
- Organize todos into categories and set priority and due dates
- View account details

## Requirements

- .NET 10 SDK
- Node.js and npm
- SQL Server
- Entity Framework Core CLI (`dotnet-ef` 10.x)

The API's default connection string targets a local SQL Server instance (`Data Source=.`). If your SQL Server is elsewhere, configure `ConnectionStrings:DefaultConnection` using user secrets or an environment variable.

## Configure and run the API

From the project root, configure a private JWT signing key. The following PowerShell commands generate a random 32-byte key and store it outside source control:

```powershell
$secretBytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($secretBytes)
$rng.Dispose()
$jwtKey = [Convert]::ToBase64String($secretBytes)
dotnet user-secrets set "Jwt:SigningKey" $jwtKey --project .\Todo.API\Todo.API.csproj
```

Apply the database migrations:

```powershell
dotnet ef database update --project .\Todo.API\Todo.API.csproj
```

If `dotnet ef` is not installed, install the matching CLI:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.0
```

Start the API:

```powershell
dotnet run --project .\Todo.API\Todo.API.csproj --launch-profile http
```

The API listens at `http://localhost:5062`; Swagger UI is available at `http://localhost:5062/swagger` in Development.

## Configure and run the Angular client

In another terminal:

```powershell
Set-Location .\Todo.Client
npm ci
npm start
```

Open `http://localhost:4200`. The client calls the API at `http://localhost:5062/api`; the API's `AllowAngular` CORS policy permits the development origin `http://localhost:4200`. Registration passwords must be 12–128 characters.

## Build

Build the API from the project root:

```powershell
dotnet build .\Todo.API\Todo.API.csproj
```

Build the client from `Todo.Client`:

```powershell
npm run build
```
