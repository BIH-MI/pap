# Models area of the application

The **Models** folder of the application is divided into various subfolders that take on specific tasks. All data models, ViewModels and configuration logic for mapping and model binding are managed here.

## ViewModels

The **ViewModels** folder contains all ViewModels that are used for the various views of the application. ViewModels are special data structures that are prepared for display in the user interface and transport the data between the controllers and views.

## Profiles

The **Profiles** folder contains configurations for **AutoMapper**, a framework that automates the mapping between different objects. **AutoMapper** facilitates the conversion of **DomainModels** (e.g. database objects) into **ViewModels** and vice versa without the need to manually write mapping code. This avoids *overposting*, simplifies the code for data transfer and increases maintainability as fewer manual mappings are required. This folder contains all the profiles that define the rules for mapping the objects between the domain models and the ViewModels or between them.

## ModelBinder

The **ModelBinder** folder contains a custom **ModelBinder** that automatically removes leading and trailing whitespace from **Strings** before they are passed to the controller action. This custom binder improves data quality and avoids problems with unwanted spaces in user input.
