# Product API Assessment

This is an ASP.NET Core Web API built to fulfill the backend developer technical assessment. It implements standard CRUD operations using SQL Server Stored Procedures via Dapper, includes error handling, and integrates with an external public API for currency conversion. It also includes an xUnit test project for the API controllers.

## Technical Stack
*   **.NET Core:** ASP.NET Core Web API (C#)
*   **Database:** SQL Server
*   **Data Access:** Dapper (Micro-ORM) executing Stored Procedures
*   **Testing:** xUnit and Moq

## Prerequisites
*   [.NET SDK](https://dotnet.microsoft.com/download) (latest version supported by your IDE)
*   [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or Developer edition)
*   IDE (Visual Studio, VS Code, or Rider)

## Setup & Running the Project Locally

### 1. Database Setup
1. Open SQL Server Management Studio (SSMS) or Azure Data Studio.
2. Locate the `DatabaseScript.sql` file in the root of the repository.
3. Open the file and execute the script. This will create the `TestSCIProductDb` database, the `Products` table, and all the required Stored Procedures.

### 2. Configure the Connection String
1. Open the project in your IDE.
2. Navigate to `TestSCIProductAPI/appsettings.json`.
3. Update the `DefaultConnection` string with your local SQL Server instance name (e.g., replace `localhost\\SQLEXPRESS` with your actual server name).

### 3. Run the API
1. Open a terminal in the `TestSCIProductAPI` directory.
2. Run the command: `dotnet run`
3. Open a browser and navigate to the Swagger UI to test the endpoints (the terminal will output the URL, typically `https://localhost:<port>/swagger`).

### 4. Run the Unit Tests
1. Open a terminal in the root domain or the `TestProductAPI.Tests` directory.
2. Run the command: `dotnet test`
3. All mock-based tests for the `ProductsController` should pass successfully.

## Features Implemented
*   **CRUD Operations:** Create, Read, Update, and Delete operations for the `Product` entity.
*   **Stored Procedures:** All database interactions are strictly performed via custom Stored Procedures.
*   **External API Consumption:** The endpoint `GET /api/Products/{id}/price/{currency}` retrieves a product and calls the public [Exchange Rate API](https://open.er-api.com) to convert the product's USD price into any requested target currency (e.g., EUR, GBP, MXN).