# Poizdui — Backend

The backend of the Poizdui railway ticketing platform. Built with **ASP.NET Core (.NET 10)** using Clean Architecture. Consists of two runnable services — the main REST API and the OpenID Connect / OAuth2 identity server.

## Solution Structure

```
src/
├── Poizdui.Api/              # REST API — controllers, Swagger, JWT auth middleware
├── Poizdui.IdentityServer/   # Duende IdentityServer — user auth, Google OAuth2
├── Poizdui.Application/      # Business logic — services, DTOs, interfaces
├── Poizdui.Domain/           # Core domain — entities, enums, value objects
└── Poizdui.Infrastructure/   # Data access — EF Core, SQL Server, external services
tests/
└── Poizdui.Application.UnitTests/
```

## Technology Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core (.NET 10) |
| ORM | Entity Framework Core 10 |
| Database | SQL Server |
| Auth | Duende IdentityServer 7, ASP.NET Identity |
| API Docs | Swagger / Swashbuckle |
| AI | Ollama (local LLM, `qwen2.5:7b`) |
| Payments | PayPal REST API (Sandbox) |
| Wallet | Google Wallet API |
| Social Login | Google OAuth2 |

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server) — local instance or connection string to a remote one
- [Ollama](https://ollama.com/) with the `qwen2.5:7b` model pulled *(optional — only needed for the AI assistant)*

```bash
ollama pull qwen2.5:7b
```

## Configuration

Both services are configured via `appsettings.json`. Sensitive values should be stored in [.NET User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) and never committed to source control.

```bash
# Initialize user secrets (run once per project)
dotnet user-secrets init --project src/Poizdui.Api
dotnet user-secrets init --project src/Poizdui.IdentityServer
```

### `Poizdui.Api` — appsettings.json

```json
{
  "ConnectionStrings": {
    "PoizduiDatabase": "Server=localhost;Database=Poizdui;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "IdentityServer": {
    "Authority": "http://localhost:5113"
  },
  "PayPal": {
    "ClientId": "SET_CLIENT_ID",
    "ClientSecret": "SET_CLIENT_SECRET",
    "BaseUrl": "https://api-m.sandbox.paypal.com"
  },
  "GoogleWallet": {
    "LogoUrl": "https://i.ibb.co/HJkrXZz/logo.png",
    "IssuerId": "SET_ISSUER_ID",
    "ClassId": "SET_CLASS_ID",
    "ServiceAccountEmail": "SET_SERVICE_ACCOUNT_EMAIL",
    "ServiceAccountPrivateKey": "SET_PRIVATE_KEY_PEM",
    "Origins": [ "http://localhost:4200" ]
  },
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "Model": "qwen2.5:7b"
  }
}
```

| Key | Description | Where to get it |
|---|---|---|
| `ConnectionStrings.PoizduiDatabase` | SQL Server connection string | Your local/remote SQL Server instance |
| `IdentityServer.Authority` | Base URL of the running `Poizdui.IdentityServer` | Set to the IdentityServer launch URL |
| `PayPal.ClientId` / `ClientSecret` | PayPal REST API credentials | [PayPal Developer Dashboard](https://developer.paypal.com/dashboard/) → Apps & Credentials → Create App |
| `PayPal.BaseUrl` | PayPal API endpoint | `https://api-m.sandbox.paypal.com` for sandbox, `https://api-m.paypal.com` for production |
| `GoogleWallet.IssuerId` | Google Wallet issuer identifier | [Google Pay & Wallet Console](https://pay.google.com/business/console/) → Wallet API → Issuer |
| `GoogleWallet.ClassId` | Pre-created pass class ID | Same console — create a Generic or Event pass class |
| `GoogleWallet.ServiceAccountEmail` | Google service account email | [Google Cloud Console](https://console.cloud.google.com/) → IAM & Admin → Service Accounts |
| `GoogleWallet.ServiceAccountPrivateKey` | PEM-formatted private key of the service account | [Google Cloud Console](https://console.cloud.google.com/) → Service Account → Keys → Add Key → JSON, then extract `private_key` |
| `GoogleWallet.LogoUrl` | Publicly accessible URL for the pass logo image | Any CDN or image hosting (e.g., imgbb) |
| `GoogleWallet.Origins` | Allowed web origins for generating passes | Your Angular frontend origin |
| `Ollama.BaseUrl` | Base URL of the local Ollama instance | `http://localhost:11434` (default when Ollama is running) |
| `Ollama.Model` | LLM model name to use for the assistant | Run `ollama list` to see available models; pull with `ollama pull qwen2.5:7b` |

---

### `Poizdui.IdentityServer` — appsettings.json

```json
{
  "ConnectionStrings": {
    "PoizduiDatabase": "Server=localhost;Database=Poizdui;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Google": {
    "ClientId": "SET_THIS_FROM_GOOGLE_DEVELOPERS_CONSOLE",
    "ClientSecret": "SET_THIS_FROM_GOOGLE_DEVELOPERS_CONSOLE"
  },
  "IdentityServer": {
    "WebRedirectUris": [ "http://localhost:4200/callback" ],
    "WebPostLogoutUris": [ "http://localhost:4200" ],
    "WebCorsOrigins": [ "http://localhost:4200" ]
  }
}
```

| Key | Description | Where to get it |
|---|---|---|
| `ConnectionStrings.PoizduiDatabase` | SQL Server connection string (same database as the API) | Your SQL Server instance |
| `Google.ClientId` / `ClientSecret` | OAuth 2.0 credentials for Google social login | [Google Cloud Console](https://console.cloud.google.com/) → APIs & Services → Credentials → Create OAuth 2.0 Client ID (Web Application); add `http://localhost:5113/signin-google` as an authorized redirect URI |
| `IdentityServer.WebRedirectUris` | Allowed OIDC redirect URIs after login | Must match `redirect_uri` configured in the Angular OIDC client (e.g. `http://localhost:4200/callback`) |
| `IdentityServer.WebPostLogoutUris` | Allowed redirect URIs after logout | Frontend root URL (e.g. `http://localhost:4200`) |
| `IdentityServer.WebCorsOrigins` | Allowed CORS origins for IdentityServer endpoints | Frontend origin (e.g. `http://localhost:4200`) |

---

## Running the Services

Both services must be running for the full application to work.

```bash
cd src/Poizdui.IdentityServer
dotnet run

cd src/Poizdui.Api
dotnet run
```