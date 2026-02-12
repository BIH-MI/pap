# Shared folder of the application

The **Shared** folder contains central application code that is used throughout the application. This folder contains general functionalities and infrastructure components that support the authentication, authorisation and data access system as well as other important functions of the application.

## Authentication

- **LDAP Authentication**: Implements custom LDAP authentication using System.DirectoryServices or libldap (linux).

## Authorization

The application uses a **permission-based authorization system** that supports:
- Fully qualified static permissions (e.g. `PAPPermissions.UpdateAllProjects`)
- Dynamically generated permission names (via `PAPPermissions.NameFor(...)`)
- Optional **tenant binding** (permissions always apply within a tenant context)
- Custom **PermissionAttribute** for controllers and actions
- Centralized permission checks via `_authService.AuthorizePermissionAsync(...)`

This system extends the built-in ASP.NET Core authorization mechanism and provides
fine-grained, multi-tenant access control.

### Overview

#### Components

- **PermissionAttribute**  
  Used on controllers and actions. Supports:
  - One or more permissions
  - Optional list of tenants

- **Authorization Service**  
  `_authService.AuthorizePermissionAsync(...)` is used across controllers,
  services, and Razor views to check permissions at runtime.

- **PAPPermissions**  
  A static class that contains:
  - Fully qualified permission names, e.g. `PAPPermissions.UpdateAllProjects`
  - The helper `NameFor(resource, action)` to generate canonical permission names.

- **Tenants**  
  Permissions are always evaluated within one or more tenants.  
  Tenant identifiers are retrieved from `TenantManager` constants.

### Applying Permissions

Permissions can be applied in multiple ways depending on the scenario.

### 1. Controller / Action via Attribute

Use the `PermissionAttribute` to declaratively protect controller endpoints:

```csharp
[Permission(PAPPermissions.CreateRequests, Tenants = [TenantManager.TENANT_BIOBANK])]
public IActionResult Create() { ... }
```

Multiple permissions are allowed:

```csharp
[Permission(PAPPermissions.ViewVotes, PAPPermissions.UpdateAllProjects)]
public IActionResult Update() { ... }
```

Tenant-specific permission:

```csharp
[Permission(
    PAPPermissions.CreateRequests, 
    Tenants = [TenantManager.TENANT_DIZ]
)]
```
### 2. Within Application Code

Dynamic checks at runtime:

```csharp
var canUpdate = await _authService.AuthorizePermissionAsync(
    User,
    PAPPermissions.NameFor(PAPResource.Requests, PAPAction.Update),
    tenantId
);

if (!canUpdate)
    return Forbid();
```
### 3. Inside Razor Views

```csharp
@inject IAuthorizationService _authService
@{
    var canAssign = await _authService.AuthorizePermissionAsync(
        User,
        PAPPermissions.NameFor(PAPResource.Actors, PAPAction.Assign),
        Model.Tenant
    );
}

@if (canAssign)
{
    <button>Assign Actor</button>
}
```

### Summary

| Location | Method | Example |
|---------|--------|---------|
| **Controllers/Actions** | Declarative | `[Permission(PAPPermissions.CreateRequests, Tenants = [...])]` |
| **Services / Business Logic** | In-code check | `_authService.AuthorizePermissionAsync(User, "Permission", tenant)` |
| **Razor Views** | Conditional rendering | `await _authService.AuthorizePermissionAsync(...)` |

## Common

- **Base Classes**: Provides various base classes that are used throughout the application.

## Filters

- **Action Filter**: Contains filters to check authorisation, perform validations and prevent attacks such as Denial of Service (DoS).

## Data access level

In the data access level, various manager and store classes are used to store and manage data for projects, persons, authorisations, roles, tenants and users. **ASP.NET Core Identity** consists of **Manager** and **Store** classes:

- **Manager classes**: Serve as general classes for operations such as creating users.
- **Store classes**: Specify how entities (e.g. users and roles) are stored and follow the **repository pattern**. The stores are closely linked to the persistence mechanism, while the managers are decoupled from the stores.

### Managers and stores in the application

- **Project Manager & Store**: Management and storage of projects. Also includes a **Project State Machine** that controls the status and status transitions of a project.
- **Person Manager & Store**: Management and storage of personal data.
- **Permission Manager & Store**: Management and storage of authorisations.
- **Request Manager & Store**: Management and storage of project requests.
- **Role Manager**: Management of user roles.
- **Tenant Manager & Store**: Implements tenant functionality and manages tenants.
- **User Manager & Store**: Management of user information and constants for **2-factor authentication**.

## Middleware

- **ValidateEmailMiddleware**: Ensures that a user's username and email address are identical.
- **RequestCultureMiddleware**: Creates a cookie for the current culture based on the user's claims.
- **HostHeaderValidationMiddleware**: Protects the web application from host header attacks by checking whether the host header contained in the request belongs to a list of permitted host names taken from the servers certificate.
If the host is not permitted, the middleware blocks the request (e.g. with 400 Bad Request or 403 Forbidden).
It realises:
    - Protection against host header injection
    - Prevention of incorrect link generation, e.g. for password reset URLs
    - Securing reverse proxy/load balancer deployments
    - Protection against cache poisoning and open redirects that can be triggered via manipulated host headers

## Claims

- **PAPClaimTypes**: Defines constants for **ClaimTypes**.
- **DbClaimsTransformation**: User-defined claims transformation that adds additional claims, e.g. for use with the **RequestCultureMiddleware**.
