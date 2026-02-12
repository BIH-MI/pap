# Controller area of the application

The **Controller** folder contains all of the application's controllers, which are responsible for processing browser requests, retrieving model data and view templates that return a response. Each controller derives from the **BaseController** base class, which provides basic functions such as consistent logging within the application.

## Functions of the controller

- **Process requests**: The controllers receive HTTP requests, process the corresponding data and forward the results to the corresponding views.
- **GET and POST requests**: There are various **Actions** within the controllers that process GET and POST requests.
- **Manage user interactions**: They control the user's interactions with the application by implementing the logic for displaying pages and editing forms.
- **Security and authorisation checks**: They perform authentication and authorisation checks to ensure that users can only access the functions for which they are authorised.
