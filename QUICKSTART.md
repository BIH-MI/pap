# Quick Start Guide — Project Application Portal (PAP)

Run PAP on your own machine with **one command** and the default settings: no `.env` file,
no certificate, no registry. This setup is for trying PAP out and for development, not for
production (see [INSTALLATION.md](INSTALLATION.md)).

# 1. Requirements

- **Docker Engine** with **Docker Compose v2.24 or later** (Docker Desktop on Windows and macOS)
- **Git**
- Free ports **8443** (PAP) and **5432** (PostgreSQL, bound to `127.0.0.1` only)

# 2. Clone and start

```bash
git clone https://github.com/BIH-MI/pap.git
cd pap
docker compose up -d
```

The first start builds the images from the sources and takes a few minutes. Docker Compose
loads `docker-compose.yml` and `docker-compose.override.yml` automatically. It then

- creates a self-signed certificate in `./certs` (`cert-init`)
- starts PostgreSQL with its data in the Docker volume `pap-data`
- starts PAP in the `Development` environment and seeds the database on the first start

Check the state with `docker compose ps` and the logs with `docker compose logs -f pap2`.

# 3. Open PAP

Open **https://localhost:8443** and accept the browser warning for the self-signed certificate.

| | |
|---|---|
| Admin e-mail | `admin@localhost.io` |
| Password | `admin123` |

The `Development` seed also creates test users. E-mails are not sent; they are written as files
to `./emails`.

# 4. Optional: worker

The worker imports projects from FDPG and needs Keycloak and FDPG settings. It is not started by
default. To start it as well:

```bash
docker compose --profile worker up -d
```

# 5. Own settings

Copy the template and change only what you need; every variable has a default:

```bash
cp .env.example .env
```

Docker Compose reads `.env` automatically. All variables are described in
[.env.schema.md](.env.schema.md); LDAP, GitLab, REDCap, the worker admin API and production
deployments are covered in [INSTALLATION.md](INSTALLATION.md).

Optional branding build (needs access to the private package feed):

```bash
docker compose -f docker-compose.yml -f docker-compose.override.yml -f docker-compose.branding.yml up -d --build
```

# 6. Update, stop, reset

```bash
git pull && docker compose up -d --build   # rebuild after an update
docker compose down                        # stop, data is kept
docker compose down -v                     # stop and delete the database volume
```

`docker compose down -v` deletes all PAP data of this setup. Remove `./certs`, `./emails` and
`./logs` as well for a completely fresh start.

# 7. Servers

Servers do not build: they pull released images and name their compose files explicitly, so
`docker-compose.override.yml` is not used there:

```bash
PAP_VERSION=v2.3.19 docker compose -f docker-compose.yml -f docker-compose.prod.yml --env-file .env.prod up -d
```

`PAP_IMAGE`, `PAP_WORKER_IMAGE` and `PAP_VERSION` select the images of PAP and the worker; both
always use the same version. See [INSTALLATION.md](INSTALLATION.md).
