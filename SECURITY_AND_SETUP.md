# AgriConnect – Authentication and security repair notes

This package contains source-level repairs based on the uploaded project. It intentionally excludes `.git`, build output, `node_modules`, and the SQL backup file.

## What was changed

- Added a fallback authorization policy to all five .NET applications so unannotated API endpoints do not silently remain public.
- Kept the Admin login endpoint anonymous; login is the entry point for obtaining a JWT.
- Added Admin-only Auth Account provisioning endpoints:
  - `GET /api/auth/accounts`
  - `GET /api/auth/accounts/{id}`
  - `POST /api/auth/accounts`
  - `PATCH /api/auth/accounts/{id}/active`
- Auth account creation hashes passwords using ASP.NET Core `PasswordHasher`; plaintext passwords are never returned.
- Added Officer/Admin authorization to Officer API controllers and scoped Officer recommendations and verifications to the authenticated officer profile ID.
- Scoped Farmer supply requests and Farmer orders to the `profileId` claim. The server sets the farmer owner on create and does not accept a client-supplied owner on update.
- Scoped Farmer crop listing create/update/delete operations to the authenticated farmer. Crop listing reads remain available to authenticated farmers for marketplace browsing.
- Restricted Farmer profile reads and updates to the authenticated profile; Farmer profile creation is not exposed through the authenticated self-service endpoint.
- Restricted Supplier profile access to the authenticated supplier profile. Listing, creation and deletion of supplier profiles are Admin-only.
- Retained supplier ownership filtering for inventory, quotations and deliveries.
- Added a role-selection/login screen to the React frontend, sends the JWT as a Bearer token on API requests, and replaced the old role-switch action with logout. The token is held in `sessionStorage` for this local-development implementation.
- Added a PowerShell script to configure one shared JWT signing key in User Secrets for all five projects.

## Important setup

1. Open PowerShell in the folder containing `AgriConnect.sln`.
2. Check the SQL Server instance name on your machine. Update each project's `appsettings.Development.json` connection string if your instance is different.
3. Configure the shared JWT settings:

   ```powershell
   .\scripts\Configure-JwtSecrets.ps1
   ```

4. Build each API separately:

   ```powershell
   dotnet build .\AdminApi\AdminApi.csproj
   dotnet build .\FarmerApi\FarmerApi.csproj
   dotnet build .\AgriSupplierApi\AgriSupplierApi.csproj
   dotnet build .\AgriOfficerApi\AgriOfficerApi.csproj
   dotnet build .\AgriConnectGateway\AgriConnectGateway.csproj
   ```

5. Install and build the frontend:

   ```powershell
   cd .\AgriConnectFrontend\AgriConnectFrontend
   npm ci
   npm run build
   ```

6. Run the five APIs and frontend using the ports configured in the launch settings and Vite proxy.

## Provisioning Farmer, Supplier and Officer login accounts

The Admin account must sign in first. Use the Admin API Swagger UI or an authenticated HTTP client to create role accounts at `POST /api/auth/accounts`.

Example request body (replace all example values):

```json
{
  "fullName": "Example Supplier",
  "email": "supplier@example.com",
  "password": "Use-A-Unique-Long-Password",
  "role": "Supplier",
  "profileId": 12
}
```

`profileId` must be the ID of an existing Supplier, Farmer or AgricultureOfficer profile in its own database. The account endpoint validates that a positive ID was supplied, but it cannot independently verify the profile across the separate databases. The administrator must verify the profile ID and email association before provisioning. Admin accounts must use `profileId: null`.

## Known limitations that still need integration work

These are not represented as completed features:

- Delivery tracking for Farmers is not enabled yet. A secure cross-API lookup is needed to verify that a delivery's `OrderId` belongs to the authenticated farmer.
- Supplier delivery creation/update still needs a cross-API check that the referenced FarmerOrder exists and that its `SupplierId` matches the authenticated supplier. Supplier ownership of the delivery row alone is not enough to prove the order relationship.
- Quotation creation still needs a cross-API check that the `SupplyRequestId` exists and that the request is eligible for quotation. Farmer-visible quotation filtering also needs that ownership check.
- Recommendations and verifications are scoped to the Officer profile, but the Officer API does not yet verify the referenced Farmer or SupplyRequest against Farmer API records.
- The login UI uses `sessionStorage`. For production, prefer an HttpOnly, Secure, SameSite cookie with a backend-for-frontend pattern, add CSRF protections as appropriate, and implement refresh/revocation if required.
- The API currently uses short-lived signed JWTs without server-side token revocation. Logging out clears the browser session but does not revoke an already-issued token.
- Auth account provisioning requires the administrator to verify that `ProfileId` belongs to the specified role and that the email matches the profile. This cross-database verification should be automated before production.
- Existing Admin `PlatformUsers` are not the same as `AuthAccounts`. Login identities are managed through `/api/auth/accounts`.

## Verification status

The source was inspected and modified in this environment. A .NET SDK was not available here, and the frontend dependencies could not be installed, so the .NET builds and Vite production build were **not run on this package**. Run the commands above on the Windows development machine before replacing the working project. Do not deploy this package to production until the known cross-service checks and integration tests are completed.
