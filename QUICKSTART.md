# Quick Start Guide — Project Request Portal (PAP)

This guide provides the **minimal steps** required to run the PAP application using **Docker**, **Kestrel**, and **PostgreSQL**.  
It assumes **no branding**, **default OSS mode**, and focuses on **fast setup**.

# 1. Requirements

Install the following:

- **Docker Engine** + **Docker Compose**
- **Git**
- **A valid HTTPS certificate (.pfx)**  
  (Self-signed is fine for testing)

Optional (for certificate generation):
- **dotnet SDK 8**
- **OpenSSL**

# 2. Clone the Repository

```bash
git clone https://gitrepository.com/group/PAP.git
cd PAP
```

# 3. Prepare Your HTTPS Certificate

The app **must** run with HTTPS. Use your own certificate or generate one:

### Self-signed certificate (fastest)

```bash
dotnet dev-certs https --clean
dotnet dev-certs https -ep ./papcert.pfx -p "Password123!" --trust
```

Place the `.pfx` file in a folder that will be mounted into Docker (example below).

# 4. Configure Environment Variables (`.env`)

Create a file named **.env** in the same directory as `compose.yml`.  
Example minimal configuration:

```
ENVIRONMENT=Production

# Certificate
CERTFOLDER=./cert
CERTFILE=papcert.pfx
CERTPWD=Password123!

# Database
DBUSER=postgres
DBPWD=MyStrongDbPassword
DBDATAFOLDER=./dbdata

# Email Settings
EMAILHOST=smtp.server.local
EMAILPORT=25
EMAILFROM=pap@example.org
EMAILUSERNAME=
EMAILPWD=
USEEMAILPICKUPDIR=false

# Admin User
ADMINEMAIL=admin@example.org
ADMINPWD=Admin1234$

# LDAP (optional)
LDAPHOST=ldap.local
LDAPDOMAIN=local

# Organisation footer text
ORGANISATION=My Organisation

# Logging
LOGDIR=./logs
EMAILPICKUPDIR=./emails
```

Create the referenced folders and ensure they are writable for the container user:

```bash
mkdir -p cert dbdata logs emails
cp papcert.pfx cert/
```

> [!NOTE]
> 
> The mounted folders (dbdata, logs, emails) must be writable by the user inside the container.
In the default setup the container runs as root, so no extra permission changes are usually needed.
If you run the container as a non-root user, make sure the host directories are owned by that user or have appropriate write permissions, for example:
> ```bash
> chown -R 1000:1000 dbdata logs emails
> chmod -R u+rwX dbdata logs emails
> ```
> (replace 1000:1000 with the UID:GID used by your container image, if different).

# 5. Start the Application

```bash
docker compose up -d
```

This will:

- build/start the **web application**
- build/start the **PostgreSQL database**
- run the **backup container**
- seed the database on first start

# 6. Access the Application

➡ **https://localhost**  
or  
➡ **https://<>your-server-ip<>**

(Default HTTPS is on port 443)

# 7. Default Seeding (First Run Only)

On first startup PAP will automatically create:

- Admin user  
- Roles & permissions  
- ICD-10 catalog  
- Biospecimen catalog  
- Test users (only in Development)

Log in with:

- **Admin Email** → value from `.env` (`ADMINEMAIL`)
- **Password** → value from `.env` (`ADMINPWD`)

# 8. (Optional) Branding Mode

Branding is **not required** for OSS usage.

If needed, enable in CI/CD or local build:

```bash
dotnet build /p:PrivateBranding=true
```

Otherwise PAP runs in clean OSS mode.

# 9. Stop the Application

```bash
docker compose down --remove-orphans
```
