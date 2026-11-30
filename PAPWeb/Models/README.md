# Models area of the application

The **Models** folder of the application is divided into various subfolders that take on specific tasks. All data models, ViewModels and configuration logic for mapping and model binding are managed here.

## ViewModels

The **ViewModels** folder contains all ViewModels that are used for the various views of the application. ViewModels are special data structures that are prepared for display in the user interface and transport the data between the controllers and views.

## Mappers

The **Mappers** folder contains the mappings between **DomainModels** (e.g. database objects) and **ViewModels** and back. They are written with **Mapperly** (`[Mapper]` partial classes), which generates the mapping code at compile time; a target member without a source fails the build. Mapping only the members of the ViewModel avoids *overposting*. Values that are derived or need services (tenant names, localised texts, hashed ids) are set in small helper methods next to the generated ones. `MapperDefaults.cs` holds the project-wide settings, and `AddPapMappers()` registers the mappers that need services.

## ModelBinder

The **ModelBinder** folder contains a custom **ModelBinder** that automatically removes leading and trailing whitespace from **Strings** before they are passed to the controller action. This custom binder improves data quality and avoids problems with unwanted spaces in user input.
