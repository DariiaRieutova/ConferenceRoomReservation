# Conference Room Reservation API

A RESTful API for managing conference room rentals and reservations.

The application allows administrators to manage conference rooms and additional services, search for available rooms, create and cancel reservations, and automatically calculate rental prices based on the selected time period and additional services.

## Features

### Conference Room Management

* Create a conference room
* Update conference room information
* Deactivate a conference room
* Search for available conference rooms
* Specify room capacity and hourly rental price
* Assign additional services to conference rooms

### Additional Services

* Create an additional service
* Update an additional service
* Deactivate an additional service
* Get all available services
* Get services by their IDs

Examples of additional services:

* Projector
* Wi-Fi
* Sound system

### Reservations

* Create a conference room reservation
* Check room availability before booking
* Prevent overlapping reservations
* Select additional services
* Automatically calculate the total reservation price
* Get a reservation by ID
* Get all reservations
* Cancel a reservation

### Price Calculation

The rental price depends on the time of the reservation.

| Time period | Price multiplier |
| ----------- | ---------------: |
| 06:00–09:00 |             0.90 |
| 09:00–12:00 |             1.00 |
| 12:00–14:00 |             1.15 |
| 14:00–18:00 |             1.00 |
| 18:00–23:00 |             0.80 |

Additional pricing rules:

* Minimum reservation duration is 1 hour
* Reservations must start and end at a full hour
* Reservations cannot start before 06:00
* Reservations cannot end after 23:00
* Start time must be earlier than end time

The final price is calculated as:

```text
Total price = Room rental price + Additional services price
```

The room rental price is calculated hour by hour, applying the appropriate multiplier for each hour.

## Architecture

The project follows a layered architecture with separation of responsibilities:

```text
ConferenceRoomReservation
│
├── API
│   ├── Controllers
│   ├── Requests
│   └── Responses
│
├── Application
│   ├── Services
│   ├── Interfaces
│   ├── Mappers
│   └── RequestResponseModels
│
├── Domain
│   ├── Domain Entities
│   └── Business Logic
│
└── Infrastructure
    ├── EF Core Entities
    ├── Repositories
    ├── DbContext
    └── Migrations
```

### Main Architectural Principles

The project uses:

* Separation of concerns
* Dependency Injection
* Repository Pattern
* DTOs
* Manual mapping
* Asynchronous database operations
* Domain-level business rules
* Soft deletion for persistent business entities

The architecture is intentionally separated so that business logic does not depend directly on the database implementation.


### Domain Layer

Contains the application's business logic and abstractions.

It includes:

* Domain entities
* DTOs
* Repository interfaces
* Service interfaces
* Application services
* Price calculators

The Domain layer does not depend on Entity Framework Core or database-specific implementation details.

### Infrastructure Layer

Responsible for data access and persistence.

It contains:

* Entity Framework Core entities
* `ApplicationDbContext`
* Repository implementations
* Entity/domain mappers
* PostgreSQL integration

### API Layer

Contains HTTP controllers responsible for exposing the application's functionality through REST endpoints.

Controllers communicate with application services rather than accessing the database directly.

## Technologies

* **C#**
* **.NET**
* **ASP.NET Core Web API**
* **Entity Framework Core**
* **PostgreSQL**
* **Npgsql**
* **Swagger / OpenAPI**
* **xUnit**
* **Moq**

### Separation of Responsibilities

Controllers are responsible for HTTP communication, while business logic is implemented in services and data access is handled by repositories.

### Repository Pattern

Repositories abstract database operations from the domain and application logic.

For example:

```text
IOrderRepository
        ↓
OrderRepository
        ↓
Entity Framework Core
        ↓
PostgreSQL
```

### Service Layer

Services contain business operations such as:

* creating reservations
* validating room availability
* validating additional services
* calculating reservation costs
* cancelling reservations

### Price Calculator Abstraction

Rental price calculation is isolated behind the `IRentalPriceCalculator` interface.

This makes the pricing rules easier to test and allows them to be changed without modifying the reservation service.

Additional services use a separate `IAddedServicePriceCalculator`.

### Request and Response models

Request and Response models are used to define API request and response models instead of exposing domain entities directly.

This helps keep the API contract independent from the internal domain model.

### Domain/Infrastructure Separation

Domain entities are separated from Entity Framework Core entities.

Mappers are used to convert between the two models.

```text
Infrastructure Entity
        ↓
      Mapper
        ↓
Domain Entity
```

## Database

The application uses PostgreSQL as its relational database.

Entity Framework Core is used as the ORM.

The main entities are:

* `ConferenceRoom`
* `AddedService`
* `Order`
* `OrderService`
* `OrderReceipt`
* `User`

Entity relationships include:

* A conference room can have multiple additional services.
* An order belongs to a conference room.
* An order belongs to a customer.
* An order can contain multiple additional services.
* An order has a receipt containing the price and customer information.

## Migrations

