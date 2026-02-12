# Resources and Localization

The application supports localization, with german as the default language and english as an additional translation. It uses the browser's requested cultures, but if the user is logged in, the preferred language (stored in the database) is loaded by the **RequestCultureMiddleware**. This selected language is also used for sending emails, with the recipient's saved language determining the email language.

## Resource Files

The localization is handled through resource files:

- **General application labels**:  
  - Default: `_Resource.resx_`  
  - English: `_Resource.en.resx_`
- **Email-related resources**:  
  - Default: `_EmailResource.resx_`  
  - English: `_EmailResource.en.resx_`
- **Validation error messages**:  
  - Default: `_ValidationErrorMessageResource.resx_`  
  - English: `_ValidationErrorMessageResource.en.resx_`
- **Enum labels**:  
  - Default: `_EnumResource.resx_`  
  - English: `_EnumResource.en.resx_`

These files manage translations for UI labels, emails, and validation messages.

## Localization Setup in Code

Localization is configured in the `PAPWeb.Program.cs` file. Here's how it's added:

1. **Localization Service**:  
   The localization service is registered with support for **Data Annotations** and custom validation.

   ```csharp
   builder.Services.AddLocalization();

   builder.Services.AddMvc(o =>
   {
       o.ModelMetadataDetailsProviders.Add(new CustomValidationMetadataProvider());
   }).AddDataAnnotationsLocalization(options =>
   {
       options.DataAnnotationLocalizerProvider = (type, factory) =>
           factory.Create(typeof(Resource));
   });
   ```

2. **Resource Suffixes**:

    Resources are identified by language suffixes, such as `de` for German. This setup also enables localization for model data annotations:

    ```csharp
    [Display(Name = "ProjectName", ResourceType = typeof(Resource))]
    [Required(AllowEmptyStrings = false)]
    public string Name { get; set; }
    ```

3. **Supported Cultures**:

    Supported cultures and the default culture are configured in `PAPWeb.Program.cs`:

    ```csharp
    builder.Services.Configure<RequestLocalizationOptions>(options =>
    {
        options.ApplyCurrentCultureToResponseHeaders = true;
        List<CultureInfo> supportedCultures = new()
        {
            new("de"),
            new("en"),
        };
        options.DefaultRequestCulture = new("de"); // Set default to German
        options.SupportedCultures = supportedCultures;
        options.SupportedUICultures = supportedCultures;
    });
    ```

## Persisting and Applying Request Culture

The application persistently saves and applies the user's language selection using the following steps:

1. **Saving the Language**:

    When a user selects a language in the UI, it is stored in the database.

2. **IClaimsTransformation**:

    On each request, an **IClaimsTransformation** loads the saved language from the database and adds it as a claim to the user's **ClaimsIdentity**.

3. **RequestCultureMiddleware**:

    The **RequestCultureMiddleware** reads the language claim and applies the appropriate culture to the request. A **RequestCulture cookie** is generated based on this culture.

This process ensures that the user's language preference is persistently stored and applied with every request, enhancing the user experience.

## Using the Localizer

To apply localization in Razor pages or controllers, the localizer is injected:

- **In Razor Pages**:

    Inject the localizer with a reference to the resource:

    ```csharp
    @inject IStringLocalizer<Resource> Localizer
    ```

    To use it globally, add the injection to `_ViewImports.cshtml`.

- **In Controllers or Actions**:

    Inject the localizer via constructor or action method:

    ```csharp
    public class ProjectController(IStringLocalizer<Resource> localizer) { ... }

    // or
    public async Task<IActionResult> Edit(string id, [FromServices] IStringLocalizer<Resource> localizer) { ... }
    ```

## Fallback Mechanism

If a translation key is not found in the language-specific resource file, the default resource file is used. If the key is also missing there, the key itself is displayed. The application uses English terms as keys, and provides the German translation as the value.

This setup ensures smooth localization and fallback handling throughout the application.

## Extend the resources

Weitere Informationen finden Sie in der Dokumentation: [How to Extend PAP — Customise Labels](../EXTEND_PAP#customise-labels).
