# AgriConnect Frontend

React + Vite frontend for the supplied AgriConnect .NET APIs.

## Run
1. Extract this folder inside your existing `AgriConnect` solution folder, alongside `FarmerApi`, `AgriSupplierApi`, `AgriOfficerApi`, `AdminApi`, and `AgriConnectGateway`.
2. Open a terminal in `AgriConnectFrontend`.
3. Run `npm.cmd install`
4. Run `npm.cmd run dev`
5. Open `http://localhost:5173`

The Vite development proxy forwards requests to the API ports in the supplied `launchSettings.json` and avoids browser CORS issues during local development. The proxy currently targets HTTPS localhost ports 7001, 7011, 7021, 7031, and 7041. If your APIs use different ports, update `vite.config.js`.

## Implemented API modules
- Farmer: `farmers`, `supply-requests`, `crops`, `farmer-orders`
- Supplier: `suppliers`, `inventory-items`, `quotations`, `deliveries`
- Agriculture Officer: `agriculture-officers`, `verifications`, `recommendations`
- Admin: `users`, `audit-logs`

Create, list, edit, delete and search operations call the corresponding CRUD endpoints in the supplied controllers. The request fields follow the DTOs in the uploaded backend.

## Important backend limitations discovered in the supplied ZIP
- The supplied backend does not contain authentication/login endpoints. The role switch in this frontend is a development role/workspace selector, not secure authentication or authorization.
- The gateway only exposes health and a few integration GET endpoints; this frontend calls the individual service APIs for the CRUD modules.
- The supplied APIs expose CRUD endpoints but do not implement the complete multi-service workflow (for example, automatic quotation-to-order conversion or a transactional approval pipeline). The UI can create and update records through the available endpoints, but those cross-service actions need backend workflow endpoints/business rules to be truly automated.
- The supplied `FarmerApi/appsettings.json` and `AgriSupplierApi/appsettings.json` contain unresolved Git merge-conflict markers in the ZIP. Since you confirmed your local services are running, do not overwrite your working local appsettings with those files. Resolve the conflicts in the source ZIP copies before trying to run a fresh backend from this archive.
- No real credentials or secrets are included in this frontend. Keep database connection strings on the server and never place them in frontend code.
