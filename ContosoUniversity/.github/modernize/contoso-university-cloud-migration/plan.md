# Modernization Plan: Contoso University Cloud Migration

**Project**: ContosoUniversity

**Source assessment**: `report-20260716124638` (.NET AppCAT — dotnet-cloud-readiness)

---

## Technical Framework

- **Language**: C# (.NET Framework 4.8)
- **Framework**: ASP.NET MVC 5
- **Build Tool**: MSBuild
- **Database**: SQL Server (Entity Framework)
- **Key Dependencies**: Entity Framework, System.Data.SqlClient, MSMQ, local file system storage

---

## Overview

This migration prepares the Contoso University application for cloud hosting on Azure by
removing on-premises and non-cloud-ready dependencies identified in the assessment. The
application currently relies on a local SQL Server database, plaintext credentials in
configuration, local file system storage, and MSMQ messaging. The modernized architecture
will:

- Replace legacy and on-premises data, storage, and messaging components with managed
  Azure services.
- Eliminate plaintext credentials by securing secrets in Azure Key Vault and using
  Managed Identity for authentication.
- Move durable content and file operations from the local file system to Azure Blob
  Storage.

The migration is scoped strictly to the six cloud-readiness categories identified in the
source assessment. Detailed, step-by-step task definitions and skill assignments are
captured in `.metadata/tasks.json`.

---

## Migration Impact Summary

| Application      | Original Service        | New Azure Service     | Authentication   | Comments                          |
|------------------|-------------------------|-----------------------|------------------|-----------------------------------|
| ContosoUniversity | System.Data.SqlClient   | Microsoft.Data.SqlClient | N/A           | Provider modernization prereq     |
| ContosoUniversity | SQL Server              | Azure SQL Database    | Managed Identity | Managed, cloud-native data tier   |
| ContosoUniversity | Plaintext credentials   | Azure Key Vault       | Managed Identity | Removes secrets from config       |
| ContosoUniversity | Local file system       | Azure Blob Storage    | Managed Identity | Static content and uploads        |
| ContosoUniversity | Local/network file I/O  | Azure Blob Storage    | Managed Identity | Adapt I/O for cloud storage       |
| ContosoUniversity | MSMQ                    | Azure Service Bus     | Managed Identity | Cloud-native messaging            |

---

## Scoped Migration Tasks

The plan contains **6 transform tasks** (one per assessed category). Execution order and
dependencies are defined in `.metadata/tasks.json`:

1. **Sqlclient** — Migrate from System.Data.SqlClient to Microsoft.Data.SqlClient.
2. **SQL Server** — Migrate to Managed Identity based Azure SQL Database (depends on #1).
3. **Local Credential** — Move plaintext credentials to Azure Key Vault + Managed Identity
   (depends on #2).
4. **Local File** — Migrate local file system storage to Azure Blob Storage.
5. **File System Management** — Adapt local/network file I/O for cloud storage
   (depends on #4).
6. **Msmq** — Migrate from MSMQ to Azure Service Bus.

---

## Open Questions & Questionnaire

- [x] Q: For the "Local File" category, which Azure target? → A: Azure Blob Storage.
- [x] Q: For the "SQL Server" category, which Azure target? → A: Azure SQL Database
  (Managed Identity).
