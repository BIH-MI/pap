#!/usr/bin/env bash
set -euo pipefail

# Simple deploy script for Docker Compose (profiles supported)
#
# Defaults:
#   ENV_FILE=.env.dev
#   BASE_COMPOSE_FILE=docker-compose.yml
#   OVERLAY_COMPOSE_FILE=docker-compose.prod.yml  (optional)

# Examples:
#   ./deploy.sh
#   ENV_FILE=.env.uat OVERLAY_COMPOSE_FILE=docker-compose.uat.yml ./deploy.sh
#   OVERLAY_COMPOSE_FILE= ./deploy.sh
#   PRUNE_IMAGES=false ./deploy.sh

ENV_FILE="${ENV_FILE:-.env.dev}"
BASE_COMPOSE_FILE="${BASE_COMPOSE_FILE:-docker-compose.yml}"
OVERLAY_COMPOSE_FILE="${OVERLAY_COMPOSE_FILE:-docker-compose.prod.yml}"
# the release passed by the caller wins over a PAP_VERSION in the env file
CALLER_PAP_VERSION="${PAP_VERSION:-}"

say() { printf '%s\n' "$*"; }
die() { printf 'ERROR: %s\n' "$*" >&2; exit 1; }

need_cmd() {
  command -v "$1" >/dev/null 2>&1 || die "Missing command: $1"
}

need_cmd docker

COMPOSE_ARGS=(-f "$BASE_COMPOSE_FILE")

# Compose v2 is "docker compose"
docker compose version >/dev/null 2>&1 || die "Docker Compose v2 not available (try updating Docker)."

[[ -f "$ENV_FILE" ]] || die "Env file not found: $ENV_FILE"
[[ -f "$BASE_COMPOSE_FILE" ]] || die "Compose file not found: $BASE_COMPOSE_FILE"
# Optional overlay
if [[ -n "${OVERLAY_COMPOSE_FILE:-}" ]]; then
  if [[ -f "$OVERLAY_COMPOSE_FILE" ]]; then
    COMPOSE_ARGS+=(-f "$OVERLAY_COMPOSE_FILE")
  else
    say "NOTE: Compose overlay not found, continuing without: $OVERLAY_COMPOSE_FILE"
  fi
fi

# Load env into current shell for validation only (safe parsing: no shell evaluation)
while IFS='=' read -r key value; do
  # skip empty lines and comments
  [[ -z "${key}" || "${key}" =~ ^[[:space:]]*# ]] && continue

  # trim whitespace around key
  key="$(echo "$key" | xargs)"

  # keep everything after the first '=' as value (supports '=' in values)
  # (the read above already split at the first '=')
  value="${value%$'\r'}"

  # remove optional surrounding quotes (simple case)
  value="${value%\"}"; value="${value#\"}"
  value="${value%\'}"; value="${value#\'}"

  export "$key=$value"
done < "$ENV_FILE"

if [[ -n "$CALLER_PAP_VERSION" ]]; then
  export PAP_VERSION="$CALLER_PAP_VERSION"
fi

# PAP_VERSION is the release tag of PAPWeb and the worker (passed by the pipeline, never "latest")
[[ -n "${PAP_VERSION:-}" ]] || die "PAP_VERSION is required (tag of PAPWeb and the worker, e.g. v2.3.19)."
[[ "${PAP_VERSION}" != "latest" ]] || die "PAP_VERSION must be a release tag, not 'latest'."

# Required variables in production
required_vars=(
  "ENVIRONMENT"
  "PAP_IMAGE"
  "PAP_WORKER_IMAGE"
  "DBUSER"
  "DBPWD"
  "DBDATAFOLDER"
  "DBBACKUPFOLDER"
  "CERTFOLDER"
  "CERTFILE"
  "CERTPWD"
  "ADMINEMAIL"
  "ADMINPWD"
  "HASHINGSALT"
)

missing=()
for v in "${required_vars[@]}"; do
  if [[ -z "${!v:-}" ]]; then
    missing+=("$v")
  fi
done

if (( ${#missing[@]} > 0 )); then
  die "Missing required env vars in $ENV_FILE: ${missing[*]}"
fi

# if [[ "${ENVIRONMENT}" != "Production" ]]; then
#   die "ENVIRONMENT must be 'Production' for deploy, got: '${ENVIRONMENT}'"
# fi

# Optional: sanity checks
if [[ ! -d "${CERTFOLDER}" ]]; then
  die "CERTFOLDER does not exist: ${CERTFOLDER}"
fi
if [[ ! -f "${CERTFOLDER}/${CERTFILE}" ]]; then
  die "Certificate file not found: ${CERTFOLDER}/${CERTFILE}"
fi

say "== Deploying with =="
say "  ENV_FILE:           $ENV_FILE"
say "  BASE_COMPOSE_FILE:  $BASE_COMPOSE_FILE"
say "  OVERLAY_COMPOSE_FILE:  $OVERLAY_COMPOSE_FILE"
say "  Project:            ${COMPOSE_PROJECT_NAME:-<default>}"
say "  PAP image:          ${PAP_IMAGE}:${PAP_VERSION}"
say "  Worker image:       ${PAP_WORKER_IMAGE}:${PAP_VERSION}"
say ""

# Pull (safe even if images are local)
say "== Pulling images =="
docker compose "${COMPOSE_ARGS[@]}" --env-file "$ENV_FILE" pull

# Start/Update
say "== Starting stack =="
docker compose "${COMPOSE_ARGS[@]}" --env-file "$ENV_FILE" up -d --remove-orphans

# Show status
say ""
say "== Status =="
docker compose "${COMPOSE_ARGS[@]}" --env-file "$ENV_FILE" ps

# The running containers must use exactly the deployed release
for container in pap2 papworker; do
  running="$(docker inspect --format '{{.Config.Image}}' "$container" 2>/dev/null || true)"
  [[ "$running" == *":${PAP_VERSION}" ]] || die "$container runs '${running:-<missing>}', expected tag ${PAP_VERSION}"
  say "  $container: $running"
done

# Optional cleanup
if [[ "${PRUNE_IMAGES:-true}" == "true" ]]; then
  say ""
  say "== Pruning unused images =="
  docker image prune -f
fi

say ""
say "Done."
