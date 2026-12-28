# How to extend PAP

If you need help how to develop .NET Core Apps please or if you need a deeper view inside concepts and paradigms visit:
[Overview of ASP.NET Core](https://learn.microsoft.com/en-gb/aspnet/core/introduction-to-aspnet-core?view=aspnetcore-8.0) 

## Add new tenant

- add a constant in *TenantManager*
- add tenant to database (entity *Tenant*)
- assign tenant to an user
- add the link to the request type on *Initiate* page (according to the existing links) as entry point for this request type

  ```csharp
  <a asp-controller="Project" asp-action="Create" asp-route-module="<TENANTNAME>" class="btn btn-primary">@Localizer["startXYZRequest"]</a>
  ```
  
As a result, the generic first page is called up in the context of the new tenant during the application process. If you then click on *Next*, the specific page for the new tenant is loaded.

### Add specific page of the new tenant

- add new controller "MANDANTNAMEController" under *Controllers*
- add new action "*Create*" (GET and POST)
- create corresponding views under *Views*
- add additional entities to the data model in PAPContext
- create the required ViewModel under Models/ViewModels, add resources
- add the mapping of the entity models to these ViewModels in Profiles
- the final action for the new client must be redirected to Projects/Details View
to display the overview page of the request and to continue the standard process of a request.

  ```csharp
  return RedirectToAction("Details", "Project", new { id = project.ID });
  ```

You can also add authorisations and their checks as well as other services as required.

## Add new permissions

Permissions are defined in `PAPWeb/Shared/Authorization/PAPPermissions.cs` (catalog v2, `Permission.Resource.Action`).
For a new permission:

1. add the constant in `PAPPermissions` (it is listed in `AllPermissions` automatically);
2. add the German and English description (resource key from `PAPPermissions.DescriptionKey`) in `PAPResources`
   and in your branding package;
3. check it in the code with `[Permission(...)]` or `AuthorizePermissionInTenantAsync` in the tenant of the project;
4. if a standard role should have it, add it in `StandardRolePermissions` (new installations) and grant it to existing
   roles under *Administration -> Roles* or with a data migration;
5. adjust `PermissionCatalogTests` (number of permissions).

See [ADMIN_GUIDE.md](ADMIN_GUIDE.md) for the permission model.

## Customise Labels

Application labels, UI texts, e-mail templates and validation messages are stored in `.resx` resource files.  
You can override these texts without modifying the open-source project by using the **branding system**.

### How Label Customisation Works

Instead of editing the built-in resource files in the repository, all custom texts are provided through a dedicated **branding NuGet package** (package ID `pap-branding`).  
This package contains your customised `.resx` files and overlays the default resources during the build process.

A sample package with the neutral texts of PAP is available at <https://github.com/BIH-MI/pap-branding>. Copy it, change the texts and publish it to your own NuGet feed; its README describes the steps, the versioning and a GitHub Actions workflow that publishes to GitHub Packages.

### Relevant Files

The following default resource files exist in the OSS project:

- `PAPResources/Resource.resx` (default language: German) and `PAPResources/Resource.en.resx` (English)
- `PAPResources/EmailResource.resx` and `.en.resx`
- `PAPResources/EnumResource.resx` and `.en.resx`
- `PAPResources/ValidationErrorMessageResource.resx` and `.en.resx`

To customise texts, **create modified copies** of these files inside your branding package.

### How Branding Overrides the Default Resources

When branding is enabled:

1. The build process loads the branding NuGet package.
2. All resources inside `contentFiles/any/any/*.resx` of the package are imported.
3. For each branded file:
   - The OSS version is removed.
   - The customised version from the package replaces it.
4. The application compiles with your branded texts.

### Important Notes

> **Branding does not modify the open-source codebase.**  
> Your branded `.resx` files live **only inside your private NuGet package**, not in the repository.

> **Branding applies at build time.**  
> The resulting Docker image or binary contains the branded resources.

### Activating Branding

To enable branded resources, set:

- In local development:

```bash
dotnet build /p:PrivateBranding=true
```

- In CI/CD (GitLab):

```yaml
variables:
  PRIVATE_BRANDING: "true"
```

The version of the branding package is set in the `PackageReference` of `PAPResources/PAPResources.csproj` (`pap-branding`); it must match the version you published.

If `PrivateBranding=false` or unset, the application uses the **default OSS resources**.

> For full instructions on branding setup and NuGet feed configuration, see  
> **INSTALLATION.md – Branding section**.

### Summary

- Do **NOT** edit `PAPResources/*.resx` inside the OSS project.
- Instead, create or modify `.resx` files inside your **branding NuGet package**.
- Enable branding to automatically overlay default resources.
- Builds with branding produce a fully customised application; OSS builds remain neutral.

## Add or update sample types

```sql
INSERT INTO "PAP"."Materials"
("Name", "Description")
VALUES('Materialname', 'Materialbeschriftung');
```
Or to update the entity:

```sql
UPDATE "PAP"."Materials"
SET "Name"='Neuer Materialname', "Description"='Neue Materialbeschriftung'
WHERE "ID"=0; -- put here the id of the row you want to update
```

## Add or update institutes

```sql
INSERT INTO "PAP"."Centrums"
("Name")
VALUES('Institute Weidenfels');
```
Or to update the entity use: 

```sql
UPDATE "PAP"."Centrums"
SET "Name"='Institute Neu-Weidenfels'
WHERE "ID"=0; -- put here the id of the row you want to update
```

## Customise existing forms

Customise the representation of the view (*PAP.Web.Views*) accordingly with HTML, CSS and JavaScript. Use or adapt the specified ViewModels (*PAP.Web.Models.ViewModels*) and the mapping in the corresponding profiles (*PAP.Web.Models.Profiles*).
