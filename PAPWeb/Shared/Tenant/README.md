## Multitenancy in applications

You can achieve multi-tenancy in several ways, the most common are:

* Standalone app: Redeploy the application on new infrastructure for each tenant
* Database per tenant: Each tenant has their own database, but the application is shared
* Sharded multi-tenant: All tenants share the same database, but tenant data is partitioned (data is isolated on the row level. This means all tenants share the same tables where each row is associated with a specific tenant by an identifier column).
We used the last approach in the application.

For that we have to solve various tasks:

### Tenant resolution

We need a way to identify which tenant is making the current request. This could be a domain, a path, or a header in the request.

### Tenant specific settings & services

The application might be configured differently depending on the which tenant context is loaded, e.g. the tenant’s name, connection string, and other such things.

### Tenant data isolation

We need to ensure that tenant data is isolated from other tenants. This could be at the database level, or at the code level; regardless, we need to ensure that a tenant can’t access another tenant’s data.

### Implentation in the app

**Tenant Resolution**

To do this, we need to be able to extract something from the HTTP request that indicates which tenant we need to load. We use an *ITenantResolutionStrategy* to extract the tenant identifier from the request. This could be the domain, the path, or a header in the request. In the application, we define a *UserResolutionStrategy* that uses the user object (username) to resolve the tenant later.

Once we have the identifier (the username), we need a way to exchange it for one or more tenants. This is where the TenantService comes into play. We use it to retrieve the tenant information for this user. This can come from a database, a configuration file, or another data source suitable for your application. Here, the tenants associated with a user are loaded from a tenant store, which is later linked to a DB context to load the information from the database.

**TenantMiddleware**

Calls the *TenantService* for authenticated users who do not yet have a tenant claim and adds the tenant information to the user claim.

**HttpContextExtensions**

To access the claim information, we use the HttpContext and extend it with a method that returns the information about a user's tenants according to the claims.

**TenantAccessor**

The *HttpContextAccessor* is injected into the *TenantAccessor* and provides the desired information to the appropriate consumer. In our case, the TenantAccessor is injected into the *DBContext* and can be used there as a *QueryFilter*.

**Development experience**

To provide a familiar developer experience to other ASP.NET Core services, we will use the builder pattern to register the tenant resolution strategy and lookup services. For that we used *TenantBuilder* and *ServiceCollectionExtension* *AddMultiTenancy* as well as *ApplicationBuilderExtension* to add multitenancy middleware to the request pipeline. 



