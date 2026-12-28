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

### Implementation in the app

All tenants share one database; every project belongs to exactly one tenant (column `Tenant`). A user holds roles per
tenant (`UserRoleTenant`), a service principal per tenant (`ServicePrincipalRoleTenant`).

**Tenants of the current request**

- Users: `PapClaimsTransformation` adds a claim `PAPClaimTypes.TenantKey` for every tenant of the user on each request
  (from `EffectiveAccessResolver`, cached and invalidated on changes).
- Service principals (background services, e.g. the FDPG import): `ServicePrincipalClaimsFactory` issues the tenant of
  the run; `IBackgroundExecutionContextAccessor` carries it.
- `HttpContextExtensions.GetTenants()` reads the tenant claims.

**TenantAccessor**

Implements `PAP.Domain.Tenant.ITenantAccessor<string>`: the tenant of the background run if there is one, otherwise the
tenant claims of the HTTP request. It is injected into `PAPContext` and `IdentityContext`, whose query filters show only
rows of these tenants (`DisableTenantFilter` switches them off for system tasks), and into the `PermissionHandler`.

**TenantManager / TenantStore**

Management of the tenants (list, find by id or name, membership of a user, remove a user from tenants), used by the
controllers.

Both are registered in `AddPapManagersAndStores` (`PapBusinessServiceCollectionExtensions`). The former middleware
approach (`TenantMiddleware`, `UseMultiTenancy`, `AddMultiTenancy`, `TenantService`, resolution strategies) was never
active and has been removed.
