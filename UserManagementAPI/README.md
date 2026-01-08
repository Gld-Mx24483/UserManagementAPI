# User Management API

An ASP.NET Core Web API for managing users with CRUD operations, validation, and custom middleware.

## Features

- ✅ Full CRUD operations (Create, Read, Update, Delete)
- ✅ Input validation (email format, required fields, duplicate prevention)
- ✅ Custom middleware (logging, error handling, authentication)
- ✅ Swagger/OpenAPI documentation
- ✅ RESTful API design

## Technologies

- ASP.NET Core 8.0
- C# 12
- Swagger/OpenAPI

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- Visual Studio 2022

### Running the Application

1. Open the solution in Visual Studio
2. Press F5 or click the Run button
3. Browser will open to Swagger UI automatically
4. Use the Authorization button and enter: `Bearer demo-token-12345`

## API Endpoints

### GET /api/users
Retrieve all users

### GET /api/users/{id}
Retrieve a specific user by ID

### POST /api/users
Create a new user

**Request Body:**
```json
{
  "name": "Alice Johnson",
  "email": "alice@example.com",
  "role": "Developer"
}
```

### PUT /api/users/{id}
Update an existing user

**Request Body:**
```json
{
  "name": "John Updated",
  "email": "john.updated@example.com",
  "role": "SuperAdmin"
}
```

### DELETE /api/users/{id}
Delete a user

## Authentication

All endpoints require a bearer token in the Authorization header:
```
Authorization: Bearer demo-token-12345
```

## Middleware

1. **Error Handling Middleware** - Catches unhandled exceptions
2. **Authentication Middleware** - Validates bearer tokens
3. **Request Logging Middleware** - Logs all requests and responses

## Testing

Use Swagger UI (opened automatically) or Postman to test endpoints.

## Project Structure
```
UserManagementAPI/
├── Controllers/
│   └── UsersController.cs
├── Middleware/
│   ├── AuthenticationMiddleware.cs
│   ├── ErrorHandlingMiddleware.cs
│   └── RequestLoggingMiddleware.cs
├── Models/
│   └── User.cs
├── Domain/
|   └──Dtos
│     └── CreateUserRequest.cs
|     └── UpdateUserRequest.cs
├── Program.cs
└── README.md
```

## Author

Toki Adedapo Israel

## Assignment

This project was completed as part of the "Back-end Development with .Net Copilot" course assignment.