# Application MES

A small Manufacturing Execution System demo with:

- **Backend:** ASP.NET Core 8 Web API, EF Core 8, SQL Server 2022, N-Tier layout
  (Controllers → Services → Repositories → DbContext).
- **Frontend:** Angular 21 standalone components, reactive forms, Bootstrap 5.
- **Database:** `ApplicationMES` on `localhost` with Windows authentication.

## Features

- Customer CRUD with unique customer code and soft delete (`Enabled`).
- Raw material CRUD with inventory (`OnHandQty`), unit of measure, and soft delete.
- WIP CRUD with customer, operation, and status.
- Many-to-many `WIPRawMaterial` junction with `QuantityUsed`.
- Assign material: validates stock, deducts inventory, and inserts the assignment
  inside a database transaction.
- Remove assignment: restores inventory and deletes the assignment inside a
  database transaction.
- `X-User` header is sent by the Angular interceptor and stored in `UpdatedBy`.
- Connection string is encrypted in `appsettings.json` and decrypted at startup
  (AES-256-CBC, key derived from `Encryption:PublicKey`).
- All data access goes through SQL Server stored procedures
  (`Database/stored-procedures.sql`); inventory and duplicate checks are atomic
  in the database.
- Lookup indexes and not-blank `CHECK` constraints are defined in the EF model.

## Prerequisites

- .NET 8 SDK
- Node.js 20+ and npm
- SQL Server (the default `localhost` instance with Windows auth)

## Run the API

Option A — from Visual Studio: set `ApplicationMesApi` as the startup project and
press **F5**. The default **IIS Express** profile listens on:

- API: <https://localhost:44303>
- Swagger: <https://localhost:44303/swagger>

Option B — from the command line:

```powershell
cd ApplicationMesApi\ApplicationMesApi
dotnet run --launch-profile http
```

- API: <http://localhost:5017>
- Swagger: <http://localhost:5017/swagger>

In Development the API applies EF Core migrations and seeds sample data on startup.

## Connection string encryption

`ConnectionStrings:DefaultConnection` is stored **encrypted** in
`appsettings.json`, together with the secret used to decrypt it:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "<base64 ciphertext>"
  },
  "Encryption": {
    "PublicKey": "<base64 secret>"
  }
}
```

The API decrypts the value at startup with
`ApplicationMesApi/Security/ConnectionStringProtector.cs`
(AES-256-CBC, key = SHA-256 of `Encryption:PublicKey`, random IV prepended,
PKCS7, Base64). If the key is missing or the payload cannot be decrypted, the
API fails fast with an actionable error.

To change the connection string or rotate the key, run the helper script and
paste the printed block into `appsettings.json`:

```powershell
.\scripts\encrypt-connection-string.ps1
# or with explicit values
.\scripts\encrypt-connection-string.ps1 -Key "my-secret" -ConnectionString "Server=localhost;Database=ApplicationMES;Trusted_Connection=True;TrustServerCertificate=True"
```

The script mirrors the C# algorithm and verifies the round trip before printing.
The design-time `dotnet ef` factory also reads `appsettings.json`, decrypts the
value when possible, and otherwise falls back to the plaintext value so local
migrations keep working.

## Run the frontend

```powershell
cd ApplicationMesView
npm install
npm start
```

- UI: <http://localhost:4200>

`npm start` uses `proxy.conf.js` to forward `/api` requests, so no CORS
configuration is needed in the browser. The proxy defaults to
`https://localhost:44303` — the HTTPS port used by the **IIS Express** profile
when the API is started from Visual Studio.

If the API runs somewhere else (for example `dotnet run --launch-profile http`
uses `http://localhost:5017`), point the proxy at it without editing any file:

```powershell
$env:MES_API_URL = 'http://localhost:5017'
npm start
```

## Data model

### Tables and relationships

```text
Customer 1 ──── * WIP 1 ──── * WIPRawMaterial * ──── 1 RawMaterial
```

```mermaid
erDiagram
    Customer ||--o{ WIP : "owns"
    WIP ||--o{ WIPRawMaterial : "uses"
    RawMaterial ||--o{ WIPRawMaterial : "consumed by"

    Customer {
        int Id PK
        string Name
        string CustomerCode UK
        bit Enabled
        datetime Updated
        string UpdatedBy
    }
    RawMaterial {
        int Id PK
        string PartNumber UK
        string Description
        decimal OnHandQty
        string UnitOfMeasure
        bit Enabled
        datetime Updated
        string UpdatedBy
    }
    WIP {
        int Id PK
        string SerialNumber UK
        string WorkOrder
        int CustomerId FK
        string PartNumber
        string Operation
        string Status
        bit Enabled
        datetime Updated
        string UpdatedBy
    }
    WIPRawMaterial {
        int Id PK
        int WipId FK
        int RawMaterialId FK
        decimal QuantityUsed
    }
```

