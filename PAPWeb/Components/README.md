# Dynamic menu using a view component

A **view component** is used in the project to create a dynamic menu. This menu is displayed as a **sidebar** within the application and adapts itself based on the authorisations of the user currently logged in.

## Functionality

- The **View component** generates the menu dynamically by checking the user's authorisations.
- Depending on the rights assigned, the menu is adapted so that users only see the functions for which they have authorisations.
- The menu component is integrated into the main layout and is called with `@Component.InvokeAsync(typeof(NavigationMenu))` in the layout file to ensure that the menu remains consistent on all pages.

This implementation makes the menu flexible and user-specific, which improves user guidance and prevents unauthorised access to certain areas.
