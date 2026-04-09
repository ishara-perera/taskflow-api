# TaskFlowAPI 🚀✨🧩

A cleanly architected ASP.NET Core Web API for task management, built to practice Domain-Driven Design principles, layered architecture, and maintainable backend development. 🚀✨🧩

## Overview 🚀✨🧩

TaskFlowAPI is a learning-focused backend project designed to build strong fundamentals in modern ASP.NET Core development using Clean Architecture. 🚀✨🧩

The project is intentionally small in business scope, but structured in a professional way to practice: 🚀✨🧩

* layered architecture
* separation of concerns
* domain modeling
* service and repository patterns
* exception handling
* maintainable backend design

## Project Goal 🚀✨🧩

The main goal of this project is to learn how to design and build a well-structured ASP.NET Core Web API that follows Clean Architecture principles. 🚀✨🧩

The API is based on a simple task management use case, where tasks can be created, updated, retrieved, and marked as completed. 🚀✨🧩

## Architecture Style 🚀✨🧩

This project follows a Clean Architecture approach with four main layers: 🚀✨🧩

### API 🚀✨🧩

Responsible for: 🚀✨🧩

* controllers
* middleware
* application startup and configuration
* HTTP request and response handling

### Application 🚀✨🧩

Responsible for: 🚀✨🧩

* DTOs
* service contracts
* repository contracts
* use-case orchestration
* application-level exceptions

### Domain 🚀✨🧩

Responsible for: 🚀✨🧩

* entities
* enums
* business rules
* domain-level exceptions

### Infrastructure 🚀✨🧩

Responsible for: 🚀✨🧩

* EF Core database context
* repository implementations
* persistence concerns
* migrations

## Solution Structure 🚀✨🧩

```text
TaskFlowAPI
│
├── TaskFlowAPI.API
│   ├── Controllers
│   │   └── TasksController.cs
│   ├── Middleware
│   │   └── ExceptionHandling
│   │       └── GlobalExceptionHandler.cs
│   ├── Program.cs
│   ├── appsettings.json
│   └── appsettings.Development.json
│
├── TaskFlowAPI.Application
│   ├── DTOs
│   │   ├── Requests
│   │   │   ├── CreateTaskRequest.cs
│   │   │   └── UpdateTaskRequest.cs
│   │   └── Responses
│   │       └── TaskResponse.cs
│   ├── Interfaces
│   │   ├── ITaskService.cs
│   │   └── ITaskRepository.cs
│   ├── Services
│   │   └── TaskService.cs
│   └── Exceptions
│       ├── ApplicationException.cs
│       └── NotFoundException.cs
│
├── TaskFlowAPI.Domain
│   ├── Entities
│   │   └── TaskItem.cs
│   ├── Enums
│   │   └── Priority.cs
│   └── Exceptions
│       ├── DomainException.cs
│       └── InvalidTaskStateException.cs
│
├── TaskFlowAPI.Infrastructure
│   ├── Data
│   │   └── AppDbContext.cs
│   ├── Repositories
│   │   └── TaskRepository.cs
│   └── EFCoreMigrations
│
└── TaskFlowAPI.sln
```

## Current Progress 🚀✨🧩

### Day 1 Completed 🚀✨🧩

The Domain layer foundation has been completed. 🚀✨🧩

Completed items: 🚀✨🧩

* `TaskItem` entity
* `Priority` enum
* `DomainException`
* `InvalidTaskStateException`
* base project and folder structure

## Planned Features 🚀✨🧩

* Create a task
* Get all tasks
* Get a task by id
* Update a task
* Delete a task
* Mark a task as completed

## Key Design Rules 🚀✨🧩

* Controllers should talk only to services
* Services should depend on interfaces, not implementations
* Repositories should handle persistence only
* Domain entities should protect their own state
* Dependencies should point inward

## Tech Stack 🚀✨🧩

* ASP.NET Core Web API
* C#
* Entity Framework Core
* Clean Architecture

## Purpose of This Repository 🚀✨🧩

This repository is primarily built for learning, practice, and architectural discipline. 🚀✨🧩

It is intended to help strengthen: 🚀✨🧩

* ASP.NET Core fundamentals
* backend design thinking
* clean layering habits
* architect-style reasoning before coding

## Next Steps 🚀✨🧩

* implement application interfaces and services
* implement repository layer
* configure EF Core DbContext
* add API endpoints
* wire up dependency injection
* test the full request flow

## Author 🚀✨🧩

Ishara Perera 🚀✨🧩
