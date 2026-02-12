# Structure of this .NET Core MVC web project

The **.NET Core MVC web project PAP II** is divided into different folders and files, each of which takes on specific tasks within the application. The structure helps to ensure a clear separation of responsibilities and improve the maintainability of the project.

## Folder structure

- **[Components](Components/README.md)**: Contains user-defined components that are used in views, such as dynamic menus or special widgets.

- **[Areas](Areas/Identity/README.md)**: A directory for modularising large applications by separating different areas (e.g. "Identity") that have their own controllers, views and routes in order to encapsulate specific functionalities such as authentication and user management.
  
- **[Controllers](Controllers/README.md)**: Contains the application's controllers that process HTTP requests and control the business logic. Each controller interacts with the corresponding models and views.

- **[Data](Data/README.md)**: Manages the initialisation of the database. This contains classes for the **seeding** of data and initialisation when the application is started.

- **[EmailTemplates](EmailTemplates/README.md)**: Contains predefined email templates that are used for sending emails from within the application.

- **[Extensions](Extensions/README.md)**: Contains **Extension methods** that extend the functionality of existing classes without changing them.

- **Helpers**: Small helper classes that perform recurring tasks, such as formatting, calculations or other frequently used functions.

- **[Models](Models/README.md)**: Contains the **DataModels** of the application as well as the **ViewModels** for data transfer between controller and view.

- **[Services](Services/README.md)**: Implements email services and can be used for further services implementations for the business logic of the application. Services provide methods for processing data called by the controllers.

- **[Shared](Shared/README.md)**: Contains reusable functionalities that are used throughout the application, such as authentication, authorisation, data access and middleware.

- **[Validators](Validators/README.md)**: Contains user-defined validations for input data, e.g. for forms, to ensure that the data is correct before it is processed.

- **[Views](Views/README.md)**: Contains the **Razor Views** that render the HTML markup for the application's user interface. This includes layouts, partials and specific pages for different areas of the application.

- **wwwroot**: Contains static files such as CSS, JavaScript, images and other resources that are loaded by the browser.

## Files

- **appsettings.json**: Contains application configuration data such as connection strings, API keys and other settings required at runtime.

- **libman.json**: Manages client-side libraries that are loaded via **LibMan** (Library Manager), such as Bootstrap or jQuery.

- **.editorconfig**: Defines the code formatting rules and conventions that should be followed by all developers in the project to ensure a consistent code format.
