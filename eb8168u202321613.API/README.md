# FIRSTstudent Platform API

## Overview

FIRSTstudent Platform API is a RESTful backend for school bus registration and student assignments. It enforces vehicle plate uniqueness, valid bus configuration, student assignment uniqueness, family grouping and bus seating capacity.

## Architecture

The application follows Domain-Driven Design, layered architecture, CQRS and the Anti-Corruption Layer pattern.

- **Assets:** manages buses and exposes bus capacity through its public facade.
- **Operations:** manages students and assignments and consumes the Assets facade through an ACL.
- **Shared:** provides common repositories, unit of work, result handling, auditing and naming conventions.

## Technologies

- C# and .NET 10 / ASP.NET Core
- Entity Framework Core and MySQL Connector/NET
- OpenAPI and Scalar
- Humanizer
- EntityFrameworkCore.CreatedUpdatedDate

## API endpoints

| Method | Route | Success status |
| --- | --- | --- |
| POST | `/api/v1/buses` | 201 Created |
| GET | `/api/v1/buses/{id}` | 200 OK |
| POST | `/api/v1/buses/{busId}/assignments` | 201 Created |

### Register a bus

```json
{
  "vehiclePlate": "ABC-1234",
  "fuelTankType": "A",
  "districtId": 1,
  "totalSeats": 20
}
```

### Register an assignment

Send the request to `/api/v1/buses/{busId}/assignments` using an existing bus identifier.

```json
{
  "studentId": 1
}
```

The assignment timestamp is generated automatically in UTC. Audit timestamps are stored internally and excluded from public responses.

## Getting started

### Prerequisites

- .NET 10 SDK
- Running MySQL Server with permissions to create the `first_student` schema and its tables
- JetBrains Rider or another compatible IDE (optional)

### Database configuration

From the solution root, enter the project directory:

```sh
cd eb8168u202321613.API
```

If the project does not already have a UserSecretsId, initialize it:

```sh
dotnet user-secrets init
```

Configure the local connection string (replace `YOUR_PASSWORD` locally; adjust the user and port if necessary):

```sh
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1;Port=3306;Database=first_student;User=root;Password=YOUR_PASSWORD"
```

Do not commit database credentials. The application uses the Development environment for local User Secrets. On a new schema, EF Core creates the tables automatically using EnsureCreatedAsync; UseSeeding and UseAsyncSeeding insert the ten required students without duplicating their identifiers on subsequent starts. EnsureCreatedAsync does not migrate an existing incompatible schema.

### Build and run

```sh
dotnet restore
dotnet build
dotnet run --launch-profile http
```

Use the HTTP address printed in the terminal. Append `/scalar/v1` for Scalar and `/openapi/v1.json` for the OpenAPI document. If the HTTPS launch profile is available, run `dotnet run --launch-profile https` instead and use the HTTPS address printed in the terminal. Trust the local development certificate if necessary.

## Academic context

Practice solution for the Web Applications final examination case FIRSTstudent (2025-10). The historical .NET 9 requirement was adapted to .NET 10 for this practice. No additional student or assignment endpoints are included.

## Authorship

- Author: YOUR_FULL_NAME
- Student code: u202321613
- NRC: 8168
- Course: 1ASI0730 – Web Applications
