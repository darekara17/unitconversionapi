# UnitConversionApi

An ASP.NET Core Web API for unit conversions across length, temperature, and weight/mass categories.

## Overview

This repository contains:

- `UnitConversionApi/` — the backend API project
- `UnitConversionApi.Tests/` — backend unit tests
- `frontend/` — React frontend and Playwright end-to-end tests

The frontend runs on Vite and communicates with the backend API.

## Prerequisites

Before starting, install these tools:

- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- [Node.js and npm](https://nodejs.org/) (recommended v18 or later)
- A terminal: Command Prompt, PowerShell, or Windows Terminal
- Optional: Visual Studio Code

## Step-by-Step Setup

### 1. Open the project folder

Open a terminal and go to the repository root:

```powershell
cd C:\Code\unitconversionapi
```

### 2. Install frontend dependencies

Change to the `frontend` folder and install packages:

```powershell
cd frontend
npm install
```

This installs React, Vite, Playwright, and other frontend tools.

### 3. Install Playwright browser binaries

Playwright needs browser binaries to run tests. Install them with:

```powershell
cd C:\Code\unitconversionapi\frontend
npx playwright install
```

If you are in PowerShell and see a script execution error, use `npm.cmd` instead:

```powershell
npm.cmd install
npx playwright install
```

## Run the application

You need two terminals: one for the backend and one for the frontend.

### Backend

In terminal 1:

```powershell
cd C:\Code\unitconversionapi
dotnet watch run --project UnitConversionApi/UnitConversionApi.csproj
```

This starts the API on `http://localhost:5100`.

### Frontend

In terminal 2:

```powershell
cd C:\Code\unitconversionapi\frontend
npm run dev
```

This starts the frontend on `http://localhost:5173`.

### Open the app

- Frontend UI: `http://localhost:5173`
- Backend API: `http://localhost:5100`
- Swagger UI: `http://localhost:5100/swagger`

## PowerShell execution policy fix

If PowerShell blocks `npm` commands with an execution policy error, run this once:

```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser -Force
```

Or use a temporary bypass:

```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass -Force
```

If you want to avoid PowerShell issues entirely, use Command Prompt and run `npm.cmd` commands.

## Run tests

### Backend unit tests

From the repository root:

```powershell
cd C:\Code\unitconversionapi
dotnet test UnitConversionApi.Tests/UnitConversionApi.Tests.csproj
```

This runs all backend unit tests.

### End-to-end tests (Playwright)

Make sure the backend is running on `http://localhost:5100` first.

Then from `frontend`:

```powershell
cd C:\Code\unitconversionapi\frontend
npm run test:e2e
```

#### Run with UI mode

```powershell
npm run test:e2e:ui
```

#### Debug Playwright tests

```powershell
npm run test:e2e:debug
```

#### Run a single Playwright test file

```powershell
npx playwright test tests/e2e/conversion.spec.ts
```

#### Run tests for one browser

```powershell
npx playwright test --project chromium
npx playwright test --project firefox
npx playwright test --project webkit
```

## Example API usage

### POST conversion

`POST /api/conversion`

Request body:

```json
{
  "category": "length",
  "fromUnit": "meter",
  "toUnit": "foot",
  "value": 1.0
}
```

### GET conversion

`GET /api/conversion?category=temperature&fromUnit=celsius&toUnit=fahrenheit&value=100`

### Supported categories

`GET /api/conversion/categories`

### Supported units for a category

`GET /api/conversion/units/length`

## Project structure

- `UnitConversionApi/Controllers` — API controller classes
- `UnitConversionApi/Models` — request and response data models
- `UnitConversionApi/Services` — conversion logic and supported units
- `UnitConversionApi.Tests/` — backend unit tests
- `frontend/` — React app, Vite config, Playwright tests

## Build for production

### Backend

```powershell
dotnet publish -c Release --project UnitConversionApi/UnitConversionApi.csproj
```

### Frontend

```powershell
cd C:\Code\unitconversionapi\frontend
npm run build
```
