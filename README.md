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

---

## API Endpoints

| Method | Route | Auth | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/ping` | Public | Health check |
| `GET` | `/api/ping/secured` | JWT Required | Verifies valid JWT Bearer authentication |
| `POST` | `/api/user/register` | Public | Registers a new user |
| `POST` | `/api/user/login` | Public | Authenticates user and returns a JWT token |
| `DELETE` | `/api/user/delete/{id}` | Admin Only | Deletes a user (by Id) |
| `GET` | `/api/ticket/all` | JWT Required | Gets all tickets |
| `GET` | `/api/ticket/id/{id}` | JWT Required | Gets a ticket (by Id) |
| `GET` | `/api/ticket/name/{name}` | JWT Required | Gets a ticket (by Name) |
| `POST` | `/api/ticket/create` | JWT Required | Creates a new ticket |
| `PUT` | `/api/ticket/update/{id}` | JWT Required | Updates an existing ticket (by Id) |
| `DELETE` | `/api/ticket/delete/{id}` | Admin Only | Deletes a ticket (by Id) |

