# Installation Guide: Deployment of the Project Application Portal (PAP)

## Table of Contents
- [Introduction](#introduction)
- [Technology Stack](#technology-stack)
- [Requirements](#requirements)
- [Project Structure](#project-structure)
- [Configuration](#configuration)
- [Certificate Preparation](#certificate-preparation)
- [Worker Admin API (mutual TLS)](#worker-admin-api-mutual-tls)
- [Branding System (Optional)](#branding-system-optional)
- [AppSettings Configuration](#appsettings-configuration)
- [Docker Compose Configuration](#docker-compose-configuration)
- [Building and Running the Application](#building-and-running-the-application)
- [Stopping the Application](#stopping-the-application)
- [Database Seeding](#database-seeding)

## Introduction

The **Project Application Portal (PAP)** is a web application that enables institutions to use a standardized application and approval process for managing project requests (requests for data and samples).  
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

## Worker Admin API (mutual TLS)

The worker can be paused, resumed and queried by system administrators on the page
*Administration → Worker control* in PAPWeb. The worker accepts these calls only from PAPWeb:
its admin API listens on port 8443 inside the Docker network (no published port) and requires a
client certificate issued by your internal CA whose SHA-256 fingerprint is on an allow list.
Without configuration the admin API and the page are disabled.

Create the certificates once (keep `ca.key` offline or in your secret store):

```bash
# 1. internal CA
openssl ecparam -name prime256v1 -genkey -noout -out ca.key
openssl req -x509 -new -key ca.key -sha256 -days 3650 -subj "/CN=PAP internal CA" \
  -addext "basicConstraints=critical,CA:TRUE" -addext "keyUsage=critical,keyCertSign,cRLSign" -out ca.crt

# 2. server certificate of the worker (SAN = host name PAPWeb uses: papworker)
openssl ecparam -name prime256v1 -genkey -noout -out worker.key
openssl req -new -key worker.key -subj "/CN=papworker" -out worker.csr
openssl x509 -req -in worker.csr -CA ca.crt -CAkey ca.key -CAcreateserial -sha256 -days 825 -out worker.crt \
  -extfile <(printf "subjectAltName=DNS:papworker\nextendedKeyUsage=serverAuth\nkeyUsage=critical,digitalSignature")
openssl pkcs12 -export -out worker.pfx -inkey worker.key -in worker.crt -passout pass:YourWorkerPassword

# 3. client certificate of PAPWeb
openssl ecparam -name prime256v1 -genkey -noout -out papweb.key
openssl req -new -key papweb.key -subj "/CN=pap2" -out papweb.csr
openssl x509 -req -in papweb.csr -CA ca.crt -CAkey ca.key -CAcreateserial -sha256 -days 825 -out papweb.crt \
  -extfile <(printf "extendedKeyUsage=clientAuth\nkeyUsage=critical,digitalSignature")
openssl pkcs12 -export -out papweb.pfx -inkey papweb.key -in papweb.crt -passout pass:YourPapWebPassword

# 4. fingerprint of the PAPWeb client certificate for the worker's allow list
openssl x509 -in papweb.crt -noout -fingerprint -sha256
```

Copy `ca.crt`, `worker.pfx` and `papweb.pfx` into `WORKER_CERTFOLDER` (default `./certs/worker`) and set:

```env
WORKER_SERVER_CERT=/worker-certs/worker.pfx
WORKER_SERVER_CERTPWD=YourWorkerPassword
WORKER_CLIENT_CA=/worker-certs/ca.crt
WORKER_CLIENT_THUMBPRINT=<fingerprint from step 4>
WORKER_ADMIN_URL=https://papworker:8443
WORKER_CLIENT_CERT=/worker-certs/papweb.pfx
WORKER_CLIENT_CERTPWD=YourPapWebPassword
WORKER_SERVER_CA=/worker-certs/ca.crt
```

**Rotation:** issue a new PAPWeb client certificate, add its fingerprint to the allow list
(`AdminApi__AllowedClientThumbprints__1`), deploy, switch PAPWeb to the new certificate, then remove
the old fingerprint. The page additionally requires the system administrator flag and the
permissions `Operations.View` (status) and `Operations.Control` (pause/resume); every control action
is logged with the user id.

## Branding System (Optional)

The application can be **branded** using a dedicated NuGet package that overrides default `.resx` files.
A sample package with the neutral texts of PAP, instructions and a publishing workflow is available at
<https://github.com/BIH-MI/pap-branding>.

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
2. The `pap-branding` package is restored, in the version referenced in `PAPResources/PAPResources.csproj`.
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

| File | Used by | Purpose |
|---|---|---|
| `docker-compose.yml` | everyone | Base: PAP (`pap2`), worker (`papworker`, profile `worker`), PostgreSQL, `cert-init`; safe local defaults for every variable |
| `docker-compose.override.yml` | local quick start | Builds the images from the sources. Loaded automatically by `docker compose up` **without** `-f` |
| `docker-compose.branding.yml` | optional | Branding build with the private package feed |
| `docker-compose.prod.yml` | servers | Pulls released images, restart policy, backup container, fixed container names, always starts the worker |

**Local quick start:** `docker compose up -d`, see [QUICKSTART.md](QUICKSTART.md).

**Servers** name the files explicitly, so the override file is never used and nothing is built:

```bash
PAP_VERSION=v2.3.19 docker compose -f docker-compose.yml -f docker-compose.prod.yml --env-file .env.prod up -d
```

`PAP_IMAGE` and `PAP_WORKER_IMAGE` (in the env file) name the images in the registry; `PAP_VERSION`
is their common tag. A release is always the same version of PAP and the worker.

### Important Environment Variables

- `ENVIRONMENT`
- `PAP_IMAGE`, `PAP_WORKER_IMAGE`, `PAP_VERSION`
- `CERTFILE`, `CERTPWD`
- `DBUSER`, `DBPWD`, `DBDATAFOLDER`, `POSTGRES_PUBLISH`
- `ADMINEMAIL`, `ADMINPWD`
- `EMAILHOST`, `EMAILFROM`, `EMAILPORT`
- `LDAPSERVER`, `LDAPPORT`, `LDAPSEARCHBASE`
- `ORGANISATION`, `STDROLE`
- `WORKER_*` (worker admin API, see [Worker Admin API (mutual TLS)](#worker-admin-api-mutual-tls))
- `DPKEYDIR` (Data Protection keys, see below)

All variables: [.env.schema.md](.env.schema.md).

### Data Protection Keys

PAP protects the sign-in cookie, the antiforgery tokens of forms and the tokens in mail links (password reset, e-mail
confirmation) with ASP.NET Core Data Protection keys. They are stored in the volume `DPKEYDIR` (default `./dpkeys`,
mounted at `/app/keys`). If the keys are lost, e.g. because the folder is not persisted, every new container signs
all users out, open forms fail once and mailed links stop working.

- Keep the folder across deployments; create it before the first start and make it readable only for the container
  user, e.g. `mkdir -p dpkeys && chmod 700 dpkeys`. The keys in it are not encrypted.
- Include it in the server backup (it is not part of the database dump).
- Without the setting `DataProtection__KeysPath` (e.g. when running from Visual Studio) the keys are kept in the
  user profile.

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
