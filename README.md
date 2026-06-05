# Conveicit Vehicle Tracking API

## Overview
A RESTful API built with .NET 10 and ASP.NET Core for tracking vehicle positions 
using GPS navigation. Embedded devices communicate with the API to register 
vehicles and update their positions every 30 seconds. Administrators can retrieve 
current positions and journey history through authenticated endpoints.

---

## Tech Stack
- Framework: .NET 10 / ASP.NET Core
- Language: C# 14
- Database: PostgreSQL 18
- ORM: Entity Framework Core 10
- Authentication: JWT Bearer
- Rate Limiting: AspNetCoreRateLimit

---

## Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL 18](https://www.postgresql.org/download/)
- [dotnet-ef tools](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)

```bash