- **`Customer` → `WIP` (one-to-many).** Each WIP belongs to exactly one customer
  through `WIP.CustomerId`. One customer can own many WIPs. The FK uses
  `DeleteBehavior.Restrict`, so a customer cannot be hard-deleted while WIPs
  reference it; the API soft-deletes instead.
- **`WIP` ↔ `RawMaterial` (many-to-many through `WIPRawMaterial`).** A WIP can
  consume many raw materials, and a raw material can be consumed by many WIPs.
  The junction row stores `QuantityUsed`. The composite unique key
  `(WipId, RawMaterialId)` means a given material can appear at most once per
  WIP.
- The junction has **two FKs**: `WipId` → `WIP.Id` with
  `DeleteBehavior.Cascade` (junction rows are removed if a WIP is ever
  hard-deleted) and `RawMaterialId` → `RawMaterial.Id` with
  `DeleteBehavior.Restrict` (a material cannot be hard-deleted while assigned).

### Constraints

**Primary keys** — every table has an identity `int Id` primary key
(`PK_Customer`, `PK_RawMaterial`, `PK_WIP`, `PK_WIPRawMaterial`).

**Unique constraints** — enforce business identifiers at the database level:

| Table | Unique index | Columns |
| --- | --- | --- |
| `Customer` | `IX_Customer_CustomerCode` | `CustomerCode` |
| `RawMaterial` | `IX_RawMaterial_PartNumber` | `PartNumber` |
| `WIP` | `IX_WIP_SerialNumber` | `SerialNumber` |
| `WIPRawMaterial` | `IX_WIPRawMaterial_WipId_RawMaterialId` | `WipId`, `RawMaterialId` |

**Foreign keys** — keep referential integrity across the three relations:

| Child table | Column | Parent | Delete behavior |
| --- | --- | --- | --- |
| `WIP` | `CustomerId` | `Customer.Id` | `RESTRICT` |
| `WIPRawMaterial` | `WipId` | `WIP.Id` | `CASCADE` |
| `WIPRawMaterial` | `RawMaterialId` | `RawMaterial.Id` | `RESTRICT` |

**`CHECK` constraints** — reject invalid values even if a client bypasses the API:

| Table | Constraint | Rule |
| --- | --- | --- |
| `Customer` | `CK_Customer_Name_NotBlank` | trimmed `Name` is not empty |
| `Customer` | `CK_Customer_CustomerCode_NotBlank` | trimmed `CustomerCode` is not empty |
| `Customer` | `CK_Customer_UpdatedBy_NotBlank` | trimmed `UpdatedBy` is not empty |
| `RawMaterial` | `CK_RawMaterial_UnitOfMeasure` | `UnitOfMeasure IN ('EA','KG','M')` |
| `RawMaterial` | `CK_RawMaterial_OnHandQty` | `OnHandQty >= 0` |
| `RawMaterial` | `CK_RawMaterial_PartNumber_NotBlank` | trimmed `PartNumber` is not empty |
| `RawMaterial` | `CK_RawMaterial_Description_NotBlank` | trimmed `Description` is not empty |
| `RawMaterial` | `CK_RawMaterial_UpdatedBy_NotBlank` | trimmed `UpdatedBy` is not empty |
| `WIP` | `CK_WIP_Operation` | `Operation IN ('Assembly','Test','Packing')` |
| `WIP` | `CK_WIP_Status` | `Status IN ('In Process','On Hold','Completed')` |
| `WIP` | `CK_WIP_SerialNumber_NotBlank` | trimmed `SerialNumber` is not empty |
| `WIP` | `CK_WIP_WorkOrder_NotBlank` | trimmed `WorkOrder` is not empty |
| `WIP` | `CK_WIP_PartNumber_NotBlank` | trimmed `PartNumber` is not empty |
| `WIP` | `CK_WIP_UpdatedBy_NotBlank` | trimmed `UpdatedBy` is not empty |
| `WIPRawMaterial` | `CK_WIPRawMaterial_QuantityUsed` | `QuantityUsed > 0` |

**Defaults and required columns** — `Enabled` is `bit NOT NULL DEFAULT 1`;
`Updated` is `datetime NOT NULL DEFAULT GETDATE()` (also refreshed by the
auditing hook and by the stored procedures); `UpdatedBy` is
`varchar(100) NOT NULL`. All business columns (`Name`, `CustomerCode`,
`PartNumber`, `Description`, `SerialNumber`, `WorkOrder`, `Operation`,
`Status`, `QuantityUsed`) are `NOT NULL`, and enums are persisted as
`varchar` so the strings are readable in the database.

**Rules enforced by stored procedures** (more expressive than a `CHECK`):

- Materials can only be assigned to an **enabled** WIP and an **enabled**
  raw material.
- The requested `QuantityUsed` cannot exceed the material's `OnHandQty`.
- The same raw material cannot be assigned to the same WIP twice (the unique
  index is also checked first to return a friendly `50001` message).
