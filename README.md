# Bank Management System

A comprehensive learning project demonstrating essential Entity Framework Core patterns and enterprise-grade data access techniques in .NET.

## Overview

This repository serves as a practical reference implementation for developers learning EF Core. It models a banking domain to showcase real-world patterns including audit logging, interception mechanisms, transaction management, and architectural best practices.

## Key Concepts Demonstrated

### 1. Audit Columns
Automatic tracking of entity lifecycle metadata including creation timestamps, modification records, and user attribution without manual intervention in business logic.

### 2. Interceptors
Implementation of EF Core interceptors to cross-cutting concerns such as:
- Automatic audit field population
- Logging and diagnostics
- Query modification and command interception
- Connection and transaction event handling

### 3. Repository Pattern
Clean abstraction over data access with generic repositories providing consistent CRUD operations across entities while maintaining testability and separation of concerns.

### 4. Unit of Work
Transaction boundary management ensuring atomic operations across multiple repositories, with proper commit/rollback semantics and resource disposal.

### 5. Code-First Migrations
Database schema versioning through EF Core migrations, demonstrating incremental schema evolution and environment-based configuration.

### 6. Relationship Mapping
Comprehensive entity relationship configurations including:
- One-to-many relationships
- Many-to-many relationships with explicit join entities
- Foreign key constraints and navigation properties

### 7. Query Optimization
Examples of eager loading, explicit loading, and query filtering patterns for efficient data retrieval.

## Project Structure

```
BankManagementSystem/
|-- Core/
|   |-- Entities/              # Domain models (Account, Transaction, Customer)
|   |-- Interfaces/            # Repository and service contracts
|   |-- Base/                  # Abstract base classes (AuditableEntity)
|-- Infrastructure/
|   |-- Data/                  # DbContext configuration
|   |-- Interceptors/          # Audit and logging interceptors
|   |-- Repositories/          # Repository implementations
|   |-- Configurations/        # Entity type configurations
|-- Migrations/                # EF Core migration files
|-- Program.cs                 # Application entry point
```

## Technologies

- .NET (Latest stable)
- Entity Framework Core
- SQL Server / LocalDB
- Dependency Injection

## Getting Started

### Prerequisites
- .NET SDK
- SQL Server LocalDB or SQL Server instance

### Running the Project
```bash
dotnet restore
dotnet ef database update
dotnet run
```

## Learning Outcomes

After exploring this codebase, you will understand:
- How to implement soft deletes and audit trails transparently
- Proper separation between domain and persistence concerns
- When and how to apply interceptors for cross-cutting concerns
- Transaction management in distributed operations
- Migration strategies for evolving database schemas
