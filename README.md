# Job Portal Project

A full-stack Job Portal application built with **Angular** for the frontend and **.NET 10** for the backend, using **PostgreSQL** as the database.

## Project Structure

- `frontend/`: Angular application.
- `backend/`: .NET 10 Web API and related projects.
  - `JobPortal.API`: The main API project.
  - `JobPortal.Application`: Business logic and interfaces.
  - `JobPortal.Domain`: Entities and core domain logic.
  - `JobPortal.Infrastructure`: Persistence and external services implementation.
  - `JobPortal.Migrator`: Database migration tool.
  - `JobPortal.Tests.*`: Unit and integration tests.

## Prerequisites

- [Node.js](https://nodejs.org/) (v18+ recommended)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [PostgreSQL](https://www.postgresql.org/)

## Getting Started

### Backend Setup

1.  Navigate to the `backend/` directory.
2.  Update the connection string in `JobPortal.API/appsettings.json` if necessary.
3.  Run the migrations (if applicable) or ensure the database is set up.
4.  Run the API:
    ```bash
    dotnet run --project JobPortal.API
    ```

The API will be available at `http://localhost:5187` (or as configured in `launchSettings.json`).

### Frontend Setup

1.  Navigate to the `frontend/` directory.
2.  Install dependencies:
    ```bash
    npm install
    ```
3.  Start the development server:
    ```bash
    npm start
    ```

The application will be available at `http://localhost:4200`.

## Features

- User Authentication (JWT)
- Job Listings and Search
- Company Profiles
- Application Tracking
- Responsive UI with Tailwind CSS

## Technologies

- **Frontend**: Angular, Tailwind CSS, RxJS, Vitest
- **Backend**: .NET 10, Entity Framework Core, PostgreSQL
- **Database**: PostgreSQL
