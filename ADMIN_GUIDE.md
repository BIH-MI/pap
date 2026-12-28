# Administration Guide

This guide is for the people who run PAP: system administrators, tenant administrators and coordinators who manage
users. Installation and deployment are described in [INSTALLATION.md](INSTALLATION.md), the daily work with requests
in [FIRST_STEPS.md](FIRST_STEPS.md).

## Contents

- [Who administers what](#who-administers-what)
- [Permission model](#permission-model)
- [Roles](#roles)
- [Users](#users)
- [Revoking access](#revoking-access)
- [Tenants](#tenants)
- [Interfaces (service principals)](#interfaces-service-principals)
- [Worker control](#worker-control)
- [Maintenance](#maintenance)

## Who administers what

| Function | Who | Where |
|---|---|---|
| System administrator | The account of `AdminEmailAdress` (made system administrator at every start) and further accounts with the flag `IsSystemAdmin` | Everything below, plus *Administration → Roles* and *Administration → Worker control* |
| Tenant administrator | Users with an administrative role (e.g. *Administrator*) in a tenant | Users of their tenants: approve, create, edit, assign roles and tenants |
| Coordinator | Users with the coordinator role in a tenant | Approve new users and assign process roles in their tenants |

Further system administrators are currently set in the database:

```sql
-- Identity database
UPDATE "PAP"."User" SET "IsSystemAdmin" = true WHERE "NormalizedEmail" = 'NAME@DOMAIN';
```

## Permission model

Access in PAP has two levels:

1. **Permission in a tenant.** A user holds roles per tenant (user × role × tenant). A role is a bundle of fine-grained
   permissions of the form `Resource.Action`, e.g. `Projects.View`, `Projects.Accept`, `Votes.CastOwn`. A permission
   applies only in the tenant of the role assignment.
2. **Relationship and state.** For an action on a request the user also needs a relationship to the project
   (requester, assigned coordinator, assigned committee member), and the project must be in a state that allows the
   action (e.g. voting only *in committee*).

Consequences for administration:

- Giving someone a role in tenant A gives no access to requests of tenant B.
- A coordinator role alone does not show the REDCap/GitLab cards of a project; the coordinator must be assigned to it.
- Who can be selected as **coordinator** or **committee member** follows from permissions, not from role names: a
  committee member needs `Projects.View` and `Votes.CastOwn` in the tenant, a coordinator `Projects.View`,
  `Projects.ListTenant`, `Projects.RequestChanges`, `Projects.Accept` and `Projects.Reject`.
- Changes take effect with the next request of the user; no sign-out is needed.

The full list of permissions with descriptions is shown when editing a role (catalog v2, 41 permissions).

## Roles

*Administration → Roles* (system administrators only).

### Standard roles

| Role | Purpose |
|---|---|
| Requester | Creates and submits own requests |
| Coordinator | Lists the requests of the tenant, reviews, assigns coordinators and committee, decides, completes |
| Committee (Voter) | Reads assigned requests, votes, comments in the committee chat |
| Administrator | Manages users, their roles and tenants in its tenants |
| Integration | For interfaces only (see [service principals](#interfaces-service-principals)) |

The names in an installation may differ (e.g. German names); what counts are the permissions. The details of a role
show which standard role it is closest to.

### Creating and editing a role

- **Create:** enter name and description in the form on the roles page.
- **Edit:** select the permissions and the **assignment level**:

| Assignment level | Who may assign the role |
|---|---|
| Process role | Coordinators and tenant administrators of the tenant |
| Administrative role | Tenant administrators; holders of an administrative role with *Assign roles* may also assign administrative roles |
| System administrators only | Only system administrators (e.g. *Integration*) |

Coordinator, committee and requester roles must be **process roles**; otherwise coordinators cannot assign them, and
the approval of new users (which assigns the standard role) fails.

- **Delete:** only roles that are no longer assigned.

## Users

*Administration → Users* and *Administration → New users*.

- **AD users** of the allowed domains are approved automatically when they sign in for the first time and get the
  standard role.
- **Other users** register themselves and are approved by a coordinator or tenant administrator under *New users*;
  the approver chooses the tenants, and the user gets the standard role there.
- **Creating users** directly: coordinators and administrators can create accounts and assign roles and tenants.
- **Editing a user** (*Users → Details/Edit*): personal data, approval, lock, roles per tenant. A user may only change
  roles and tenants that the editor may assign; other assignments stay untouched.

## Revoking access

- **Remove a role or a tenant** from the user (*Users → Edit roles / tenants*), or **lock** the account (*Users →
  Edit*). The next request of the user already runs without the removed permissions; a locked user is sent to the
  sign-in page.
- **Projects keep their assignments.** A coordinator or committee member who lost the permission stays assigned to the
  project but has no access any more. There is no automatic notification:
  - assign another coordinator to the project (*Assign coordinators*);
  - for the committee: change the members under *Assign committee*, or the coordinator votes on behalf. A vote may be
    completed with the remaining members; a replacement is not required.
- Saved **committee lists** may contain members who are no longer eligible; the assignment page shows them greyed out
  and they cannot be selected.

## Tenants

*Administration → Tenants*. A tenant separates requests and users; every request belongs to one tenant. Biobank, DIZ
and BioDIZ are delivered as standard tenants. Adding a tenant with its own pages is described in
[EXTEND_PAP.md](EXTEND_PAP.md#add-new-tenant).

## Interfaces (service principals)

Interfaces such as the FDPG import act as **service principals**, not as users. A service principal needs the role
**Integration** (`Integration.Create`, `Integration.Submit`) in the tenant of the imported proposals; there is no user
interface for this assignment. Check it in the identity database:

```sql
SELECT sp."ClientId", t."Name" AS tenant, r."Name" AS role
FROM "PAP"."ServicePrincipal" sp
LEFT JOIN "PAP"."ServicePrincipalRoleTenant" sprt ON sprt."ServicePrincipalId" = sp."Id"
LEFT JOIN "PAP"."Tenant" t ON t."Id" = sprt."TenantId"
LEFT JOIN "PAP"."Role" r ON r."Id" = sprt."RoleId";
```

and add it if missing:

```sql
INSERT INTO "PAP"."ServicePrincipalRoleTenant" ("ServicePrincipalId", "RoleId", "TenantId")
SELECT sp."Id", r."Id", '<TenantId>'
FROM "PAP"."ServicePrincipal" sp, "PAP"."Role" r
WHERE sp."ClientId" = '<client id, e.g. fdpg-import>' AND r."Name" = 'Integration'
ON CONFLICT DO NOTHING;
```

Without it every imported proposal fails with `Service principal lacks Permission.Integration.Create` and stays
*Failed* in the staging; after the fix, set those proposals back to *New* (`Status = 0`) in the staging database.

Imported drafts are corrected by the coordinators of the tenant (the interface cannot edit). Drafts of human requesters
returned for correction are listed under *Returned for correction* for the assigned coordinators.

## Worker control

*Administration → Worker control* (system administrators only) shows the status of the FDPG worker and pauses or
resumes it. PAP reaches the worker over mutual TLS; without the certificates configured (`WORKER_*`, see
[INSTALLATION.md](INSTALLATION.md#worker-admin-api-mutual-tls)) the page reports that the connection is not configured.
The worker keeps importing in that case; only the control from PAP is unavailable.

## Maintenance

- **Data Protection keys** (`DPKEYDIR`): keep the folder across deployments and include it in the server backup;
  otherwise every new container signs all users out (see [INSTALLATION.md](INSTALLATION.md#data-protection-keys)).
- **Maintenance scripts** in [docs/maintenance](docs/maintenance) (run in the database named in each header; most end
  with `ROLLBACK` and are a dry run until it is replaced by `COMMIT`):

| Script | Purpose |
|---|---|
| `S1_report_assignments_without_tenant_permission.sql` | Coordinators/committee members assigned to projects without the permission in the project's tenant |
| `S6_cleanup_unapproved_users.sql` | Delete accounts that were never approved |
| `P1_role_permissions_report.sql` | Effective permissions per role, user and tenant |
| `P5_legacy_permissions_report.sql` | Legacy permissions removed by the migration of P5 |
| `P2_staging_duplicates_report.sql` | Proposals staged more than once (before the unique index) |
| `F_imported_file_types.sql` | File types of projects imported from FDPG before the release with own file types |
