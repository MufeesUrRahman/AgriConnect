# AgriConnect Frontend

A responsive React + TypeScript + Vite frontend for the AgriConnect .NET 8 service-oriented backend.

## Requirements
- Node.js 20.19+ or 22.12+
- npm
- The AgriConnect .NET APIs and SQL Server running locally

## Run
```bash
npm install
cp .env.example .env.local
npm run dev
```
Open the local URL printed by Vite (normally http://localhost:5173).

## API configuration
Edit `.env.local` to match the HTTPS URLs printed by each .NET API when running. Defaults are based on the backend launch profiles: Farmer 7001, Supplier 7011, Officer 7021, Admin 7031, Gateway 7041.

## Important: enable CORS
The current backend Program.cs files do not register CORS. Before a browser frontend can call the APIs, add a CORS policy to each API's `Program.cs` before `builder.Build()`:
```csharp
builder.Services.AddCors(options =>
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()));
```
Then, after `var app = builder.Build();` and before `app.MapControllers();`, add:
```csharp
app.UseCors("Frontend");
```
Apply this to FarmerApi, AgriSupplierApi, AgriOfficerApi and AdminApi. Apply it to the Gateway too if the frontend calls it directly. Do not use AllowAnyOrigin with credentials when authentication is added.

## Current integration
The dashboard reads supply requests, crop listings and platform users from the existing GET endpoints. Other role pages and create/update workflows can be added against the existing controller DTOs as the backend is verified. This starter does not invent authentication or role permissions; implement those before production use.
