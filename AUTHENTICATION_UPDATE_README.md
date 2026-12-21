# AgriConnect authentication update

## Included changes
- Added authenticated `POST /api/auth/change-password` endpoint. A user must provide the current password, a new password (minimum 12 characters), and matching confirmation.
- Added Admin-only `POST /api/auth/accounts/{id}/reset-password` endpoint.
- Added frontend Change password modal for signed-in users.
- Added Admin > Login Accounts page to create role accounts, list accounts, reset passwords, and activate/deactivate accounts.
- Forced the sign-in button to retain a visible green background and white label.
- Existing login endpoint and role selection remain in place.

## Important account provisioning order
Every Farmer, Supplier, and Officer login needs an existing profile ID in its own API database.
Known profiles from the supplied project context:
- Farmer profile ID 2: Test Farmer
- Farmer profile ID 3: aa
- Supplier profile ID 1: Green Harvest Supplies
- Officer: create a profile first through the Officer API `POST /api/officers` using an Admin JWT, then use the returned ID.

Admin account creation endpoint: `POST /api/auth/accounts` (through the frontend proxy `/api/admin/auth/accounts`).
Admin login accounts page uses this endpoint.

## Local configuration
For safety, `appsettings.Development.json` files were deliberately not included because the uploaded archive contained machine-specific database connection strings. Restore/create local ignored `appsettings.Development.json` files on your machine with your own SQL Server connection settings. Do not commit those files, passwords, JWT signing keys, or `.env` files.

The project requires the same JWT signing key, issuer, and audience across AdminApi, FarmerApi, AgriSupplierApi, AgriOfficerApi, and AgriConnectGateway. Configure these locally using .NET User Secrets as in your existing setup guide.

## Run
From the repository root, run each backend API in its own terminal as you did previously. Then run the frontend from:
`AgriConnectFrontend/AgriConnectFrontend`
using `npm ci` and `npm run dev`.

## Verification note
The archive was inspected and updated from the supplied source. A full .NET/Vite build could not be run in this environment because the required .NET SDK and npm dependency installation were unavailable here. Run the normal local builds before using this update beyond development.
