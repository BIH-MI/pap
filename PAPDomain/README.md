# Domain Assembly Description

## Overview

The domain assembly in this .NET Core MVC project contains the **Domain Layer**. This layer contains the business logic and models for the application and is managed by **Entity Framework Core (EF Core)** using a **code-first approach**. There are two separate **DbContext** classes within the domain:

1. **PAPContext**: This context contains the business logic and the domain models of the application.
2. **IdentityContext**: A specialised context that uses **ASP.NET Core Identity** with multiple **customisations** to map user management, authentication and authorisation tasks.

In addition, **multitenancy** has been implemented on a **row basis**, making it possible to separate data for different clients within the same tables.

## Entity Framework Core - Code First Approach

In this project **EF Core Code First** is used. This means that the models are first defined as C# classes and then translated into a relational database using EF Core Migrations. EF Core ensures that changes to the model classes can be transferred to the database in the form of migrations.

### Working with EF Core

Here is a basic guide on how to work with EF Core and migrations:

### 1. creating migrations

Before you can make changes to the database, migrations must be created to translate the changes to the model classes into the database structure.

**Syntax:**

```bash
dotnet ef migrations add <MigrationName> --context <DbContextName>
```

* `<MigrationName>`: A descriptive name for the migration, e.g. `AddNewTable`.
* `<DbContextName>`: The name of the DbContext, e.g. `PAPContext` or `IdentityContext`.

### 2. apply migrations (update database)

After a migration has been created, it must be applied to publish the changes in the database.

**Syntax:**

```bash
dotnet ef database update --context <DbContextName>
```

Example:

```bash
dotnet ef database update --context PAPContext
```

This command updates the database based on the migrations that were created in the specified DbContext.

The update does not have to be carried out before every deployment. The following code can be used in a consuming web application, which automatically applies pending migrations or creates the database again if it does not yet exist.

```csharp
await papDbContext.Database.MigrateAsync();
```

### 3. working with multiple DbContexts

As two DbContexts are used in this project, migrations and database updates must always be carried out with the corresponding context. This means that migrations for the `PAPContext` and the `IdentityContext` must be managed separately.

### 4. multitenancy on a row basis

Multitenancy was implemented in this project on a **row basis**, which means that data for different clients (tenants) is separated by an additional **tenant identifier** in the tables. Each record in the relevant tables contains a column indicating the tenant to which the record belongs.

EF Core uses a filter to ensure that only data for the current tenant is retrieved or manipulated.

```csharp
modelBuilder.Entity<Entity>()
    .HasQueryFilter(a => TenantAccessor == null || 
             TenantAccessor.Tenants!.Count == 0 || 
             TenantAccessor.Tenants.Contains(a.Tenant));
```

The checks for NULL and empty tenant list (a tenant can be assigned to several clients) were used to grant access to the _ApplicationUser_ information even without tenant information. This is the case, for example, before a login.
The tenant information is accessed with the _TenantAccessor_, which was defined specifically in this namespace to prevent dependency on the consuming application.
For each query, the tenant identifier is used as part of the queries via EF Core, thus implementing multitenancy.

The domain assembly is a central component of the .NET Core MVC project. With the combination of **EF Core Code First, ASP.NET Core Identity** and the **Multitenancy Implementation** we can develop a robust and scalable application. The flexible handling of database migrations allows us to react quickly to model changes and ensure that the database structure is always up to date.
