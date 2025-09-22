# GEMINI Project Analysis

## Project Overview

This project is a Blazor WebAssembly application named "mini-ecom". It's a single-page web application (SPA) built with C# and .NET 8. The project structure is standard for a Blazor app, with components in the `Pages` and `Layout` directories, and static assets in `wwwroot`. The application uses Bootstrap for styling.

## Building and Running

To build and run this project, you will need the .NET 8 SDK.

**Running the application:**

```bash
dotnet run
```

This will start a local development server. You can then access the application in your web browser at the URL provided in the console output (usually `http://localhost:5000` or a similar address).

**Building the application:**

```bash
dotnet build
```

This will compile the application and place the build artifacts in the `bin` directory.

## Development Conventions

*   **Framework:** The project uses the Blazor WebAssembly framework.
*   **Language:** The primary language is C#.
*   **Styling:** The project uses Bootstrap for styling, with custom styles in `wwwroot/css/app.css`.
*   **Components:** Reusable UI components are located in the `Layout` directory, while page-level components are in the `Pages` directory.
*   **Routing:** Page routing is handled by the `@page` directive in the Razor components.

## User Interface (UI) and User Experience (UX)

The application will be a Single Page Application (SPA) with three distinct sections based on user role:

*   **Public Section:** Accessible to all visitors. This section will feature product browsing, searching, and filtering. Users can view product details, add items to a shopping cart, and proceed to checkout.
*   **Customer Section:** A dedicated management area for logged-in users. Here, customers can manage their personal information (profile) and view their order history.
*   **Administrator Section:** A comprehensive dashboard for administrators, using a visual theme based on the AdminLTE template. This section will provide access to all management functions, including products, categories, orders, and users.

## Quality Assurance and Documentation

*   **Unit Testing:** Every module, component, and service must be accompanied by a comprehensive suite of unit tests. The goal is to ensure code correctness, facilitate safe refactoring, and prevent regressions.
*   **Documentation:** Each major section, module, and component should be clearly documented. This includes inline code comments for complex logic and higher-level documentation explaining the architecture and usage of the component.
    *   **XML Documentation Comments:** All public classes, methods, and properties in the `Shared` and `Server` projects should include XML documentation comments (`/// <summary>`).
    *   **README Files:** Each major project (`Client`, `Server`, `Shared`, `Tests`) should have a `README.md` file explaining its purpose, how to build/run it, and any specific conventions.

## Functional Requirements

Based on the `urds.txt` file, the application is an e-commerce system with the following features:

### 1. User Management
- User registration and login (JWT-based).
- Role-based authorization (Admin, Customer).
- Customers can update their personal information (Email, Address, Phone).
- Admins can view, lock, or delete users.

### 2. Product Management
- Admins have full CRUD (Create, Read, Update, Delete) operations for Products, Categories, and Product Attributes.
- Public users can view a paginated list of products.
- View product details, including attributes (e.g., Color, Size).
- Search products by name or category.
- Filter products by price range and sort by price or name.
- Stock levels decrease automatically after a successful order.

### 3. Cart Management
- Add, update, and remove products from the shopping cart.
- View the entire contents of the cart.
- Calculate the total price of items in the cart.

### 4. Order Management
- Create an order from the shopping cart.
- Admins have full CRUD operations for orders.
- Customers can view their own order history and details.
- Order status can be updated (e.g., Pending, Paid, Shipped, Completed, Cancelled).
- Admins can generate sales reports by day/month and view best-selling products.

### 5. Payment
- Supports two payment methods: Cash on Delivery (COD), Bank Transfer.
- Payment information (date, amount, method, status) is recorded for each order.
