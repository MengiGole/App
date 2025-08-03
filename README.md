# Clean Architecture .NET Application

This is a minimal .NET application built with Clean Architecture principles, featuring CQRS, AutoMapper, and DTOs.

## Architecture

The solution follows Clean Architecture with the following layers:

- **Domain**: Contains entities (Product, ProductGroup) and business logic
- **Application**: Contains DTOs, CQRS commands/queries, AutoMapper profiles, and application services
- **Infrastructure**: Contains data access (Entity Framework), repositories, and external services
- **App**: Contains the API controllers and configuration

## Features

- **CQRS**: Commands and Queries are separated using MediatR
- **AutoMapper**: Automatic mapping between entities and DTOs
- **Entity Framework**: SQL Server database with Code First approach
- **Swagger**: API documentation available at `/swagger`

## API Endpoints

### Product Groups
- `GET /api/productgroups` - Get all product groups
- `GET /api/productgroups/{id}` - Get product group by ID
- `POST /api/productgroups` - Create new product group

### Products
- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update existing product
- `DELETE /api/products/{id}` - Delete product

## Setup

1. Ensure you have SQL Server LocalDB installed
2. Run the application
3. Navigate to `/swagger` to see the API documentation
4. Use the Swagger UI to test the endpoints

## Database

The application uses Entity Framework Code First. The database will be created automatically when you first run the application.

## Dependencies

- MediatR for CQRS
- AutoMapper for object mapping
- Entity Framework Core for data access
- Swagger for API documentation 