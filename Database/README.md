# Database

The schema is managed with EF Core migrations from the API project
(`ApplicationMesApi/Data/Migrations`). The scripts here are generated/kept
in sync for reference and manual setup.

- `schema.sql` — idempotent schema script generated with:
  `dotnet ef migrations script --idempotent --output ..\..\Database\schema.sql`
- `stored-procedures.sql` — stored procedures used by the API (`CREATE OR ALTER`,
  idempotent). Embedded in the API assembly and applied by the
  `AddStoredProcedures` migration; can also be run directly.
- `seed.sql` — optional idempotent sample data.

The migrations also add the lookup indexes (`IX_Customer_*`,
`IX_RawMaterial_*`, `IX_WIP_*`) and the not-blank `CHECK` constraints declared in
`MesDbContext.OnModelCreating`. Regenerating `schema.sql` includes all of them.

The connection string in `appsettings.json` is encrypted. To produce a new
encrypted value, run `..\scripts\encrypt-connection-string.ps1` from the
repository root and paste the output into `appsettings.json`.

The API applies migrations and seeds sample data automatically in the
Development environment. To create the database manually:

```powershell
sqlcmd -S localhost -E -C -Q "IF DB_ID('ApplicationMES') IS NULL CREATE DATABASE ApplicationMES;"
sqlcmd -S localhost -E -C -d ApplicationMES -i .\Database\schema.sql
sqlcmd -S localhost -E -C -d ApplicationMES -i .\Database\seed.sql
```
