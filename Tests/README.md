# mini-ecom.Tests

This project contains unit tests for the `mini-ecom` solution, primarily focusing on the backend services and controllers.

## Technologies Used

*   xUnit (testing framework)
*   Moq (mocking library)
*   Microsoft.EntityFrameworkCore.InMemory (in-memory database for testing data access logic)

## How to Run Tests

1.  Ensure you have the .NET 8 SDK installed.
2.  Navigate to the `Tests` directory in your terminal.
3.  Run `dotnet test`.

## Test Coverage

Currently, this project includes unit tests for:
*   `AuthService` (user registration, login, and existence checks).

Future test coverage will expand to other services and controllers as the application develops.
