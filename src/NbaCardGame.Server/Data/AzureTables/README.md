# Azure Table Storage Configuration

## Development Environment

For local development, this project uses **Azurite** (Azure Storage Emulator).

### Option 1: Azurite via Docker

```powershell
docker run -p 10002:10002 mcr.microsoft.com/azure-storage/azurite azurite-table --tableHost 0.0.0.0
```

### Option 2: Azurite via npm

```powershell
npm install -g azurite
azurite --silent --location c:\azurite --debug c:\azurite\debug.log
```

### Option 3: VS Code Extension

Install the **Azurite** extension from the VS Code marketplace.

## Configuration

The connection string is stored in **User Secrets** (development) and **Azure App Service Configuration** (production).

### Development (User Secrets)

Already configured via:
```powershell
dotnet user-secrets set "Azure:TableStorage:ConnectionString" "UseDevelopmentStorage=true"
```

### Production (Azure App Service)

Set the connection string in Azure Portal:
- Go to your App Service
- Configuration → Application settings
- Add new setting: `Azure__TableStorage__ConnectionString` = `<your-azure-tables-connection-string>`

**Important:** No connection strings are hardcoded in source code (NFR26 compliance).
