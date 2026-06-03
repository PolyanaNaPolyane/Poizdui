# Poizdui — Railway Ticketing Platform

Poizdui is a full-stack railway ticketing system that allows passengers to search for train routes, select seats, purchase tickets, and manage their travel history. The platform includes an AI-powered assistant, PayPal payment integration, and Google Wallet pass support.

## Architecture Overview

```
Poizdui — Railway Ticketing Platform/
├── Poizdui/          # .NET 10 backend (API + IdentityServer)
├── poizdui-ui/       # Angular 20 web frontend
└── poizdui-mobile/   # Mobile frontend (in development)
```

## Sub-projects

| Project | Technology | Description |
|---|---|---|
| `Poizdui` | ASP.NET Core (.NET 10), EF Core, Duende IdentityServer | REST API, authentication server, business logic |
| `poizdui-ui` | Angular 20, TypeScript, OIDC | Web SPA for passengers |
| `poizdui-mobile` | TBD | Mobile app (in development) |

## Key Features

- **Train search** — search routes by origin, destination and date
- **Seat selection** — interactive wagon/seat picker
- **Booking & payment** — reserve seats and pay via PayPal
- **Google Wallet** — add purchased tickets as Google Wallet passes
- **AI Assistant** — chat with a local LLM (Ollama / qwen2.5:7b) for travel help
- **Authentication** — OpenID Connect with local accounts and Google OAuth2
- **Reviews** — passengers can rate and review trains

## Technology Stack

### Backend
- **.NET 10** / ASP.NET Core
- **Entity Framework Core** + **SQL Server**
- **Duende IdentityServer 7** (OpenID Connect / OAuth2)
- **Ollama** (local LLM inference)
- **PayPal REST API**
- **Google Wallet API**

### Frontend
- **Angular 20**
- **angular-oauth2-oidc** — OIDC client
- **jsPDF** + **html2canvas** — PDF ticket generation
- **qrcode** — QR code generation for tickets

## Quick Start

Refer to the README in each sub-project for full setup instructions:

- [Backend (Poizdui)](./Poizdui/README.md)
- [Web Frontend (poizdui-ui)](./poizdui-ui/README.md)

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server)
- [Node.js 22+](https://nodejs.org/) and npm
- [Ollama](https://ollama.com/) with `qwen2.5:7b` pulled

### Running everything locally

```bash
# 1. Start the API
cd Poizdui/src/Poizdui.Api
dotnet run

# 2. Start IdentityServer
cd Poizdui/src/Poizdui.IdentityServer
dotnet run

# 3. Start the web frontend
cd poizdui-ui
npm install
npm start
```

Open `http://localhost:4200` in your browser.