# mini-ecom.Server

This project is the ASP.NET Core Web API backend for the mini-ecom e-commerce system. It provides RESTful APIs for managing products, categories, users, carts, and orders. It uses Entity Framework Core for data persistence.

## Technologies Used

*   ASP.NET Core Web API
*   C#
*   Entity Framework Core (with SQLite for development)
*   JWT (JSON Web Tokens) for authentication and authorization

## How to Run

1.  Ensure you have the .NET 8 SDK installed.
2.  Navigate to the `Server` directory in your terminal.
3.  Run `dotnet ef database update` to ensure the database is up-to-date.
4.  Run `dotnet run`.
5.  The API will typically run on `http://localhost:5090` (check `Properties/launchSettings.json` for exact ports).

## Key Features

*   Authentication and Authorization (JWT-based).
*   CRUD operations for:
    *   Products
    *   Categories
    *   Product Attributes
    *   Users (Admin only)
    *   Carts and Cart Items (user-specific)
    *   Orders and Order Items (user-specific and Admin management)
*   Admin reports (daily revenue, best-selling products).
