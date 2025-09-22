# mini-ecom.Shared

This project is a .NET Standard class library that contains shared models (entities and DTOs) used by both the `mini-ecom.Client` (Blazor WebAssembly frontend) and `mini-ecom.Server` (ASP.NET Core Web API backend) projects.

## Purpose

The primary purpose of this project is to define common data structures and contracts, ensuring consistency and type safety across the frontend and backend components of the application.

## Contents

*   **Entities:**
    *   `User`
    *   `Product`
    *   `Category`
    *   `ProductAttribute`
    *   `Cart`
    *   `CartItem`
    *   `Order`
    *   `OrderItem`
*   **Data Transfer Objects (DTOs):**
    *   `UserRegister`
    *   `UserLogin`
    *   `ServiceResponse<T>`
    *   `DailyRevenue`
    *   `BestSellingProduct`