- Assignment deducts `OnHandQty`; removal restores it. Both happen in one
  transaction with row locks, so stock cannot go negative or drift under
  concurrency.

### Soft delete and referential integrity

The API's `DELETE` endpoints set `Enabled = 0` instead of physically deleting
rows. This keeps FK targets valid (a material used by a WIP can still be
disabled), preserves history, and keeps unique identifiers reserved. List
endpoints include disabled rows by default; pass `?includeDisabled=false` to
hide them. Because rows are not physically removed, the `RESTRICT`/`CASCADE`
behaviors are a safety net for manual database operations rather than the
normal path.

**Lookup indexes** (non-unique) support filtering and sorting:
`IX_Customer_Name`, `IX_Customer_Enabled`, `IX_Customer_Updated`,
`IX_RawMaterial_Enabled`, `IX_RawMaterial_Updated`, `IX_WIP_WorkOrder`,
`IX_WIP_Status`, `IX_WIP_Operation`, `IX_WIP_Enabled`, `IX_WIP_Updated`, plus
the FK indexes `IX_WIP_CustomerId` and `IX_WIPRawMaterial_RawMaterialId`.
All of this is declared in `MesDbContext.OnModelCreating`, so the EF model,
migrations, and `Database/schema.sql` stay in sync.

## Database scripts

- `Database/schema.sql` — idempotent schema script generated from the EF migrations.
  It includes the tables, indexes, `CHECK` constraints, and (via the
  `AddStoredProcedures` migration) every stored procedure.
- `Database/stored-procedures.sql` — the stored procedures used by the API.
  It is idempotent (`CREATE OR ALTER`) and embedded in the API assembly so the
  migration can execute it. You can also run it directly in SSMS/sqlcmd.
- `Database/seed.sql` — optional sample data.
- `Database/README.md` — manual setup commands.

### Stored procedures and integrity rules

Each endpoint has a matching stored procedure (`usp_Customer_*`,
`usp_RawMaterial_*`, `usp_Wip_*`, `usp_WipMaterial_*`). The repositories call
them through a thin ADO.NET executor that enlists in the current EF transaction.

Database-level rules raise errors that the executor maps to HTTP responses:

| SQL error | Meaning | HTTP |
| --- | --- | --- |
| `50001` | Duplicate value (for example, material already assigned to the WIP) | `409 Conflict` |
| `50002` | Business rule violation (disabled record, bad quantity) | `400 Bad Request` |
| `50003` | Record not found | `404 Not Found` |
| `2627` / `2601` | Unique index/constraint violation | `409 Conflict` |

`usp_WipMaterial_Assign` locks the WIP and raw-material rows, checks duplicates
and stock, deducts `OnHandQty`, and inserts the assignment in one call, so stock
can never go negative or be double-assigned under concurrency. Removing an
assignment restores the stock in the same transaction.

Indexes (`IX_Customer_Name`, `IX_Customer_Enabled`, `IX_Customer_Updated`,
`IX_RawMaterial_Enabled`, `IX_RawMaterial_Updated`, `IX_WIP_WorkOrder`,
`IX_WIP_Status`, `IX_WIP_Operation`, `IX_WIP_Enabled`, `IX_WIP_Updated`) and the
not-blank `CHECK` constraints are declared in `MesDbContext.OnModelCreating`,
so they stay in sync with the migrations.

To regenerate the schema script:

```powershell
cd ApplicationMesApi\ApplicationMesApi
dotnet ef migrations script --idempotent --output ..\..\Database\schema.sql
```

## API endpoints

| Method | Route | Description |
| --- | --- | --- |
| GET/POST | `/api/customers` | List / create customers |
| GET/PUT/DELETE | `/api/customers/{id}` | Read / update / soft-delete |
| PATCH | `/api/customers/{id}/enabled` | Enable or disable |
| GET/POST | `/api/rawmaterials` | List / create raw materials |
| GET/PUT/DELETE | `/api/rawmaterials/{id}` | Read / update / soft-delete |
| PATCH | `/api/rawmaterials/{id}/enabled` | Enable or disable |
| GET/POST | `/api/wip` | List / create WIP |
| GET/PUT/DELETE | `/api/wip/{id}` | Read / update / soft-delete |
| PATCH | `/api/wip/{id}/enabled` | Enable or disable |
| GET/POST | `/api/wip/{id}/materials` | List / assign materials |
| DELETE | `/api/wip/{id}/materials/{assignmentId}` | Remove assignment and restore stock |

All requests from the frontend include `X-User: SystemAdmin`. The API falls back
to `SystemAdmin` when the header is absent.

## Verification checklist

- Duplicate customer code → `409 Conflict`.
- Assigning more than `OnHandQty` → `400 Bad Request` and inventory is unchanged.
- Valid assignment → `201 Created` and `OnHandQty` is reduced.
- Removing an assignment → `204 No Content` and `OnHandQty` is restored.
- `UpdatedBy` reflects the `X-User` header.
