MyProject – Clean Architecture .NET 8 Web API (Dapper)

This project demonstrates how to build a Clean Architecture Web API using ASP.NET Core, Dapper, and SQL Server.
The goal is to create a maintainable, testable, and performance-focused solution with simple CRUD (Create, Read, Update, Delete) operations.
MyProject/
        
        ├── src/
        │   ├── MyProject.Api/           <-- Web API (Presentation Layer)
        │   ├── MyProject.Application/   <-- Application Layer (Use Cases, DTOs, Interfaces)
        │   ├── MyProject.Domain/        <-- Domain Layer (Entities, Value Objects, Business Rules)
        │   └── MyProject.Infrastructure/ <-- Infrastructure Layer (Data Access, Repositories, External Services)
        

**1. Architectural Overview**

    The solution follows the Clean Architecture pattern and is divided into four layers:

**1. Domain Layer**

    Contains only business entities (e.g., Product).
    
    No dependencies on any system, database, or framework.
    
    Represents the core business model.
    
    Why:
    This ensures your business logic stays pure and independent of infrastructure or UI concerns.
  
**2. Application Layer**

    Contains interfaces (contracts) and business services.
    
    Defines what your system can do (e.g., Product service, repository interface).
    
    This layer depends only on the Domain layer.
    
    Why:
    It separates business behavior from implementation details and ensures testability.

**3. Infrastructure Layer**

    Contains actual implementations of repositories using Dapper.
    
    Contains database connection logic and SQL queries.
    
    Bridges the application with external systems such as SQL Server.
    
    Why:
    All database-related code stays in one place, making it easy to switch from Dapper to EF Core or any other data source without touching business logic.
  
**4. API Layer**

    Exposes REST API endpoints (controllers).
    
    Accepts HTTP requests and returns responses.
    
    Uses dependency injection to call services from the Application layer.
    
    Why:
    Keeps the Web API lightweight and focused on HTTP handling, not business logic.

**2. Why Dapper?**

    Dapper is chosen because:
    
    It is much faster than Entity Framework.
    
    It gives more control over SQL.
    
    It's easy to use and ideal for performance-critical systems.
    
    It doesn't enforce a rigid ORM pattern—you keep control.
    
    Perfect when:
    
    You want high performance
    
    You already have SQL queries or stored procedures
    
    You want minimal abstraction between your code and the database

**3. Step-by-Step Implementation (High-level)**

      Step 1: Create Project & Layers
      Create a main solution.      
      Add four projects: Domain, Application, Infrastructure, API.      
      Add references between layers so that dependencies follow Clean Architecture rules.
      
      Why:
      Allows each layer to have a clear responsibility without leaking logic into other layers.
      
      Step 2: Add NuGet Packages
      Install:      
      Dapper (for data access)      
      SqlClient (to connect to SQL Server)      
      Swagger (to test APIs easily)      
      Why:
      These libraries provide lightweight, fast DB access and modern API documentation.
      
**Step 3: Define Entities (Domain)**

      Define your entity (e.g., Product).
      Only properties and simple rules.      
      Why:
      Entities represent your core data model without infrastructure or framework noise.
      
**Step 4: Create Repository Interfaces (Application Layer)**

      Define contracts such as:      
      GetAll      
      GetById      
      Add      
      Update      
      Delete
      
      Why:
      Interfaces define WHAT operations are needed without knowing HOW they are implemented.
      
**Step 5: Implement Repositories (Infrastructure Layer)**

    Implement the repository using Dapper:    
    Open SQL connection    
    Execute SQL queries or stored procedures    
    Return results to the application layer
    
    Why:
    This is where the real data access logic exists.
    If you switch databases or technologies, only this layer changes.
    
**Step 6: Create Business Services (Application Layer)**

      Create services that:      
      Use repository interfaces      
      Hold business logic      
      Validate or coordinate data processing
      
      Why:
      Keeps business rules centralized and reusable by different UI layers (API, Blazor, mobile apps, etc.)

**Step 7: Configure Dependency Injection (API Layer)**

      Register:      
      Repository implementation      
      Business services
      
      Why:
      Enables the API to call the correct implementations without tight coupling.

**Step 8: Create API Controllers**

      Expose endpoints for:      
      GET (all and by ID)
      
      POST      
      PUT      
      DELETE
      
      Why:
      Controllers handle HTTP communication only.
      All logic is delegated to Application Services.

**Step 9: Create Database Table**

        Create necessary tables manually or using SQL scripts.
        
        Why:
        Dapper doesn’t create databases automatically like EF Core; you maintain full DB control.
        
        Step 10: Run and Test using Swagger        
        Start the project:        
        Open Swagger UI        
        Test endpoints
        
        Verify Dapper is correctly reading/writing the database
        
        Why:
        Swagger provides built-in testing without requiring Postman or external tools.

**4. Summary – Why This Structure Works**
        Layer	Responsibility	Benefit
        Domain	Entities only	Pure business model
        Application	Interfaces + Services	Reusable, testable logic
        Infrastructure	SQL/Dapper	Performance & DB control
        API	HTTP endpoints	Thin controllers, clean code
        
        This approach ensures:
        
        Separation of concerns
        
        Highly testable code
        
        Easy replacement of DB technology

        Fast performance thanks to Dapper
        
        Clean, professional architecture
