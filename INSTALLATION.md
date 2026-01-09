# Installation Guide: Deployment of the Project request Portal (PAP)

## Table of Contents
- [Introduction](#introduction)
- [Technology Stack](#technology-stack)
- [Requirements](#requirements)
- [Project Structure](#project-structure)
- [Configuration](#configuration)
- [Certificate Preparation](#certificate-preparation)
- [Branding System (Optional)](#branding-system-optional)
- [AppSettings Configuration](#appsettings-configuration)
- [Docker Compose Configuration](#docker-compose-configuration)
- [Building and Running the Application](#building-and-running-the-application)
- [Stopping the Application](#stopping-the-application)
- [Database Seeding](#database-seeding)

## Introduction

The **Project Request Portal (PAP)** is a web application that enables institutions to use a standardized application and approval process for managing project requests (requests for data and samples).  
It also provides support for the execution and documentation of the entire approval workflow.

This document describes how to deploy PAP using **Docker**, **Kestrel**, and **PostgreSQL**, and how to configure environment variables, certificates, branding, and runtime behavior.

## Technology Stack

PAP is built using modern, stable technologies:

- **.NET 8.0**
- **ASP.NET Core MVC 8**
- **Entity Framework Core 8**
- **PostgreSQL 15.6**
- **Bootstrap 5.2.3**
- **jQuery 3.6**
- **Serilog 8.0** for structured logging
- **Kestrel** as the web server
- **OpenLDAP** support via System.DirectoryServices.Protocols / library Libldap 2.5.0

## Requirements

You need the following tools installed:

- Git (SSH or HTTPS)
- Docker Engine + Docker Compose
- .NET SDK 8 (optional for certificate creation)
- OpenSSL (optional for certificate creation)
- Optional: CI/CD tooling (GitLab recommended)

## Project Structure

```
├── PAPDomain
├── PAPResources
├── PAPWeb
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── appsettings.Production.json
│   └── Dockerfile
├── compose.yml
├── .gitlab-ci.yml
├── .env
├── deploy_script.sh
```

## Configuration

Clone the repository:

```bash
git clone https://gitrepository.com/group/PAP.git
```

## Certificate Preparation

PAP requires an HTTPS certificate in `.pfx` format.  
You may use:

- A real certificate (recommended for production)
- A development certificate
- A self‑signed certificate via OpenSSL or `dotnet dev-certs`

### Using dotnet dev-certs (Windows)

```powershell
dotnet dev-certs https --clean
dotnet dev-certs https -ep $env:USERPROFILE\.aspnet\https\papcert.pfx -p "YourPassword" --trust
```

### Using dotnet dev-certs (Linux)

```bash
sudo apt install dotnet-sdk-8.0
dotnet dev-certs https -ep ~/.aspnet/https/papcert.pfx -p "YourPassword" --trust
```

### Using OpenSSL (ECC)

```bash
openssl ecparam -name secp384r1 -genkey -noout -out private.key
openssl req -x509 -new -key private.key -out certificate.crt -days 365 -sha384
openssl pkcs12 -export -out certificate.pfx -inkey private.key -in certificate.crt -passout pass:YourPassword
```

## Branding System (Optional)

The application can be **branded** using a dedicated NuGet package that overrides default `.resx` files.

Branding allows:

- Customized UI text  
- Customized email templates  
- Organization-specific terminology  
- A full OSS version without branding (default)

### How Branding Works

Resource branding is applied **during the build of the application**, not when the container is started.

When the Docker image is built, the build process (`dotnet build` / `dotnet publish`) evaluates the `PrivateBranding` flag.  

```
PrivateBranding = true
```

If branding is enabled, the branding resources are compiled into the application assemblies.

Once the Docker image has been created:

- All resources are already embedded in the binaries
- The container startup does **not** affect branding
- Runtime environment variables cannot enable or change branding

> **Important:**  
> To change or update branding, a **new Docker image must be built**.  
> Running containers will always use the branding state that was active at build time.
> The `PRIVATE_BRANDING` variable must be passed as a **build argument**.
> Setting it only as an environment variable is not sufficient.
>
> When using Docker Compose, ensure that `PRIVATE_BRANDING` is defined under `build.args`.

This design ensures deterministic builds and prevents accidental runtime configuration changes.

During build:

1. The branding NuGet feed is registered.
2. The `PAP.Resources.Branding` package is restored.
3. All `.resx` files inside the package **replace** the OSS resources.
4. Satellite assemblies are generated automatically.

### Enabling Branding (CI/CD)

```yaml
variables:
  PRIVATE_BRANDING: "true"
```

### Local Development

```bash
dotnet build /p:PrivateBranding=true
```

### If Branding Package Is Not Available

Users can simply build without branding:

```
PRIVATE_BRANDING=false
```

The OSS version remains fully functional.

## AppSettings Configuration

The configuration is defined in:

- `appsettings.json` → base settings
- `appsettings.Development.json`
- `appsettings.Production.json`

All settings can be overridden using **environment variables**, e.g.:

```
EMailSettings__Host=smtp.server.com
AdminEmailAdress=admin@example.org
DbPassword=SECRET
```

This is essential for Docker deployments.

## Docker Compose Configuration

The `compose.yml` file defines:

- The web application container  
- The PostgreSQL database  
- An automated backup container  

Example folder structure:

```
├── pap/
│   └── PAPWeb/Dockerfile
├── compose.yml
├── .env
```

### Important Environment Variables

- `ENVIRONMENT`
- `CERTFILE`, `CERTPWD`
- `DBUSER`, `DBPWD`
- `ADMINEMAIL`, `ADMINPWD`
- `EMAILHOST`, `EMAILFROM`, `EMAILPORT`
- `LDAPSERVER`, `LDAPPORT`, `LDAPSEARCHBASE`
- `ORGANISATION`, `STDROLE`

### Starting the Application

```bash
docker compose up -d
```

### Stopping

```bash
docker compose down --remove-orphans
```

## Database Seeding

The application seeds:

- Admin user  
- Roles and permissions  
- ICD-10 catalog  
- Biospecimen catalog  
- Test users in Development mode  

This is triggered on first run in `Program.cs`.

## Full Functionality Without Branding

The application builds perfectly in OSS mode:

```
PRIVATE_BRANDING=false
```

This ensures full usability without internal packages.
