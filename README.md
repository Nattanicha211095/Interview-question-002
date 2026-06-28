# Interview Question - Authentication System

A Full Stack Authentication System built with **ASP.NET Core 10 Web API**, **Angular 21**, **PostgreSQL**, and **JWT Authentication**.

---

# Prerequisites

- .NET SDK 10
- Node.js 22+
- PostgreSQL 16+
- Angular CLI 21

---

# Tech Stack

## Backend

- ASP.NET Core 10
- Entity Framework Core
- PostgreSQL
- JWT Authentication
- xUnit
- FluentAssertions

## Frontend

- Angular 21
- TypeScript
- Reactive Forms
- Angular Router
- HttpClient
- Route Guard
- HTTP Interceptor
- SCSS

---

# Features

- User Registration
- User Login
- JWT Authentication
- Current User API (`/api/users/me`)
- Password Hashing
- Route Authorization
- Logout
- Form Validation
- Unit Tests

---

# Project Structure

```
backend/
│
├── src/
│     └── InterviewQuestion.Api/
│
└── tests/
      └── InterviewQuestion.Api.Tests/

frontend/
│
└── interview-question-web/
```

---

# Backend Setup

## 1. Navigate to Backend

```bash
cd backend/src/InterviewQuestion.Api
```

## 2. Restore Packages

```bash
dotnet restore
```

## 3. Configure Database

Update `appsettings.json`

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=InterviewQuestionDb;Username=postgres;Password=yourpassword"
}
```

## 4. Apply Database Migration

```bash
dotnet ef database update
```

## 5. Run API

```bash
dotnet run
```

Swagger

```
http://localhost:5139/swagger
```

---

# Backend Tests

```bash
dotnet test
```

---

# Frontend Setup

Navigate to Angular project

```bash
cd frontend/interview-question-web
```

Install packages

```bash
npm install
```

Run application

```bash
ng serve
```

Application URL

```
http://localhost:4200
```

---

# Build Frontend

```bash
ng build
```

---

# API Endpoints

## Register

```
POST /api/auth/register
```

Example Request

```json
{
  "fullName": "John Doe",
  "email": "john@example.com",
  "password": "Password123!"
}
```

> **Note**
>
> The frontend UI accepts a **Username** and internally maps it to an email address (e.g. `john` → `john@example.com`) to match the backend model used in this assignment.

---

## Login

```
POST /api/auth/login
```

Example Request

```json
{
  "email": "john@example.com",
  "password": "Password123!"
}
```

---

## Current User

```
GET /api/users/me
```

Authorization

```
Bearer {JWT_TOKEN}
```

---

# System Architecture

```
+-------------+
| Angular 21  |
+-------------+
        |
        | HTTP + JWT
        |
+----------------------+
| ASP.NET Core Web API |
+----------------------+
        |
        | Entity Framework Core
        |
+----------------+
| PostgreSQL DB  |
+----------------+
```

---

# Authentication Flow

```
Register
        │
        ▼
Password Hash
        │
        ▼
Login
        │
        ▼
JWT Token
        │
        ▼
Angular LocalStorage
        │
        ▼
HTTP Interceptor
        │
        ▼
Protected API (/me)
```

---

# Validation

- Required Fields
- Password Confirmation
- Duplicate User Validation
- Invalid Login Validation

---

# Security

- Password Hashing
- JWT Authentication
- Route Guard
- HTTP Interceptor
- Authorization Middleware
- Global Exception Middleware
- CORS Policy

---

# Future Improvements

The following features are recommended for a production environment:

- Refresh Token
- Audit Logging
- Email Verification
- Password Reset
- Rate Limiting
- Docker Compose
- CI/CD Pipeline
- Structured Logging (Serilog)

---

# Author

**Nattanicha Phedpo**

Full Stack Developer (.NET & Angular)