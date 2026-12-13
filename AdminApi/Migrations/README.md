# EF Core migrations

This folder is reserved for generated Entity Framework Core migrations. Generate the initial migration after restoring packages:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project . --startup-project .
dotnet ef database update
```
