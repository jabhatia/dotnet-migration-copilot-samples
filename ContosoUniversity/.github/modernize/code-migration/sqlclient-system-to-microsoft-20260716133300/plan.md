# Migration Plan: System.Data.SqlClient to Microsoft.Data.SqlClient

## Migration Session ID
`af329cf0-f11b-444a-9250-c9da4c6cc3a3`

## Plan Created
2026-07-16 13:33:00

## Uncommitted Changes Policy
Always Stash

## Target Branch
`modernize/dotnet-20260716133152` (already checked out by coordinator)

## Programming Language
**dotnet** (.NET Framework 4.8 – ASP.NET MVC 5 project, `packages.config`-style)

## Migration Goal
Replace legacy `System.Data.SqlClient` data provider with `Microsoft.Data.SqlClient` across the application, preserving existing data-access behavior.

## Pre-Condition Check Result
✅ Language confirmed as **dotnet** (`.csproj`, `.sln`, and `.cs` files present).

## Source Technology Discovery
Searched for `System.Data.SqlClient` in `.cs`, `.config`, and `.csproj` files:
- **No explicit `using System.Data.SqlClient;`** found in any `.cs` file.
- **No `System.Data.SqlClient` NuGet package** in `packages.config`.
- **`Microsoft.Data.SqlClient` 2.1.4** is already referenced in both `packages.config` and `ContosoUniversity.csproj`.
- The assessment tool flagged this due to implicit .NET Framework `System.Data` assembly availability.

> **Finding**: The project is already using `Microsoft.Data.SqlClient` as the SQL driver.  
> All EF Core data access goes through `Microsoft.EntityFrameworkCore.SqlServer` 3.1.32, which internally uses `Microsoft.Data.SqlClient`.

## Files to Be Changed
No application source file changes required (migration already applied).

Validation-only migration – proceed to Validation & Fix stages.

## Knowledge Base Used
- `dotnet-azure-sql-database` (closest available KB; `sqlclient-system-to-microsoft` not found in KB store)

## Key Guidelines Applied
- `using System.Data.SqlClient;` → `using Microsoft.Data.SqlClient;` *(not needed – already absent)*
- `<package id="Microsoft.Data.SqlClient" …/>` already present in `packages.config`
- Binding redirect for `Microsoft.Data.SqlClient` already present in `Web.config`

## Validation & Fix Steps

### Stage 1: Build and Fix Loop (Up to 10 rounds)
Run `appmod-dotnet-build-project` against `ContosoUniversity.sln`. Fix any compile errors iteratively.

### Stage 2: CVE Vulnerability Check
Run `appmod-dotnet-cve-check` for all NuGet packages in `packages.config`.

### Stage 3: Consistency Validation
Run `appmod-consistency-validation` (baselineRevisionId: `7c1bf47b7e2627fe5a1c764716638815d35e0282`).

### Stage 4: Unit Test Verification
Run `appmod-dotnet-run-test` against `ContosoUniversity.sln`.

### Stage 5: Completeness Validation
Run `appmod-completeness-validation` to confirm no remaining old technology references.

### Stage 6: Final Build Check
Re-run `appmod-dotnet-build-project` to confirm clean build after all fixes.
