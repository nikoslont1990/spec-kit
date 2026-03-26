# Architecture Specification

## Overview
The AggregateApi follows a **Clean Architecture** pattern with clear separation of concerns across three layers.

## Layers

### 1. Presentation Layer (`Presentation/`)
- **Responsibility**: Handle HTTP requests/responses
- **Contents**: Controllers, request/response models
- **Example**: `Controllers/AggregateController.cs` - exposes REST endpoints

### 2. Application Layer (`Application/`)
- **Responsibility**: Business logic and orchestration
- **Contents**: 
  - `Interfaces/`: Service contracts (ISomething)
  - `Implementation/`: Concrete service implementations
- **Key Services**:
  - `IAggregateService`: Orchestrates data aggregation
  - `IApiService`: External API communication
  - `ICacheService`: Caching strategy
  - `IWeatherApiClient`: Weather API integration

### 3. Domain Layer (`Domain/`)
- **Responsibility**: Business entities and DTOs
- **Contents**:
  - `AggregateResponse`: Response model for aggregated data
  - `RequestParamsDTO`: Input parameters

## Cross-Cutting Concerns
- **Caching**: `CacheService` with configurable TTL
- **HTTP Handling**: `MockHttpMessageHandler` for testing

## Data Flow