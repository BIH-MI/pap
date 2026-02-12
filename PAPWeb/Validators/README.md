# Validators folder

The ``Validators`` folder contains custom validators that are used to validate models in the application. These validators use different mechanisms for validation:

1. **ValidateAttribute and IClientModelValidator**: These validators implement the `ValidateAttribute` and `IClientModelValidator` interface to enable server-side and client-side validations. ValidateAttribute is used to define custom validation logic on the server side, while IClientModelValidator transfers the validation logic to the client side.

2. **FluentValidation**: Some validators in the folder use the FluentValidation library to provide a fluent and expressive API for validation. FluentValidation makes it possible to define complex validation rules in a readable and maintainable way.

These validators guarantee that data integrity and consistency is maintained in the application by ensuring that the input data conforms to the defined rules.
