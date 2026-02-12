# User administration and user management area

In this project, an **Area** is used to implement user administration and user management in a modular and structured way. An **Area** in **ASP.NET Core MVC** is used for the logical separation of functional areas and contains its own **Controllers**, **Views** and **Routes**.

## Account Controller

The **Account Controller** manages the login and registration process as well as password management. This includes

- User login and logout (local and AD)
- Multifactor authentication
- Registration of new users
- Password recovery

## Management Controller

The **Management Controller** handles the administration of user roles and authorisations:

- Administration of user profiles
- Editing user information

In this application, an **Area** is used to clearly separate the user administration and user management from the actual application. This allows us to organise and manage the controllers, views and routes for these functionalities in isolation from other parts of the application. In this way, user management can be developed independently, which ensures a clear structure and a clean separation of responsibilities.
