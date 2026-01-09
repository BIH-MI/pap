# Services Folder Documentation

The `Services` folder contains the various service components of the application that handle domain-specific business logic and integrations with external systems.  
It includes the **Email Service**, as well as several generic and specialized services used to communicate with external platforms and directory services.

## Overview of Services

### 1. Email Service
The **Email Service** is responsible for sending emails from within the application.  
It uses Razor view templates to generate email content and an email model that encapsulates the sending logic.

**Used libraries:**
- **FluentEmail Core** – Provides a fluent API for building and rendering emails; supports Razor templates.
- **MailKit .NET** – Handles SMTP-based email delivery; stable, high-performance, and highly configurable.

**Current implementation:**
- The template `GenericEmail.cshtml` is used by default.
- Templates can be extended or customized to meet specific project requirements.

### 2. ExternalData Service (Generic)
The **ExternalData Service** is a generic reusable service that provides shared functionality for working with external data sources.  
It serves as a common foundation for other services to avoid code duplication and ensure consistent interfaces.

It is used by:
- GitLab Service  
- REDCap Service

> If no token is specified in the configuration, the service will not be used.

### 3. GitLab Service
The **GitLab Service** uses the ExternalData Service to create, update, or retrieve data within a GitLab project area.

**Key responsibilities:**
- Creating project items (Issues, objects)
- Synchronizing metadata
- Communicating with GitLab API endpoints

### 4. REDCap Service
The **REDCap Service** enables data transfer and synchronization between the application and a REDCap project.

**Functionality:**
- Importing and exporting form data
- Managing project-related data synchronization
- Using the REDCap API through the ExternalData Service

### 5. LDAP Service
The **LDAP Service** provides authentication and directory-querying functionality for user and group information.

**Supported directory implementations:**
- OpenLDAP with System.DirectoryServices
- libldap (linux)

**Key responsibilities:**
- Validating user logins
- Querying users masterdata
- Integrating with Active-Directory–compatible authentication mechanisms

## Summary
The `Services` folder centralizes all services that implement internal logic or interface with external systems.  
By separating logic into specialized services (Email, GitLab, REDCap, LDAP) and using the generic ExternalData Service, the structure remains modular, maintainable, and scalable.

