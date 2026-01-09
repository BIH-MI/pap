# Test assembly for PAPWeb

This project is a test assembly for testing the PAP II web application, which was implemented with **xUnit** and **Microsoft.NET.Test.Sdk**. The tests cover various areas of the application as examples.

## Contents

### 1. **User-defined validation tests**

- Tests for checking user-defined validation rules (e.g. RequiredIfValue).
- These are bound to the properties of a Model by **DataAnnotations**.

### 2. **Data access tests**

- Tests for accessing the database for authorisations, roles and user administration.
- Use of an in-memory database (with Entity Framework Core) to isolate the logic.
- Checking the business logic for user and role administration.

### 3. **Services integration tests**

- Tests for accessing external services (gitlab und redecap)
- using Moq to simulate a service connection in intgeration szenarios

### 4. **Test environment**

- Test framework: **xUnit**
- Test SDK: **Microsoft.NET.Test.Sdk**

The tests ensure solid validation and robust user management functions within the application.
