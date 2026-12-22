# DragonStadium

## Overview
A .NET microservice and REST API solution built with **ASP.NET Core**, **REST API**, **Dapper**, **SQL Server**, **Encryption**, and **JWT Bearer Token Authentication**, with a consuming **Console Client**.

---

## Project Architecture
```text
DragonStadium.sln
│
├── Dragon.Shared       # Shared HTTP client, API routes, and models.
├── Dragon.Database     # SQL Server repositories (User, Ticket) using Dapper.
├── Dragon.Core         # Encryption (BCrypt) password hashing, Authentication Service (JWT Bearer Token, Registration), Ticket Service (CRUD).
├── Dragon.API          # ASP.NET Core REST API, JWT Authentication and Authorization, and test HTTP file.
└── Dragon.Console      # Console Client to test API and decoupled HTTP DragonClient.
```
