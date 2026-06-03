# Poizdui UI — Web Frontend

The Angular 20 web application for the Poizdui railway ticketing platform. Allows passengers to search trains, choose seats, purchase tickets, view their travel history, and chat with an AI assistant.

## Technology Stack

| Technology | Purpose |
|---|---|
| **Angular 20** | SPA framework |
| **TypeScript 5.9** | Language |
| **angular-oauth2-oidc** | OpenID Connect authentication |
| **jsPDF** + **html2canvas** | PDF ticket generation |
| **qrcode** | QR code rendering on tickets |

## Prerequisites

- [Node.js 22+](https://nodejs.org/) and npm

## Setup

### 1. Install dependencies

```bash
npm install
```

### 2. Configure secrets

Copy the secrets template and fill in your values:

```bash
cp src/environments/environment.secrets.template.ts src/environments/environment.secrets.ts
```

Then edit `src/environments/environment.secrets.ts`:

```ts
export const secrets = {
  paypalClientId: 'YOUR_PAYPAL_SANDBOX_CLIENT_ID'
};
```

| Key | Description | Where to get it |
|---|---|---|
| `paypalClientId` | PayPal SDK client ID used in the browser to render the PayPal button | [PayPal Developer Dashboard](https://developer.paypal.com/dashboard/) → Apps & Credentials → your app → Client ID |

> `environment.secrets.ts` is git-ignored. **Never commit real credentials.**

### 3. Configure environment (optional)

`src/environments/environment.ts` points to the backend services. Default values for local development:

```ts
export const environment = {
  apiBaseUrl: 'https://localhost:7046',          // Poizdui.Api
  identityServerBaseUrl: 'http://localhost:5113', // Poizdui.IdentityServer
  paypalClientId: secrets.paypalClientId
};
```

Update these URLs if your backend services run on different ports.

## Running Locally

```bash
npm start
```

The app will be available at `http://localhost:4200`.

> Both `Poizdui.Api` and `Poizdui.IdentityServer` must be running. See [Poizdui/README.md](../Poizdui/README.md).

## Building for Production

```bash
npm run build
```

Build artifacts are placed in the `dist/` directory.

## Running Tests

```bash
npm test
```

## Application Structure

```
src/app/
├── auth/              # OIDC login / callback handling
├── home/              # Landing page, train search form, popular routes
├── search-results/    # List of found trains
├── seat-selection/    # Interactive wagon and seat picker
├── tickets/           # Purchased tickets list
├── passenger/         # Passenger details form during booking
├── profile/           # User profile
├── layout/            # Shell layout (header, footer)
└── shared/            # Reusable components (AI assistant, etc.)
```
