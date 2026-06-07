# Conveicit Vehicle Tracking API

## Overview
A RESTful API built with .NET 10 and ASP.NET Core for tracking vehicle positions 
using GPS navigation. Embedded devices communicate with the API to register 
vehicles and update their positions every 30 seconds. Administrators can retrieve 
current positions and journey history through authenticated endpoints.

---

## Architecture
Built using Clean Architecture with four separate projects:

### Layer Responsibilities
- **Domain** Core business models and repository interfaces. No dependencies on other layers.
- **Application** Business logic, service interfaces and implementations, DTOs. Depends on Domain only.
- **Infrastructure** Database context, EF Core migrations, repository implementations. Depends on Domain and Application.
- **API** Controllers, middleware, configuration. Depends on Application and Infrastructure.

---

## Tech Stack
- **Framework**: .NET 10 / ASP.NET Core
- **Language**: C# 14
- **Database**: PostgreSQL 18
- **ORM**: Entity Framework Core 10
- **Authentication**: JWT Bearer
- **Rate Limiting**: AspNetCoreRateLimit

---

## Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL 18](https://www.postgresql.org/download/)
- [dotnet-ef tools](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)

```bash
dotnet tool install --global dotnet-ef
```

---

## Setup & Installation

### 1. Clone the repository
```bash
git clone https://github.com/Luel-z/Conveicit-Vehicle-Tracking.git
cd Conveicit-Vehicle-Tracking
```

### 2. Install dependencies
```bash
dotnet restore
```

### 3. Configure environment variables

```env
DB_CONNECTION=Host=localhost;Database=conveicit_vehicle_tracking;Username=user_name;Password=password_of_user
JWT_KEY=your_secret_key
JWT_ISSUER=ConveicitVehicleTracking
JWT_AUDIENCE=ConveicitVehicleTrackingClient
ADMIN_USERNAME=admin_username
ADMIN_PASSWORD=admin_password
```

### 4. Create the database
```bash
sudo -u postgres psql
```
```sql
CREATE DATABASE conveicit_vehicle_tracking;
CREATE USER user_name WITH PASSWORD 'user_password';
GRANT ALL PRIVILEGES ON DATABASE conveicit_vehicle_tracking TO your_user;
\q
```

```bash
sudo -u postgres psql -d conveicit_vehicle_tracking -c "GRANT ALL ON SCHEMA public TO your_user;"
```

### 5. Run migrations
```bash
cd ConveicitVehicleTracking.Infrastructure
dotnet ef database update --startup-project ../ConveicitVehicleTracking.API
```

### 6. Run the API
```bash
cd ConveicitVehicleTracking.API
dotnet run
```

API will be available at `http://localhost:5077` port number may be different

---

## Security
- **JWT Authentication** on all admin endpoints
- **Device Token** validation each device can only update its own vehicle
- **Rate Limiting**:
  - Global: 60 requests/minute per IP
  - Login: 5 requests per 5 minutes
  - Register: 10 requests per hour
  - Position update: 5 requests per minute
- **GUID IDs** non-predictable resource identifiers
- **Security Headers**: X-Content-Type-Options, X-Frame-Options, X-XSS-Protection
- **CORS** configurable allowed origins via environment variables
- **Environment Variables** no secrets in source code
- **Global Exception Handler** no stack traces exposed to clients

---

**Indexes:**
- `Positions(VehicleId, RecordedAt)` composite index for fast journey queries
- `Vehicles(LicensePlate)` unique
- `Vehicles(DeviceToken)`  unique

---

## Scalability
The system is designed for 10,000 vehicles updating every 30 seconds:
- ~28.8 million position records per day
- Composite index on `VehicleId + RecordedAt` for efficient time-range queries
- Pagination on all list endpoints (max 10 items per page)
- PostgreSQL chosen for proven performance at scale
