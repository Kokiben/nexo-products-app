# Products Management App

Simple full-stack application for managing products with authentication and role-based access.

## Features

### Backend (.NET)
- JWT Authentication
- Role-based authorization (Admin)
- CRUD Products API
- Secure endpoints with [Authorize]

### Frontend (React)
- Login with username & password
- Display products list
- Admin can:
- Add product
- Update product
- Delete product
- Protected actions using JWT token

## Tech Stack
- Backend: ASP.NET Core Web API
- Frontend: React
- Auth: JWT
- Database: In-Memory / Simulation

## Roles
- **Admin**
- Can add, edit, delete products
- **User**
- Can view products only

## Run the project

### Backend
```bash
dotnet run