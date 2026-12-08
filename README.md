# Billing Project

A React client and ASP.NET Core API for managing products, orders, and order items. The API uses SQL Server with Entity Framework Core and JWT authentication.

## Requirements

- .NET 10 SDK and SQL Server LocalDB (or a SQL Server instance)
- Node.js and npm

## Run locally

1. Configure a signing key. From the `API` directory, initialize user secrets and set a random value of at least 32 UTF-8 bytes:

   ```powershell
   dotnet user-secrets init
   dotnet user-secrets set "AppSettings:Secret" "<a-random-secret-of-at-least-32-bytes>"
   ```

   The API intentionally does not ship with a usable JWT key. Production deployments should provide `AppSettings__Secret` through a secret manager or environment variable.

2. From `API`, apply the database migrations and start the API:

   ```powershell
   dotnet tool install --global dotnet-ef --version 10.0.15
   dotnet ef database update
   dotnet run --launch-profile "Billing API"
   ```

   The local profile serves HTTP at `http://localhost:4000`. The default database connection uses SQL Server LocalDB; override `ConnectionStrings__DefaultConnection` for another SQL Server.

3. In another terminal, copy `Client/.env.example` to `Client/.env`, then install and start the client:

   ```powershell
   cd Client
   npm install
   npm start
   ```

   The client runs at `http://localhost:3000`. To use another client origin, configure `Cors__AllowedOrigins__0` (or `Cors:AllowedOrigins` in configuration) on the API.

4. Open `http://localhost:3000`. Swagger is available at `http://localhost:4000/swagger` in the Development environment.

## Authentication and API access

Product reads are public. Product writes, order and order-item operations, and listing users require a valid bearer token; authenticate with `POST /users/authenticate`. Existing plaintext passwords are upgraded to password hashes after a successful login. This repository does not include user registration or seed a default account, so an account must already exist in the `Users` table.

## Production notes

Add a secure user provisioning workflow, configure a strong signing key and production database connection, and allow only trusted CORS origins. Do not use the development LocalDB connection in production.