Entity Framework Core migrations are used to manage database schema changes.

Create a migration:

```powershell
Add-Migration MigrationName
```

Update the database:

```powershell
Update-Database
```

To check existing migrations:

```powershell
Get-Migration
```

## API Documentation

The API is documented using Swagger / OpenAPI.

After starting the application, Swagger UI can be used to explore and test the available endpoints.

Swagger provides:

* available endpoints
* request parameters
* request/response models
* HTTP status codes
* interactive API testing

## API Overview

### Conference Rooms

```text
POST   /api/conferenceroom
PUT    /api/conferenceroom
DELETE /api/conferenceroom
GET    /api/conferenceroom/search
```

### Additional Services

```text
POST   /api/addedservice
PUT    /api/addedservice
DELETE /api/addedservice
GET    /api/addedservice
GET    /api/addedservice/{id}
```

### Orders

```text
POST   /api/order
GET    /api/order
GET    /api/order/{id}
DELETE /api/order/{id}
```

> Exact routes may depend on the controller route attributes in the current implementation.

## Validation and Business Rules

The application validates important business conditions before creating a reservation.

For example:

* The conference room must exist.
* The conference room must be active.
* The customer must exist.
* All selected additional services must exist.
* All selected additional services must be active.
* The selected room must not have an overlapping reservation.
* The reservation must satisfy the allowed time range.
* The reservation must have a valid duration.

Overlapping reservations are detected using the following logic:

```text
existing.StartTime < requested.EndTime
AND
existing.EndTime > requested.StartTime
```

Cancelled reservations do not block a room from being reserved again.

## Testing

The project contains unit tests for the main business logic.

Testing tools:

* **xUnit**
* **Moq**

The tests cover:

### Rental Price Calculator

* Standard hours
* Morning discount
* Evening discount
* Peak-hour surcharge
* Invalid start/end times
* Reservations before 06:00
* Reservations after 23:00
* Reservations shorter than one hour
* Reservations that do not start/end at a full hour
* Negative hourly price

### Additional Service Price Calculator

* Calculation of the total price of selected services

### Conference Room Service

Tests cover scenarios such as:

* successful room creation
* room not found
* room deactivation
* room update
* available room search
* existing additional services
* new additional services

### Order Service

Tests cover:

* successful reservation creation
* non-existent conference room
* inactive conference room
* non-existent customer
* overlapping reservation
* non-existent additional service
* inactive additional service
* retrieving an order by ID
* retrieving a non-existent order
* retrieving all orders
* cancelling an order

Mocks are used for repositories and calculators so that service tests focus only on business logic.

## Initial Data

The task specification provides the following example rooms:

| Room   | Capacity | Base price/hour |
| ------ | -------: | --------------: |
| Hall A |       50 |        2000 UAH |
| Hall B |      100 |        3500 UAH |
| Hall C |       30 |        1500 UAH |

Example additional services:

| Service   |   Price |
| --------- | ------: |
| Projector | 500 UAH |
| Wi-Fi     | 300 UAH |
| Sound     | 700 UAH |

## Error Handling

The current implementation uses exceptions such as:

* `ArgumentException`
* `InvalidOperationException`

Some repository methods return `null` when an entity is not found.

Centralized error handling can be added as a future improvement using ASP.NET Core middleware or a global exception handler.

## Security and Scalability

The project is structured to allow further implementation of production-level security and scalability features.

Potential future improvements include:

* authentication and authorization
* role-based access control
* centralized exception handling
* request validation
* rate limiting
* structured logging
* health checks
* concurrency handling for simultaneous reservations
* database transaction management
* caching for frequently requested data
* pagination for large collections
* API versioning

## Business Reports and Analytics

The system can be extended with reporting functionality useful for the business.

Possible reports include:

* total revenue for a selected period
* most frequently booked conference rooms
* most popular additional services
* number of reservations per day/month
* room utilization rate
* cancelled reservations
* revenue generated by additional services

These reports can later be implemented as separate services or read-only queries optimized for analytical workloads.

## How to Run

### Requirements

Make sure the following are installed:

* .NET SDK
* PostgreSQL
* Visual Studio or another compatible IDE

### Configuration

Configure the PostgreSQL connection string in the application's configuration.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=ConferenceRoomReservation;Username=postgres;Password=your_password"
  }
}
```

### Run the application

Restore dependencies:

```bash
dotnet restore
```

Build the project:

```bash
dotnet build
```

Apply database migrations:

```powershell
Update-Database
```

Run the application:

```bash
dotnet run
```

Then open Swagger UI in the browser.

## Project Status

The core functionality of the conference room reservation system has been implemented, including:

* conference room management
* additional service management
* reservation management
* room availability checking
* rental price calculation
* additional service price calculation
* PostgreSQL persistence
* Entity Framework Core migrations
* Swagger API documentation
* unit tests for core business logic

The project is designed as a foundation that can be extended with authentication, centralized error handling, reporting, logging, and other production features.
